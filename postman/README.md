# API tests

The API checks live in a Postman v3 collection under `postman/collections/Marketplace`. Each top-level folder is one section; request files are small YAML documents that can be reviewed one at a time in Git.

```text
postman/
├── collections/Marketplace/
│   ├── .resources/definition.yaml       # collection name and {{url}} variable
│   ├── section-01-smoke-tests/
│   │   ├── .resources/definition.yaml   # display name, order, enabled, folder assertions
│   │   └── Health.request.yaml
│   ├── section-02-api-basics/           # self-cleaning create → get → update → delete
│   ├── section-03-architecture/
│   ├── section-04-specification/
│   ├── section-05-paging-sorting-filtering/
│   ├── section-06-error-handling/       # real 404/400/405/CORS cases
│   ├── section-12-shopping-cart/
│   └── section-14-identity/             # future: enabled: false
├── tools/
│   ├── run-api-tests.mjs                # runner, CLI summary, HTML report
│   ├── collection.mjs                   # section discovery and request parsing
│   ├── report.mjs                       # standalone HTML report
│   ├── yaml.mjs                         # dependency-free YAML subset reader
│   └── expectations.json                # allowed error status codes
└── reports/                             # generated, git-ignored
```

Sections 1–6 and 12 are active. Sections 14, 16, 17, 20, 21, and 22 are marked `enabled: false` because their features are not implemented yet; they are skipped by default and can still be selected explicitly.

## Commands

Run these from the repository root:

```sh
make test-sections          # list active and future sections
make test section=1         # run one section (starts the stack if needed)
make test section 1         # same, with space-separated Make goals
make test-only section=1    # run against the stack already running
make test                   # run every active section
make test-report            # open the latest report
make test-clean             # remove postman/reports and postman/.tmp
```

`make test` starts Compose, waits for `https://localhost:8443/health`, runs the active sections, and opens `postman/reports/latest.html` when a graphical session is available. Set `OPEN=0` to keep it closed, or override the target with `TEST_BASE_URL=https://localhost:8443`.

A section can be selected by id, slug, or short name:

```sh
make test section 12
make test section=section-12-shopping-cart
make test section="shopping cart"
```

## Active sections

| Section | Coverage |
| --- | --- |
| 1 — Smoke Tests | `/health`, product list, brands, types |
| 2 — API Basics | list/get plus create → get → update → delete of a temporary product |
| 3 — Architecture | catalog list/get, brands/types, filtering, sorting |
| 4 — Specification | the same catalog behavior through the specification pipeline |
| 5 — Paging, Sorting and Filtering | page clamping, brand/type filters, search, sort order |
| 6 — Error Handling | 404, 400, 405, CORS preflight |
| 12 — Shopping Cart | get cart, add item, delete cart through the Redis-backed API |

Section 2 captures the created product ID from the POST response and reuses it for the follow-up requests, then deletes the temporary product. Section 12 uses the isolated `qa-cart` key, not a developer's real cart.

## How a run works

1. The runner discovers top-level section folders under `postman/collections/Marketplace`.
2. It reads each folder's `.resources/definition.yaml` (`name`, `order`, `enabled`) and sorts requests by their `order` field, including nested folders.
3. Every request is sent with the Postman CLI so Postman variables, cookies, and test scripts behave as they do in Postman.
4. Requests run sequentially. Cookies are shared between sections in a full run and kept per-section for a single-section run.
5. A request can capture a response field for later requests:

   ```yaml
   capture:
     createdProductId: id
   ```

6. The runner writes `latest.html` and a timestamped HTML/JSON report.

The CLI shows the HTTP status, response time, and assertion count per request, then a per-section table, failure list, and report paths. The HTML report adds response bodies, headers, assertions, and runner output for failures.

## Pass/fail rules

- A request passes when its HTTP status is expected **and** all Postman assertions pass.
- By default the expected status is `2xx` or `3xx`.
- Intentional error responses are listed in `tools/expectations.json`.
- Active sections inherit a folder-level success/time assertion; catalog sections also assert that the response is JSON.
- The runner exits `1` when at least one request fails and `2` for setup errors (missing Postman CLI, unknown section).

## Requirements

- Node.js 18+ (host).
- Postman CLI v1.75+ (`postman`). Install it from <https://www.postman.com/downloads/postman-cli/>, or point `POSTMAN_CLI` at the binary.
- The stack reachable through nginx; `make test` starts it, while `make test-only` assumes it is already running.

## Adding a section

1. Create `postman/collections/Marketplace/section-XX-short-name/`.
2. Add `.resources/definition.yaml`:

   ```yaml
   $kind: collection
   name: 'Section XX - Short Name'
   order: 13000
   enabled: true
   ```

3. Add `*.request.yaml` files with a professional `Area: behavior` name and `{{url}}` for the API origin.
4. Add expected error codes to `postman/tools/expectations.json` when needed.
5. Validate and run:

   ```sh
   postman collection lint postman/collections/Marketplace
   make test section=XX
   ```

Set `enabled: false` for a section that documents an unimplemented feature. `make test` skips it; `make test section=XX` still runs it explicitly with a warning.
