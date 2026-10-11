# 01.01 — Answers

Fill every `…`. The tasks are in [exercise.md](exercise.md).

## Task 1 — Check your tools

| Question | Answer |
|---|---|
| `node --version` | v24.21.0 |
| Angular CLI version (`ng version`) | 22.2.2 |
| Does Angular CLI 22.2 accept this Node.js version? Why? | yes, because ng 22 need a version 22.22.3, 24.15.0 or >=26.0.0  of node.js and we have 24.21.0 |

## Task 2 — A project with the questions

| Question | Answer |
|---|---|
| The `Data path` line for `"pizza shop"` | Data path "/name" must match pattern "^(?:@[a-zA-Z0-9-*~][a-zA-Z0-9-*._~]*/)?[a-zA-Z0-9-~][a-zA-Z0-9-._~]*$". |
| A valid project name for "Pizza Shop" | pizza-shop |
| Question 1 → your answer | Which stylesheet system would you like to use? → css |
| Question 2 → your answer | Do you want to enable Server-Side Rendering (SSR) and Static Site Generation (SSG/Prerendering)? (y/N) → n |
| Question 3 → your answer | Which AI tools should Angular integrate with? https://angular.dev/ai/develop-with-ai →  None |
| The last line `ng new` printed |     Directory is already under version control. Skipping initialization of git. |
| Why was Git skipped? | because we already have a git in the parent folder |
| The files in `pizza-shop/src/app/` | app.config.ts  app.css  app.html  app.routes.ts  app.spec.ts  app.ts |

## Task 3 — A zoneless project, without questions

| What to look for | `pizza-shop` | `pizza-shop-zoneless` |
|---|---|---|
| `"zone.js"` in `package.json` → `dependencies` | I found "zone.js": "~0.16.0" | none |
| `"polyfills": ["zone.js"]` in `angular.json` | found in projects --> architect --> build --> options --> "polyfills": ["zone.js"] | none |
| `provideZoneChangeDetection(...)` in `src/app/app.config.ts` | We import provideZoneChangeDetection and us it in providers | none |

## Task 4 — Run it and change it

| Question | Answer |
|---|---|
| The big heading on `http://localhost:4200/` | Hello, pizza-shop |
| The line under it (before your change) | Congratulations! Your app is running. 🎉 |
| What did you have to do to see your change in the browser? | just to have the `http://localhost:4200/` open, and save your changes, it will reload when change anything |

## Task 5 — Shortcuts and a second server

| Keys | What happened |
|---|---|
| `h` + Enter | show shortcuts list |
| `u` + Enter | show server url |
| `c` + Enter | clear the console |
| `r` + Enter | force reload browser |
| `o` + Enter | open browser |

| Question | Answer |
|---|---|
| Answer `n`: the `An unhandled exception occurred` line | An unhandled exception occurred: Port 4200 is already in use. Use '--port' to specify a different port. |
| Answer `Y`: the `Local:` address | http://localhost:34693/ |
| The command for port 4300, with `npm start` instead of `ng serve` | npm start -- --port 4300 |

## Task 6 — `ng version` inside a project

| Question | Answer |
|---|---|
| The `Angular` line | 22.2.2 |
| `@angular/core`: Installed Version | 22.2.2 |
| `@angular/core`: Requested Version | ^22.2.0 |
| Where does the Requested Version come from? | package.json |
