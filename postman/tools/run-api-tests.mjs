#!/usr/bin/env node
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { spawn, spawnSync } from 'node:child_process';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

import { findSection, listSections, loadCollection } from './collection.mjs';
import { writeReport } from './report.mjs';

const TOOLS_DIR = path.dirname(fileURLToPath(import.meta.url));
const POSTMAN_DIR = path.resolve(TOOLS_DIR, '..');
const ROOT_DIR = path.resolve(POSTMAN_DIR, '..');

const DEFAULTS = {
  baseUrl: 'https://localhost:8443',
  collection: path.join(POSTMAN_DIR, 'collections', 'Marketplace'),
  reportsDir: path.join(POSTMAN_DIR, 'reports'),
  expectations: path.join(TOOLS_DIR, 'expectations.json'),
  timeout: 30000,
};

const COLOR = Boolean(process.stdout.isTTY) && !process.env.NO_COLOR;
const paint = (code, text) => (COLOR ? `\x1b[${code}m${text}\x1b[0m` : text);
const colors = {
  bold: (text) => paint('1', text),
  dim: (text) => paint('2', text),
  red: (text) => paint('31', text),
  green: (text) => paint('32', text),
  yellow: (text) => paint('33', text),
  blue: (text) => paint('34', text),
  cyan: (text) => paint('36', text),
  gray: (text) => paint('90', text),
};

function usage() {
  return `Usage: node postman/tools/run-api-tests.mjs [options]

Run the enabled Postman sections in postman/collections/Marketplace and write an
HTML report. Sections marked "future" are skipped unless selected explicitly.

Options:
  --section <id|slug|name>  Run one section (for example: 1, 2, api-basics)
  --base-url <url>          Override the API base URL (default: ${DEFAULTS.baseUrl})
  --collection <dir>        Collection directory (default: postman/collections/Marketplace)
  --reports-dir <dir>       Report output directory (default: postman/reports)
  --expectations <file>     Expected-status config (default: postman/tools/expectations.json)
  --timeout <ms>            Per-request HTTP timeout (default: 30000)
  --list                    List available sections and exit
  --open                    Open the HTML report when the run completes
  --keep-temp               Keep temporary request/response files
  --help                    Show this help

Examples:
  node postman/tools/run-api-tests.mjs --list
  node postman/tools/run-api-tests.mjs --section 1
  node postman/tools/run-api-tests.mjs --section api-basics --base-url https://localhost:8443
`;
}

function parseArgs(argv) {
  const args = {
    collection: DEFAULTS.collection,
    reportsDir: DEFAULTS.reportsDir,
    expectations: DEFAULTS.expectations,
    baseUrl: DEFAULTS.baseUrl,
    timeout: DEFAULTS.timeout,
    section: null,
    open: false,
    list: false,
    keepTemp: false,
    help: false,
  };

  const needValue = (name, index) => {
    const value = argv[index + 1];
    if (value === undefined || value.startsWith('--')) {
      throw new Error(`Option ${name} requires a value.`);
    }
    return value;
  };

  for (let index = 0; index < argv.length; index += 1) {
    const argument = argv[index];
    if (argument === '--help' || argument === '-h') {
      args.help = true;
    } else if (argument === '--list') {
      args.list = true;
    } else if (argument === '--open') {
      args.open = true;
    } else if (argument === '--no-open') {
      args.open = false;
    } else if (argument === '--keep-temp') {
      args.keepTemp = true;
    } else if (argument === '--section') {
      args.section = needValue('--section', index);
      index += 1;
    } else if (argument.startsWith('--section=')) {
      args.section = argument.slice('--section='.length);
    } else if (argument === '--base-url') {
      args.baseUrl = needValue('--base-url', index).replace(/\/+$/, '');
      index += 1;
    } else if (argument.startsWith('--base-url=')) {
      args.baseUrl = argument.slice('--base-url='.length).replace(/\/+$/, '');
    } else if (argument === '--collection') {
      args.collection = path.resolve(ROOT_DIR, needValue('--collection', index));
      index += 1;
    } else if (argument.startsWith('--collection=')) {
      args.collection = path.resolve(ROOT_DIR, argument.slice('--collection='.length));
    } else if (argument === '--reports-dir') {
      args.reportsDir = path.resolve(ROOT_DIR, needValue('--reports-dir', index));
      index += 1;
    } else if (argument.startsWith('--reports-dir=')) {
      args.reportsDir = path.resolve(ROOT_DIR, argument.slice('--reports-dir='.length));
    } else if (argument === '--expectations') {
      args.expectations = path.resolve(ROOT_DIR, needValue('--expectations', index));
      index += 1;
    } else if (argument.startsWith('--expectations=')) {
      args.expectations = path.resolve(ROOT_DIR, argument.slice('--expectations='.length));
    } else if (argument === '--timeout') {
      args.timeout = Number(needValue('--timeout', index));
      index += 1;
    } else if (argument.startsWith('--timeout=')) {
      args.timeout = Number(argument.slice('--timeout='.length));
    } else {
      throw new Error(`Unknown option: ${argument}`);
    }
  }

  if (!Number.isFinite(args.timeout) || args.timeout <= 0) {
    throw new Error('--timeout must be a positive number of milliseconds.');
  }
  return args;
}

function timestamp(date = new Date()) {
  const pad = (value) => String(value).padStart(2, '0');
  return [
    date.getFullYear(),
    pad(date.getMonth() + 1),
    pad(date.getDate()),
  ].join('') + '-' + [pad(date.getHours()), pad(date.getMinutes()), pad(date.getSeconds())].join('');
}

function postmanVersion(command) {
  const result = spawnSync(command, ['--version'], {
    encoding: 'utf8',
    timeout: 15000,
    env: { ...process.env, NO_COLOR: '1', FORCE_COLOR: '0' },
  });
  if (result.error) return null;
  const text = `${result.stdout ?? ''}\n${result.stderr ?? ''}`;
  const match = text.match(/\b(\d+\.\d+\.\d+)\b/);
  return match ? match[1] : (text.trim().split('\n').filter(Boolean).pop() ?? 'unknown');
}

function loadExpectations(file) {
  try {
    return JSON.parse(readFileSync(file, 'utf8'));
  } catch {
    return { default: [[200, 399]] };
  }
}

function normalizeRanges(value, fallback) {
  if (value === undefined || value === null) return fallback;
  if (typeof value === 'number') return [[value, value]];
  if (!Array.isArray(value) || value.length === 0) return fallback;
  if (Array.isArray(value[0])) {
    return value
      .filter((range) => Array.isArray(range) && range.length >= 2)
      .map(([min, max]) => [Number(min), Number(max)]);
  }
  return value
    .filter((code) => Number.isFinite(Number(code)))
    .map((code) => [Number(code), Number(code)]);
}

function expectedStatuses(config, section, request) {
  const sectionConfig = config?.sections?.[section.slug] ?? {};
  const direct = sectionConfig[request.name];
  const nested = sectionConfig.requests?.[request.name];
  const fallback = normalizeRanges(config?.default ?? [[200, 399]], [[200, 399]]);
  return normalizeRanges(direct ?? nested, fallback);
}

function expectedLabel(ranges) {
  return ranges.map(([min, max]) => (min === max ? String(min) : `${min}–${max}`)).join(', ');
}

function isExpectedCode(code, ranges) {
  return ranges.some(([min, max]) => code >= min && code <= max);
}

function expandVariables(value, variables) {
  return String(value ?? '').replace(/\{\{([^{}]+)\}\}/g, (match, key) => {
    if (key.startsWith('$')) return match;
    return Object.prototype.hasOwnProperty.call(variables, key) ? variables[key] : match;
  });
}

function escapeRegExp(value) {
  return String(value).replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

function buildUrl(request, variables, baseUrl) {
  let url = expandVariables(request.url, variables);
  if (!/^https?:\/\//i.test(url)) {
    url = new URL(url, baseUrl).toString();
  }

  for (const { key, value } of request.pathVariables) {
    url = url.replace(new RegExp(`:${escapeRegExp(key)}(?=/|\\?|$)`), encodeURIComponent(value));
  }

  if (request.queryParams.length === 0) return url;

  let parsed;
  try {
    parsed = new URL(url);
  } catch {
    return url;
  }

  for (const param of request.queryParams) {
    const value = expandVariables(param.value, variables);
    if (parsed.searchParams.has(param.key)) continue;
    if (value.includes('{{')) {
      const separator = parsed.toString().includes('?') ? '&' : '?';
      parsed = new URL(`${parsed.toString()}${separator}${encodeURIComponent(param.key)}=${value}`);
    } else {
      parsed.searchParams.append(param.key, value);
    }
  }
  return parsed.toString();
}

function buildPreScript(request, variables) {
  const pieces = [];
  const headers = request.headers
    .map((header) => ({
      key: expandVariables(header.key, variables),
      value: expandVariables(header.value, variables),
    }))
    .filter((header) => header.key);

  if (headers.length > 0) {
    pieces.push('// Header values are injected here because `postman request -H` truncates values containing ":".');
    for (const header of headers) {
      pieces.push(
        `pm.request.headers.upsert({ key: ${JSON.stringify(header.key)}, value: ${JSON.stringify(header.value)} });`,
      );
    }
  }

  for (const script of request.preScripts) {
    pieces.push(String(script.code).trimEnd());
  }

  return pieces.join('\n\n').trim() ? `${pieces.join('\n\n').trim()}\n` : '';
}

function buildPostScript(request) {
  const pieces = request.postScripts.map((script) => String(script.code).trimEnd()).filter(Boolean);
  return pieces.length ? `${pieces.join('\n\n')}\n` : '';
}

function ensureCookieJar(file) {
  mkdirSync(path.dirname(file), { recursive: true });
  if (existsSync(file)) return;
  writeFileSync(
    file,
    JSON.stringify(
      {
        version: 'tough-cookie@4.1.3-postman.1',
        storeType: 'MemoryCookieStore',
        rejectPublicSuffixes: true,
        enableLooseMode: false,
        allowSpecialUseDomain: true,
        prefixSecurity: 'silent',
        cookies: [],
      },
      null,
      2,
    ),
  );
}

function cleanLog(text) {
  return String(text ?? '')
    .replace(/\x1b\[[0-9;]*m/g, '')
    .split('\n')
    .filter((line) => !/Cannot open directory .*dev-certs/.test(line))
    .filter((line) => !/No authorization data found/.test(line))
    .filter((line) => !/Refer:https:\/\/learning\.postman\.com/.test(line))
    .filter((line) => !/^Running your collection\.\.\./.test(line))
    .filter((line) => !/^Report created successfully!/.test(line))
    .join('\n')
    .trim();
}

function normalizeTests(raw) {
  const total = Number(raw?.total ?? 0);
  const passed = Number(raw?.passed ?? 0);
  const failed = Number(raw?.failed ?? 0);
  const results = Array.isArray(raw?.results)
    ? raw.results.map((test) => ({
        name: String(test.name ?? 'Assertion'),
        passed: Boolean(test.passed),
        error: test.error?.message ? { message: String(test.error.message) } : null,
      }))
    : [];
  return { total, passed, failed, results };
}

function truncateLog(text, limit = 4500) {
  const value = cleanLog(text);
  if (value.length <= limit) return value;
  return `…\n${value.slice(-limit)}`;
}

function runRequest({ request, section, index, postmanCli, baseUrl, variables, tempRoot, jarPath, timeout, expectations }) {
  const requestDir = path.join(tempRoot, 'requests', String(index).padStart(3, '0'));
  mkdirSync(requestDir, { recursive: true });

  const url = buildUrl(request, variables, baseUrl);
  const preScript = buildPreScript(request, variables);
  const postScript = buildPostScript(request);
  const preScriptPath = path.join(requestDir, 'pre-request.js');
  const postScriptPath = path.join(requestDir, 'post-request.js');
  const outputPath = path.join(requestDir, 'response.json');

  if (preScript) writeFileSync(preScriptPath, preScript, 'utf8');
  if (postScript) writeFileSync(postScriptPath, postScript, 'utf8');

  const body = request.body ? expandVariables(request.body.content, variables) : '';
  const args = [
    'request',
    request.method,
    url,
    '--no-report-events',
    '--timeout',
    String(timeout),
    '--cookie-jar',
    jarPath,
    '--export-cookie-jar',
    jarPath,
    '-k',
    '-o',
    outputPath,
  ];
  if (preScript) args.push('--script-pre-request', `@${preScriptPath}`);
  if (postScript) args.push('--script-post-request', `@${postScriptPath}`);
  if (body !== '') args.push('--body', body);

  const started = performance.now();
  const result = spawnSync(postmanCli, args, {
    encoding: 'utf8',
    timeout: timeout + 30000,
    maxBuffer: 25 * 1024 * 1024,
    env: { ...process.env, NO_COLOR: '1', FORCE_COLOR: '0' },
  });
  const wallTime = performance.now() - started;

  if (result.error?.code === 'ENOENT') {
    throw new Error(`Postman CLI not found: ${postmanCli}`);
  }

  let data = null;
  let parseError = null;
  if (existsSync(outputPath)) {
    try {
      data = JSON.parse(readFileSync(outputPath, 'utf8'));
    } catch (error) {
      parseError = error;
    }
  }

  const response = data?.response ?? null;

  if (response && request.capture && Object.keys(request.capture).length > 0) {
    try {
      const payload = JSON.parse(String(response.body ?? ''));
      for (const [variable, fieldPath] of Object.entries(request.capture)) {
        const value = String(fieldPath)
          .split('.')
          .reduce((current, key) => (current == null ? undefined : current[key]), payload);
        if (value !== undefined) variables[variable] = String(value);
      }
    } catch {
      // Capture is best-effort; a malformed body will fail the request assertions.
    }
  }

  const tests = normalizeTests(data?.tests);
  const expected = expectedStatuses(expectations, section, request);
  const httpCode = Number.isFinite(response?.code) ? response.code : null;
  const statusOk = httpCode !== null && isExpectedCode(httpCode, expected);
  const testsOk = tests.failed === 0;
  const passed = statusOk && testsOk;

  let error = null;
  if (!data || !response) {
    const log = truncateLog(`${result.stdout ?? ''}\n${result.stderr ?? ''}`);
    error = parseError
      ? `Could not parse the Postman response: ${parseError.message}`
      : log || 'No response received from the API.';
  } else {
    const reasons = [];
    if (!statusOk) {
      const actual = `${httpCode}${response.status ? ` ${response.status}` : ''}`;
      reasons.push(`Expected HTTP ${expectedLabel(expected)}, got ${actual}.`);
    }
    if (!testsOk) {
      const failedNames = tests.results.filter((test) => !test.passed).map((test) => test.name);
      reasons.push(`Assertion failed: ${failedNames.join(', ') || `${tests.failed} check(s)`}.`);
    }
    if (reasons.length) error = reasons.join(' ');
  }

  const rawLog = passed
    ? ''
    : truncateLog(`${result.stdout ?? ''}\n${result.stderr ?? ''}`);

  return {
    anchor: `request-${index}`,
    name: request.name,
    method: request.method,
    url,
    folderName: request.folderName,
    folderPath: request.folderPath,
    status: passed ? 'pass' : 'fail',
    httpCode,
    responseStatus: response?.status ?? '',
    expected,
    responseTime: Number.isFinite(response?.responseTime) ? response.responseTime : null,
    wallTime,
    size: Number.isFinite(response?.responseSize) ? response.responseSize : null,
    tests,
    error,
    requestHeaders: Array.isArray(data?.request?.header) ? data.request.header : [],
    requestBody: String(data?.request?.body ?? body ?? ''),
    responseHeaders: Array.isArray(response?.header) ? response.header : [],
    responseBody: String(response?.body ?? ''),
    rawLog,
    file: request.file,
  };
}

function printHeader({ collection, sections, baseUrl, version }) {
  console.log('');
  console.log(`  ${colors.bold('Transcendence API tests')}`);
  console.log(`  ${colors.dim('Base URL')}     ${baseUrl}`);
  console.log(`  ${colors.dim('Collection')}   ${path.relative(ROOT_DIR, collection.dir)}`);
  console.log(`  ${colors.dim('Sections')}     ${sections.length === collection.sections.length ? `all (${sections.length})` : sections.map((section) => section.name).join(', ')}`);
  console.log(`  ${colors.dim('Postman CLI')}  ${version ?? 'unknown'}`);
  console.log('');
}

function printResult(result) {
  const icon = result.status === 'pass' ? colors.green('✔') : colors.red('✘');
  const code = result.httpCode ?? 'ERR';
  const codeText = result.status === 'pass' ? colors.green(String(code)) : colors.red(String(code));
  const method = result.method.padEnd(6);
  const name = result.name.length > 46 ? `${result.name.slice(0, 43)}...` : result.name;
  const tests = result.tests.total > 0 ? colors.dim(`${result.tests.passed}/${result.tests.total} checks`) : colors.dim('no assertions');
  const duration = Number.isFinite(result.responseTime) ? result.responseTime : result.wallTime;
  console.log(`    ${icon} ${method} ${name.padEnd(48)} ${codeText.padStart(4)}  ${String(Math.round(duration)).padStart(5)} ms  ${tests}`);
  if (result.error) {
    console.log(`       ${colors.red(result.error)}`);
  }
}

function printSummary(sectionResults, summary, reportPaths) {
  const rows = sectionResults.map((section) => {
    const failed = section.requests.filter((request) => request.status !== 'pass').length;
    return {
      icon: failed ? colors.red('✘') : colors.green('✔'),
      name: section.name,
      requests: section.requests.length,
      passed: section.requests.length - failed,
      failed,
      time: section.durationMs,
    };
  });

  const nameWidth = Math.max(28, ...rows.map((row) => row.name.length));
  const header = `  ${'Section'.padEnd(nameWidth)}  ${'Req'.padStart(4)}  ${'Pass'.padStart(5)}  ${'Fail'.padStart(5)}  ${'Time'.padStart(8)}`;
  console.log('');
  console.log(colors.bold(header));
  console.log(`  ${'─'.repeat(nameWidth)}  ${'─'.repeat(4)}  ${'─'.repeat(5)}  ${'─'.repeat(5)}  ${'─'.repeat(8)}`);
  for (const row of rows) {
    const failed = row.failed ? colors.red(String(row.failed).padStart(5)) : String(row.failed).padStart(5);
    console.log(
      `  ${row.icon} ${row.name.padEnd(nameWidth - 2)}  ${String(row.requests).padStart(4)}  ${String(row.passed).padStart(5)}  ${failed}  ${formatDuration(row.time).padStart(8)}`,
    );
  }

  console.log('');
  const verdict = summary.failed === 0
    ? colors.green(`✔ ${summary.passed}/${summary.total} requests passed`)
    : colors.red(`✘ ${summary.failed}/${summary.total} requests failed`);
  console.log(`  ${colors.bold(verdict)}  ${colors.dim(`(${formatDuration(summary.durationMs)}, ${summary.assertionsPassed}/${summary.assertionsTotal} assertions)`)}`);

  const failures = sectionResults.flatMap((section) =>
    section.requests
      .filter((request) => request.status !== 'pass')
      .map((request) => ({ section, request })),
  );
  if (failures.length > 0) {
    console.log('');
    console.log(`  ${colors.bold('Failures')}`);
    for (const { section, request } of failures.slice(0, 25)) {
      console.log(`    ${colors.red('✘')} ${section.name} / ${request.name}`);
      if (request.error) console.log(`       ${colors.dim(request.error)}`);
    }
    if (failures.length > 25) {
      console.log(`    ${colors.dim(`… and ${failures.length - 25} more in the report`)}`);
    }
  }

  console.log('');
  console.log(`  ${colors.dim('Report')}  ${reportPaths.latestPath}`);
  console.log(`  ${colors.dim('JSON')}    ${reportPaths.latestJsonPath}`);
  console.log('');
}

function formatDuration(ms) {
  if (!Number.isFinite(ms)) return '—';
  if (ms < 1000) return `${Math.round(ms)} ms`;
  return `${(ms / 1000).toFixed(ms < 10000 ? 2 : 1)} s`;
}

function openReport(file) {
  if (!existsSync(file)) return false;
  if (process.platform === 'linux' && !process.env.DISPLAY && !process.env.WAYLAND_DISPLAY) {
    return false;
  }

  let command;
  let args;
  if (process.platform === 'darwin') {
    command = 'open';
    args = [file];
  } else if (process.platform === 'win32') {
    command = 'cmd';
    args = ['/c', 'start', '', file];
  } else {
    command = 'xdg-open';
    args = [file];
  }

  try {
    const child = spawn(command, args, { detached: true, stdio: 'ignore' });
    child.on('error', () => {});
    child.unref();
    return true;
  } catch {
    return false;
  }
}

function printSectionList(collection) {
  const sections = listSections(collection);
  const nameWidth = Math.max(12, ...sections.map((section) => section.name.length));
  console.log('');
  console.log(`  ${colors.bold(collection.name)} — ${sections.length} sections, ${collection.requestCount} requests`);
  console.log('');
  console.log(`  ${'ID'.padEnd(4)}  ${'Section'.padEnd(nameWidth)}  ${'Req'.padStart(4)}  ${'State'.padEnd(6)}  ${'Slug'}`);
  console.log(`  ${'─'.repeat(4)}  ${'─'.repeat(nameWidth)}  ${'─'.repeat(4)}  ${'─'.repeat(6)}  ${'─'.repeat(28)}`);
  for (const section of sections) {
    const stateText = section.enabled === false ? 'future' : 'active';
    const state = section.enabled === false ? colors.dim(stateText) : colors.green(stateText);
    console.log(`  ${String(section.id).padEnd(4)}  ${section.name.padEnd(nameWidth)}  ${String(section.requests).padStart(4)}  ${state}  ${colors.dim(section.slug)}`);
  }
  console.log('');
  console.log('  Usage:');
  console.log(`    ${colors.cyan('make test')}                  run every active section`);
  console.log(`    ${colors.cyan('make test section=1')}        run one section`);
  console.log(`    ${colors.cyan('make test-sections')}         list sections`);
  console.log('');
}

async function main() {
  let args;
  try {
    args = parseArgs(process.argv.slice(2));
  } catch (error) {
    console.error(`error: ${error.message}`);
    console.error('');
    console.error(usage());
    return 2;
  }

  if (args.help) {
    console.log(usage());
    return 0;
  }

  let collection;
  try {
    collection = loadCollection(args.collection);
  } catch (error) {
    console.error(`error: ${error.message}`);
    return 2;
  }

  if (args.list) {
    printSectionList(collection);
    return 0;
  }

  // By default run only the active sections; future sections are opt-in.
  let sections = collection.sections.filter((section) => section.enabled !== false);
  if (args.section) {
    const section = findSection(collection, args.section);
    if (!section) {
      console.error(`error: section "${args.section}" was not found.`);
      console.error('');
      printSectionList(collection);
      return 2;
    }
    if (section.enabled === false) {
      console.log(`  ${colors.yellow('warning')} section ${section.number} is marked future; running it explicitly.`);
    }
    sections = [section];
  }

  if (sections.length === 0) {
    console.error('error: the collection has no sections.');
    return 2;
  }

  const postmanCli = process.env.POSTMAN_CLI || 'postman';
  const version = postmanVersion(postmanCli);
  if (!version) {
    console.error(`error: Postman CLI not found (${postmanCli}).`);
    console.error('');
    console.error('Install it from https://www.postman.com/downloads/postman-cli/');
    console.error('or set POSTMAN_CLI=/path/to/postman.');
    return 2;
  }

  const expectations = loadExpectations(args.expectations);
  const stamp = timestamp();
  // Keep per-request scripts outside the repository so moving or cleaning the
  // workspace cannot delete them while Postman CLI is starting.
  const tempRoot = path.join(
    os.tmpdir(),
    'transcendence-api-tests',
    `run-${stamp}-${process.pid}`,
  );
  mkdirSync(tempRoot, { recursive: true });

  const variables = { ...collection.variables, url: args.baseUrl, baseUrl: args.baseUrl };
  const sharedJar = path.join(tempRoot, 'cookies.json');
  if (sections.length > 1) ensureCookieJar(sharedJar);

  printHeader({ collection, sections, baseUrl: args.baseUrl, version });

  const startedAt = Date.now();
  const sectionResults = [];
  let requestIndex = 0;

  try {
    for (const section of sections) {
      console.log(`  ${colors.bold(`▶ ${section.name}`)} ${colors.dim(`(${section.requests.length} requests)`)}`);
      const sectionStarted = performance.now();
      const jarPath = sections.length > 1
        ? sharedJar
        : path.join(tempRoot, section.slug, 'cookies.json');
      ensureCookieJar(jarPath);

      const requests = [];
      for (const request of section.requests) {
        requestIndex += 1;
        const result = runRequest({
          request,
          section,
          index: requestIndex,
          postmanCli,
          baseUrl: args.baseUrl,
          variables,
          tempRoot,
          jarPath,
          timeout: args.timeout,
          expectations,
        });
        requests.push(result);
        printResult(result);
      }

      sectionResults.push({
        ...section,
        durationMs: performance.now() - sectionStarted,
        requests,
      });
      console.log('');
    }
  } finally {
    if (!args.keepTemp) {
      rmSync(tempRoot, { recursive: true, force: true });
    }
  }

  const allRequests = sectionResults.flatMap((section) => section.requests);
  const assertionsTotal = allRequests.reduce((total, request) => total + request.tests.total, 0);
  const assertionsPassed = allRequests.reduce((total, request) => total + request.tests.passed, 0);
  const responseTimes = allRequests
    .map((request) => request.responseTime)
    .filter((value) => Number.isFinite(value) && value >= 0);
  const summary = {
    total: allRequests.length,
    passed: allRequests.filter((request) => request.status === 'pass').length,
    failed: allRequests.filter((request) => request.status !== 'pass').length,
    assertionsTotal,
    assertionsPassed,
    durationMs: Date.now() - startedAt,
    averageResponseTime: responseTimes.length
      ? responseTimes.reduce((total, value) => total + value, 0) / responseTimes.length
      : 0,
  };

  const reportPaths = writeReport(args.reportsDir, {
    collection,
    sections: sectionResults,
    summary,
    meta: {
      generatedAt: new Date().toISOString(),
      timestamp: stamp,
      baseUrl: args.baseUrl,
      collectionPath: path.relative(ROOT_DIR, args.collection) || args.collection,
      postmanVersion: version,
    },
  });

  printSummary(sectionResults, summary, reportPaths);

  if (args.open) {
    const opened = openReport(reportPaths.latestPath);
    if (!opened) {
      console.log(`  ${colors.yellow('Could not open a browser automatically.')} Open ${reportPaths.latestPath}`);
      console.log('');
    }
  }

  return summary.failed === 0 ? 0 : 1;
}

main()
  .then((code) => {
    process.exitCode = code;
  })
  .catch((error) => {
    console.error('');
    console.error(`error: ${error.message}`);
    if (process.env.DEBUG) console.error(error.stack);
    process.exitCode = 2;
  });
