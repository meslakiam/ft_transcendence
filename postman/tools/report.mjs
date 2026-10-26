import { copyFileSync, mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';

const HTML_ESCAPE = {
  '&': '&amp;',
  '<': '&lt;',
  '>': '&gt;',
  '"': '&quot;',
  "'": '&#39;',
};

export function escapeHtml(value) {
  return String(value ?? '').replace(/[&<>"']/g, (character) => HTML_ESCAPE[character]);
}

function formatDuration(ms) {
  if (!Number.isFinite(ms)) return '—';
  if (ms < 1) return '<1 ms';
  if (ms < 1000) return `${Math.round(ms)} ms`;
  return `${(ms / 1000).toFixed(ms < 10000 ? 2 : 1)} s`;
}

function formatBytes(bytes) {
  if (!Number.isFinite(bytes) || bytes <= 0) return '0 B';
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(bytes < 10240 ? 1 : 0)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

function formatDate(iso) {
  const date = new Date(iso);
  return Number.isNaN(date.getTime())
    ? iso
    : new Intl.DateTimeFormat('en-GB', {
        dateStyle: 'medium',
        timeStyle: 'medium',
        timeZone: 'UTC',
      }).format(date) + ' UTC';
}

function prettyBody(body) {
  const text = String(body ?? '');
  if (!text.trim()) return '';
  try {
    return JSON.stringify(JSON.parse(text), null, 2);
  } catch {
    return text;
  }
}

function codeClass(code) {
  if (!Number.isFinite(code)) return 'code-none';
  if (code < 300) return 'code-2xx';
  if (code < 400) return 'code-3xx';
  if (code < 500) return 'code-4xx';
  return 'code-5xx';
}

function methodClass(method) {
  const value = String(method ?? '').toUpperCase();
  return `method-${value.toLowerCase()}`;
}

function expectedLabel(ranges) {
  if (!Array.isArray(ranges) || ranges.length === 0) return '2xx/3xx';
  const parts = ranges.map(([min, max]) => (min === max ? String(min) : `${min}–${max}`));
  return parts.join(', ');
}

function isExpectedError(ranges) {
  if (!Array.isArray(ranges) || ranges.length === 0) return false;
  return ranges.some(([min]) => min >= 400);
}

function renderHeaders(headers, { onlyCustom = false } = {}) {
  const list = Array.isArray(headers) ? headers : [];
  const visible = onlyCustom ? list.filter((header) => !header.system) : list;
  if (visible.length === 0) return '<p class="muted">No headers.</p>';
  const rows = visible
    .map(
      (header) => `<tr>
        <th>${escapeHtml(header.key ?? header.name ?? '')}</th>
        <td>${escapeHtml(header.value ?? '')}</td>
      </tr>`,
    )
    .join('');
  return `<table class="headers-table"><tbody>${rows}</tbody></table>`;
}

function renderTests(tests) {
  const total = Number(tests?.total ?? 0);
  if (total === 0) return '<p class="muted">No assertions defined for this request.</p>';
  const results = Array.isArray(tests.results) ? tests.results : [];
  const items = results
    .map((test) => {
      const passed = Boolean(test.passed);
      const error = test.error?.message ? `<div class="test-error">${escapeHtml(test.error.message)}</div>` : '';
      return `<li class="test ${passed ? 'test-pass' : 'test-fail'}">
        <span class="test-icon">${passed ? '✔' : '✘'}</span>
        <span>${escapeHtml(test.name ?? 'Assertion')}</span>
        ${error}
      </li>`;
    })
    .join('');
  const failed = Number(tests.failed ?? 0);
  return `<div class="test-summary">${total - failed}/${total} assertions passed</div>
    <ul class="test-list">${items}</ul>`;
}

function renderRequest(request, section) {
  const status = request.status === 'pass' ? 'pass' : 'fail';
  const code = Number.isFinite(request.httpCode) ? request.httpCode : null;
  const expected = isExpectedError(request.expected);
  const searchText = [request.name, request.method, request.url, section.name, request.folderName]
    .filter(Boolean)
    .join(' ')
    .toLowerCase();
  const open = status === 'fail' ? ' open' : '';
  const tests = request.tests ?? { total: 0, passed: 0, failed: 0, results: [] };
  const testCount = Number(tests.total ?? 0);
  const testFailures = Number(tests.failed ?? 0);
  const assertions = testCount > 0
    ? `<span class="test-count ${testFailures ? 'has-failures' : ''}">${testCount - testFailures}/${testCount} checks</span>`
    : '<span class="test-count">no assertions</span>';
  const folder = request.folderName
    ? `<span class="folder">${escapeHtml(request.folderName)}</span>`
    : '';
  const expectedPill = expected && status === 'pass'
    ? `<span class="pill pill-expected" title="Expected status: ${escapeHtml(expectedLabel(request.expected))}">expected ${code ?? 'error'}</span>`
    : '';
  const reason = request.error
    ? `<div class="reason">${escapeHtml(request.error)}</div>`
    : '';

  return `<article class="request ${status}" data-status="${status}" data-duration="${Math.round(request.responseTime ?? request.wallTime ?? 0)}" data-expected="${expected}" data-search="${escapeHtml(searchText)}" id="${escapeHtml(request.anchor)}">
    <details${open}>
      <summary>
        <span class="status-dot"></span>
        <span class="method ${methodClass(request.method)}">${escapeHtml(request.method)}</span>
        <span class="request-title">
          <span class="request-name">${escapeHtml(request.name)}</span>
          ${folder}
          <span class="request-url">${escapeHtml(request.url)}</span>
        </span>
        <span class="request-meta">
          ${assertions}
          ${expectedPill}
          <span class="code ${codeClass(code)}">${code ?? 'ERR'}</span>
          <span class="time">${formatDuration(request.responseTime ?? request.wallTime)}</span>
          <span class="chevron">⌄</span>
        </span>
      </summary>
      ${reason}
      <div class="request-body">
        <div class="detail-grid">
          <section class="detail-card">
            <h4>Request</h4>
            <div class="line"><span class="method ${methodClass(request.method)}">${escapeHtml(request.method)}</span> <code>${escapeHtml(request.url)}</code></div>
            <h5>Headers</h5>
            ${renderHeaders(request.requestHeaders, { onlyCustom: true })}
            <h5>Body</h5>
            ${request.requestBody ? `<pre class="code-block">${escapeHtml(prettyBody(request.requestBody))}</pre>` : '<p class="muted">No request body.</p>'}
          </section>
          <section class="detail-card">
            <h4>Response</h4>
            <div class="response-line">
              <span class="code ${codeClass(code)}">${code ?? 'ERR'}</span>
              <span>${escapeHtml(request.responseStatus ?? (request.error ? 'No response' : ''))}</span>
              <span class="muted">${formatDuration(request.responseTime)} · ${formatBytes(request.size)}</span>
            </div>
            <h5>Headers</h5>
            ${renderHeaders(request.responseHeaders)}
            <h5>Body</h5>
            ${request.responseBody ? `<pre class="code-block">${escapeHtml(prettyBody(request.responseBody))}</pre>` : '<p class="muted">No response body.</p>'}
          </section>
        </div>
        <section class="tests-card">
          <h4>Assertions</h4>
          ${renderTests(tests)}
        </section>
        ${request.rawLog ? `<details class="raw-log"><summary>Runner output</summary><pre class="code-block">${escapeHtml(request.rawLog)}</pre></details>` : ''}
      </div>
    </details>
  </article>`;
}

function renderSection(section) {
  const failed = section.requests.filter((request) => request.status !== 'pass').length;
  const total = section.requests.length;
  const badge = failed === 0
    ? '<span class="pill pill-pass">all passed</span>'
    : `<span class="pill pill-fail">${failed} failed</span>`;
  const requests = section.requests.map((request) => renderRequest(request, section)).join('\n');
  const number = String(section.number).padStart(2, '0');
  return `<section class="section-card" id="section-${escapeHtml(section.slug)}">
    <header class="section-header">
      <div class="section-title">
        <span class="section-number">${escapeHtml(number)}</span>
        <div>
          <h2>${escapeHtml(section.shortName)}</h2>
          <p>${escapeHtml(section.name)} · ${total} request${total === 1 ? '' : 's'} · ${formatDuration(section.durationMs)}</p>
        </div>
      </div>
      <div class="section-badge">${badge}</div>
    </header>
    <div class="requests">${requests}</div>
  </section>`;
}

function renderStat(label, value, tone = '') {
  return `<div class="stat ${tone}"><span class="stat-value">${escapeHtml(value)}</span><span class="stat-label">${escapeHtml(label)}</span></div>`;
}

export function renderReport({ collection, sections, summary, meta }) {
  const total = summary.total;
  const passed = summary.passed;
  const failed = summary.failed;
  const passRate = total ? Math.round((passed / total) * 100) : 0;
  const verdict = failed === 0
    ? `<span class="verdict verdict-pass">✓ all ${total} requests passed</span>`
    : `<span class="verdict verdict-fail">✕ ${failed} of ${total} requests failed</span>`;
  const sectionLinks = sections
    .map((section) => {
      const failedCount = section.requests.filter((request) => request.status !== 'pass').length;
      return `<a class="section-chip ${failedCount ? 'has-failures' : ''}" href="#section-${escapeHtml(section.slug)}">
        <span>${escapeHtml(section.number)}</span>${escapeHtml(section.shortName)}
        ${failedCount ? `<b>${failedCount}</b>` : ''}
      </a>`;
    })
    .join('');
  const body = sections.map(renderSection).join('\n');
  const failedRequests = sections.flatMap((section) =>
    section.requests
      .filter((request) => request.status !== 'pass')
      .map((request) => ({ section, request })),
  );
  const failureList = failedRequests.length
    ? `<section class="failure-panel">
        <h3>Failures to investigate</h3>
        <ul>
          ${failedRequests
            .map(
              ({ section, request }) => `<li>
                <a href="#${escapeHtml(request.anchor)}"><strong>${escapeHtml(request.name)}</strong></a>
                <span class="muted">${escapeHtml(section.name)}</span>
                <span>${escapeHtml(request.error ?? 'failed')}</span>
              </li>`,
            )
            .join('')}
        </ul>
      </section>`
    : '';

  return `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>API test report — ${escapeHtml(collection.name)}</title>
<style>${REPORT_CSS}</style>
</head>
<body>
<header class="hero">
  <div class="hero-inner">
    <div class="eyebrow">${escapeHtml(collection.name)} · API test report</div>
    <div class="hero-row">
      <div>
        <h1>${failed === 0 ? 'Everything is green.' : 'Something needs attention.'}</h1>
        <p class="hero-meta">
          Base URL <code>${escapeHtml(meta.baseUrl)}</code>
          <span class="dot-sep">·</span> ${escapeHtml(formatDate(meta.generatedAt))}
          <span class="dot-sep">·</span> ${formatDuration(summary.durationMs)} total
        </p>
      </div>
      <div class="hero-verdict">
        ${verdict}
        <div class="pass-rate"><span style="width:${passRate}%"></span></div>
        <div class="pass-rate-label">${passRate}% of requests passed</div>
      </div>
    </div>
  </div>
</header>

<main>
  <section class="summary-grid" aria-label="Summary">
    ${renderStat('Requests', String(total))}
    ${renderStat('Passed', String(passed), 'stat-pass')}
    ${renderStat('Failed', String(failed), failed ? 'stat-fail' : '')}
    ${renderStat('Assertions', `${summary.assertionsPassed}/${summary.assertionsTotal}`)}
    ${renderStat('Duration', formatDuration(summary.durationMs))}
    ${renderStat('Avg response', formatDuration(summary.averageResponseTime))}
  </section>

  ${failureList}

  <section class="toolbar" aria-label="Filter requests">
    <div class="filters">
      <button type="button" class="active" data-filter="all">All</button>
      <button type="button" data-filter="failed">Failed</button>
      <button type="button" data-filter="slow">Slow &gt; 500 ms</button>
      <button type="button" data-filter="expected">Expected errors</button>
    </div>
    <label class="search">
      <span>Search</span>
      <input id="search" type="search" placeholder="Filter by request name or URL…" autocomplete="off">
    </label>
    <span class="visible-count" id="visible-count">${total}</span>
  </section>

  <nav class="section-chips" aria-label="Sections">${sectionLinks}</nav>

  <div class="sections">${body}</div>

  <footer class="footer">
    <span>Collection <code>${escapeHtml(meta.collectionPath)}</code></span>
    <span>Postman CLI <code>${escapeHtml(meta.postmanVersion ?? 'unknown')}</code></span>
    <span>Generated by <code>make test</code></span>
  </footer>
</main>

<script>
(function () {
  const state = { filter: 'all', query: '' };
  const requests = Array.from(document.querySelectorAll('.request'));
  const buttons = Array.from(document.querySelectorAll('[data-filter]'));
  const search = document.getElementById('search');
  const visibleCount = document.getElementById('visible-count');

  function apply() {
    requests.forEach(function (request) {
      const status = request.dataset.status;
      const duration = Number(request.dataset.duration || 0);
      const expected = request.dataset.expected === 'true';
      let visible = true;
      if (state.filter === 'failed') visible = status === 'fail';
      if (state.filter === 'slow') visible = duration >= 500;
      if (state.filter === 'expected') visible = expected;
      if (visible && state.query) visible = (request.dataset.search || '').includes(state.query);
      request.hidden = !visible;
    });
    document.querySelectorAll('.section-card').forEach(function (card) {
      card.hidden = !Array.from(card.querySelectorAll('.request')).some(function (request) {
        return !request.hidden;
      });
    });
    if (visibleCount) visibleCount.textContent = String(requests.filter(function (request) { return !request.hidden; }).length);
  }

  buttons.forEach(function (button) {
    button.addEventListener('click', function () {
      state.filter = button.dataset.filter;
      buttons.forEach(function (candidate) { candidate.classList.toggle('active', candidate === button); });
      apply();
    });
  });

  if (search) {
    search.addEventListener('input', function () {
      state.query = search.value.trim().toLowerCase();
      apply();
    });
  }

  document.querySelectorAll('a[href^="#"]').forEach(function (link) {
    link.addEventListener('click', function (event) {
      const target = document.querySelector(link.getAttribute('href'));
      if (!target) return;
      event.preventDefault();
      target.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });
  });

  apply();
})();
</script>
</body>
</html>`;
}

const REPORT_CSS = `
:root {
  --bg: #f3f5fa;
  --panel: #ffffff;
  --ink: #111827;
  --muted: #64748b;
  --line: #e2e8f0;
  --green: #0f9d76;
  --green-soft: #e7f7f1;
  --red: #e11d48;
  --red-soft: #fdecef;
  --amber: #b45309;
  --amber-soft: #fff5e6;
  --blue: #2563eb;
  --blue-soft: #eaf0ff;
  --purple: #7c3aed;
  --navy: #0b1220;
  --shadow: 0 18px 45px rgba(15, 23, 42, .08);
  color-scheme: light;
}
* { box-sizing: border-box; }
html { scroll-behavior: smooth; }
body {
  margin: 0;
  background: var(--bg);
  color: var(--ink);
  font: 14px/1.55 ui-sans-serif, system-ui, -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif;
}
code, pre, .code-block { font-family: ui-monospace, SFMono-Regular, Menlo, Consolas, "Liberation Mono", monospace; }
a { color: inherit; }
.hero {
  background:
    radial-gradient(900px 380px at 88% -10%, rgba(37, 99, 235, .5), transparent 62%),
    radial-gradient(600px 300px at 0% 0%, rgba(124, 58, 237, .24), transparent 58%),
    linear-gradient(135deg, #0b1220 0%, #121d35 58%, #0b1220 100%);
  color: #f8fafc;
  padding: 48px clamp(20px, 5vw, 76px) 42px;
}
.hero-inner { max-width: 1380px; margin: 0 auto; }
.eyebrow { color: #93c5fd; font-size: 12px; font-weight: 700; letter-spacing: .14em; text-transform: uppercase; }
.hero-row { display: flex; align-items: flex-end; justify-content: space-between; gap: 32px; flex-wrap: wrap; margin-top: 14px; }
h1 { font-size: clamp(30px, 4vw, 48px); line-height: 1.05; letter-spacing: -.035em; margin: 0 0 14px; font-weight: 750; }
.hero-meta { color: #cbd5e1; margin: 0; font-size: 13px; }
.hero-meta code { color: #e2e8f0; background: rgba(255,255,255,.08); padding: 2px 7px; border-radius: 6px; }
.dot-sep { color: #64748b; margin: 0 4px; }
.hero-verdict { min-width: 270px; }
.verdict { display: inline-flex; align-items: center; gap: 7px; border-radius: 999px; padding: 8px 14px; font-weight: 700; font-size: 13px; letter-spacing: .01em; }
.verdict-pass { background: rgba(16, 185, 129, .16); color: #6ee7b7; border: 1px solid rgba(110, 231, 183, .28); }
.verdict-fail { background: rgba(244, 63, 94, .16); color: #fda4af; border: 1px solid rgba(253, 164, 175, .3); }
.pass-rate { height: 7px; border-radius: 99px; background: rgba(255,255,255,.12); margin-top: 13px; overflow: hidden; }
.pass-rate span { display: block; height: 100%; border-radius: inherit; background: linear-gradient(90deg, #34d399, #60a5fa); }
.pass-rate-label { color: #94a3b8; font-size: 12px; margin-top: 7px; }
main { max-width: 1380px; margin: 0 auto; padding: 30px clamp(16px, 4vw, 76px) 64px; }
.summary-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(145px, 1fr)); gap: 14px; margin-top: -58px; position: relative; z-index: 2; }
.stat { background: var(--panel); border: 1px solid var(--line); border-radius: 16px; padding: 18px 20px; box-shadow: var(--shadow); }
.stat-value { display: block; font-size: 25px; font-weight: 760; letter-spacing: -.03em; }
.stat-label { display: block; color: var(--muted); font-size: 11px; font-weight: 700; letter-spacing: .1em; text-transform: uppercase; margin-top: 3px; }
.stat-pass .stat-value { color: var(--green); }
.stat-fail .stat-value { color: var(--red); }
.failure-panel { margin-top: 24px; background: var(--red-soft); border: 1px solid #fecdd3; border-radius: 16px; padding: 20px 24px; }
.failure-panel h3 { margin: 0 0 12px; font-size: 16px; color: #9f1239; }
.failure-panel ul { margin: 0; padding: 0; list-style: none; display: grid; gap: 8px; }
.failure-panel li { display: flex; gap: 10px; flex-wrap: wrap; align-items: baseline; }
.failure-panel a { color: #9f1239; }
.failure-panel span:last-child { color: #7f1d1d; font-size: 13px; }
.toolbar { display: flex; justify-content: space-between; align-items: center; gap: 16px; flex-wrap: wrap; margin: 28px 0 14px; }
.filters { display: flex; gap: 7px; flex-wrap: wrap; }
.filters button { border: 1px solid var(--line); background: var(--panel); color: var(--muted); border-radius: 999px; padding: 8px 14px; font: inherit; font-weight: 650; cursor: pointer; }
.filters button:hover { border-color: #cbd5e1; color: var(--ink); }
.filters button.active { background: var(--ink); border-color: var(--ink); color: #fff; }
.search { display: flex; align-items: center; gap: 9px; color: var(--muted); font-size: 12px; font-weight: 700; text-transform: uppercase; letter-spacing: .06em; }
.search input { width: min(300px, 48vw); border: 1px solid var(--line); background: var(--panel); border-radius: 10px; padding: 9px 12px; font: inherit; color: var(--ink); text-transform: none; letter-spacing: 0; outline: none; }
.search input:focus { border-color: #93c5fd; box-shadow: 0 0 0 3px rgba(59,130,246,.13); }
.visible-count { color: var(--muted); font-size: 12px; }
.section-chips { display: flex; gap: 7px; flex-wrap: wrap; margin: 12px 0 22px; }
.section-chip { display: inline-flex; align-items: center; gap: 7px; background: var(--panel); border: 1px solid var(--line); border-radius: 999px; padding: 6px 11px; font-size: 12px; text-decoration: none; color: var(--muted); }
.section-chip span { color: #94a3b8; font-variant-numeric: tabular-nums; }
.section-chip b { background: var(--red-soft); color: var(--red); border-radius: 999px; padding: 1px 6px; font-size: 11px; }
.section-chip:hover { border-color: #bfdbfe; color: var(--ink); }
.sections { display: grid; gap: 20px; }
.section-card { background: var(--panel); border: 1px solid var(--line); border-radius: 18px; box-shadow: 0 8px 25px rgba(15, 23, 42, .045); overflow: hidden; }
.section-header { display: flex; justify-content: space-between; align-items: center; gap: 18px; padding: 20px 22px; border-bottom: 1px solid var(--line); }
.section-title { display: flex; gap: 14px; align-items: center; }
.section-number { display: grid; place-items: center; width: 43px; height: 43px; border-radius: 12px; background: var(--blue-soft); color: var(--blue); font-weight: 800; font-size: 14px; }
.section-header h2 { margin: 0; font-size: 18px; letter-spacing: -.02em; }
.section-header p { margin: 2px 0 0; color: var(--muted); font-size: 12px; }
.pill { display: inline-flex; align-items: center; border-radius: 999px; padding: 4px 9px; font-size: 11px; font-weight: 750; }
.pill-pass { background: var(--green-soft); color: var(--green); }
.pill-fail { background: var(--red-soft); color: var(--red); }
.pill-expected { background: var(--amber-soft); color: var(--amber); }
.requests { padding: 0 14px 8px; }
.request { border-bottom: 1px solid #f1f5f9; }
.request:last-child { border-bottom: 0; }
.request > details > summary { display: grid; grid-template-columns: 14px 58px minmax(0, 1fr) auto; align-items: center; gap: 10px; padding: 13px 8px; cursor: pointer; list-style: none; border-radius: 10px; }
.request > details > summary::-webkit-details-marker { display: none; }
.request > details > summary:hover { background: #f8fafc; }
.status-dot { width: 9px; height: 9px; border-radius: 99px; background: var(--green); box-shadow: 0 0 0 4px var(--green-soft); margin-left: 2px; }
.request.fail .status-dot { background: var(--red); box-shadow: 0 0 0 4px var(--red-soft); }
.method { display: inline-flex; align-items: center; justify-content: center; font-size: 10px; font-weight: 800; letter-spacing: .04em; border-radius: 6px; padding: 3px 6px; }
.method-get { color: #1d4ed8; background: #eaf0ff; }
.method-post { color: #047857; background: #e8f8f1; }
.method-put { color: #b45309; background: #fff5e6; }
.method-patch { color: #6d28d9; background: #f3e8ff; }
.method-delete { color: #be123c; background: #fdecef; }
.request-title { min-width: 0; display: flex; align-items: baseline; gap: 8px; flex-wrap: wrap; }
.request-name { font-weight: 650; color: var(--ink); }
.request-url { display: none; color: var(--muted); font-size: 11px; font-family: ui-monospace, monospace; }
.request[open] .request-url { display: block; width: 100%; }
.folder { color: var(--muted); font-size: 11px; background: #f1f5f9; border-radius: 5px; padding: 1px 6px; }
.request-meta { display: flex; align-items: center; gap: 10px; white-space: nowrap; }
.test-count { color: var(--muted); font-size: 11px; }
.test-count.has-failures { color: var(--red); font-weight: 700; }
.code { display: inline-flex; min-width: 38px; justify-content: center; border-radius: 6px; padding: 3px 7px; font-size: 11px; font-weight: 800; font-variant-numeric: tabular-nums; }
.code-2xx { color: #047857; background: #e8f8f1; }
.code-3xx { color: #1d4ed8; background: #eaf0ff; }
.code-4xx { color: #b45309; background: #fff5e6; }
.code-5xx { color: #be123c; background: #fdecef; }
.code-none { color: #64748b; background: #f1f5f9; }
.time { color: var(--muted); font-size: 11px; font-variant-numeric: tabular-nums; min-width: 48px; text-align: right; }
.chevron { color: #94a3b8; font-size: 14px; transition: transform .15s ease; }
.request[open] .chevron { transform: rotate(180deg); }
.reason { margin: 0 8px 8px 82px; background: var(--red-soft); color: #9f1239; border-radius: 8px; padding: 7px 10px; font-size: 12px; }
.request-body { padding: 4px 8px 16px 82px; }
.detail-grid { display: grid; grid-template-columns: minmax(0, 1fr) minmax(0, 1fr); gap: 14px; }
.detail-card, .tests-card { border: 1px solid var(--line); border-radius: 12px; padding: 14px; background: #fcfdff; min-width: 0; }
.detail-card h4, .tests-card h4 { margin: 0 0 10px; font-size: 12px; letter-spacing: .08em; text-transform: uppercase; color: var(--muted); }
.detail-card h5 { margin: 13px 0 5px; font-size: 11px; color: var(--muted); text-transform: uppercase; letter-spacing: .05em; }
.line { display: flex; align-items: center; gap: 8px; flex-wrap: wrap; }
.line code { font-size: 12px; overflow-wrap: anywhere; }
.response-line { display: flex; align-items: center; gap: 9px; flex-wrap: wrap; font-size: 12px; }
.headers-table { width: 100%; border-collapse: collapse; font-size: 11px; }
.headers-table th { text-align: left; color: var(--muted); font-weight: 650; padding: 3px 8px 3px 0; vertical-align: top; white-space: nowrap; }
.headers-table td { padding: 3px 0; overflow-wrap: anywhere; }
.code-block { margin: 0; background: #0f172a; color: #e2e8f0; border-radius: 9px; padding: 11px 13px; font-size: 11.5px; line-height: 1.5; overflow: auto; max-height: 340px; }
.tests-card { margin-top: 14px; }
.test-summary { font-size: 12px; font-weight: 700; margin-bottom: 8px; }
.test-list { list-style: none; margin: 0; padding: 0; display: grid; gap: 5px; }
.test { display: flex; gap: 8px; align-items: baseline; font-size: 12px; flex-wrap: wrap; }
.test-icon { font-weight: 800; }
.test-pass .test-icon { color: var(--green); }
.test-fail { color: #9f1239; }
.test-fail .test-icon { color: var(--red); }
.test-error { width: 100%; margin-left: 20px; color: #9f1239; font-family: ui-monospace, monospace; font-size: 11px; background: var(--red-soft); border-radius: 6px; padding: 6px 8px; }
.raw-log { margin-top: 12px; font-size: 12px; }
.raw-log summary { cursor: pointer; color: var(--muted); }
.muted { color: var(--muted); }
.footer { display: flex; gap: 18px; flex-wrap: wrap; justify-content: space-between; color: var(--muted); font-size: 11px; margin-top: 28px; padding-top: 16px; border-top: 1px solid var(--line); }
.footer code { background: #eef2f7; padding: 1px 5px; border-radius: 4px; }
[hidden] { display: none !important; }
@media (max-width: 900px) {
  .detail-grid { grid-template-columns: 1fr; }
  .request-body { padding-left: 8px; }
  .reason { margin-left: 8px; }
  .request > details > summary { grid-template-columns: 14px 52px minmax(0, 1fr) auto; }
  .test-count { display: none; }
}
@media (max-width: 620px) {
  .summary-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); }
  .request > details > summary { grid-template-columns: 14px 50px minmax(0, 1fr); }
  .request-meta { grid-column: 1 / -1; justify-content: flex-end; padding-right: 6px; }
  .section-header { align-items: flex-start; }
  .section-badge { display: none; }
}
@media print {
  body { background: #fff; }
  .hero { background: #0b1220 !important; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
  .toolbar, .section-chips, .failure-panel { display: none; }
  .section-card { break-inside: avoid; box-shadow: none; }
  .request > details > summary { cursor: default; }
}
`;

export function writeReport(reportDir, { collection, sections, summary, meta }) {
  mkdirSync(reportDir, { recursive: true });
  const stamp = meta.timestamp;
  const html = renderReport({ collection, sections, summary, meta });
  const htmlPath = path.join(reportDir, `api-tests-${stamp}.html`);
  const latestPath = path.join(reportDir, 'latest.html');
  writeFileSync(htmlPath, html, 'utf8');
  copyFileSync(htmlPath, latestPath);

  const jsonPath = path.join(reportDir, `api-tests-${stamp}.json`);
  const latestJsonPath = path.join(reportDir, 'latest.json');
  const payload = {
    generatedAt: meta.generatedAt,
    baseUrl: meta.baseUrl,
    collection: meta.collectionPath,
    postmanVersion: meta.postmanVersion,
    summary,
    sections: sections.map((section) => ({
      id: section.number,
      slug: section.slug,
      name: section.name,
      durationMs: section.durationMs,
      status: section.requests.every((request) => request.status === 'pass') ? 'pass' : 'fail',
      requests: section.requests.map((request) => ({
        name: request.name,
        method: request.method,
        url: request.url,
        folder: request.folderName,
        status: request.status,
        httpCode: request.httpCode,
        responseStatus: request.responseStatus,
        expected: request.expected,
        responseTime: request.responseTime,
        size: request.size,
        tests: request.tests,
        error: request.error,
        requestHeaders: request.requestHeaders,
        requestBody: request.requestBody,
        responseHeaders: request.responseHeaders,
        responseBody: request.responseBody,
      })),
    })),
  };
  writeFileSync(jsonPath, JSON.stringify(payload, null, 2), 'utf8');
  copyFileSync(jsonPath, latestJsonPath);

  return { htmlPath, latestPath, jsonPath, latestJsonPath };
}
