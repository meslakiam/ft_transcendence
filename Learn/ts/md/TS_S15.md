# TS Section 15 — Creating & Running TypeScript Projects with Vite (Quick Revision)


**The section:** most projects so far were **Node.js** projects with only `.ts` files, built with **`tsc`**. A **browser** project also has **HTML, CSS, images, …**, and `tsc` only **compiles TypeScript**: after `npm run build`, `dist/` holds `app.js` but **no HTML and no CSS**, so there's nothing to deploy. Build tools like **webpack** and **esbuild** handle **all** kinds of files (copy, transform, optimize, bundle) and compile TypeScript too, but configuring them is a topic of its own. **Vite** sets such a tool up for you: **`npm create vite@latest`** creates a ready project (here the **Vanilla** + **TypeScript** preset; React and others exist too), **`npm run dev`** starts a **development server** that updates the page whenever you save, and **`npm run build`** (`tsc && vite build`) checks the types, then writes a deployable **`dist/`** folder: `index.html`, plus optimized JS and CSS files with **hashed names** (for caching) in `assets/`. The section also explains why **`typescript`** is a **dev dependency** of each project (no global install needed, a different version per project), what **`.d.ts`** files are (types only, nothing to execute; `vite-env.d.ts` loads Vite's types), and why **`import './style.css'`** and **`import logo from './logo.svg'`** work: that's a **Vite** feature, not a TypeScript one.

---

## Table of Contents

1. [About This Section](#1-about-this-section)
2. [The Problem with the TypeScript Compiler](#2-the-problem-with-the-typescript-compiler)
3. [Building with webpack or esbuild](#3-building-with-webpack-or-esbuild)
4. [Introducing Vite](#4-introducing-vite)
5. [Creating a Vite Project](#5-creating-a-vite-project)
6. [Running the Dev Server & Building for Production](#6-running-the-dev-server--building-for-production)
7. [Installing TypeScript per Project](#7-installing-typescript-per-project)
8. [Making Sense of `.d.ts` Files](#8-making-sense-of-dts-files)
9. [Importing Non-TS Files](#9-importing-non-ts-files)
10. [Wrap Up](#10-wrap-up)
11. [Cheat Sheet](#11-cheat-sheet)

---

## 1. About This Section

- Up to this point, the course used relatively **simple** demo projects and project setups.
- Real projects are usually **more complex**: they consist of **many files**, and not only TypeScript files: also **HTML, CSS** and all kinds of other files.
- This section shows how to **build and work with** such TypeScript projects. It looks **beyond `tsc`**, the TypeScript compiler installed in [Section 1](TS_S01.md), at **alternative build tools**, most importantly **Vite**.

---

## 2. The Problem with the TypeScript Compiler

### The starting project

A very basic **frontend** (client-side) project that should run in the **browser**: three code files, and not only `.ts` files (course repo: `attachments/15-build-tools-vite/starting-project/`, the same as `code/15-build-tools-vite/without-vite/`).

```
starting-project/
├── src/
│   ├── app.ts
│   ├── index.html        ← loads styles.css and app.js
│   └── styles.css
├── .gitignore            ← node_modules, dist
├── package.json          ← "build": "tsc"
└── tsconfig.json         ← code in ./src, output in ./dist
```

That's the big difference from most projects so far: those were **Node.js** projects (apps meant to run with Node.js), with only `.ts` files compiled to `.js`. (Node.js projects can also have files that aren't TypeScript, of course.)

```ts
// src/app.ts
const btn = document.querySelector('button')!;

btn.addEventListener('click', () => {
  console.log('Clicked!');
});
```

```html
<!-- src/index.html (head) -->
<link rel="stylesheet" href="styles.css">
<script src="app.js" defer></script>
```

The project is built with the **same `tsc` command** used in the terminal before, but this time as an **npm script**:

```json
// package.json
"scripts": {
  "build": "tsc"
}
```

```jsonc
// tsconfig.json (the important part)
{
  "compilerOptions": {
    "target": "ES2022",
    "module": "commonjs",
    "strict": true,
    // …
    "rootDir": "./src",   // the code lives in src
    "outDir": "./dist"    // produce a dist folder
  }
}
```

> **Note:** `package.json` has no `typescript` dependency here, so the `build` script uses the **globally** installed `tsc`. [§7](#7-installing-typescript-per-project) explains why a project should have its own.

### The result of `npm run build`

`npm run build` runs the `build` script, so `tsc`. Everything works, and you get a `dist` folder:

```
dist/
└── app.js
```

```js
// dist/app.js
"use strict";
const btn = document.querySelector('button');
btn.addEventListener('click', () => {
    console.log('Clicked!');
});
```

There's not a lot of TypeScript code in `app.ts`, only the `!`, and it's gone in the compiled code.

**The problem:** `index.html` and `styles.css` are **missing** from `dist`. If you deploy the content of `dist`, you don't get a website people can visit: there's only a JavaScript file.

- `tsc` is, at its core, **just a TypeScript compiler**: it's there to **compile TypeScript code**, not to **build entire web projects**.
- It doesn't **copy** other files, let alone **optimize** or build them.

---

## 3. Building with webpack or esbuild

Possible solutions:

| Solution | What it does |
|---|---|
| **Your own build script** (JavaScript, shell script, …) | runs in the `build` script **in addition to** `tsc` and **copies** all non-TypeScript files from `src` to `dist`. A perfectly fine approach, especially for a **simple** project, but maybe not the best one |
| **webpack** ([webpack.js.org](https://webpack.js.org)) | a tool for **building and managing** web projects made of all kinds of files: it **bundles** them together, **optimizes** and **transforms** them, then outputs a folder with the built files. Very popular, especially in the past, and still used a lot today, but not the most modern or trending tool |
| **esbuild** ([esbuild.github.io](https://esbuild.github.io)) | an alternative to webpack that became extremely popular over the past years, mainly because of its **performance**: it's **extremely fast** (its website shows benchmark numbers for building a project of many files). It can also build, optimize, compile, transform and copy all kinds of files |

With webpack or esbuild, you **configure** how each file in `src` is handled:

- the **HTML** file gets **copied** to `dist`;
- the **CSS** file gets copied too, and maybe **transformed** (for example, to support older browsers);
- the **TypeScript** files get **compiled**: both tools support TypeScript compilation (see their official docs).

> **Good practice:** you typically **don't** need to become a webpack or esbuild expert. You'll often work with projects where the configuration **has already been created** for you (in bigger companies, maybe by a dedicated team member). As a TypeScript developer, you don't need to know how to configure webpack: these tools are worth entire courses of their own.

> **Note:** the course also has an older section with a webpack setup: Section 16, *Using Webpack with TypeScript*.

---

## 4. Introducing Vite

**Vite** ([vite.dev](https://vite.dev)) is a super popular tool for building all kinds of web projects. Its projects come **already set up** to support **TypeScript**, file optimization, CSS optimization and much more.

- Vite creates projects that come with **esbuild or a similar build tool built in**, which handle all the **copying and optimization** of the different code files.
- So Vite **sets up** such a build tool for you, then adds **more features** on top of it (all listed in the official docs).
- Under **Getting Started** in the docs ([vite.dev/guide](https://vite.dev/guide/)): how to create projects from **presets** (templates), many of them with **TypeScript** support. For example, if you know you'll work with **React** (a popular frontend library that also works with TypeScript), the `react-ts` preset creates a React + TypeScript project, and **one simple command** gives you a deployable, JavaScript-based React project. React with TypeScript comes later in the course (Section 19, *React.js & TypeScript*).
- This section uses **Vanilla JavaScript**: no framework, but TypeScript during development.

The presets of `create-vite` (each one as `name` for JavaScript and `name-ts` for TypeScript):

| Preset | Framework |
|---|---|
| `vanilla-ts` | none (plain TypeScript + DOM), used in this section |
| `react-ts`, `react-compiler-ts`, `preact-ts` | React, React with the React Compiler, Preact |
| `vue-ts`, `svelte-ts`, `solid-ts`, `lit-ts`, `qwik-ts` | Vue, Svelte, Solid, Lit, Qwik |

> **Note:** which tools Vite runs under the hood depends on its version. **Vite 5** (the course's version) uses **esbuild** to compile TypeScript and minify the code, and **Rollup** to bundle for production; **Vite 8** uses **Rolldown**, a newer bundler, and the **Oxc** compiler for all of it. Either way, Vite configures them: you don't.

> **Note:** new **Angular CLI** projects (version 17 and later) use the same kind of tools internally: esbuild for `ng build`, and Vite inside the development server of `ng serve`. You configure them through `angular.json`, not through Vite.

---

## 5. Creating a Vite Project

### The command

You need **npm** (installed with Node.js). In a terminal, go to the folder where the new project should be created, then run:

```bash
npm create vite@latest
```

1. npm asks you to **confirm** installing `create-vite` (`Ok to proceed? (y)`).
2. **Project name:** any name, e.g. `vite-demo-ts`.
3. **Select a framework:** `Vanilla` (just JavaScript in the browser, no framework or library like React).
4. **Select a variant:** `TypeScript`: you write TypeScript during development, and it's compiled to JavaScript for production.

You get a **new folder** with the project's name. Then:

```bash
cd vite-demo-ts
npm install       # download the dependencies (§6)
npm run dev       # start the development server (§6)
```

The same thing without the questions:

```bash
npm create vite@latest vite-demo-ts -- --template vanilla-ts
```

> **Note:** newer versions of `create-vite` also offer to run `npm install` and start the dev server right away (`--immediate`).

### The project folder

The project created for the course (course repo: `code/15-build-tools-vite/vite/`):

```
vite-demo-ts/
├── public/
│   └── vite.svg            ← copied to dist as it is (§9)
├── src/
│   ├── counter.ts
│   ├── main.ts             ← the entry point: index.html loads it
│   ├── style.css
│   ├── typescript.svg
│   └── vite-env.d.ts       ← §8
├── .gitignore
├── index.html              ← in the root folder, not in src/
├── package.json
└── tsconfig.json
```

It doesn't look that different from the starting project: `package.json`, `tsconfig.json`, `.gitignore`, and a `src` folder with TypeScript files, a CSS file and an SVG image. What's new: **`index.html`** in the **root** folder, the **`.d.ts`** file, and a **`public`** folder with another image. That's the folder structure Vite gives you (or forces on you).

`index.html` loads the **`.ts`** file directly, as a module. That works because Vite handles the file before the browser gets it:

```html
<!doctype html>
<html lang="en">
  <head>
    <meta charset="UTF-8" />
    <link rel="icon" type="image/svg+xml" href="/vite.svg" />   <!-- the tab icon, from public/ -->
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Vite + TS</title>
  </head>
  <body>
    <div id="app"></div>
    <script type="module" src="/src/main.ts"></script>
  </body>
</html>
```

`main.ts` puts the page's HTML into `<div id="app">` (as a template string) and sets up the button with `setupCounter` from `counter.ts`:

```ts
// src/main.ts
import './style.css'
import typescriptLogo from './typescript.svg'
import viteLogo from '/vite.svg'
import { setupCounter } from './counter.ts'

document.querySelector<HTMLDivElement>('#app')!.innerHTML = `
  <div>
    <a href="https://vitejs.dev" target="_blank">
      <img src="${viteLogo}" class="logo" alt="Vite logo" />
    </a>
    <a href="https://www.typescriptlang.org/" target="_blank">
      <img src="${typescriptLogo}" class="logo vanilla" alt="TypeScript logo" />
    </a>
    <h1>Vite + TypeScript</h1>
    <div class="card">
      <button id="counter" type="button"></button>
    </div>
    <p class="read-the-docs">
      Click on the Vite and TypeScript logos to learn more
    </p>
  </div>
`

setupCounter(document.querySelector<HTMLButtonElement>('#counter')!)
```

- `querySelector<HTMLDivElement>('#app')`: a **generic** type argument ([Section 8](TS_S08.md#5-generic-functions--inference)) tells TypeScript which kind of element the selector finds (TypeScript can't know it from an `#id`), and **`!`** says it's never `null`.
- The imports at the top are explained in [§9](#9-importing-non-ts-files).

`counter.ts` exports the function that makes the button count its clicks:

```ts
// src/counter.ts
export function setupCounter(element: HTMLButtonElement) {
  let counter = 0
  const setCounter = (count: number) => {
    counter = count
    element.innerHTML = `count is ${counter}`
  }
  element.addEventListener('click', () => setCounter(counter + 1))
  setCounter(0)
}
```

### `package.json`

```json
{
  "name": "vite-demo-ts",
  "private": true,
  "version": "0.0.0",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc && vite build",
    "preview": "vite preview"
  },
  "devDependencies": {
    "typescript": "^5.5.3",
    "vite": "^5.4.1"
  }
}
```

- Two **development dependencies**: **TypeScript** ([§7](#7-installing-typescript-per-project) explains why) and **Vite**, the build tool that uses esbuild or something similar under the hood.
- `"private": true` stops the project from being published to npm by accident; `"type": "module"` makes Node.js treat the project's `.js` files (like a `vite.config.js`) as ES modules.
- The scripts, run with `npm run <name>`:

| Script | Runs | What it does |
|---|---|---|
| `npm run dev` | `vite` | starts the **development server** ([§6](#6-running-the-dev-server--building-for-production)) |
| `npm run build` | `tsc && vite build` | runs the TypeScript compiler, then (`&&`: only if `tsc` had no errors) Vite's build, which handles all the files and prepares them for **deployment** |
| `npm run preview` | `vite preview` | serves the built `dist` folder locally, to check the production version before deploying |

### `tsconfig.json`

```json
{
  "compilerOptions": {
    "target": "ES2020",
    "useDefineForClassFields": true,
    "module": "ESNext",
    "lib": ["ES2020", "DOM", "DOM.Iterable"],
    "skipLibCheck": true,

    /* Bundler mode */
    "moduleResolution": "bundler",
    "allowImportingTsExtensions": true,
    "isolatedModules": true,
    "moduleDetection": "force",
    "noEmit": true,

    /* Linting */
    "strict": true,
    "noUnusedLocals": true,
    "noUnusedParameters": true,
    "noFallthroughCasesInSwitch": true
  },
  "include": ["src"]
}
```

These are the settings Vite needs to compile and use your TypeScript code. **Keep them** as they are, unless you know what you're doing. One thing you could change: **`target`**, to output a more modern JavaScript version.

The options that are special to a Vite project:

| Option | Meaning |
|---|---|
| `"noEmit": true` | `tsc` writes **no** files: it only **checks the types**. Vite does the compiling |
| `"moduleResolution": "bundler"` | find imported files the way bundlers like Vite do (for example, no file extension needed) |
| `"allowImportingTsExtensions": true` | allows `.ts` at the end of import paths ([§9](#9-importing-non-ts-files)); only works together with `noEmit` |
| `"isolatedModules": true` | reports code that can't be compiled **one file at a time**: Vite compiles each file on its own, without type information |
| `"moduleDetection": "force"` | every file is a module (its own scope), even without `import`/`export` |
| `"include": ["src"]` | only the files in `src` are checked |

### `tsc` checks, Vite compiles

Because of `noEmit`, the `tsc` in `tsc && vite build` produces **nothing**: it's only there to **check the types**. **Vite doesn't check types**: it just **removes** them and compiles the code. With a type error:

```ts
const x: number = 'hi';
```

- `vite build` alone: builds without complaining.
- `npm run build`: stops at `tsc` → `error TS2322: Type 'string' is not assignable to type 'number'.`, and `vite build` never runs.

The same goes for `npm run dev`: the page keeps working with type errors, and you only see them in the editor (or with `npx tsc`).

> **Good practice:** always build with **`npm run build`**, not `vite build` alone, so the type check runs before every production build.

### The current template

Today's `npm create vite@latest` (Vite 8, TypeScript 6) creates a slightly different project:

| | Course (Vite 5, TypeScript 5) | Current template (Vite 8, TypeScript 6) |
|---|---|---|
| Vite's types | `src/vite-env.d.ts` | `"types": ["vite/client"]` in `tsconfig.json` ([§8](#8-making-sense-of-dts-files)) |
| Images | `src/typescript.svg`, `public/vite.svg` | `src/assets/` (`hero.png`, `typescript.svg`, `vite.svg`), `public/favicon.svg`, `public/icons.svg` |
| `target` | `ES2020` | `es2023` |
| `lib` | `ES2020`, `DOM`, `DOM.Iterable` | `ES2023`, `DOM` (TypeScript 6 includes `DOM.Iterable` in `DOM`) |
| `"strict": true` | listed | not listed: TypeScript 6 turns `strict` on **by default** |
| Extra options | | `verbatimModuleSyntax` ([Section 14](TS_S14.md#11-understanding-type-imports)), `erasableSyntaxOnly`, `allowArbitraryExtensions` |
| Options left out | | `isolatedModules` (`verbatimModuleSyntax` includes its checks), `useDefineForClassFields` (already the default for a `target` of ES2022 or later) |
| TypeScript version range | `^5.5.3` | `~6.0.2` ([§7](#7-installing-typescript-per-project)) |

Everything else in this section works the same in both.

---

## 6. Running the Dev Server & Building for Production

### `npm install`

Run it first: it **downloads** all the dependencies listed in `package.json` and stores them in the **`node_modules`** folder, so these third-party packages (TypeScript and Vite) are available. Vite is needed, for example, for the `vite build` command to work.

### `npm run dev`: the development server

```
  VITE v8.3.2  ready in 115 ms

  ➜  Local:   http://localhost:5173/
  ➜  Network: use --host to expose
```

- It starts a website you can visit in the browser (`http://localhost:5173`).
- It **watches** your code files and **updates** the website **whenever you make changes**, which is super convenient for previewing your work.
- In development, Vite doesn't create a `dist` folder: it compiles each file when the browser asks for it.
- Stop it with `Ctrl + C`.

### Changing the address & port

With flags (the `--` passes them on to `vite`, not to npm):

```bash
npm run dev -- --port 3000       # another port (default: 5173)
npm run dev -- --host            # listen on all addresses (0.0.0.0), not only localhost
```

Or once in a **`vite.config.ts`** in the root folder (the template doesn't have one: create it):

```ts
import { defineConfig } from 'vite';

export default defineConfig({
  server: {            // npm run dev
    host: true,        // listen on all addresses (0.0.0.0)
    port: 3000,        // default: 5173
    strictPort: true,  // fail if the port is taken, instead of trying the next one
  },
  preview: {           // npm run preview
    port: 8080,        // default: 4173
  },
});
```

> **Note:** `--host` (or `host: true`) is needed when Vite runs inside a **Docker container**: `localhost` inside the container isn't your computer's `localhost`. The container's port must also be published (`-p 5173:5173`). It's also how phones and other devices on your network reach the dev server (the `Network:` address).

### `npm run build`: a deployable folder

Instead of the dev server, run the `build` script to build the project for **production**. Like the starting project, you get a `dist` folder, but with a totally different structure from `src`:

```
dist/
├── assets/
│   ├── index--a547eA_.js     ← main.ts + counter.ts: compiled, bundled into one file, minified
│   └── index-dv8c_Ups.css    ← style.css, optimized
├── index.html                ← from the root folder, pointing at the new files
└── vite.svg                  ← copied from public/ as it is
```

- **`index.html`** is in `dist`, though it isn't even part of `src`: Vite copies it there, so you can put the **contents of `dist`** onto a server and have a running website.
- The **weirdly named JavaScript file** in `assets` holds the compiled TypeScript code, already **optimized for production**: pretty unreadable, but therefore as **small as possible**. (The HTML in it is just the template string from `main.ts`.)
- The **CSS file** has a similar name and holds the optimized CSS.
- Vite puts the new file names into `dist/index.html`:

  ```html
  <script type="module" crossorigin src="/assets/index--a547eA_.js"></script>
  <link rel="stylesheet" crossorigin href="/assets/index-dv8c_Ups.css">
  ```

**Why the weird names?** The part after `index-` is a **hash** of the file's content. It helps with **caching**: browsers (and CDNs) can keep the file in their cache. When you build and deploy a new version with changed code, that part of the name **changes**, so the old cached files are **invalidated** and visitors get the new ones.

> **Note:** open the result with **`npm run preview`** (`http://localhost:4173`), not by double-clicking `dist/index.html`: from the disk (`file://…`), the browser blocks module scripts and can't find the `/assets/…` paths.

This is why you'd use a tool like Vite: it builds projects for production and makes them easy to deploy, even when they don't consist of just TypeScript files. `tsc` alone isn't a suitable tool for more than compiling TypeScript code.

---

## 7. Installing TypeScript per Project

**Why is `typescript` a dependency of the project**, when it's already installed globally? Because it's a **good practice**, with two advantages:

1. **No global install needed:** you can run the `build` script, and so the compiler, even on a system **without** a global TypeScript: `npm install` installs it **into this project** (only into this project).
2. **A different TypeScript version per project:** you probably always want the latest version, but an **older** project might not work with it, and you might not have the time to fix it right now. Then you **pin** the older version (e.g. `4.x`) in that project's `package.json`, and that project keeps using it.

```bash
npm install -g typescript                  # global (Section 1): one version for the whole system
npm install --save-dev typescript          # per project, as a dev dependency (or: npm i -D typescript)
npm install --save-dev typescript@4.9.5    # pin an exact version
npx tsc -v                                 # the project's version
```

- npm scripts (`"build": "tsc && vite build"`) and `npx` run the **project's** `tsc` from `node_modules/.bin`, not the global one.
- The version range in `package.json`: `^5.5.3` accepts any `5.x` from `5.5.3` on; `~6.0.2` only accepts `6.0.x`. TypeScript's minor versions (`5.4` → `5.5`) can add new errors, so `~` is the safer choice, and the current template uses it.

> **Warning!** The package is called **`typescript`**, not `tsc`. `npm install tsc` installs a **deprecated placeholder** whose `tsc` command only prints *"This is not the tsc command you are looking for"* and exits with an error. With **both** packages installed, `node_modules/.bin/tsc` can point at the placeholder, so `npm run build` fails. Fix: `npm uninstall tsc`, then `npm install` (it links the real `tsc` again). The same message appears when you run **`npx tsc`** in a folder **without** `typescript` installed: npx downloads the placeholder.

---

## 8. Making Sense of `.d.ts` Files

The project has a file with rather strange code, which you won't see too often in TypeScript projects:

```ts
// src/vite-env.d.ts
/// <reference types="vite/client" />
```

**`.d.ts` files** are **TypeScript declaration files** (type declaration files):

| `main.ts` (a normal `.ts` file) | `vite-env.d.ts` (a `.d.ts` file) |
|---|---|
| code that should be **executed** after being compiled | only **type definitions**, used by other files |
| compiles to JavaScript | can't be executed: compiles to **nothing** |

- The **reference** comment is the only code in this file: it points at another file, part of the **vite** package. **Ctrl/Cmd + click** on `vite/client` takes you to `node_modules/vite/client.d.ts`, full of type definitions and the **`declare`** keyword, which just declares TypeScript information:

  ```ts
  // node_modules/vite/client.d.ts (excerpt)
  declare module '*.css' {}

  declare module '*.svg' {
    const src: string
    export default src
  }
  ```

  This says: "a module whose name ends in `.svg` exists, and its default export is a `string`". All just type information, nothing that runs as JavaScript.
- It's used under the hood for **proper TypeScript support**: to **avoid errors** and to get **good IDE support**. Without `vite-env.d.ts`, TypeScript doesn't know what importing an image means ([§9](#9-importing-non-ts-files)):

  ```
  src/main.ts(2,28): error TS2307: Cannot find module './typescript.svg' or its corresponding type declarations.
  src/main.ts(3,22): error TS2307: Cannot find module '/vite.svg' or its corresponding type declarations.
  ```

  TypeScript 6 and later also report the CSS import, because they turn on `noUncheckedSideEffectImports` by default: `error TS2882: Cannot find module or type declarations for side-effect import of './style.css'.`
- `/// <reference types="…" />` points at the types of a **package**; `/// <reference path="…" />` ([Section 14](TS_S14.md#3-working-with-namespaces)) points at a **file**.
- The current template has no `vite-env.d.ts`: `"types": ["vite/client"]` in `tsconfig.json` loads the same types.

**Writing your own:**

- You can write `.d.ts` files in your project, for a file that only contains **type definitions**.
- But a regular **`.ts`** file (without the `.d`) works just as well: compiling a file that doesn't lead to any executable JavaScript code causes no problems (like the interfaces-only `drag-drop.ts` in [Section 14](TS_S14.md)).
- One difference in a Vite project: `"moduleDetection": "force"` makes every `.ts` file a **module**, so its types must be **exported** and **imported** where you use them. A `.d.ts` file without `import`/`export` stays **global**: every file can use its types without an import.

  ```ts
  // src/globals.d.ts
  interface GlobalUser { name: string }   // global: usable everywhere

  // src/models.ts
  interface LocalUser { name: string }    // only inside this file: add `export`, then import it
  ```

  > **Warning!** Don't give a `.d.ts` file the same name as a `.ts` file in the same folder (`types.d.ts` next to `types.ts`): TypeScript takes it for the compiled output of `types.ts` and **ignores** it → `error TS2304: Cannot find name 'GlobalUser'.`
- `.d.ts` files are mostly important for **libraries**: when you build a library, you ship type definitions **along with** your compiled JavaScript code, so its users get TypeScript support. `tsc` generates them with `"declaration": true`.

---

## 9. Importing Non-TS Files

`main.ts` starts with some interesting imports:

```ts
// src/main.ts
import './style.css'
import typescriptLogo from './typescript.svg'
import viteLogo from '/vite.svg'
import { setupCounter } from './counter.ts'
```

### `.ts` in the import path

In Vite projects, you can write **`.ts`** in the import path (`allowImportingTsExtensions`, [§5](#tsconfigjson)). `.js` works too, and so does no extension at all:

| Import path | `tsc` | `vite build` |
|---|---|---|
| `'./counter.ts'` | ✅ | ✅ |
| `'./counter.js'` | ✅ | ✅ (Vite finds `counter.ts`) |
| `'./counter'` | ✅ | ✅ |
| `'./counter.ts'` without `allowImportingTsExtensions` | ❌ `error TS5097: An import path can only end with a '.ts' extension when 'allowImportingTsExtensions' is enabled.` | |

> **Note:** `allowImportingTsExtensions` requires `noEmit`: if `tsc` wrote `.js` files, they would still import `./counter.ts`, a file that doesn't exist next to them. Without `noEmit` → `error TS5096: Option 'allowImportingTsExtensions' can only be used when either 'noEmit' or 'emitDeclarationOnly' is set.` In [Section 14](TS_S14.md#7-using-es-modules), the browser loaded the files `tsc` wrote, so imports needed `.js`. Here Vite resolves the paths, and the browser never sees them.

### CSS and image imports

The project also imports **SVG files** and a **CSS file**: something you typically don't do or see in regular JavaScript code. It works in Vite projects because **Vite**, the tool that handles the build process, is configured internally to **understand and resolve** imports like these. When it finds one, it looks for the file, **transforms and optimizes** it (if configured to), and puts it into `dist`:

| Import | The imported value | What ends up in `dist` |
|---|---|---|
| `import './style.css'` | nothing (imported only for its effect) | `assets/index-[hash].css`, linked from `index.html`. In development, Vite adds the CSS to the page as a `<style>` element |
| `import typescriptLogo from './typescript.svg'` | a **URL** string for `<img src="…">` | files under **4 KB** (like this 1.4 KB SVG) go **into the JavaScript** as a `data:image/svg+xml,…` URL, so there's no extra file; bigger ones become `assets/name-[hash].svg` |
| `import viteLogo from '/vite.svg'` | `'/vite.svg'` | a path starting with `/` is a file in **`public/`**: copied to `dist/vite.svg` **as it is**, no hash |

- The imports themselves **can't be found** in the compiled JavaScript: searching it for `.css` gives no results. They're only in the input TypeScript file.
- This is **not a TypeScript feature**: it's a feature of **Vite**, the build tool this project uses. TypeScript only knows the **types** of these imports, thanks to `vite/client` ([§8](#8-making-sense-of-dts-files)).

---

## 10. Wrap Up

- There's more you can do with Vite: you can **configure** all kinds of things (in `vite.config.ts`).
- You could also configure everything **from scratch**, without Vite, by using build tools like **webpack** or **esbuild** directly.
- But most of the time, you'll work with projects that **have been set up for you**, for example by an extremely popular tool like Vite.
- That's why it's important to know **what such tools do** and **how to use them** to create TypeScript-ready projects.

---

## 11. Cheat Sheet

```bash
# create a project
npm create vite@latest                                    # asks: name, framework (Vanilla), variant (TypeScript)
npm create vite@latest my-app -- --template vanilla-ts    # same, no questions

cd my-app
npm install                    # dependencies → node_modules
npm run dev                    # dev server: http://localhost:5173, updates on save
npm run dev -- --host --port 3000   # all addresses (Docker, phone), another port
npm run build                  # tsc (check types) && vite build → dist/
npm run preview                # serve dist/: http://localhost:4173

# TypeScript per project
npm install --save-dev typescript          # the package is "typescript", not "tsc"
npx tsc -v                                 # the project's version
```

| | `tsc` | Vite |
|---|---|---|
| Compiles TypeScript | ✅ | ✅ (removes the types) |
| Checks types | ✅ | ❌ (that's why `build` runs `tsc` first) |
| Copies HTML, CSS, images | ❌ | ✅ |
| Bundles & minifies | ❌ | ✅ (one JS file, one CSS file) |
| Hashed file names (caching) | ❌ | ✅ |
| Dev server that updates on save | ❌ | ✅ |
| `import './style.css'`, `import logo from './logo.svg'` | ❌ | ✅ |

| File / folder | What it is |
|---|---|
| `index.html` (root) | the page; loads `/src/main.ts` with `<script type="module">` |
| `src/` | your code: `.ts`, `.css`, images you import |
| `public/` | files copied to `dist` as they are (no hash); used with `/name.ext` |
| `src/vite-env.d.ts` | `/// <reference types="vite/client" />`: types for CSS & image imports (current template: `"types": ["vite/client"]` in `tsconfig.json`) |
| `*.d.ts` | types only, compiles to nothing; without `import`/`export` its types are global. Mostly shipped with libraries (`"declaration": true`) |
| `tsconfig.json` | `noEmit` (only type checks), `moduleResolution: "bundler"`, `allowImportingTsExtensions`, `isolatedModules` |
| `vite.config.ts` | optional: `server` / `preview` (`host`, `port`, `strictPort`), and more |
| `dist/` | the deployable result: `index.html`, `assets/*-[hash].js`, `assets/*-[hash].css`, the `public/` files |

| Situation | Result |
|---|---|
| `tsc` on a browser project | `dist/` only has the `.js` files: no HTML, no CSS |
| A type error, `vite build` alone | builds anyway: Vite doesn't check types |
| A type error, `npm run build` | `tsc` stops it: `error TS2322: …` |
| No Vite types (`vite-env.d.ts` / `"types"`) | `error TS2307: Cannot find module './typescript.svg' or its corresponding type declarations.`; TypeScript 6+: also `error TS2882` for `import './style.css'` |
| A type from another `.ts` file without `export`/`import` (Vite's `moduleDetection: "force"`) | `error TS2304: Cannot find name 'LocalUser'.` (a `.d.ts` file without `import`/`export` is global: no error) |
| `types.d.ts` next to `types.ts` | the `.d.ts` file is ignored → `error TS2304: Cannot find name …` |
| `.ts` in an import without `allowImportingTsExtensions` | `error TS5097: An import path can only end with a '.ts' extension …` |
| `allowImportingTsExtensions` without `noEmit` | `error TS5096: Option 'allowImportingTsExtensions' can only be used when either 'noEmit' or 'emitDeclarationOnly' is set.` |
| `npm install tsc`, or `npx tsc` without `typescript` installed | *"This is not the tsc command you are looking for"* |
| Vite inside Docker, without `--host` | the page doesn't load from outside the container |
| An imported image under 4 KB | inlined into the JS as a `data:` URL, no file in `dist` |

**Summary:** `tsc` only **compiles TypeScript**, so for a browser project with HTML and CSS, `dist/` ends up with just the `.js` files; build tools like **webpack** and **esbuild** handle all file types, and **Vite** sets one up for you: **`npm create vite@latest`** (Vanilla + TypeScript), **`npm install`**, **`npm run dev`** (a dev server at `localhost:5173` that updates on save; `--host` / `--port` or `vite.config.ts` change the address), and **`npm run build`** (`tsc` checks the types, because of `noEmit` and because Vite doesn't, then `vite build` writes `dist/` with `index.html` and minified, **hashed** JS and CSS files for caching). Install **`typescript`** (not `tsc`) **per project** to build without a global install and to pin a version; **`.d.ts`** files hold only **types** (`vite-env.d.ts` loads `vite/client`, which declares what `.css` and `.svg` imports are); and importing **`.ts` paths, CSS and images** works because of **Vite**, not TypeScript.
