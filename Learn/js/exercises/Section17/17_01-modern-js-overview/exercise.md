# 17.01 — An overview of modern JavaScript development

> **Main topic:** a modern project is split into **modules** and uses **3rd-party packages**; **npm** is both a repository and a command line tool, for **packages** (code in the app: React, Leaflet, lodash) and **development tools** (code that builds the app: Parcel, Babel, live-server); the **build process**: **bundling** (join modules, remove unused code, compress) then **transpiling / polyfilling** (back to ES5 with Babel) → one **bundle** for production; build tools: webpack (lots of config) vs Parcel (zero config) — [JS_S17.md §1](../../../md/JS_S17.md#1-an-overview-of-modern-javascript-development)
> **Also uses:** `Object.groupBy` (S11 §23), `includes` (S03 §9), `map` / `join` (S11 §8)
> **Time:** ~20 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Before touching modules and tools: know what each piece of a modern setup is for, and in which order they work.

## Revise first (10 min)

- [S17 §1 An Overview of Modern JavaScript Development](../../../md/JS_S17.md#1-an-overview-of-modern-javascript-development): the diagram, npm, the build process, the tools table.

## Starting point

- `script.js`: a list of 10 npm names, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Packages or dev tools?

Write your own array `devTools` with the names that **build** the app (the others end up **inside** the app). Group `tools` with `Object.groupBy`, and log each group:

```
Packages: react, leaflet, lodash-es, three, core-js
Dev tools: parcel, babel, live-server, webpack, eslint
```

`core-js` ends up in the app: why? (Look at S17 §10 if you don't know yet.)

### Task 2 — The build process in order

Put these 4 steps in the right order in an array, and log them numbered:

`'bundle'`, `'send the bundle to production'`, `'write modules'`, `'transpile & polyfill'`

```
1. write modules → 2. bundle → 3. transpile & polyfill → 4. send the bundle to production
```

### Task 3 — Why bundle? (in comments)

Give the 3 reasons from the lesson, in your own words. For each one, say what would happen **without** it on a phone with a slow connection.

### Task 4 — Transpile or polyfill? (in comments)

For each, say whether an old browser needs it **transpiled** (syntax) or **polyfilled** (a missing function): an arrow function · `Array.prototype.find` · `const` · `Promise` · a class · the `??` operator.

### Task 5 — webpack or Parcel? (in comments)

Which one does the course use, and why? What is a "dev dependency"?

## Rules

- Task 1: the groups come from `Object.groupBy`, not typed by hand.

## Expected result

```
Packages: react, leaflet, lodash-es, three, core-js
Dev tools: parcel, babel, live-server, webpack, eslint
1. write modules → 2. bundle → 3. transpile & polyfill → 4. send the bundle to production
```

## Done when

- [ ] Task 1: packages and dev tools grouped
- [ ] Task 2: the 4 steps in order
- [ ] Task 3: 3 reasons to bundle
- [ ] Task 4: 6 features sorted into transpile / polyfill
- [ ] Task 5: webpack vs Parcel, dev dependency

## Bonus (optional)

Open `https://www.npmjs.com` and look up `leaflet`: how many weekly downloads? Which other packages does it depend on (the **Dependencies** tab)?

## Hints

<details><summary>Task 4</summary>

If it's a new way of **writing** code, it can be rewritten in old syntax (transpile). If it's a **function or object** that old browsers simply don't have, it must be added (polyfill).

</details>
