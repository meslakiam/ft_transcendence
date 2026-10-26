import { readdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';

import { parseYamlFile } from './yaml.mjs';

const DEFINITION_DIR = '.resources';
const DEFINITION_FILE = 'definition.yaml';

export function readDefinition(dir) {
  const file = path.join(dir, DEFINITION_DIR, DEFINITION_FILE);
  try {
    return parseYamlFile(file) ?? {};
  } catch (error) {
    if (error.code === 'ENOENT') return {};
    throw new Error(`Cannot read ${file}: ${error.message}`);
  }
}

export function definitionScripts(definition) {
  const scripts = Array.isArray(definition?.scripts) ? definition.scripts : [];
  return scripts
    .filter((script) => script && typeof script.code === 'string')
    .map((script) => ({
      type: normalizeScriptType(script.type),
      code: script.code,
      language: script.language ?? 'text/javascript',
    }));
}

export function normalizeScriptType(type) {
  return String(type ?? '').replace(/^http:/, '');
}

export function normalizePairs(value) {
  if (!value) return [];
  if (Array.isArray(value)) {
    return value
      .filter((entry) => entry && !entry.disabled)
      .map((entry) => ({
        key: String(entry.key ?? ''),
        value: stringifyValue(entry.value),
      }));
  }
  if (typeof value === 'object') {
    return Object.entries(value)
      .filter(([, entryValue]) => entryValue !== null && entryValue !== undefined)
      .map(([key, entryValue]) => ({ key, value: stringifyValue(entryValue) }));
  }
  return [];
}

function stringifyValue(value) {
  if (value === null || value === undefined) return '';
  return String(value);
}

function readVariables(definition) {
  const value = definition?.variables;
  const variables = {};
  if (!value) return variables;
  if (Array.isArray(value)) {
    for (const entry of value) {
      if (entry && !entry.disabled && entry.key !== undefined) {
        variables[String(entry.key)] = stringifyValue(entry.value);
      }
    }
    return variables;
  }
  if (typeof value === 'object') {
    for (const [key, entryValue] of Object.entries(value)) {
      variables[key] = stringifyValue(entryValue);
    }
  }
  return variables;
}

function numericOrder(value) {
  if (typeof value === 'number' && Number.isFinite(value)) return value;
  if (typeof value === 'string' && value.trim() !== '' && Number.isFinite(Number(value))) {
    return Number(value);
  }
  return 0;
}

function fileStem(filename) {
  return filename.replace(/\.request\.yaml$/i, '');
}

function readRequest(file, inheritedScripts) {
  const definition = parseYamlFile(file);
  if (!definition || definition.$kind !== 'http-request') {
    throw new Error(`Expected an http-request document in ${file}`);
  }

  const scripts = definitionScripts(definition);
  const preScripts = [...inheritedScripts.pre];
  const postScripts = [...inheritedScripts.post];
  for (const script of scripts) {
    if (script.type === 'beforeRequest') preScripts.push(script);
    else if (script.type === 'afterResponse') postScripts.push(script);
  }

  const body = definition.body
    ? {
        type: String(definition.body.type ?? ''),
        content: definition.body.content === null || definition.body.content === undefined
          ? ''
          : String(definition.body.content),
      }
    : null;

  return {
    type: 'request',
    name: String(definition.name ?? fileStem(path.basename(file))),
    method: String(definition.method ?? 'GET').toUpperCase(),
    url: String(definition.url ?? ''),
    headers: normalizePairs(definition.headers),
    queryParams: normalizePairs(definition.queryParams),
    pathVariables: normalizePairs(definition.pathVariables),
    body,
    capture: Object.fromEntries(
      Object.entries(definition.capture ?? {}).map(([key, value]) => [key, String(value)]),
    ),
    preScripts,
    postScripts,
    order: numericOrder(definition.order),
    file,
  };
}

function readFolder(dir, inheritedScripts, root = false) {
  const definition = readDefinition(dir);
  const folderName = String(definition.name ?? path.basename(dir));
  const scripts = definitionScripts(definition);
  const nextScripts = {
    pre: [...inheritedScripts.pre],
    post: [...inheritedScripts.post],
  };
  for (const script of scripts) {
    if (script.type === 'beforeRequest') nextScripts.pre.push(script);
    else if (script.type === 'afterResponse') nextScripts.post.push(script);
  }

  const children = [];
  let entries = [];
  try {
    entries = readdirSync(dir);
  } catch (error) {
    throw new Error(`Cannot read collection directory ${dir}: ${error.message}`);
  }

  for (const entry of entries) {
    if (entry.startsWith('.')) continue;
    const fullPath = path.join(dir, entry);
    const stats = statSync(fullPath);
    if (stats.isDirectory()) {
      children.push(readFolder(fullPath, nextScripts));
    } else if (stats.isFile() && /\.request\.yaml$/i.test(entry)) {
      children.push(readRequest(fullPath, nextScripts));
    }
  }

  children.sort((left, right) => {
    if (left.order !== right.order) return left.order - right.order;
    return left.name.localeCompare(right.name, undefined, { numeric: true });
  });

  return {
    type: 'folder',
    name: folderName,
    dir,
    order: numericOrder(definition.order),
    children,
    scripts: nextScripts,
    definition,
    root,
  };
}

function walkFolders(folder, visit) {
  visit(folder);
  for (const child of folder.children) {
    if (child.type === 'folder') walkFolders(child, visit);
  }
}

export function loadCollection(collectionDir) {
  let stats;
  try {
    stats = statSync(collectionDir);
  } catch (error) {
    throw new Error(`Collection directory not found: ${collectionDir}`);
  }
  if (!stats.isDirectory()) {
    throw new Error(`Collection path is not a directory: ${collectionDir}`);
  }

  const rootDefinition = readDefinition(collectionDir);
  const variables = readVariables(rootDefinition);
  const scripts = definitionScripts(rootDefinition);
  const inheritedScripts = {
    pre: scripts.filter((script) => script.type === 'beforeRequest'),
    post: scripts.filter((script) => script.type === 'afterResponse'),
  };

  const topLevel = readdirSync(collectionDir, { withFileTypes: true })
    .filter((entry) => entry.isDirectory() && !entry.name.startsWith('.'))
    .map((entry) => readFolder(path.join(collectionDir, entry.name), inheritedScripts))
    .sort((left, right) => {
      if (left.order !== right.order) return left.order - right.order;
      return left.name.localeCompare(right.name, undefined, { numeric: true });
    });

  const sections = topLevel.map((folder, index) => {
    const numberMatch = folder.name.match(/section\s*(\d+)/i) ?? path.basename(folder.dir).match(/(\d+)/);
    const number = numberMatch ? Number(numberMatch[1]) : index + 1;
    const shortName = folder.name.replace(/^section\s*\d+\s*[-–—:]\s*/i, '').trim();
    const slug = path.basename(folder.dir);
    return {
      id: number,
      number,
      name: folder.name,
      shortName: shortName || folder.name,
      slug,
      enabled: folder.definition?.enabled !== false,
      dir: folder.dir,
      order: folder.order,
      folder,
      requests: flattenRequests(folder),
    };
  });

  const requestCount = sections.reduce((total, section) => total + section.requests.length, 0);

  return {
    dir: collectionDir,
    name: String(rootDefinition.name ?? path.basename(collectionDir)),
    description: String(rootDefinition.description ?? ''),
    variables,
    sections,
    requestCount,
  };
}

export function flattenRequests(folder, parentNames = []) {
  const requests = [];
  for (const child of folder.children) {
    if (child.type === 'request') {
      requests.push({
        ...child,
        folderPath: parentNames,
        folderName: parentNames.length ? parentNames[parentNames.length - 1] : '',
      });
    } else {
      requests.push(...flattenRequests(child, [...parentNames, child.name]));
    }
  }
  return requests;
}

export function findSection(collection, selector) {
  const query = String(selector ?? '').trim();
  if (!query) return null;
  const lower = query.toLowerCase();
  const numeric = Number(query);

  return collection.sections.find((section) => {
    if (section.slug.toLowerCase() === lower) return true;
    if (section.name.toLowerCase() === lower) return true;
    if (section.shortName.toLowerCase() === lower) return true;
    if (String(section.number) === query) return true;
    if (Number.isFinite(numeric) && section.number === numeric) return true;
    return false;
  }) ?? null;
}

export function listSections(collection) {
  return collection.sections.map((section) => ({
    id: section.number,
    slug: section.slug,
    name: section.name,
    shortName: section.shortName,
    enabled: section.enabled,
    requests: section.requests.length,
  }));
}

export function countRequests(folder) {
  let count = 0;
  walkFolders(folder, (current) => {
    count += current.children.filter((child) => child.type === 'request').length;
  });
  return count;
}

export function readCollectionFile(pathToFile) {
  return readFileSync(pathToFile, 'utf8');
}
