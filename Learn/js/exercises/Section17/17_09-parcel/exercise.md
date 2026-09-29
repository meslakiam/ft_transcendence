# 17.09 — Bundling with Parcel and npm scripts

> **Main topic:** Parcel is a zero-config **build tool** installed as a **dev dependency** (`npm i parcel --save-dev`); `npx parcel index.html` runs the local Parcel: a dev server on `http://localhost:1234` and a `dist` folder; packages can be imported **by name** (`import { cloneDeep } from 'lodash-es'`) and CommonJS packages work too; **HMR** (`if (module.hot) module.hot.accept()`) updates the page without reloading, keeping the state; **npm scripts** (`npm start`, `npm run build`); the production build is minified, without dead code, with **hashed** file names; Parcel 2 notes (keep `type="module"`, no `"main"`) — [JS_S17.md §9](../../../md/JS_S17.md#9-bundling-with-parcel-and-npm-scripts)
> **Also uses:** npm (S17 §8), ES modules (S17 §3), the command line (S17 §7)
> **Time:** ~45 min · **Run:** a terminal in this folder (`npx parcel index.html`), then `http://localhost:1234`

## Goal

Turn this small café page into a real bundled project: install Parcel, import lodash by its name, keep the cart while you edit the code (HMR), and build a production bundle.

## Revise first (15 min)

- [S17 §9 Bundling With Parcel and NPM Scripts](../../../md/JS_S17.md#9-bundling-with-parcel-and-npm-scripts): the whole section, including the bug note and the Parcel 1 vs 2 table.

## Starting point

- `index.html`: a module script (keep `type="module"`: Parcel 2 needs it), a message, a counter and an **Add a mint tea** button.
- `script.js`: a working cart (the button adds teas), and `// TODO` markers.
- `style.css`: finished.

## Tasks

### Task 1 — Set up the project

In a terminal in this folder:

1. `npm init` (Enter for the defaults), then **delete** the `"main"` line from `package.json` (Parcel 2 would treat the project as a library and the build would fail).
2. Create a `.gitignore` **in this folder** with 3 lines: `node_modules/`, `dist/`, `.parcel-cache/`. (Parcel creates the last 2: they must never be committed.)
3. `npm i lodash-es`, then `npm i parcel --save-dev`. In `package.json`: what's the difference between `"dependencies"` and `"devDependencies"`?

### Task 2 — Run Parcel

`npx parcel index.html`, then open `http://localhost:1234` and click the button a few times. What new folders appeared? Why `npx` and not just `parcel`?

### Task 3 — Import a package by its name

`import { cloneDeep } from 'lodash-es';` (a named import, no path). Make a deep copy of the cart on each click and log it. Then open `index.html` with **Live Server** instead: what error do you get, and why does it work with Parcel?

### Task 4 — The default-import trap

Change it to `import cloneDeep from 'lodash-es';` (the lesson's bug), and log `cloneDeep(cart)`: is it an array? What did you really import? Put the named import back.

### Task 5 — Hot module replacement

1. Click **Add** 3 times. Change the `message` text from JS (for example `message.textContent = 'Marhaba! 👋'`) and save: the page reloads and the counter goes back to 0.
2. Add `if (module.hot) { module.hot.accept(); }` at the end of `script.js`. Click 3 times again, change the message text again and save: the text changes, the cart **keeps** its teas.

Why must `module.hot` be inside an `if`?

### Task 6 — npm scripts and the production build

1. In `package.json`, add the scripts `"start": "parcel index.html"` and `"build": "parcel build index.html"`. Stop Parcel (Ctrl+C) and run `npm start`.
2. Stop it and run `npm run build`. Open `dist/`: what do the file names look like? Open the JS file: is it readable?
3. Build once with the **default** import of Task 4 and once with the named one: compare the size of the JS file in the terminal output. (About 80 kB vs about 15 kB.) Why such a difference?

## Rules

- `node_modules/`, `dist/` and `.parcel-cache/` are never committed.
- Parcel runs from the local install (`npx` or npm scripts), not a global one.

## Expected result

- `package.json` with `lodash-es` in `dependencies`, `parcel` in `devDependencies`, the 2 scripts, and no `"main"`.
- The page on `http://localhost:1234`; each click logs a deep copy of the cart.
- With HMR: editing the code doesn't reset the cart.
- `npm run build`: `dist/index.html` + a minified `dist/<name>.<hash>.js` (about 15 kB with the named import).

## Done when

- [ ] Task 1: project, `.gitignore`, a dependency and a dev dependency
- [ ] Task 2: Parcel's dev server running
- [ ] Task 3: a package imported by name (and why Live Server can't)
- [ ] Task 4: the default-import bug seen
- [ ] Task 5: HMR keeps the state
- [ ] Task 6: npm scripts, a production build, the size difference explained

## Bonus (optional)

Install Leaflet (`npm i leaflet`), import it in `script.js`, and log `typeof L` or the imported object. Leaflet's main file is CommonJS: which tool made the import work?

## Hints

<details><summary>Task 3</summary>

The browser only understands paths (`./`, `../`, `/`) in imports. Parcel reads `'lodash-es'`, finds it in `node_modules`, and bundles the file.

</details>

<details><summary>Task 6</summary>

With the default import you get the **whole** lodash library in the bundle; with `{ cloneDeep }` Parcel keeps only what you use (dead code elimination).

</details>
