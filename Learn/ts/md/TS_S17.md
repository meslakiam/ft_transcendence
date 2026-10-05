# TS Section 17 — 3rd Party Libraries & TypeScript (Quick Revision)


**The section:** real projects rarely use only their own code: they also install **third-party libraries** from npm. A **JavaScript** library like **lodash** works in a TypeScript project, but TypeScript doesn't know what's inside it: `import _ from 'lodash'` gives **`error TS7016: Could not find a declaration file for module 'lodash'`**. The fix is an extra package with the library's **type definitions**: **`npm install --save-dev @types/lodash`**. The `@types/…` packages come from **DefinitelyTyped**, a huge repository of types for almost every library, and contain only **`.d.ts`** (declaration) files: **interfaces**, type aliases and **`declare`** statements that tell TypeScript what exists, without any code that runs. You'll rarely write such files yourself (mostly when you build a **library**), but you can **`declare`** a missing variable or namespace in your own code (`declare var MODE: string;`). Libraries **written in TypeScript**, like **Prisma**, ship their own types, so they need no `@types` package. **TypeScript-first** libraries go further: **Zod** lets you define a **schema** (`z.object({ title: z.string(), … })`) and **validate data at runtime** with `parse`, something TypeScript can't do, because its types are gone after compiling. If `parse` doesn't throw, its result is **typed automatically**, and **`z.infer<typeof schema>`** turns the schema into a normal TypeScript type: runtime validation and type safety from **one** definition.

---

## Table of Contents

1. [About This Section & the Starting Project](#1-about-this-section--the-starting-project)
2. [The Problem: a JavaScript Library in a TypeScript Project](#2-the-problem-a-javascript-library-in-a-typescript-project)
3. [The Solution: `@types` Packages](#3-the-solution-types-packages)
4. [Exploring the `.d.ts` Files](#4-exploring-the-dts-files)
5. [`.d.ts` Files & Libraries](#5-dts-files--libraries)
6. [Using `declare` Manually](#6-using-declare-manually)
7. [Libraries with Great TypeScript Support](#7-libraries-with-great-typescript-support)
8. [Exploring Zod: Validating Data at Runtime](#8-exploring-zod-validating-data-at-runtime)
9. [Diving Deeper into Zod: Object Schemas & Automatic Types](#9-diving-deeper-into-zod-object-schemas--automatic-types)
10. [Runtime vs Compile-time Types: `z.infer`](#10-runtime-vs-compile-time-types-zinfer)
11. [Cheat Sheet](#11-cheat-sheet)

---

## 1. About This Section & the Starting Project

When you use TypeScript in your projects, you'll very often use **more than your own TypeScript code**: it's quite common to also use **third-party libraries** (packages from npm). You can use them in TypeScript projects too, but there are a couple of **potential problems**, or things to be aware of. This section explores:

- how to use TypeScript with **JavaScript libraries**, libraries that are **not** written in TypeScript ([§2](#2-the-problem-a-javascript-library-in-a-typescript-project)–[§3](#3-the-solution-types-packages)), and what **`.d.ts` files** are all about ([§4](#4-exploring-the-dts-files)–[§6](#6-using-declare-manually));
- libraries written **with TypeScript in mind**, and **TypeScript-first** libraries that are really meant for TypeScript projects ([§7](#7-libraries-with-great-typescript-support)–[§10](#10-runtime-vs-compile-time-types-zinfer)).

### The starting project

A brand-new, basic project (course repo: `attachments/16-libs-and-ts/starting-project/`; the finished code is in `code/16-libs-and-ts/`):

> **Note:** from this section on, the course repo's folder numbers are **one lower** than the course's section numbers: Section 16 (*Using Webpack with TypeScript*) has no folder.

```
starting-project/
├── app.ts            ← empty
├── package.json      ← "type": "module", no dependencies yet
└── tsconfig.json
```

```json
// tsconfig.json
{
  "compilerOptions": {
    "skipLibCheck": true,
    "target": "es2022",
    "strict": true,
    "noUncheckedIndexedAccess": true,
    "noImplicitOverride": true,
    "module": "NodeNext",
    "outDir": "dist",
    "sourceMap": true,
    "lib": ["es2022", "dom", "dom.iterable"]
  }
}
```

- It's a **Node.js** project: `"type": "module"` in `package.json` and `"module": "NodeNext"` make the code **ES modules** (`import`/`export`, [Section 14](TS_S14.md#8-configuring-tsconfigjson-for-es-modules)).
- `skipLibCheck`: TypeScript doesn't type-check `.d.ts` files, like the ones the `@types` packages of this section install ([Section 3](TS_S03.md#8-an-example-tsconfigjson)).
- Compile with `tsc` in the project folder (the project has no `typescript` dependency, so that's the global `tsc`), and run the result with `node dist/app.js`.

> **Note:** with TypeScript 6 and later, [§8](#8-exploring-zod-validating-data-at-runtime) also needs `"types": ["node"]` in this `tsconfig.json`, for `node:fs`.

---

## 2. The Problem: a JavaScript Library in a TypeScript Project

The goal: use TypeScript, and also a third-party library: **lodash** ([npmjs.com/package/lodash](https://www.npmjs.com/package/lodash)).

- A very, very **popular JavaScript** library. It provides **tons of helper methods** that help you work with **objects and arrays**, change their structure, and much more: lots of useful **utility** functions.
- That's also its **problem**: it's a **JavaScript** library, not written with TypeScript in mind. Its GitHub repository has **no TypeScript code or configuration**: all the code is plain JavaScript.

The example: lodash's **`chunk`** method **splits an array** into multiple sub-arrays (chunks) of a given size. The last chunk holds whatever remains.

Install it (the command from lodash's npm page):

```bash
npm install --save lodash
```

This downloads and installs the lodash package and makes it available in the project. (`--save` adds it to `dependencies`; that's the default since npm 5, so `npm install lodash` does the same.)

Then **import** it, typically under the name **`_`** (underscore), and call `chunk` with the array and the **size** of the chunks (`2` creates chunks with two elements each, `3` with three each, …):

```ts
// app.ts
import _ from 'lodash';

const arr = [1, 2, 3, 4, 5, 6];

console.log(_.chunk(arr, 2));
```

You get an **error**, in VS Code and when you compile the project with `tsc` (the same in TypeScript 5, 6 and 7):

```
app.ts(1,15): error TS7016: Could not find a declaration file for module 'lodash'. '…/node_modules/lodash/lodash.js' implicitly has an 'any' type.
  Try `npm i --save-dev @types/lodash` if it exists or add a new declaration (.d.ts) file containing `declare module 'lodash';`
```

**Why?** lodash is a **JavaScript-only** library, so TypeScript doesn't really understand **what's inside** it. It doesn't know that there's a `chunk` method in there, and it's not happy with you using this JavaScript library in a TypeScript project.

> **Note:** the JavaScript code itself is fine: `tsc` still writes `dist/app.js` (`noEmitOnError` is off by default, [Section 3](TS_S03.md#5-emit-the-output-files)), and `node dist/app.js` prints `[ [ 1, 2 ], [ 3, 4 ], [ 5, 6 ] ]`. Only the **types** are missing.

> **Note:** TS7016 is a **`noImplicitAny`** error (part of `strict`). Without that check, the import compiles, but `_` is **`any`**: no error, but also no autocompletion, and a typo like `_.chunkk(arr, 2)` compiles and only crashes when the code runs.

---

## 3. The Solution: `@types` Packages

A suggestion for the fix is right inside the error message: install **another package**, under the **`@types`** alias, which adds a **declaration file** (a **`.d.ts`** file) to the project.

That's indeed what you'll typically do when you use a JavaScript library in a TypeScript project: install an **extra package** that contains the **type definitions** for that library, from the `@types` repository.

### DefinitelyTyped

`@types` refers to the **DefinitelyTyped** repository ([github.com/DefinitelyTyped/DefinitelyTyped](https://github.com/DefinitelyTyped/DefinitelyTyped)), which maintains type definitions for a **huge** number of libraries: for essentially all libraries you could ever use ([Section 3](TS_S03.md#11-installing-type-packages-types) installed `@types/node` from there).

- Its `types` folder has a sub-folder for **lodash** (so far down the list that GitHub doesn't even load it: use the search).
- That folder contains the code that gets installed when you run `npm install @types/lodash`: a bunch of **type definition files**, ending with **`.d.ts`** ([§4](#4-exploring-the-dts-files)).

### Installing the types

```bash
npm install --save-dev @types/lodash      # short: npm i -D @types/lodash
```

- **`--save-dev`**: a **development dependency**. The types are only needed while you write and compile the code, not when the compiled JavaScript runs.
- After a couple of seconds, the **error disappears**: the project has type definitions for this JavaScript-only library.

```json
// package.json (course versions)
"dependencies": {
  "lodash": "^4.17.21"
},
"devDependencies": {
  "@types/lodash": "^4.17.15"
}
```

TypeScript **does** allow you to use JavaScript libraries in TypeScript projects; it's totally fine with that. It just wants to know the **types** that the library uses, and the `@types` package provides them.

### What you get

- **Great autocompletion**: the editor shows that there's a `chunk` method, that its first argument is an **array**, and that the second one is the **`size`**, which must be of type **`number`**.
- The **result type**: hover over the result, and you see that it's an array of number arrays, which is what `chunk` produces:

  ```ts
  const chunkedArray = _.chunk(arr, 2);   // number[][]
  ```

- **Errors for mistakes**: `_.chunkk(arr, 2)` → `error TS2551: Property 'chunkk' does not exist on type 'LoDashStatic'. Did you mean 'chunk'?`

That's how you use JavaScript libraries in TypeScript projects in general: install the respective **`@types/<library>`** package.

| Library | Types package |
|---|---|
| jQuery | `@types/jquery` |
| lodash | `@types/lodash` |
| React | `@types/react` |
| Node.js APIs (`node:fs`, …) | `@types/node` ([§8](#8-exploring-zod-validating-data-at-runtime)) |

> **Note:** TypeScript 6 and later don't load every installed `@types` package automatically: only the ones listed in `"types"` in `tsconfig.json` (default: `[]`) and the ones your imports find. `import … from 'lodash'` finds `node_modules/@types/lodash` by itself, so `@types/lodash` works without being listed. `@types/node` must be listed ([§8](#8-exploring-zod-validating-data-at-runtime)).

---

## 4. Exploring the `.d.ts` Files

What exactly did you install? You can look at it on GitHub (DefinitelyTyped), or in the project's **`node_modules`** folder: that's where the libraries a project uses are downloaded to and stored.

```
node_modules/
├── lodash/                ← the library: JavaScript files only
└── @types/
    └── lodash/            ← its types: .d.ts files only
        ├── add.d.ts
        ├── after.d.ts
        ├── …
        ├── chunk.d.ts     ← one file per lodash method (about 300)
        ├── …
        ├── common/        ← the actual type definitions, grouped by topic
        │   ├── array.d.ts
        │   ├── collection.d.ts
        │   ├── common.d.ts
        │   └── …
        ├── fp/            ← types for lodash/fp (lodash's functional-programming variant)
        ├── index.d.ts     ← the entry point ("types": "index.d.ts" in its package.json)
        └── package.json
```

These are simply files with **type definitions** for the different utility methods lodash offers.

### `chunk.d.ts`

```ts
import { chunk } from "./index";
export = chunk;
```

A very simple file: it imports `chunk` from `./index` and **exports it again**. It's used when you import only this one method from its own file (`import chunk from 'lodash/chunk.js'`). `export =` is how TypeScript describes a CommonJS module that exports one single thing (`module.exports = chunk`).

### `index.d.ts`

```ts
/// <reference path="./common/common.d.ts" />
/// <reference path="./common/array.d.ts" />
/// <reference path="./common/collection.d.ts" />
/// <reference path="./common/date.d.ts" />
/// <reference path="./common/function.d.ts" />
/// <reference path="./common/lang.d.ts" />
/// <reference path="./common/math.d.ts" />
/// <reference path="./common/number.d.ts" />
/// <reference path="./common/object.d.ts" />
/// <reference path="./common/seq.d.ts" />
/// <reference path="./common/string.d.ts" />
/// <reference path="./common/util.d.ts" />

export = _;
export as namespace _;

declare const _: _.LoDashStatic;
declare namespace _ {
    // eslint-disable-next-line @typescript-eslint/no-empty-interface -- (This will be augmented)
    interface LoDashStatic {}
}
```

Some weird code:

- The **`///`** lines look like a bunch of comments, but they're the TypeScript **reference** feature from [Section 14](TS_S14.md#3-working-with-namespaces): they reference, kind of **import** and **merge together** other TypeScript files (here: type definition files), so they're all in the scope of this one file, without putting all the code into the same file. That keeps it more manageable.
- **`declare`**: a TypeScript keyword that **declares** that something exists, like a constant or a namespace. It lets TypeScript know about the existence of a certain **name** on a global level, or how certain types are **grouped** together ([§6](#6-using-declare-manually)). (The lecture says the namespaces section covers `declare`; the lecture *Using "declare" Manually* explains it: [§6](#6-using-declare-manually).)

| Line | Meaning |
|---|---|
| `declare const _: _.LoDashStatic;` | a **constant** `_` exists (the lodash object), of type `LoDashStatic` |
| `declare namespace _ { interface LoDashStatic {} }` | a **namespace** with the same name holds lodash's **types**. `LoDashStatic` starts **empty**: the files in `common/` add all the methods to it |
| `export = _;` | the module exports `_` as a whole (`module.exports = _`): that's what `import _ from 'lodash'` gets |
| `export as namespace _;` | lodash loaded with a `<script>` tag creates a **global** `_`; this line describes that global, for files that aren't modules |

### `common/array.d.ts`

The referenced files are in the `common` sub-folder. `array.d.ts`, yet another `.d.ts` file, finally contains a bit more code (course version, excerpt):

```ts
import _ = require("../index");   // TypeScript's import for a module that uses `export =`

declare module "../index" {
    interface LoDashStatic {
        /**
         * Creates an array of elements split into groups the length of size. If collection can’t be split evenly, the
         * final chunk will be the remaining elements.
         *
         * @param array The array to process.
         * @param size The length of each chunk.
         * @return Returns the new array containing chunks.
         */
        chunk<T>(array: List<T> | null | undefined, size?: number): T[][];
    }
    interface Collection<T> {
        /**
         * @see _.chunk
         */
        chunk(size?: number): Collection<T[]>;
    }
    interface CollectionChain<T> {
        /**
         * @see _.chunk
         */
        chunk(size?: number): CollectionChain<T[]>;
    }
    // … compact, concat, difference, … (all the array methods)
}
```

- **`declare module "../index"`** uses `declare` again: it groups all the types defined here into one common module, `../index` (`index.d.ts`), the **same module name** used in all the other files in `common/`. So even though the types are stored in **different files**, TypeScript treats them as all **belonging together**, as if they were defined in one and the same file. (The technical name is **module augmentation**: each file adds its methods to the `LoDashStatic` interface of `index.d.ts`. That works because interfaces with the same name **merge**: [declaration merging](TS_S06.md#12-interfaces-vs-type-aliases--declaration-merging).)
- Inside, there are things you already know: **interfaces** and **type aliases**.
- The `/** … */` comment is a **JSDoc** comment: it's the description the editor shows when you hover over `_.chunk`.
- `chunk` is defined **multiple times**, on different interfaces, because lodash's `chunk` can be used in **different ways**:

| Interface | How you call `chunk` | Result |
|---|---|---|
| `LoDashStatic` | `_.chunk(arr, 2)`: an array, then a size (the lecture's way) | `number[][]` |
| `Collection<T>` | `_(arr).chunk(2).value()`: the array wrapped first | `number[][]` |
| `CollectionChain<T>` | `_.chain(arr).chunk(2).value()`: a chain of several methods | `number[][]` |

- `chunk<T>` is a **generic method** ([Section 8](TS_S08.md#5-generic-functions--inference)), because you can use it on an array with **any kind of data** in it. `T` is inferred from the array you pass (`number`), so the result `T[][]` is `number[][]`.

| Part of the signature | Meaning |
|---|---|
| `array: List<T> \| null \| undefined` | `List<T>` is `ArrayLike<T>` (defined in `common.d.ts`): an array or an array-like value; `null` and `undefined` give `[]` |
| `size?: number` | optional: the default size is `1` |
| `: T[][]` | an array of arrays of `T` |

> **Note:** newer versions of `@types/lodash` start `array.d.ts` with a few helper types (`_Eq`, `_IsWritable`, `RejectReadonly`), built with the mapped and conditional types of [Section 10](TS_S10.md): methods that change the array they get (`fill`, `pull`, …) use them to reject readonly arrays. The course's version (4.17.15) starts directly with `declare module`.

### What this means for you

- You will very likely **never write code like this**. It's only needed if you write your **own type definition files**, which you really only do if you **maintain a library** that others use, and you also want to provide type definitions ([§5](#5-dts-files--libraries)).
- If you build a TypeScript **application**, as throughout this course, you don't need to `declare` things: you just write your TypeScript code.
- What happens behind the scenes: you installed a bunch of **type definitions** that TypeScript uses to understand the types of this **JavaScript** library.
- As an application developer, you just need to know: when you use a JavaScript library in a TypeScript project and you have **problems with missing types**, install the respective **`@types`** package. It gives you `.d.ts` files with the type definitions TypeScript needs.

---

## 5. `.d.ts` Files & Libraries

This course focuses on using TypeScript in your own **applications**. Another area where you can use TypeScript is building **libraries** (packages used by other projects and developers). That's where `.d.ts` files become more relevant.

**`.d.ts`** stands for **declaration file** (or **type declaration file**). These files contain the type declarations needed to **bridge the gap** between the **JavaScript** code your library may be shipped in, and the **TypeScript** code of a project that wants to use your library.

When you create and share a library, you have **three main options** to help TypeScript users:

| # | You ship | The types come from |
|---|---|---|
| 1 | your library code in **`.ts`** files (not compiled to JavaScript) | the TypeScript code itself |
| 2 | **`.js`** files (compiled, or written in JavaScript) **and** **`.d.ts`** files | your package: the `.d.ts` files are the bridge from JS to TS |
| 3 | **`.js`** files only | other people create `.d.ts` files, installable via **`@types/<your-library>`** (or you share them in that repository yourself) |

- Typically, **2)** or **3)** is chosen, and in both cases, `.d.ts` files must be created.
- This section has examples of both: **lodash** uses option 3 (`@types/lodash`). **Zod** ([§7](#7-libraries-with-great-typescript-support)) uses option 2: it's written in TypeScript, and its package has the compiled JavaScript **plus** `.d.ts` files (`"types": "./index.d.cts"` in its `package.json`).
- If the library is written in TypeScript, `tsc` creates the `.d.ts` files for you: **`"declaration": true`** in `tsconfig.json` ([Section 4](TS_S04.md#2-project-setup) shows what such a file looks like).
- More about writing `.d.ts` files: the **Declaration Files** chapter of the TypeScript handbook ([typescriptlang.org/docs/handbook/declaration-files/introduction.html](https://www.typescriptlang.org/docs/handbook/declaration-files/introduction.html)).

---

## 6. Using `declare` Manually

`.d.ts` files add **missing type declarations**: indirectly, by installing `@types` packages, or by creating them manually. If you just need **one or two** missing type declarations, you can also **declare** them yourself, in your own **`.ts`** files (not `.d.ts`).

### A global variable from an HTML file

For example, an HTML file (`index.html`) may define a **global variable**:

```html
<body>
  <script>
    var MODE = 'DEFAULT';
  </script>
</body>
```

What if your other code is written in TypeScript, stored in other files, but **relies** on that variable?

```ts
const selectedMode = MODE;   // ❌ error TS2304: Cannot find name 'MODE'.
```

TypeScript complains: `MODE` isn't defined in the TypeScript file itself, so TypeScript doesn't know it. And even if it knew that `MODE` exists, it wouldn't know which **type** of value `MODE` stores.

That's where a custom type declaration with the **`declare`** keyword comes in handy. "Convince" TypeScript that `MODE` exists and stores a `string`:

```ts
declare var MODE: string;
const selectedMode = MODE;   // ✅ selectedMode: string
```

- `declare` "tells" TypeScript that a certain thing (here a **variable**) **exists**, and is of a certain **type**.
- It **creates** nothing: the `declare` line is removed when compiling. The compiled JavaScript is just `const selectedMode = MODE;`, which reads the global variable created by the `<script>`.

> **Warning!** TypeScript **trusts** your `declare`. If nothing defines `MODE` when the code runs, it crashes: `ReferenceError: MODE is not defined`.

### Declaring a namespace

You can also declare other things, for example the existence and **structure** of a **namespace** that may contain various types:

```ts
declare namespace D3 {
  export interface Selectors {
    select: {
      (selector: string): Selection;
      (element: EventTarget): Selection;
    };
  }
  export interface Event {
    x: number;
    y: number;
  }
  export interface Base extends Selectors {
    event: Event;
  }
}
```

- `select` has **two call signatures** (like the function type in an interface, [Section 6](TS_S06.md#13-interfaces-for-function-types)): it's a function you can call with a selector string **or** with an element.
- The example comes from the TypeScript handbook (*Namespaces* → *Ambient Namespaces*), where it ends with one more line: the namespace only holds **types**, and this line declares the global **`d3`** variable that has them:

  ```ts
  declare var d3: D3.Base;

  d3.select('body');   // ✅
  d3.event.x;          // ✅ number
  ```

- `Selection` and `EventTarget` aren't declared in the snippet: they're the browser's **DOM** types (`"dom"` in `lib`). Without the `dom` lib → `error TS2304: Cannot find name 'Selection'.`

If you explore the `.d.ts` files of popular packages like lodash ([§4](#4-exploring-the-dts-files)), you find **many** such `declare` statements.

### Where the declaration is known

| Where you write `declare var MODE: string;` | Where `MODE` is known |
|---|---|
| a **script**: a `.ts` file that isn't a module | in every file: it's global |
| a **module**: a file with `import`/`export`, and **every** `.ts` file with `"module": "NodeNext"` (like this section's project) | only in **that file**. Another file → `error TS2304: Cannot find name 'MODE'.` |
| a **`.d.ts`** file without `import`/`export` (e.g. `globals.d.ts`) | in every file ([Section 15](TS_S15.md#8-making-sense-of-dts-files)) |
| `declare global { var MODE: string; }` inside a module | in every file |

### Other things you can declare

| Declaration | Tells TypeScript that … exists |
|---|---|
| `declare var MODE: string;` (or `let` / `const`) | a variable |
| `declare function greet(name: string): void;` | a function (no body) |
| `declare class Point { x: number; y: number; }` | a class |
| `declare namespace D3 { … }` | a namespace with these types |
| `declare module 'node:fs' { … }` | a module and its exports: that's how `@types/node` describes `node:fs` |
| `declare module 'lodash';` (in a `.d.ts` file) | a module whose exports are all **`any`**: the quick fix the TS7016 message suggests when no `@types` package exists (no type safety at all) |

---

## 7. Libraries with Great TypeScript Support

You can use a JavaScript library like lodash in a TypeScript project, maybe after installing those extra type definitions that help TypeScript understand the types of its functions, variables and so on. But since TypeScript is **extremely popular**, there are also libraries **written with TypeScript in mind**: written **in TypeScript**, not in plain JavaScript. There are even **TypeScript-first** libraries: meant to be used **with** TypeScript.

| | Prisma | Zod |
|---|---|---|
| What it is | a database toolkit (ORM) for Node.js | a data validation library ([§8](#8-exploring-zod-validating-data-at-runtime)) |
| Written in | TypeScript | TypeScript |
| Kind | written in TypeScript: great TypeScript support built in, but **not** TypeScript-first | **TypeScript-first**: really meant to be used in TypeScript projects |
| In vanilla JavaScript projects | ✅ works too | meant for TypeScript (in JavaScript, you lose its automatic types, [§9](#9-diving-deeper-into-zod-object-schemas--automatic-types)) |
| Extra `@types` package | ❌ not needed: `npm install prisma` already brings TypeScript code and type definitions | ❌ not needed |

### Another TypeScript library: class-validator

Zod is just **one** example of a library written for TypeScript. Another one is **class-validator** ([Section 12](TS_S12.md#class-validator)). It lets you use **decorators** inside a class to add **validation logic** to the class properties:

```ts
import { Length } from 'class-validator';

class Post {
  @Length(10, 20)
  title = '';
}
```

`title` must be set to a string that is **at least 10** characters long, but **no longer than 20**. A useful library if you work with **classes** and want to add TypeScript-powered validation logic to your properties. (It uses the **experimental** decorators: `"experimentalDecorators": true`, [Section 11](TS_S11.md#2-what-are-decorators-ecmascript-vs-experimental-decorators).)

### Does a library ship its own types?

- On **npmjs.com**, a **TS** icon next to the package name means that the package includes its types (like `zod`). A **DT** icon means that types are available on DefinitelyTyped (like `lodash`: the icon links to `@types/lodash`).
- In the library's own `package.json`, a **`"types"`** field (or `"types"` inside `"exports"`) points at its declaration file.
- Or simply install and import it: if TypeScript reports TS7016 ([§2](#2-the-problem-a-javascript-library-in-a-typescript-project)), look for `@types/<library>`.

---

## 8. Exploring Zod: Validating Data at Runtime

**Zod** ([zod.dev](https://zod.dev)) is all about **validating data**. Ensuring that things have the **right type** is one of the strong advantages of TypeScript in general (TypeScript's overall thing), and Zod takes that to the **next level**, just like class-validator does for classes: you define the **structure** (shape) and the **types** of values, and Zod ensures that the **actual values** you work with have that shape, structure and type.

That might not be immediately obvious, since TypeScript in general is about ensuring that the correct types are used in the right places. So: step by step.

### Installing Zod

Zod's installation instructions list two requirements: **TypeScript** must be installed, and **`"strict": true`** must be set in `tsconfig.json`. Then:

```bash
npm install zod
```

Zod is built for TypeScript, so there's **no extra types package**: just import it and start using it:

```ts
import { z } from 'zod';
```

That something is the **`z` constant**, which holds an object that exposes a broad variety of **methods** you can call on it.

> **Note:** the current Zod docs write `import * as z from 'zod';`. Both forms work.

> **Note:** why `strict`? With the course's Zod 3 and `"strict": false`, the automatic types ([§9](#9-diving-deeper-into-zod-object-schemas--automatic-types)) are wrong: every object property becomes **optional** (`title?: string`), although the schema requires it.

### The idea: a schema for data you're not sure about

Zod lets you define a **schema** for **any** kind of data you might receive: for example, the data of an **incoming request** if you're building a web server, or data read from a **JSON file**, as here:

```json
// data.json
{
  "title": "Test",
  "id": 5,
  "values": ["5.13", "9.19", "-5.12"]
}
```

`values` is an array of strings: strings that contain numbers, but still strings. Just some **dummy data**.

- In your code, you might be well aware of the **shape** of data you expect to get, but you might not be so sure if the **actual data** matches that shape: because it's **user-generated**, or because the shape **changes** from time to time.
- That's where Zod comes in: you define the shape of your data, then perform **runtime validation** for that data, against that defined shape.

**The difference to TypeScript:** TypeScript is compiled to JavaScript, so at **runtime** it's JavaScript. TypeScript **can't validate** any value at runtime: it's a **compilation** thing. Zod transfers the advantages TypeScript gives you during **compilation** to the **runtime**.

| | TypeScript types | Zod schemas |
|---|---|---|
| Checked | at compile time | at runtime |
| In the compiled JavaScript | gone (`: string` is compiled away) | still there: they're **method calls** on a library object |
| Can check data from a file, a request, a user | ❌ | ✅ |

### A first schema

```ts
import fs from 'node:fs';

import { z } from 'zod';

const dataSchema = z.string();    // "I expect the data to be a string"

const content = fs.readFileSync('data.json');

const parsedData = dataSchema.parse(content);   // parsedData: string
```

- **`z.string()`**: tells Zod that you expect the data to be a **string**.
- **`node:fs`**: Node.js's built-in **file system** module. Importing it gives an error at first: install **`@types/node`** as a development dependency, so you can use the built-in Node modules without problems in TypeScript ([Section 3](TS_S03.md#11-installing-type-packages-types)):

  ```bash
  npm install --save-dev @types/node
  ```

- **`fs.readFileSync('data.json')`**: reads the file **synchronously** and gives you its content.
- **`dataSchema.parse(content)`**: Zod parses the value you pass to `parse` (here, the content of the file) and checks **at runtime** whether it's in line with the schema. If it is, `parse` returns the data (`parsedData`); if not, it **throws an error**.
- Zod uses **names** similar to what you know from TypeScript (`string`, `number`, …), but they **run at runtime**: you're not using TypeScript features here, you're calling **methods** from the library.

The `node:fs` error, by TypeScript version:

| | Error |
|---|---|
| TypeScript 5, without `@types/node` | `error TS2307: Cannot find module 'node:fs' or its corresponding type declarations.` |
| TypeScript 6+, without `@types/node`, **or** with it but without `"types": ["node"]` | ``error TS2591: Cannot find name 'node:fs'. Do you need to install type definitions for node? Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.`` |

So with TypeScript 6 and later, add this to `tsconfig.json` too:

```jsonc
"types": ["node"],
```

`node:fs` isn't a package in `node_modules`: `@types/node` declares it **globally** (`declare module 'node:fs' { … }`, [§6](#other-things-you-can-declare)), and TypeScript 6+ only loads global types from the packages listed in `"types"`.

> **Warning!** Don't `npm install fs`: `fs` is **built into Node.js**, only its **types** are missing. The npm package called `fs` is an empty **security placeholder** (version `0.0.1-security`): npm holds the name so that nobody can publish malicious code under it.

### When the data doesn't match

With **`z.number()`** instead of `z.string()`, `parsedData` is a **`number`**. But if the content turns out to be something that's not a number, you get an **error** when the code runs. Compile the project (`tsc` → `dist/app.js`) and run it:

```bash
node dist/app.js
```

```
ZodError: [
  {
    "expected": "number",
    "code": "invalid_type",
    "path": [],
    "message": "Invalid input: expected number, received Buffer"
  }
]
```

`content` is a **Buffer** here: the raw data of the file. It can be converted to a string, but in its raw form it's an **object**, and definitely **not a number**. (With `z.string()` it fails too: `expected string, received Buffer`.)

> **Note:** the course's Zod 3 prints the same error in another format: `"received": "object"` and `"message": "Expected number, received object"`.

| Code | Type |
|---|---|
| `fs.readFileSync('data.json')` | a `Buffer` (raw bytes; current `@types/node` calls the type `NonSharedBuffer`) |
| `fs.readFileSync('data.json').toString()` | `string` |
| `fs.readFileSync('data.json', 'utf-8')` | `string` (the same, shorter) |

> **Note:** a relative path like `'data.json'` is relative to the folder you **run** `node` in, not to the `.js` file. Run `node dist/app.js` from the project folder; from inside `dist/` → `Error: ENOENT: no such file or directory, open 'data.json'`.

**That's the idea behind Zod:** define **expected schemas**, and use them to **parse** data wherever you want a certain shape, where you need certain types, but where you're not sure that the data really has them: because it's user-generated, because it changes from time to time, or for any other reason.

---

## 9. Diving Deeper into Zod: Object Schemas & Automatic Types

So far: **runtime validation** in a TypeScript-like way, **without** actually using TypeScript. It's all JavaScript code, no TypeScript features, just **names** that are familiar from TypeScript.

### Types for free

There's one more thing you get: if `parse` **doesn't throw** an error, `parsedData` is of **whichever type the schema defines**. Without defining any type, without passing any type to any generic method, you get **type safety**: with `z.number()`, if `parse` doesn't throw, `parsedData` is of type `number`. That's a **huge** thing: you leverage TypeScript without defining a type explicitly, through Zod, a TypeScript-first library.

### An object schema

`data.json` holds an **object** with three properties, so the schema should be an object too:

```ts
const dataSchema = z.object({
  title: z.string(),
  id: z.number(),
  values: z.array(z.string()),
});
```

- **`z.object({ … })`**: you pass an object to the `object` method, where you further describe the **shape** of the object: each key gets its own schema.
- `title` should be a string (`z.string()`), `id` a number (`z.number()`), and `values` an **array** of strings: **`z.array(z.string())`**. Again: not TypeScript, but Zod, so the code works at **runtime**.
- Zod offers all the **building blocks** you need: object shapes, array shapes, numbers, strings, booleans, whatever you need.

If the array may also contain some **raw numbers**, and you want to support **both** strings and numbers, the array should contain a **union type**: **`z.union`**, with the schemas wrapped in **square brackets** (an array):

```ts
values: z.array(z.union([z.string(), z.number()])),
```

| Zod schema (runs at runtime) | TypeScript type (compile time) |
|---|---|
| `z.string()` | `string` |
| `z.number()` | `number` |
| `z.boolean()` | `boolean` |
| `z.array(z.string())` | `string[]` |
| `z.union([z.string(), z.number()])` | `string \| number` |
| `z.object({ title: z.string(), id: z.number() })` | `{ title: string; id: number }` |

It takes some time to get used to this Zod syntax, and you need to know which methods Zod offers: the **official documentation** ([zod.dev](https://zod.dev)) lists all the methods, how to use them to define types, how to configure the error messages that might be thrown, and so on. It's a really powerful library.

### Reading the file properly

```ts
const content = JSON.parse(fs.readFileSync('data.json').toString());   // any

const parsedData = dataSchema.parse(content);
// parsedData: { title: string; id: number; values: (string | number)[] }
```

- **`.toString()`** converts the Buffer to a **string**, and **`JSON.parse`** converts that string in JSON format to a JavaScript **object**.
- `content` is of type **`any`**: TypeScript has **no chance** of knowing what's inside that file, what's inside that parsed string.
- `parsedData` has proper TypeScript support because of **Zod**. If `parse` doesn't throw, it's an object with a `title` that's a string, an `id` that's a number, and `values`, an array of strings **or** numbers (the union type), simply because of how the schema is defined. That's why Zod can be so amazing.

Compile and run it again: this time it runs **without issues** (and prints nothing yet), because the schema fits the data. The finished project's `data.json` also has a raw number in the array, which the union allows:

```json
{
  "title": "Test",
  "id": 5,
  "values": ["5.13", "9.19", "-5.12", 3.11]
}
```

With data that **doesn't** fit, for example `"id": "5"` (a string), `path` tells you **which property** is wrong:

```
ZodError: [
  {
    "expected": "number",
    "code": "invalid_type",
    "path": [
      "id"
    ],
    "message": "Invalid input: expected number, received string"
  }
]
```

### `safeParse`: no exception

`parse` **throws** a `ZodError`, which stops the program unless you catch it. **`safeParse`** never throws: it returns an object that says whether the data fits.

```ts
const result = dataSchema.safeParse(content);

if (result.success) {
  console.log(result.data.title);       // the typed data
} else {
  console.log(result.error.issues);     // what's wrong
}
```

`result` is a **discriminated union** ([Section 7](TS_S07.md#4-discriminated-unions)): checking `result.success` narrows it to `{ success: true, data }` or `{ success: false, error }`.

---

## 10. Runtime vs Compile-time Types: `z.infer`

So far, `app.ts` has **only JavaScript** code, yet you get all the advantages of TypeScript, because Zod sets the proper type for `parsedData` behind the scenes.

### The problem: a function that gets the data

A function **`output`** should receive the parsed data and log it (in reality, it might do something more useful with it). In a TypeScript file, you need to define the **type** of its parameter:

- **`any`**? Not that great, if you want to do more with the data than just log it.
- The type you actually want is the one Zod sets behind the scenes for `parsedData`.

You could define a **type alias** (switching to the TypeScript world) and **copy** the type that Zod produces:

```ts
type Data = {
  title: string;
  id: number;
  values: (string | number)[];
};

function output(data: Data) {
  console.log(data);
}

output(parsedData);
```

That works, but it's **annoying** and really **error-prone**: whenever you change the shape in the schema (add a new key, say a string), you must also change the type, by hand.

### The fix: `z.infer`

Zod gives you an easier way of constructing such type aliases:

```ts
type Data = z.infer<typeof dataSchema>;
```

- **`z.infer`** is a **type alias** that you access on the `z` namespace. It's a **generic** type alias, so you use **angle brackets**, and pass the type of `dataSchema` as the value for its type parameter.
- You're **not calling** `infer` as a method: there are **no parentheses**.
- **`typeof dataSchema`** is the type of the **value** `dataSchema` ([Section 10](TS_S10.md#2-using-typeof)). That's a very complex thing, a Zod object, because it's the result of calling `z.object`:

  ```ts
  z.ZodObject<{
      title: z.ZodString;
      id: z.ZodNumber;
      values: z.ZodArray<z.ZodUnion<readonly [z.ZodString, z.ZodNumber]>>;
  }, z.core.$strip>
  ```

- `z.infer` **simplifies** that type to a plain type: exactly the type `parsedData` has.

  ```ts
  { title: string; id: number; values: (string | number)[] }
  ```

So `z.infer` is a very useful **utility** feature offered by Zod: it gives you access to the type definition that Zod generates under the hood for your schema, so you can use it under your **own** type alias **anywhere** in your code. Change the schema, and `Data` follows **automatically**.

**The best of both worlds:** **runtime validation**, a feature you might need in many apps, **and** **type safety**, all from one schema.

> **Note:** `z.infer` isn't the `infer` keyword of [Section 10](TS_S10.md#14-making-sense-of-the-infer-keyword): it's a generic type alias that Zod **named** `infer`. It's built with Section 10's features, though: in Zod 4 it's a **conditional type** that reads the schema's output type (`T["_zod"]["output"]`, an **indexed access type**); in Zod 3 it's simply `T["_output"]`.

### The finished code

```ts
// app.ts (course repo: code/16-libs-and-ts/app.ts)
import fs from 'node:fs';

import { z } from 'zod';

const dataSchema = z.object({
  title: z.string(),
  id: z.number(),
  values: z.array(z.union([z.string(), z.number()])),
});

type Data = z.infer<typeof dataSchema>;

function output(data: Data) {
  console.log(data);
}

const content = JSON.parse(fs.readFileSync('data.json').toString());

const parsedData = dataSchema.parse(content);
output(parsedData);
```

Compile and run: it executes **without any error** and prints the object, with the data read from the dummy `data.json` file:

```
{ title: 'Test', id: 5, values: [ '5.13', '9.19', '-5.12', 3.11 ] }
```

In the compiled `dist/app.js`, the type alias and the `: Data` annotation are **gone**, but the **Zod calls stay**: they're the runtime validation.

```js
import fs from 'node:fs';
import { z } from 'zod';
const dataSchema = z.object({
    title: z.string(),
    id: z.number(),
    values: z.array(z.union([z.string(), z.number()])),
});
function output(data) {
    console.log(data);
}
const content = JSON.parse(fs.readFileSync('data.json').toString());
const parsedData = dataSchema.parse(content);
output(parsedData);
```

That's a simple example of using a **TypeScript-first** library. Zod can be very useful in **many** projects, because many projects **need to validate data**.

### Course (Zod 3) vs current (Zod 4)

| | Course (Zod 3.24) | Current (Zod 4) |
|---|---|---|
| Import | `import { z } from 'zod'` | the same works; the docs use `import * as z from 'zod'` |
| `parse` error message | `Expected number, received object` | `Invalid input: expected number, received Buffer` |
| `typeof dataSchema` | `ZodObject<{ … }, "strip", ZodTypeAny, { … }, { … }>` | `ZodObject<{ … }, z.core.$strip>` |
| `z.infer<typeof dataSchema>` | `{ title: string; id: number; values: (string \| number)[] }` | the same |
| With `"strict": false` | every property optional (`title?: string`) | properties stay required (Zod still asks for `strict`) |

Everything else in this section works the same with both versions.

---

## 11. Cheat Sheet

```bash
npm install lodash                     # a JavaScript library (dependencies)
npm install --save-dev @types/lodash   # its types, from DefinitelyTyped (devDependencies)
npm install --save-dev @types/node     # types for node:fs & co; TypeScript 6+: also "types": ["node"]
npm install zod                        # ships its own types: no @types package
tsc && node dist/app.js                # compile, then run from the project folder
```

| Kind of library | Example | What you need |
|---|---|---|
| JavaScript only | lodash, jQuery | the library + **`@types/<name>`** as a dev dependency |
| Written in TypeScript | Prisma | just the library (types included) |
| TypeScript-first | Zod | just the library; meant for TypeScript (`"strict": true`) |
| No types anywhere | | `declare module 'name';` in a `.d.ts` file (everything `any`), or write the types yourself |

```ts
// declare: "this exists, with this type" (removed when compiling)
declare var MODE: string;                       // a global from a <script>
declare function greet(name: string): void;
declare namespace D3 { export interface Event { x: number; y: number } }
declare global { var MODE: string; }            // inside a module: make it global
declare module 'some-lib';                      // in a .d.ts file: a module with only `any`
```

```ts
// Zod
import fs from 'node:fs';
import { z } from 'zod';

const dataSchema = z.object({
  title: z.string(),
  id: z.number(),
  values: z.array(z.union([z.string(), z.number()])),
});

type Data = z.infer<typeof dataSchema>;          // the schema as a TypeScript type

const content = JSON.parse(fs.readFileSync('data.json', 'utf-8'));   // any
const data = dataSchema.parse(content);          // typed; throws a ZodError if it doesn't fit
const result = dataSchema.safeParse(content);    // { success: true, data } or { success: false, error }
```

| File | What it is |
|---|---|
| `node_modules/lodash/` | the library: JavaScript |
| `node_modules/@types/lodash/` | its types: `.d.ts` files only (DefinitelyTyped) |
| `index.d.ts` | the entry point: `/// <reference path>` to `common/*.d.ts`, `declare const _`, `declare namespace _`, `export = _` |
| `common/array.d.ts` | `declare module "../index" { interface LoDashStatic { chunk<T>(…): T[][] } }`: adds the methods to `LoDashStatic` |
| `chunk.d.ts` | re-exports `chunk`, for `import chunk from 'lodash/chunk.js'` |

| Situation | Result |
|---|---|
| `import _ from 'lodash'` without `@types/lodash` | `error TS7016: Could not find a declaration file for module 'lodash'. … implicitly has an 'any' type.` (the `.js` is still written and runs) |
| The same with `"strict": false` | no error, `_` is `any` (no autocompletion, typos compile) |
| A typo with `@types/lodash` | `error TS2551: Property 'chunkk' does not exist on type 'LoDashStatic'. Did you mean 'chunk'?` |
| `import fs from 'node:fs'` without `@types/node` (TypeScript 5) | `error TS2307: Cannot find module 'node:fs' or its corresponding type declarations.` |
| The same in TypeScript 6+, or `@types/node` without `"types": ["node"]` | `error TS2591: Cannot find name 'node:fs'. Do you need to install type definitions for node? …` |
| A global from a `<script>`, without `declare` | `error TS2304: Cannot find name 'MODE'.` |
| `declare var MODE` in a module, used in another file | `error TS2304: Cannot find name 'MODE'.` |
| `declare`d, but missing when the code runs | `ReferenceError: MODE is not defined` |
| `z.number().parse(fs.readFileSync('data.json'))` | `ZodError`: `expected number, received Buffer` |
| A property with the wrong type (`"id": "5"`) | `ZodError` with `"path": ["id"]` |
| `node app.js` inside `dist/` | `Error: ENOENT: no such file or directory, open 'data.json'` |

**Summary:** JavaScript libraries like **lodash** work in TypeScript projects, but TypeScript doesn't know their types (**`TS7016`**), so install the matching **`@types/<library>`** package from **DefinitelyTyped** as a **dev dependency** (`@types/node` for `node:fs` also needs `"types": ["node"]` in TypeScript 6+). These packages hold only **`.d.ts`** files: interfaces, type aliases and **`declare`** statements (`/// <reference path>`, `declare const _`, `declare module "../index"`), which you'll rarely write yourself unless you build a **library** (ship `.d.ts` files, or rely on `@types`). For one or two missing declarations, **`declare`** them in your own code (`declare var MODE: string;`). Libraries written **in TypeScript** (Prisma) ship their own types; **TypeScript-first** libraries like **Zod** go further: a **schema** (`z.object`, `z.string`, `z.array`, `z.union`) **validates data at runtime** with **`parse`** (a **`ZodError`** if it doesn't fit; **`safeParse`** doesn't throw), the result is **typed automatically**, and **`z.infer<typeof schema>`** turns the schema into a TypeScript type: runtime validation and type safety from **one** definition.
