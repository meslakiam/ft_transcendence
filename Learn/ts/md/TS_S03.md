# TS Section 03 — The TypeScript Compiler & its Configuration (Quick Revision)


**The section:** compiling file by file with `tsc file.ts` gets annoying as a project grows, and you may also want to **change how TypeScript behaves**. You do both **per project** with a **`tsconfig.json`** file, which the **compiler** and your **IDE** (VS Code) both pick up. The section walks through the most important options: which JavaScript is produced (`target`, `lib`), how imports work and where files come from and go to (`module`, `rootDir`, `allowJs`, `outDir`, `sourceMap`, `noEmitOnError`), how strict type checking is (`strict`), and extra **code quality checks**. Then how to compile the **whole project** with `tsc`, recompile automatically with **watch mode**, and install **type packages** like `@types/node`.

---

## Table of Contents

1. [Why Configure TypeScript?](#1-why-configure-typescript)
2. [Creating a `tsconfig.json` File](#2-creating-a-tsconfigjson-file)
3. [Language & Environment: `target` & `lib`](#3-language--environment-target--lib)
4. [Modules & Input Files: `module`, `rootDir`, JavaScript Support](#4-modules--input-files-module-rootdir-javascript-support)
5. [Emit: The Output Files](#5-emit-the-output-files)
6. [Type Checking: `strict`](#6-type-checking-strict)
7. [Code Quality Checks](#7-code-quality-checks)
8. [An Example `tsconfig.json`](#8-an-example-tsconfigjson)
9. [Compiling the Project with `tsc`](#9-compiling-the-project-with-tsc)
10. [Watch Mode](#10-watch-mode)
11. [Installing Type Packages (`@types/...`)](#11-installing-type-packages-types)
12. [Cheat Sheet](#12-cheat-sheet)

---

## 1. Why Configure TypeScript?

Until now we worked with **a few single `.ts` files** and compiled each one with `tsc file.ts`. That's not much effort. But:

- the **bigger** a project gets and the **more files** it has, the more annoying it is to compile files one by one;
- you might want to configure **how** the files are compiled and **which rules** TypeScript follows.

You **can** configure how TypeScript and its compiler behave. Your IDE (most code editors) **picks up that configuration too** and shows errors according to it.

So this section is about:

- managing **projects** with TypeScript,
- configuring **how type checking works**,
- configuring **how the code gets compiled**.

---

## 2. Creating a `tsconfig.json` File

You configure TypeScript **per project**. It doesn't matter if the project has one file or hundreds.

Run this in the **project folder**:

```bash
tsc --init      # → creates tsconfig.json
```

- The `tsconfig.json` file configures TypeScript for **this folder and its sub-folders**.
- It's picked up by the **TypeScript compiler** and by your **IDE**.
- In the course video, the created file lists **all the options** you can set: most of them **commented out**, each with a short explanation on the right.

> **Note:** with tsc 7, `tsc --init` creates a **much shorter** file with a set of recommended settings (`strict`, `module: nodenext`, `target: esnext`, `sourceMap`, `skipLibCheck`, …). `rootDir`/`outDir` and the Node.js settings are there as commented-out hints. The full list of options is in the reference (below).

**You don't need to understand every option.**

- The **default settings are often fine**.
- Some options are for **specific use cases** (e.g. working with monorepos).
- Some are simply **niche** or exist for **historical reasons**.

Ignore most of them unless you must tweak TypeScript's behavior in a certain way. To dive deep into any option (what it does, why it exists, with examples): the official **TSConfig Reference** page, `https://www.typescriptlang.org/tsconfig`.

> **Note:** `tsconfig.json` is not strict JSON: `//` comments and trailing commas are allowed.

---

## 3. Language & Environment: `target` & `lib`

The options are walked through **from top to bottom** of the file (the one `tsc --init` created in the course), skipping the ones that don't matter.

### Projects (advanced, ignore)

The file starts with general **project setup** options. For most projects you can ignore them: they're for advanced project setups.

Example: **`disableReferencedProjectLoad`**. In a project that **consists of multiple projects** that all use TypeScript, TypeScript loads **all files from all the projects** into memory to understand your code and check the types. That can **slow down** type checking a lot. Set this to `true` and TypeScript won't load all sub-projects together, so it's faster again.

### `target`: which JavaScript version is produced

```jsonc
"target": "ES2022",
```

`target` controls **which version of JavaScript** your TypeScript code is compiled to, so **which language features the compiled code uses**.

- An **older** target → TypeScript rewrites newer features with older JavaScript code (in the course video: `var` instead of `let`).
- In the course, `tsc --init` set **`ES2016`** (a couple of years old).
- Which one to pick depends on the project:
  - a **frontend** web app that must support **very old browsers** → something like `ES2016`;
  - your users have **modern browsers** (or it runs on **Node.js**) → something modern like `ES2022`.

Same TypeScript code, two targets (`??` was added to JavaScript in ES2020):

```ts
const value = input ?? 'default';
```

```js
// "target": "ES2016" → rewritten with older syntax
const value = input !== null && input !== void 0 ? input : 'default';

// "target": "ES2022" → kept as it is
const value = input ?? 'default';
```

> **Note:** tsc 7 removed `"target": "ES5"` (`error TS5108: Option 'target=ES5' has been removed.`). The oldest target is ES2015, so the compiled code always keeps `let`/`const`. The `var` in the course videos comes from older compiler defaults.

> In the video, compiling the file **still** gives old JavaScript after changing `target`. That's **not** a problem with `target`: the setting is correct. It's because of **how** the file was compiled (explained in [§9](#9-compiling-the-project-with-tsc)).

### `lib`: which built-in type libraries TypeScript knows

Earlier we used types like `HTMLElement`. They are only **kind of** built in:

- they **ship together with TypeScript**,
- but they're a **separate type library** (the **DOM library** gives all the HTML types),
- which is **unlocked by default**.

With `lib` you control **in detail which libraries** are included. It's an **array**, so you can enable several (the IDE autocompletes a long list of prebuilt ones):

```jsonc
"lib": ["es2022", "dom", "dom.iterable"],
```

- **`lib` not set** → you get the **default set** of libraries, which includes all the DOM / HTML element types. The default JavaScript library follows your `target`.
- **`lib` set** → your list **replaces** the default, so include everything you need:

```jsonc
"lib": ["es2022"]   // no "dom"
```

```
error TS2584: Cannot find name 'document'. Do you need to change your target library?
Try changing the 'lib' compiler option to include 'dom'.
```

### Other options in this part

- **`jsx`**: for projects that use **JSX** (e.g. **React**): how JSX code is treated when TypeScript compiles it to JavaScript. More JSX settings follow further down.
- **`experimentalDecorators`**: **decorators** are explored later in the course.

In most JSX + TypeScript projects the setup is **already configured for you**, e.g. by a build tool like **Vite** (which uses TypeScript under the hood; a separate section later in the course). Many of the options here are set for you when you use an existing project setup or one created by tools like Vite.

---

## 4. Modules & Input Files: `module`, `rootDir`, JavaScript Support

### `module`: how imports & exports work

```jsonc
"module": "NodeNext",
```

| Value | Use it for |
|---|---|
| `NodeNext` | **Node.js** projects: supports modern Node.js `import` / `export` statements |
| `preserve` | projects where a **bundler** (webpack, Vite) bundles the code |

Again, this is typically **set for you**.

> **Note:** with `NodeNext`, the `"type"` field in `package.json` decides what the output looks like. `"type": "module"` → the compiled `.js` keeps `import`/`export` (ES modules). No `"type"` → it's converted to CommonJS (`require(...)`).

### `rootDir`: where your source files are

Useful if you're **not** in a project where everything is set up for you. Create a `src` folder, move `app.ts` into it, and point `rootDir` to it:

```jsonc
"rootDir": "./src",
```

```
project/
├── src/
│   └── app.ts
└── tsconfig.json
```

Together with `outDir` ([§5](#5-emit-the-output-files)), the folder structure **inside `rootDir`** is copied to the output folder: `src/app.ts` → `dist/app.js`.

> **Warning!** `rootDir` does **not** choose which files get compiled. `tsc` compiles **every `.ts` file in the project folder** and its sub-folders. A `.ts` file outside `rootDir` gives:
> ```
> error TS6059: File '.../outside.ts' is not under 'rootDir' '.../src'. 'rootDir' is expected to contain all source files.
> ```
> To compile **only** the `src` folder, add `"include": ["src"]` at the **top level** of `tsconfig.json` (next to `"compilerOptions"`, not inside it).

> **Note:** with tsc 7, setting `outDir` **without** `rootDir` is an error, and the output lands in `dist/src/app.js`:
> ```
> error TS5011: The common source directory of 'tsconfig.json' is './src'. The 'rootDir' setting must be explicitly set to this or another path to adjust your output's file layout.
> ```
> So when you use `outDir`, set `rootDir` too.

The next options (how files are **resolved and loaded**) can all keep their defaults.

### JavaScript support: `allowJs` & `checkJs`

You can **mix TypeScript and JavaScript** in the same project:

```jsonc
"allowJs": true,   // .js files can be part of the project
"checkJs": true,   // also report type errors in .js files
```

- **`allowJs`**: you can have `.ts` files and, next to them, `.js` files. The compiler **won't complain** if a TypeScript file uses a JavaScript file. The `.js` files are **not compiled** (they already are JavaScript); they're just copied to the output folder. Helpful when **migrating** a JavaScript project to TypeScript.

  Without it, importing a `.js` file from a `.ts` file (with `strict`) gives:
  ```
  error TS7016: Could not find a declaration file for module './helper.js'. '.../helper.js' implicitly has an 'any' type.
  ```

- **`checkJs`**: turns on **basic type checking in JavaScript files**. There are no type annotations there, but TypeScript **infers** types where it can. You get some TypeScript benefits even if you only write JavaScript:

  ```js
  // helper.js
  let count = 5;
  count = 'five';   // ❌ (checkJs) Type 'string' is not assignable to type 'number'.
  ```

---

## 5. Emit: The Output Files

"Emit" = the files the compiler **outputs**. Lots of settings here that you'll **rarely** need. The interesting ones:

| Option | What it does |
|---|---|
| `"sourceMap": true` | also generates **source map** files (`.js.map`). They help with **debugging** the running application: the browser's dev tools can show you the original `.ts` code |
| `"outDir": "./dist"` | the **folder** where the compiled files are stored (created if it doesn't exist) |
| `"outFile"` | **bundles** multiple input files into **one** output file: TypeScript as a basic bundler |
| `"removeComments": true` | no comments in the compiled code |
| `"noEmit": true` | **don't output any files**: TypeScript only **checks** the code |
| `"noEmitOnError": true` | output files are only created if compiling finished **without an error** |

**`sourceMap`:** with it, the compiled file ends with a comment that points to its map file:

```js
// dist/app.js
// ...
//# sourceMappingURL=app.js.map
```

**`outFile`:** in most projects you **won't** use it. You use a dedicated bundler like **webpack** or a build tool like **Vite** (which can also bundle), because they have more capabilities, may be faster and offer more features.

> **Note:** tsc 7 removed `outFile` (`error TS5102: Option 'outFile' has been removed. Please remove it from your configuration.`). Bundling is a bundler's job.

**`noEmitOnError`:** by default, `tsc` **still writes the `.js` file even if there is a type error** in your TypeScript code (Section 1). With `"noEmitOnError": true`:

```ts
add('1', 2);   // ❌ Argument of type 'string' is not assignable to parameter of type 'number'.
```

→ the error is reported **and no files are written**. The `.js` files only appear once the code has no errors. The instructor's final `tsconfig.json` for this section turns it on.

### Interop constraints (advanced)

Settings about the **differences in how the ES module system works** in JavaScript, and how imports/exports work under different rules. Very advanced, and typically controlled by the tool you use to create the project.

It's important to understand essentials like `target`, but the part that matters most to you as a developer is usually **type checking**.

---

## 6. Type Checking: `strict`

This part controls **how strict TypeScript is** and **which kinds of potential errors it complains about**.

```jsonc
"strict": true,
```

`strict: true` (**the default**) turns on **most of the type checking settings**, so you get a **pretty strict** type checker that doesn't allow a lot of things.

### Example: `noImplicitAny`

```ts
function add(a, b) {
  return a + b;
}
```

```
error TS7006: Parameter 'a' implicitly has an 'any' type.
error TS7006: Parameter 'b' implicitly has an 'any' type.
```

Earlier in the course this was only a **hint** (three dots: "implicitly has an `any` type"). Now it's an **error**, because the IDE picks up `tsconfig.json` with `strict: true`, and that also turns on **`noImplicitAny`**.

- `noImplicitAny` = if you **really** want a value to be of type `any` (usually not recommended), **set it explicitly**:

  ```ts
  function add(a: any, b: any) {   // ✅ explicit any (the instructor's code)
    return a + b;
  }
  ```

- It makes sure you **don't accidentally** work with `any` values in places where you just **forgot** to set a type.

### Example: `strictNullChecks`

Makes sure you can't accidentally work with a value that **might be `null`**. We saw it in Section 2:

```ts
const el = document.getElementById('user-name');
console.log(el.id);   // ❌ 'el' is possibly 'null'.
```

### The options `strict` turns on

| Option | Checks |
|---|---|
| `noImplicitAny` | errors for values with an **implied** `any` type |
| `strictNullChecks` | takes `null` and `undefined` into account |
| `strictFunctionTypes` | when assigning functions, parameters and return values must be compatible |
| `strictBindCallApply` | the arguments of `bind`, `call` and `apply` must match the original function |
| `strictPropertyInitialization` | class properties must be set in the constructor |
| `noImplicitThis` | errors when `this` has the type `any` |
| `useUnknownInCatchVariables` | `catch (err)` → `err` is `unknown` instead of `any` |
| `alwaysStrict` | `"use strict"` is always emitted |

- You **don't** need to set these one by one when `strict` is `true`.
- You **can** set one individually to **turn it off**: `"strict": true, "strictNullChecks": false` → everything strict except null checks.
- The descriptions next to each option in the file help you understand which scenarios they handle.

> **Good practice:** set **`strict: true`** in most TypeScript projects. A very strict type checker gives you the **most benefits** from TypeScript: it forces you to write good code without tiny potential errors. The many errors can be annoying sometimes, but ultimately they help you write better code.

> **Note:** with tsc 7, strict checking is on even with no `tsconfig.json` (`tsc file.ts` also reports `implicitly has an 'any' type`).

There are way too many options to cover them all, and most are niche and advanced. If they're needed, they're typically **set for you** by the project setup. There, you might just tweak **the strictness** and maybe **the target**.

---

## 7. Code Quality Checks

Besides compiling and type checking, `tsconfig.json` can turn on some **"quality of life" checks**: they're **not directly related to types**, but they help you improve your code quality.

```jsonc
{
  "compilerOptions": {
    "noUnusedLocals": true,             // detect unused variables
    "noUnusedParameters": true,         // detect unused function parameters
    "noFallthroughCasesInSwitch": true  // detect switch cases without break or return
  }
}
```

```ts
function greet(name: string, age: number) {   // ❌ 'age' is declared but its value is never read.
  const unused = 5;                            // ❌ 'unused' is declared but its value is never read.
  return 'Hi ' + name;
}

function describe(role: string) {
  switch (role) {
    case 'admin':                    // ❌ Fallthrough case in switch.
      console.log('Admin');          //    (no break → it runs into the next case)
    case 'guest':
      console.log('Guest');
      break;
  }
}
```

> **Note:** a parameter whose name starts with `_` (`_name`) doesn't trigger `noUnusedParameters`. Use it for parameters you must accept but don't use (e.g. in a callback).

---

## 8. An Example `tsconfig.json`

The `tsconfig.json` file can be **scary**: over the years, dozens of options have been added, and making sense of them all is almost impossible. You **don't need to understand them all**.

- Very often you'll work in a project created with **build tools like Vite**, which **create a fitting `tsconfig.json`** for you.
- To understand a setting you see in such a generated file → the **official reference** (§2).
- For a project that **doesn't come with one**, this basic config is a good start (from the course):

```jsonc
{
  "compilerOptions": {
    "esModuleInterop": true, // Ensures ESM and CJS imports work together well
    "skipLibCheck": true, // Ensures .d.ts files from 3rd libraries are not type-checked
    "target": "es2022", // Sets a relatively modern ECMAScript version as compilation target
    "allowJs": true, // Allows importing .js files into .ts (helpful when migrating projects)
    "strict": true, // Ensures strict type checking (i.e., noImplicitAny etc)
    "noUncheckedIndexedAccess": true, // Adds undefined as a value when accessing by index
    // "noImplicitOverride": true, // Enable this when working with classes & inheritance
    "noUnusedLocals": true, // to avoid unused variables
    "module": "NodeNext", // Supports both ESM & CJS modules / imports
    "outDir": "dist", // Store compiled files in "dist" folder
    "sourceMap": true, // Enables source maps for easier debugging
    "lib": ["es2022", "dom", "dom.iterable"] // Or without "dom" libs when building for Node
  }
}
```

> **Warning!** The course's version of this file **also** has `"target": "ES2022"` **above** `"compilerOptions"`. At the top level, `target` is **silently ignored** (no error, no effect). Compiler options only work **inside** `"compilerOptions"`.

| Option | Meaning |
|---|---|
| `esModuleInterop` | ES modules (`import`) and CommonJS modules (`require`) work together well, e.g. `import fs from 'node:fs'`. tsc 7 always has it on (`false` is removed) |
| `skipLibCheck` | `.d.ts` files (**type declaration** files, e.g. from `@types` packages, [§11](#11-installing-type-packages-types)) are **not** type-checked: faster, and no errors from library types you can't fix |
| `target` | a relatively modern JavaScript version ([§3](#3-language--environment-target--lib)) |
| `allowJs` | `.js` files can be imported into `.ts` files ([§4](#4-modules--input-files-module-rootdir-javascript-support)) |
| `strict` | strict type checking ([§6](#6-type-checking-strict)) |
| `noUncheckedIndexedAccess` | accessing by **index** adds `undefined` to the type (see below) |
| `noImplicitOverride` | commented out: turn it on when working with **classes & inheritance** (later in the course) |
| `noUnusedLocals` | errors for unused variables ([§7](#7-code-quality-checks)) |
| `module` | `NodeNext`: supports ES modules **and** CommonJS imports |
| `outDir` | compiled files go to `dist` |
| `sourceMap` | source maps for easier debugging |
| `lib` | ES2022 + DOM types. `dom.iterable` lets you loop over DOM lists (e.g. `for...of` on `querySelectorAll`); in tsc 7 `dom` already includes it. For **Node.js** only, leave out the `dom` libs |

**`noUncheckedIndexedAccess`:** an array might not have an element at that index, so TypeScript adds `undefined`:

```ts
const hobbies = ['Sports', 'Cooking'];
const first = hobbies[0];            // string | undefined
console.log(first.toUpperCase());    // ❌ 'first' is possibly 'undefined'.
console.log(first?.toUpperCase());   // ✅
```

**For a Node.js project with tsc 7**, add these two lines inside `"compilerOptions"` (why: [§4](#4-modules--input-files-module-rootdir-javascript-support) and [§11](#11-installing-type-packages-types)):

```jsonc
"rootDir": "src",     // required together with outDir
"types": ["node"],    // load the @types/node package
```

> **Warning!** This config will likely **not** work with **third-party build tools or bundlers**. But if you use such tools, you also use them (or helper tools) to **create** the project, with a fitting `tsconfig.json` already in it.

### The instructor's `tsconfig.json` for this section

In `code/03-tsconfig/` the instructor keeps the full `tsc --init` file. These options are turned on:

```jsonc
{
  "compilerOptions": {
    "target": "ES2022",
    "module": "NodeNext",
    "rootDir": "./src",
    "allowJs": true,
    "sourceMap": true,
    "outDir": "./dist",
    "noEmitOnError": true,
    "esModuleInterop": true,
    "forceConsistentCasingInFileNames": true, // the casing in imports must match the file names
    "strict": true,
    "skipLibCheck": true
  }
}
```

---

## 9. Compiling the Project with `tsc`

We have a config file with all these settings, but compiling like before **seems to ignore them**:

```bash
tsc src/app.ts
```

In the course video: `app.js` is created **in the `src` folder** (not in `dist`), and it still contains the **old JavaScript syntax**.

**Why:** if you give the compiler **one file**, that file is compiled **without** the `tsconfig.json` settings. The settings belong to the **overall project**, and you **ignore the project** when you target a single file.

**The fix:** run `tsc` **without a file name**, in the project folder (the folder where `tsconfig.json` is):

```bash
tsc
```

Now the `dist` folder gets a **`.js` file** and a **source map file**, and the JavaScript is **modern** (it follows `target`):

```
project/
├── dist/              ← created by tsc
│   ├── app.js
│   └── app.js.map
├── src/
│   └── app.ts
└── tsconfig.json
```

That's how you trigger the compiler in a project that uses `tsconfig.json`.

> **Note:** with tsc 7, `tsc src/app.ts` in a folder that has a `tsconfig.json` is an **error** instead of silently ignoring the config:
> ```
> error TS5112: tsconfig.json is present but will not be loaded if files are specified on commandline. Use '--ignoreConfig' to skip this error.
> ```
> `tsc --ignoreConfig src/app.ts` compiles the single file on purpose. `tsc -p path/to/project` compiles a project from another folder.

> **Note:** errors in the config itself (like TS5011 above) are reported **first**. Type errors in your code only show up once the config errors are fixed.

---

## 10. Watch Mode

While you're **actively working** on a project, you don't have to run the compiler manually after every change:

```bash
tsc --watch     # short: tsc -w
```

- **Watch mode** watches your project's **source files**.
- **Whenever you save a change**, it **re-runs the compilation**, and the updated output file lands in `dist`.
- It keeps running until you stop it (**Ctrl + C**).

```
Starting compilation in watch mode...
Found 0 errors. Watching for file changes.

File change detected. Starting incremental compilation...
Found 0 errors. Watching for file changes.
```

Pretty convenient when you don't want to re-trigger compilation manually every time just to preview a change.

---

## 11. Installing Type Packages (`@types/...`)

It's common to work with **libraries** or **Node.js APIs** whose types are **not built into TypeScript**.

Example: a Node.js app that uses the **file system module** to open, read and write files:

```ts
import fs from 'node:fs';   // ❌ error
```

TypeScript **can't find a module named `node:fs` or its type declarations**. It doesn't know what that is, what the module provides, or which types of values it provides. tsc 7's message even says what to do:

```
error TS2591: Cannot find name 'node:fs'. Do you need to install type definitions for node?
Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.
```

If Node.js is installed, you can import `node:fs` without installing anything. So why doesn't it work?

### Step 1: make it a Node.js project

One reason it wouldn't work even in vanilla JavaScript: there's **no `package.json`**, so it's not a Node.js project yet.

```bash
npm init -y        # -y = accept all the default choices → creates package.json
```

In `package.json`, set the project **type** to `module`, so you can use `import` statements instead of `require` (in TypeScript files this `import` syntax always works; building Node.js + TypeScript projects gets its own section later):

```json
{
  "type": "module"
}
```

### Step 2: install the type package

From a JavaScript point of view it works now, but the **type error is still there**. Unlike the core DOM / browser types (`HTMLElement`, …), the **Node.js types are not built into TypeScript**. The same goes for **third-party libraries** like lodash, Moment.js, React, …: TypeScript doesn't know their types.

That's why you often **install extra type packages**, so TypeScript (and therefore your IDE) knows the types of third-party packages or Node.js APIs:

```bash
npm install --save-dev @types/node
```

- **`@types/node`** = the **type declarations** for Node.js APIs. Similar packages exist for React, lodash and all the other libraries you could work with (`@types/<library>`).
- They are all managed in the huge GitHub repository **DefinitelyTyped** (`https://github.com/DefinitelyTyped/DefinitelyTyped`).
- **`--save-dev`** = a **development-only** dependency. It's not needed at runtime: TypeScript is a pure **development tool**, the code that runs is the **compiled JavaScript**, and type packages aren't needed there.

```json
{
  "type": "module",
  "devDependencies": {
    "@types/node": "^22.5.0"
  }
}
```

> **Note:** with tsc 7, installed `@types` packages are **not loaded automatically** (the `types` option defaults to `[]`), so the error stays after the install. List them in `tsconfig.json`:
> ```jsonc
> "types": ["node"],
> ```

With the package installed (and loaded), the error is gone and you get **proper TypeScript support** for all the methods of the `fs` module. Call `fs.readFileSync(` and the IDE shows what it wants:

- a `path` argument with a quite **complex custom type** from the type package, but in the end it's just a type,
- an `options` object where e.g. `flag` is a **union type** (`string | undefined`).

It's everything you've learned so far, just for this built-in API.

> **Good practice:** many types are **not built into TypeScript**. When TypeScript can't find a module or its types, install the matching **`@types/...`** package as a **dev dependency**.

---

## 12. Cheat Sheet

```bash
tsc --init                          # create tsconfig.json in the project folder
tsc                                 # compile the WHOLE project with tsconfig.json (no file name!)
tsc src/app.ts                      # one file → tsconfig ignored (tsc 7: error TS5112)
tsc --ignoreConfig src/app.ts       # tsc 7: compile one file without the config
tsc -p path/to/project              # compile a project from another folder
tsc --watch                         # (-w) recompile on every save, Ctrl + C to stop

npm init -y                         # create package.json → then set "type": "module"
npm install --save-dev @types/node  # types for Node.js APIs (dev only, DefinitelyTyped)
```

```jsonc
// tsconfig.json: // comments and trailing commas are allowed
{
  "compilerOptions": {              // ⚠️ options ONLY work in here (top-level "target" is ignored)
    // language & environment
    "target": "ES2022",             // JS version of the output (older → newer syntax rewritten)
    "lib": ["es2022", "dom"],       // built-in type libraries; setting it REPLACES the default
                                    //   (default includes DOM; leave "dom" out for Node.js)
    // modules & input files
    "module": "NodeNext",           // Node.js imports ("preserve" for bundlers like Vite)
    "rootDir": "./src",             // where the sources are (tsc 7: required with outDir)
    "types": ["node"],              // tsc 7: load these @types packages
    "allowJs": true,                // mix .js files into the project
    "checkJs": true,                // type-check .js files too
    // emit
    "outDir": "./dist",             // compiled files go here
    "sourceMap": true,              // .js.map files for debugging
    "noEmitOnError": true,          // no output files if there is an error
    // "noEmit": true,              // only check, never write files
    // "removeComments": true,      // strip comments from the output
    // type checking
    "strict": true,                 // default; turns on noImplicitAny, strictNullChecks, ...
    // "strictNullChecks": false,   // turn ONE strict option off again
    "noUncheckedIndexedAccess": true,   // arr[0] is T | undefined
    // code quality
    "noUnusedLocals": true,             // unused variables → error
    "noUnusedParameters": true,         // unused parameters → error (_name is allowed)
    "noFallthroughCasesInSwitch": true, // case without break/return → error
    "skipLibCheck": true            // don't type-check .d.ts files
  },
  "include": ["src"]                // which files are compiled (top level, NOT in compilerOptions)
}
```

```ts
function add(a, b) {}             // ❌ strict (noImplicitAny): Parameter 'a' implicitly has an 'any' type.
function add2(a: any, b: any) {}  // ✅ want any? say it explicitly
```

**Summary:** configure TypeScript per project with a `tsconfig.json` (`tsc --init`), which the compiler and the IDE both use. Most options can keep their defaults; the important ones are `target` and `lib` (which JavaScript and which built-in types), `module`, `rootDir` and `outDir` (imports, sources and output), `sourceMap` and `noEmitOnError`, and `strict` (keep it on) plus quality checks like `noUnusedLocals`. Compile the whole project with a plain `tsc` (a file name skips the config), use `tsc --watch` while working, and install `@types/...` packages (like `@types/node`) as dev dependencies for APIs and libraries whose types aren't built in.
