# 17.08 — Introduction to NPM

> **Main topic:** why npm (no more `<script>` tags for libraries, global variables, manual updates); `npm -v`, `npm init` (→ `package.json`), `npm install <name>` / `npm i` (→ `node_modules`, a `"dependencies"` entry, `package-lock.json` with the exact versions); `npm i` alone reinstalls everything from `package.json`; `lodash-es` gives lodash as ES modules, so one function file can be imported by path; never commit `node_modules` — [JS_S17.md §8](../../../md/JS_S17.md#8-introduction-to-npm)
> **Also uses:** ES modules (S17 §3), shallow vs deep copies (S08), the command line (S17 §7)
> **Time:** ~30 min · **Run:** a terminal in this folder for npm, then `index.html` with **Live Server**

## Before you start

`npm` comes with Node.js. If your computer runs `node` / `npm` through Docker aliases, they work the same from this folder.

## Goal

Turn this folder into an npm project, install a real package (lodash), use one of its functions to make a **deep** copy of the café app's state, and see why a normal copy isn't enough.

## Revise first (10 min)

- [S17 §8 Introduction to NPM](../../../md/JS_S17.md#8-introduction-to-npm): the commands, what appears after an install, and the lodash example.

## Starting point

- `index.html`: loads `script.js` as a module.
- `script.js`: a nested `state` object and `// TODO` markers.
- `style.css`: finished.

## Tasks

### Task 1 — Check and start

In a terminal, in this folder: `npm -v` (which version?), then `npm init` (answer the questions, or press Enter for the defaults). Open the new `package.json`: what's in it?

### Task 2 — Install a package

`npm i lodash-es`. Then look (in comments):

1. What appeared in the folder?
2. What changed in `package.json`?
3. What is `package-lock.json` for?
4. Open `node_modules/lodash-es/`: find `cloneDeep.js`. How many files are there, roughly?

### Task 3 — Don't commit `node_modules`

Run `git status` from the repo: does `node_modules` show up? (It shouldn't: the repo's `.gitignore` ignores it.) Delete the `node_modules` folder, then run `npm i` alone: what comes back, and from which file did npm know what to install?

### Task 4 — Import `cloneDeep` from `node_modules`

In `script.js`, import the **default** export of `./node_modules/lodash-es/cloneDeep.js` as `cloneDeep`. (With a path: the browser doesn't know package names; the next exercise fixes that with Parcel.)

### Task 5 — Shallow copy vs deep copy

1. `shallow` = `Object.assign({}, state)`; `deep` = `cloneDeep(state)`.
2. **Then** change the original: log the user out, and add 1 harira to the cart.
3. Log both copies:

```
Shallow copy → loggedIn: false · items: 3
Deep copy → loggedIn: true · items: 2
Same user object? shallow: true · deep: false
```

Why did the shallow copy "see" the changes?

## Rules

- Install with `npm`, never by downloading files by hand.
- `node_modules` is never added to git.

## Expected result

A `package.json` with `"lodash-es"` in `"dependencies"`, a `package-lock.json`, a `node_modules` folder (ignored by git), and in the console:

```
Shallow copy → loggedIn: false · items: 3
Deep copy → loggedIn: true · items: 2
Same user object? shallow: true · deep: false
```

## Done when

- [ ] Task 1: `package.json` created
- [ ] Task 2: a package installed, the 4 changes explained
- [ ] Task 3: `node_modules` ignored, rebuilt with `npm i`
- [ ] Task 4: a function imported from `node_modules` by path
- [ ] Task 5: shallow vs deep copy proved

## Bonus (optional)

Modern browsers have a built-in deep copy: `structuredClone(state)`. Does it give the same result as `cloneDeep`? Then why do libraries like lodash still exist? (Think of the 300 other functions.)

## Hints

<details><summary>Task 4</summary>

`cloneDeep.js` has **one default** export: the import has no `{ }` and uses any name you like.

</details>

<details><summary>Task 5</summary>

`Object.assign({}, state)` copies only the first level: `shallow.user` and `shallow.cart` point to the **same** objects as `state.user` and `state.cart`.

</details>
