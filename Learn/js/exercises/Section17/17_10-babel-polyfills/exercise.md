# 17.10 — Configuring Babel and polyfilling

> **Main topic:** **transpiling** rewrites new **syntax** (arrow functions, classes, `const`, `??`, private fields) as ES5 so old browsers can run it (Babel with `@babel/preset-env` in the course; Parcel 2 uses SWC and the `"browserslist"` of `package.json`); **new features** (`Array.prototype.find`, `Promise`) can't be transpiled: they must be **polyfilled** (recreated) with `core-js`, and async functions need `regenerator-runtime`; polyfilling everything makes the bundle much bigger, cherry-picking keeps it small — [JS_S17.md §10](../../../md/JS_S17.md#10-configuring-babel-and-polyfilling)
> **Also uses:** Parcel and npm scripts (S17 §9), classes and private fields (S14 §20), `??` (S09 §6)
> **Time:** ~40 min · **Run:** a terminal in this folder (`npm i`, then `npm run build`), and your editor to read `dist/`

## Goal

See with your own eyes what a build tool does to modern code for an old browser: what gets rewritten, what doesn't, and what polyfills cost in bundle size.

## Revise first (10 min)

- [S17 §10 Configuring Babel and Polyfilling](../../../md/JS_S17.md#10-configuring-babel-and-polyfilling): transpiling vs polyfilling, `core-js`, `regenerator-runtime`, and the Parcel 2 row of the table in S17 §9.

## Starting point

- `package.json`: Parcel as a dev dependency and the 2 npm scripts (no `"main"`).
- `.gitignore`: `node_modules/`, `dist/`, `.parcel-cache/`.
- `script.js`: modern test code (a private field, `??`, `find`, a promise, an async arrow function). Don't change it, except the polyfill imports in Task 3–4.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — A modern build

`npm i`, then `npm run build`. Open the JS file in `dist/` and search for `#greeting` (it may be renamed, look for `#`), `=>`, and `class`. Were they rewritten? Why not? (Look for a `"browserslist"` in `package.json`.)

Also serve it (`npm start`) and check the console: `Marhaba, Karim`, `no table yet`, the msemen object, `TEST`, `served`.

### Task 2 — Target an old browser

Add `"browserslist": ["ie 11"]` to `package.json`, delete `dist/`, and build again.

1. How many JS files are in `dist/` now? Look at `dist/index.html`: why 2? (Think `type="module"` vs old browsers.)
2. In the **legacy** file (the one used by old browsers): find `var` instead of `const`, `function` instead of `=>`, and what replaced the private field (search for `WeakMap`).
3. Now search for `.find(` and `Promise`: are they still there, unchanged? Why can't a compiler rewrite them?

### Task 3 — Polyfill everything

`npm i core-js regenerator-runtime`. At the top of `script.js`: `import 'core-js/stable';` and `import 'regenerator-runtime/runtime';`. Build again and compare the size of the JS files in the terminal output with Task 2. (About 2.5 kB → about 134 kB.)

### Task 4 — Polyfill only what you use

Replace `core-js/stable` with only `core-js/stable/array/find` and `core-js/stable/promise` (keep the regenerator one). Build: about 39 kB. In a comment: the trade-off between the 2 ways.

### Task 5 — Decide (in comments)

Remove the polyfill imports and the `browserslist`, and build once more. For a café website used on today's phones, which setup would you choose, and why? When would you need Task 3?

## Rules

- Never edit files in `dist/`: they're generated. Change the source and build again.
- Delete `dist/` before each build, so old files don't mix with new ones.

## Expected result

| Build | JS files in `dist/` | Size (about) | Private field / arrows |
|---|---|---|---|
| no `browserslist` | 1 | 2.5 kB | kept |
| `ie 11` | 2 (modern + legacy) | 2.5 kB each | legacy: `WeakMap`, `function`, `var` |
| `ie 11` + `core-js/stable` | 2 | 134 kB | same, + every polyfill |
| `ie 11` + `find` + `promise` | 2 | 39 kB | same, + 2 polyfills |

The page's console shows the same 5 lines every time.

## Done when

- [ ] Task 1: a modern build read, and why nothing was rewritten
- [ ] Task 2: the `ie 11` build: 2 files, transpiled syntax, untouched features
- [ ] Task 3: all polyfills, and the size cost
- [ ] Task 4: only 2 polyfills, the trade-off
- [ ] Task 5: a reasoned choice for a real site

## Bonus (optional)

Open `node_modules/core-js/stable/array/find.js`: follow the imports a few levels down until you find where `find` is really written. What does the polyfill check before adding `find`?

## Hints

<details><summary>Task 2</summary>

`find` and `Promise` are not syntax: they are a method and an object that old browsers don't have. Rewriting them would mean writing the whole feature: that's exactly what a polyfill is.

</details>

<details><summary>Task 3</summary>

`core-js/stable` recreates every stable feature of modern JS, even the ones your code never uses.

</details>
