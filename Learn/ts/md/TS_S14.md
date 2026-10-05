# TS Section 14 — Modules & Namespaces (Quick Revision)


**The section:** so far, the code lived in **one file**. This section **splits** the drag & drop project of Section 13 across **many files** and connects them again, in the **two ways** TypeScript supports. **Namespaces** are a **TypeScript-only** feature: wrap the code of each file in **`namespace App { … }`**, **`export`** what other files need, point at the file you use with a special comment, **`/// <reference path="…" />`**, and put the code that uses it into a namespace with the **same name**. The files compile **standalone**, so the **`outFile`** option (with **`"module": "amd"`**) bundles them into **one** `bundle.js` (TypeScript 6 deprecates both options, tsc 7 removed them). The catch: a file can quietly rely on **another file's** references; remove one, and you get **no compile error, only a runtime error**, because the references only decide the **order** of the code in the bundle. **ES modules** are the **official JavaScript** way: **`export`** in one file, **`import { … } from './file.js'`** (with **`.js`**) in the other; **`"module": "es2015"`** keeps them as they are, and **`<script type="module">`** lets the browser load every imported file itself. Every file **must** import what it uses, or TypeScript reports an error: that's why ES modules are the **recommended**, de-facto standard. The section also covers the recommended **`tsconfig.json`**, **`import * as`**, **`as` aliases**, **named vs default exports**, the fact that a module's code **runs once** however often it's imported, **`import type`**, and why you still **bundle** for production (fewer requests, older browsers).

---

## Table of Contents

1. [About This Section & the Starting Project](#1-about-this-section--the-starting-project)
2. [Two Options for Splitting Code](#2-two-options-for-splitting-code)
3. [Working with Namespaces](#3-working-with-namespaces)
4. [Bundling Namespaces into One File: `outFile`](#4-bundling-namespaces-into-one-file-outfile)
5. [Organizing Files & Folders](#5-organizing-files--folders)
6. [A Problem with Namespace Imports](#6-a-problem-with-namespace-imports)
7. [Using ES Modules](#7-using-es-modules)
8. [Configuring `tsconfig.json` for ES Modules](#8-configuring-tsconfigjson-for-es-modules)
9. [Import & Export Syntax Variations](#9-import--export-syntax-variations)
10. [How Does Code in Modules Execute?](#10-how-does-code-in-modules-execute)
11. [Understanding `type` Imports](#11-understanding-type-imports)
12. [Wrap Up: Namespaces or ES Modules?](#12-wrap-up-namespaces-or-es-modules)
13. [The Finished Code & the Compiled JavaScript](#13-the-finished-code--the-compiled-javascript)
14. [Cheat Sheet](#14-cheat-sheet)

---

## 1. About This Section & the Starting Project

Up to this point in the course, you typically only worked in **one** code file, or, with several files, you didn't **connect** them. This section is about **modules and namespaces**: TypeScript features (and, to some extent, JavaScript features in general) that help you **split your code across multiple files** and then **connect** it again. You organize your code in several files, but you can **import and export** between them, for example use a function defined in file A in file B.

### The starting project

The lectures start from the finished project of Section 13 (*Practice Time! Let's build a Drag & Drop Project*): all the code is in **one** `src/app.ts` (course repo: `code/13-decorators-practice/`).

> **Note:** the `starting-project` attached to this section in the course repo (`attachments/14-modules-namespaces/starting-project/`) is already split into namespace files: it's the code at the end of [§6](#6-a-problem-with-namespace-imports). The finished ES module version is in `code/14-modules-namespaces/`.

```
project/
├── src/
│   └── app.ts          ← the whole app
├── app.css
├── index.html          ← three <template>s, <div id="app">, loads dist/app.js
├── package.json        ← lite-server
└── tsconfig.json
```

- Download the zip file, extract it, run **`npm install`** to install all dependencies, and **`npm start`** to start the development server (lite-server), which serves `index.html` (`localhost:3000`).
- In a separate terminal, run the compiler: **`tsc`**, or **`tsc -w`** for watch mode ([Section 3](TS_S03.md#10-watch-mode)), which picks up every change you save.

The app is a small project manager:

- a form (title, description, number of people) adds a project, after validating the input;
- two lists show the **active** and the **finished** projects;
- drag a project from one list to the other to change its status.

The pieces of `app.ts`, from top to bottom, and the file each one ends up in:

| Piece of `app.ts` | What it is | File at the end of the section |
|---|---|---|
| `Draggable`, `DragTarget` | interfaces: the methods a draggable item and a drop target must have | `models/drag-drop.ts` |
| `ProjectStatus`, `Project` | an enum (`Active`, `Finished`) and the class for one project | `models/project.ts` |
| `Listener`, `State`, `ProjectState`, `projectState` | the app state: one `ProjectState` object (a singleton, `getInstance()`) stores the projects and calls the listeners when they change | `state/project-state.ts` |
| `Validatable`, `validate` | the validation rules for one value, and the function that checks them | `util/validation.ts` |
| `autobind` | the method decorator that binds `this` ([Section 12](TS_S12.md#11-example-an-autobind-decorator)) | `decorators/autobind.ts` |
| `Component` | the abstract generic base class: copies a `<template>` into a host element | `components/base-component.ts` |
| `ProjectItem` | one project in a list (draggable) | `components/project-item.ts` |
| `ProjectList` | one list of projects (a drop target) | `components/project-list.ts` |
| `ProjectInput` | the form | `components/project-input.ts` |
| `prjInput`, `activePrjList`, `finishedPrjList` | three constants: `new ProjectInput()`, `new ProjectList('active')`, `new ProjectList('finished')` start the app | `app.ts` |

The options the starting `tsconfig.json` turns on (`module` and `outFile` are the ones this section plays with):

```jsonc
{
  "compilerOptions": {
    "target": "es6",
    "module": "commonjs",
    "lib": ["dom", "es6", "dom.iterable", "scripthost"],
    "sourceMap": true,
    "outDir": "./dist",
    "rootDir": "./src",
    "removeComments": true,
    "noEmitOnError": true,
    "strict": true,
    "noUnusedLocals": true,
    "noUnusedParameters": true,
    "noImplicitReturns": true,
    "esModuleInterop": true,
    "experimentalDecorators": true      // for @autobind (Section 12)
  },
  "exclude": ["node_modules"]
}
```

---

## 2. Two Options for Splitting Code

When it comes to splitting TypeScript code across multiple files, and importing and exporting features across files, TypeScript gives you **two main options** (slide):

| Namespaces & file bundling | ES modules |
|---|---|
| a **TypeScript** feature: the `namespace` keyword puts related code into the **same group**, even if that code is stored in different files | **not** TypeScript specific: the **official JavaScript** way to split code across files |
| a special syntax to use things (functions, classes, …) from other files | `import` / `export` |
| per-file or **bundled** compilation: with `tsconfig.json`, TypeScript can merge the files into **one** JavaScript file | bundling is still possible, with extra build tools like **webpack** |

- Why does TypeScript have its own solution, besides supporting ES modules? Because ES modules **haven't always been around**: it's a relatively new JavaScript feature.
- The point of bundling: when **writing** the code, you split it across many files; for **serving** it in production, there's just **one** file.

---

## 3. Working with Namespaces

### Creating a namespace

Cut the two drag & drop interfaces from `app.ts`, add a new file, `drag-drop-interfaces.ts`, and paste them there. To use a namespace, add the keyword **`namespace`**, a **name** (`DDInterfaces`, for drag & drop interfaces; the name is up to you) and **curly braces** around the code:

```ts
// drag-drop-interfaces.ts
namespace DDInterfaces {
  export interface Draggable {
    dragStartHandler(event: DragEvent): void;
    dragEndHandler(event: DragEvent): void;
  }

  export interface DragTarget {
    dragOverHandler(event: DragEvent): void;
    dropHandler(event: DragEvent): void;
    dragLeaveHandler(event: DragEvent): void;
  }
}
```

- It's a **TypeScript** feature, not a JavaScript feature: there's no direct equivalent in vanilla JavaScript. TypeScript compiles it to an **object**, you could say, where the things you put into the namespace are stored in **properties** ([§4](#what-a-namespace-compiles-to)). You don't have to worry about that: TypeScript takes care of resolving the access to these properties.
- You can put **anything** into a namespace, not just interfaces: classes, constants, functions, whatever you want. You can wrap a namespace around any code.

### `export`: available outside the namespace

Things in a namespace are only available **inside** that namespace. You could move the code that depends on the interfaces into the namespace too, but that would blow it up: `ProjectList` and `ProjectItem` are quite long classes.

Instead, add the **`export`** keyword in front of a thing (above): it's then available inside the namespace, but **also outside of this file**, wherever the namespace is used. Again, you can export anything, not just interfaces.

> **Note:** from code **outside** the namespace, an exported thing is reached with a dot: `implements DDInterfaces.Draggable`.

### `/// <reference path>`: using another file

To use the namespace in `app.ts`, TypeScript has a special syntax. At the **top** of `app.ts`:

```ts
/// <reference path="drag-drop-interfaces.ts" />
```

- **Three** forward slashes, not two: this is not a normal comment, but a **special comment** that TypeScript understands.
- In it: a **self-closing XML tag**, `reference path=` and the name of the file you want to use.
- It's **not** vanilla JavaScript: for JavaScript, it's just a comment (and `removeComments` deletes it from the compiled code).

> **Note:** these triple-slash comments only work at the **top** of a file (only other comments may come before them). After any code, it's an ordinary comment.

### One namespace, several files

The editor still complains, and compiling gives errors:

```
error TS2304: Cannot find name 'Draggable'.
error TS2304: Cannot find name 'DragTarget'.
```

The special thing about namespaces: you can **split one namespace across multiple files**. Export things in a namespace, use the reference syntax, and put the code that wants to use them into the **same namespace**. So `DDInterfaces` isn't the best name: name it **`App`**, and create a namespace of the same name in `app.ts`, around **all** its code:

```ts
// drag-drop-interfaces.ts
namespace App {
  export interface Draggable { /* … */ }
  export interface DragTarget { /* … */ }
}
```

```ts
// app.ts
/// <reference path="drag-drop-interfaces.ts" />

namespace App {
  // ... all the other code

  class ProjectItem extends Component<HTMLUListElement, HTMLLIElement>
    implements Draggable {      // ✅ found: the same namespace
    // ...
  }

  // ...
}
```

The error is gone. But compiling still fails:

```
error TS6133: 'prjInput' is declared but its value is never read.
error TS6133: 'activePrjList' is declared but its value is never read.
error TS6133: 'finishedPrjList' is declared but its value is never read.
```

That's correct: the constants aren't used, and not needed either. Just create the objects:

```ts
namespace App {
  // ...
  new ProjectInput();
  new ProjectList('active');
  new ProjectList('finished');
}
```

> **Note:** why only inside the namespace? A file without `import`/`export` is a **script**: its top-level names are **global** ([Section 2](TS_S02.md#1-setup-running-the-code-with-nodejs)), and `noUnusedLocals` doesn't report global variables (another file might use them). Inside the namespace, they're **local**, so they're reported.

### The result: one JavaScript file per TypeScript file

It compiles without errors. The `dist` folder has **two** files: `app.js` and `drag-drop-interfaces.js`. The second one is pretty much empty:

```js
"use strict";
```

Interfaces compile to **nothing**: there's no JavaScript equivalent, they're a pure TypeScript feature. You import them with the TypeScript syntax to get the type checking, but in production it doesn't matter whether they're in a separate file or not.

---

## 4. Bundling Namespaces into One File: `outFile`

### Moving code that exists in JavaScript

What about things that **do** exist in JavaScript? Move the `ProjectStatus` enum and the `Project` class into a new file, `project-model.ts`. Same as before: a namespace named **`App`** (it has to be the namespace where you use them), and `export` both, so that other files can use them:

```ts
// project-model.ts
namespace App {
  export enum ProjectStatus {
    Active,
    Finished
  }

  export class Project {
    constructor(
      public id: string,
      public title: string,
      public description: string,
      public people: number,
      public status: ProjectStatus
    ) {}
  }
}
```

```ts
// app.ts
/// <reference path="drag-drop-interfaces.ts" />
/// <reference path="project-model.ts" />

namespace App {
  // ...
}
```

### What a namespace compiles to

`dist/project-model.js` has code in it:

```js
"use strict";
var App;
(function (App) {
    let ProjectStatus;
    (function (ProjectStatus) {
        ProjectStatus[ProjectStatus["Active"] = 0] = "Active";
        ProjectStatus[ProjectStatus["Finished"] = 1] = "Finished";
    })(ProjectStatus = App.ProjectStatus || (App.ProjectStatus = {}));
    class Project {
        constructor(id, title, description, people, status) {
            this.id = id;
            this.title = title;
            this.description = description;
            this.people = people;
            this.status = status;
        }
    }
    App.Project = Project;
})(App || (App = {}));
```

- `App` is a plain **object**. The namespace block becomes a function that runs right away and adds every **exported** thing as a **property**: `App.Project = Project`, `App.ProjectStatus`.
- Things **without** `export` stay local variables of that function: code in other files can't use them (`error TS2304: Cannot find name '…'.`).
- `App || (App = {})`: the first file creates the object, every other file **reuses** it. That's how one namespace spreads across files. It works because these files are scripts: `var App` is the **same global** variable in all of them.
- Code in `app.ts` that uses an exported thing becomes a property access: `new App.Project(…, App.ProjectStatus.Active)`.

### The runtime error

Does the app still work? Reload it and add a project:

```
Uncaught TypeError: Cannot read properties of undefined (reading 'Active')
```

(The video shows an older browser wording: `Cannot read property 'Active' of undefined`.)

The files are compiled **standalone**. Namespaces only exist in the TypeScript world, there's no JavaScript equivalent:

- In TypeScript, everything is great: TypeScript finds everything you need. The reference just **tells TypeScript where to find** `Project`.
- Once compiled to JavaScript, this **connection is destroyed**. `index.html` only loads `dist/app.js`, so `App.Project` and `App.ProjectStatus` are never created. When you add a project, `addProject` runs `new App.Project(…, App.ProjectStatus.Active)`, and JavaScript doesn't find them. (Before that, nothing uses them, so the page itself loads fine.)

### `outFile`: concatenate into one file

To carry the connection over, uncomment the **`outFile`** option in `tsconfig.json`. It tells TypeScript to **concatenate** the namespace files (following the references it knows during compilation) into **one** JavaScript file, instead of one JavaScript file per TypeScript file. Here, a file named `bundle.js` in the `dist` folder:

```jsonc
"outFile": "./dist/bundle.js",
```

Saving gives an error:

```
error TS6082: Only 'amd' and 'system' modules are supported alongside --outFile.
```

There are different ways of loading or bundling JavaScript files into one, for historic reasons (the first link in [§12's resources](#useful-resources) compares them). You don't need to understand them: set **`module`** to **`amd`** instead of `commonjs`:

```jsonc
"module": "amd",
"outFile": "./dist/bundle.js",
```

Then it compiles, and `dist` has a new `bundle.js`, which holds **all** the code, compiled. Delete the other `.js` files in `dist` and restart `tsc -w`: only `bundle.js` is generated. In `index.html`, load `bundle.js` instead of `app.js`:

```html
<script src="dist/bundle.js" defer></script>
```

Reload: a working application again, drag & drop included, because it's all in one file. But only in the **final result**: during development, you have the namespaces, which is one step in the right direction.

> **Note:** `tsc` never deletes old output files: `.js` files of earlier compilations stay in `dist` until you delete them.

> **Note:** these namespace files have no `import`/`export`, so `"module": "amd"` doesn't change their code: `bundle.js` is just the compiled files one after the other (`var App; (function (App) { … })(App || (App = {}));` each), no AMD `define(…)`. The option is only needed because of the rule above.

> **Warning!** Newer TypeScript versions don't support this setup:
> - **TypeScript 6** reports both options as deprecated:
>   ```
>   error TS5107: Option 'module=AMD' is deprecated and will stop functioning in TypeScript 7.0. Specify compilerOption '"ignoreDeprecations": "6.0"' to silence this error.
>   error TS5101: Option 'outFile' is deprecated and will stop functioning in TypeScript 7.0. Specify compilerOption '"ignoreDeprecations": "6.0"' to silence this error.
>   ```
>   With `"ignoreDeprecations": "6.0"` in `compilerOptions`, it works as in the video.
> - **tsc 7** removed both:
>   ```
>   error TS5108: Option 'module=AMD' has been removed. Please remove it from your configuration.
>   error TS5102: Option 'outFile' has been removed. Please remove it from your configuration.
>   ```
>   (plus `error TS5095: Option 'bundler' can only be used when 'module' is set to …`, also caused by `"module": "amd"`).
>
> To follow the namespace lectures as recorded, compile with TypeScript 5: `npx -p typescript@5 tsc -w`. With tsc 7, skip `outFile` and keep `"module": "commonjs"`: you get one `.js` file per `.ts` file. Load **one `<script>` per file**, each file **after** the files it uses (the empty interfaces file isn't needed):
> ```html
> <script src="dist/project-model.js" defer></script>
> <script src="dist/app.js" defer></script>
> ```
> Classic scripts share one global scope, so both add to the same `App` object, and `defer` scripts run in the order of their tags.

---

## 5. Organizing Files & Folders

Continue on that route and split the code into more files. Each time: a namespace named **`App`** (the name is important: that's where the rest of the code is), **`export`** what's needed outside of the file, and a reference in `app.ts`.

**The state management** → `project-state.ts`, everything including the creation of the `projectState` instance:

```ts
// project-state.ts
namespace App {
  type Listener<T> = (items: T[]) => void;      // only used in this file: no export

  class State<T> {                               // only used in this file: no export
    protected listeners: Listener<T>[] = [];
    // ...
  }

  export class ProjectState extends State<Project> {
    // ...
  }

  export const projectState = ProjectState.getInstance();
}
```

Export the `ProjectState` class and the `projectState` constant: the rest of the application needs them. `Listener` and `State` don't need `export`: they're only used in this file.

**The validation** → `validation.ts`: export the `Validatable` interface and the `validate` function.

**The decorator** → `autobind-decorator.ts`: export the `autobind` function.

```ts
// app.ts
/// <reference path="drag-drop-interfaces.ts" />
/// <reference path="project-model.ts" />
/// <reference path="project-state.ts" />
/// <reference path="validation.ts" />
/// <reference path="autobind-decorator.ts" />
```

### Sub-folders

More and more files on the same level. The dash names give a hint about what's in a file (`autobind-decorator.ts` probably has a decorator, `drag-drop-interfaces.ts` interfaces, `project-model.ts` a model). With three or four files that's perfectly fine, but with more files you end up with a hard-to-understand folder structure. So create **sub-folders**:

| Folder | Files | Why |
|---|---|---|
| `decorators/` | `autobind.ts` | in the decorators folder, of course there's a decorator in it: no need for it in the name |
| `models/` | `drag-drop.ts`, `project.ts` | definitions: the drag & drop interfaces say how draggable and droppable classes look, the project model how a project object looks |
| `util/` | `validation.ts` | utility code |
| `state/` | `project-state.ts` | keeps the name `project-state` to avoid confusion with `models/project.ts` (technically, `project.ts` would work too) |
| `components/` | `base-component.ts`, `project-input.ts`, `project-item.ts`, `project-list.ts` | each class in its own file, so that each file is small and easy to manage; related files stay together |

Fix the references in `app.ts` with the new paths (`models/drag-drop.ts`, `models/project.ts`, `state/project-state.ts`, `util/validation.ts`, `decorators/autobind.ts`).

### The components

Cut the abstract `Component` base class from `app.ts`, move it into `components/base-component.ts`, into a namespace `App`, and export it. The files that use it aren't `app.ts`: the component classes move too, each into its own file and namespace `App`, and each exported: `ProjectItem` → `project-item.ts`, `ProjectList` → `project-list.ts`, `ProjectInput` → `project-input.ts`.

`ProjectItem` extends `Component`, which is in another file, so `project-item.ts` gets its own reference:

```ts
// components/project-item.ts
/// <reference path="base-component.ts" />

namespace App {
  export class ProjectItem extends Component<HTMLUListElement, HTMLLIElement>
    implements Draggable {
    // ...
  }
}
```

A reference path is always **relative to the file** it's in: `project-item.ts` is already in the `components` folder, so it's just `base-component.ts`, not `components/base-component.ts`.

`app.ts` references the two components it creates, `project-input.ts` and `project-list.ts`. Compiling still fails, because these two use `Component` too, and `app.ts` pulls them into the bundle **before** `base-component.ts` (why: [§6](#why-theres-no-compile-error-what-the-references-really-do)):

```
error TS2449: Class 'Component' used before its declaration.
error TS2449: Class 'Component' used before its declaration.
```

So `project-input.ts` and `project-list.ts` get the same reference to `base-component.ts`, and it compiles. `app.ts` at this point:

```ts
// app.ts
/// <reference path="models/drag-drop.ts" />
/// <reference path="models/project.ts" />
/// <reference path="state/project-state.ts" />
/// <reference path="util/validation.ts" />
/// <reference path="decorators/autobind.ts" />
/// <reference path="components/project-input.ts" />
/// <reference path="components/project-list.ts" />

namespace App {
  new ProjectInput();
  new ProjectList('active');
  new ProjectList('finished');
}
```

```
src/
├── app.ts
├── components/
│   ├── base-component.ts
│   ├── project-input.ts
│   ├── project-item.ts
│   └── project-list.ts
├── decorators/
│   └── autobind.ts
├── models/
│   ├── drag-drop.ts
│   └── project.ts
├── state/
│   └── project-state.ts
└── util/
    └── validation.ts
```

It compiles and works (adding, dragging and dropping). You still get **one** file in the end, but working on the code is much more manageable: small, focused files where you quickly find what you're looking for, instead of scrolling through a huge file.

---

## 6. A Problem with Namespace Imports

`ProjectList` uses the `@autobind` decorator, but `project-list.ts` has no reference to the decorator file. It works because **`app.ts`** references everything. But `app.ts` itself only uses `ProjectInput` and `ProjectList`, so these would be the correct references:

```ts
// app.ts
/// <reference path="components/project-input.ts" />
/// <reference path="components/project-list.ts" />
```

Reload: an error. Unfortunately **no compilation error**, but a **runtime** error, as soon as the page loads:

```
Uncaught TypeError: Cannot read properties of undefined (reading 'addListener')
```

Technically, you can reference everything in `app.ts`: then the decorator comes before `ProjectInput` and `ProjectList`, which use it later, so it's available when they need it. But that's not the cleanest way: you rely on some global file that imports everything, where you might remove an import one day, and suddenly everything breaks.

### The fix: every file references what it needs

Import everything a file needs **from inside that file**: then you guarantee that the file has it available when it needs it. `../` goes up one level:

```ts
// components/project-input.ts
/// <reference path="base-component.ts" />
/// <reference path="../decorators/autobind.ts" />
/// <reference path="../util/validation.ts" />
/// <reference path="../state/project-state.ts" />
```

```ts
// components/project-item.ts
/// <reference path="base-component.ts" />
/// <reference path="../decorators/autobind.ts" />
/// <reference path="../models/project.ts" />
/// <reference path="../models/drag-drop.ts" />
```

```ts
// components/project-list.ts
/// <reference path="base-component.ts" />
/// <reference path="../decorators/autobind.ts" />
/// <reference path="../state/project-state.ts" />
/// <reference path="../models/project.ts" />
/// <reference path="../models/drag-drop.ts" />
```

It compiles and works again, no runtime errors. That's the **proper** way of using namespaces: every file says what it needs, you split your code and still end up with one file: the best of both worlds, you could say. Yet not necessarily the best possible way ([§7](#7-using-es-modules)).

### Why there's no compile error: what the references really do

- With a `tsconfig.json` (and no `include`/`files`), `tsc` compiles **every** `.ts` file in the folder anyway. These files have no `import`/`export`, so they're scripts that share **one global scope**: all the `namespace App` blocks merge, and TypeScript sees every exported thing, **with or without** references. A missing reference never gives a compile error.
- With `outFile`, the references decide the **order** of the code in `bundle.js`. Before a file, TypeScript puts the files it references (and their references, first). Files that nothing has pulled in yet come after, in folder order (the files of a folder, then its sub-folders, alphabetically).
- The bundle runs from **top to bottom**. Code at the top level of a file (like `new ProjectList('active')`) runs right away, and everything it uses at that moment must already be **above** it in the bundle.

The bundle order with only the two references in `app.ts`:

| # | Code in `bundle.js` | Why there |
|---|---|---|
| 1 | `base-component` | referenced by `project-input` |
| 2 | `project-input` | referenced by `app`; its `@autobind` is applied here |
| 3 | `project-list` | referenced by `app` |
| 4 | `app` | **runs** `new ProjectInput()`, `new ProjectList('active')` |
| 5 | `project-item` | not referenced: folder order |
| 6 | `autobind` | folder order |
| 7 | `drag-drop` | folder order (empty: interfaces only) |
| 8 | `project` | folder order |
| 9 | `project-state` | folder order |
| 10 | `validation` | folder order |

- Row 4: the constructor of `ProjectList` calls `configure()`, which calls `projectState.addListener(…)`, but `project-state` (row 9) hasn't run yet: `App.projectState` is `undefined` → the error above.
- A second, hidden bug: when `project-input` (row 2) runs, `autobind` (row 6) doesn't exist yet. The decorator is `undefined`, and the compiled decorator helper (`__decorate`, [Section 12](TS_S12.md#whats-left-in-the-compiled-javascript)) silently **skips** it. Submitting the form would then fail with `TypeError: this.gatherUserInput is not a function`: without the binding, `this` is the form element.

With all references in `app.ts`, they pull `project`, `project-state`, `validation`, `autobind` and `base-component` in **before** the components and `app`, so everything exists in time. The per-file references of the fix do the same, file by file. (With one `<script>` per file, the order of the `<script>` tags decides it, and you keep it right by hand.)

> **Note:** TypeScript checks the order only in the simplest case: a class used at the **top level** above its own code in the bundle, like `extends Component` in [§5](#the-components). With no references at all, `app.ts` comes first → `error TS2449: Class 'ProjectInput' used before its declaration.` Uses inside functions and methods (like `projectState.addListener(…)` in `configure()`) aren't checked: TypeScript doesn't know when they run.

> **Note:** the instructor's finished namespace code still has two hidden dependencies: `project-state.ts` uses `Project` and `ProjectStatus` without a reference to `models/project.ts`, and `project-list.ts` uses `ProjectItem` without a reference to `project-item.ts` (in the bundle, `project-item` even comes after `app`). It works only because both are used later, when a project is added. [§7](#7-using-es-modules) runs into the first one.

---

## 7. Using ES Modules

### The remaining problem

Namespaces are pretty nice, but not perfect: you add all the dependencies to each file **by hand**. Remove the drag & drop reference from `project-list.ts`: it still compiles without errors. It might or might not work, depending on whether some other file references what this file needs (for `models/drag-drop.ts`, `project-item.ts` does). That's pretty dangerous: you rely on some file to handle it for you, and if you delete or change that file, you change something totally unrelated and the app stops working.

It would be nice to have imports and exports that **clearly state what you import from which file**, and to get an **error** when you use something (`DragTarget`, for example) without importing it explicitly. That's what **ES modules** (ES6 modules) give you:

- They exist outside the TypeScript world: **modern browsers support them natively**. The browser downloads all the dependencies of a file when it executes it.
- TypeScript also understands them and gives you type support when you use them.

### `export`

Start with drag & drop: remove the `namespace`, which is a pure TypeScript feature, but **keep the `export` keyword**. It's not only there to work with namespaces: it's **standard JavaScript** syntax, also supported by TypeScript. It means: export this interface **from this file**, so you can import it into another file:

```ts
// models/drag-drop.ts
export interface Draggable {
  dragStartHandler(event: DragEvent): void;
  dragEndHandler(event: DragEvent): void;
}

export interface DragTarget {
  dragOverHandler(event: DragEvent): void;
  dropHandler(event: DragEvent): void;
  dragLeaveHandler(event: DragEvent): void;
}
```

Do the same in **every** file: delete the `namespace App {` line and its closing curly brace, keep the `export`s, delete **all** `/// <reference>` lines, and in `app.ts` the references and the namespace. You get errors everywhere (`Component`, `Project`, … are missing), and that's what you want: you start over and add the imports.

### `import`

```ts
// components/project-item.ts
import { Draggable } from '../models/drag-drop.js';
```

- `import` goes at the **top** of the file (or near the top), before you write any actual code.
- **`import { … } from '…'`**: between the curly braces, what you want to import from that file (auto-completion helps).
- The path is **relative to the file you're importing into**: `../` (two dots and a slash) goes up one level, into the `src` folder, then `models/drag-drop`. For a file in the **same** folder: `./` and the file name (`'./base-component.js'`).
- Add **`.js`**, not `.ts`: you import as if the code were already compiled. This line is taken over into the vanilla JavaScript as it is, and there it must point at the JavaScript file. Don't forget the `.js` at the end.
- Import **several** things from one file: separate them with **commas** between the curly braces: `import { Project, ProjectStatus } from '../models/project.js';`.

The imports of each file:

```ts
// components/project-input.ts
import { Component } from './base-component.js';
import { Validatable, validate } from '../util/validation.js';
import { autobind } from '../decorators/autobind.js';
import { projectState } from '../state/project-state.js';
```

```ts
// components/project-item.ts
import { Draggable } from '../models/drag-drop.js';
import { Project } from '../models/project.js';
import { Component } from './base-component.js';
import { autobind } from '../decorators/autobind.js';
```

```ts
// components/project-list.ts
import { DragTarget } from '../models/drag-drop.js';
import { Project, ProjectStatus } from '../models/project.js';
import { Component } from './base-component.js';
import { autobind } from '../decorators/autobind.js';
import { projectState } from '../state/project-state.js';
import { ProjectItem } from './project-item.js';
```

```ts
// state/project-state.ts
import { Project, ProjectStatus } from '../models/project.js';
```

(The namespace version of this file has no reference to `models/project.ts`: it relies on another file, the dangerous behavior of [§6](#6-a-problem-with-namespace-imports). ES modules force you to add the import.)

```ts
// app.ts
import { ProjectInput } from './components/project-input.js';
import { ProjectList } from './components/project-list.js';

new ProjectInput();
new ProjectList('active');
new ProjectList('finished');
```

`base-component.ts`, `models/project.ts`, `util/validation.ts` and `decorators/autobind.ts` use nothing from other files: they just keep their `export`s. It compiles without errors.

### `tsconfig.json`: keep the imports as they are

The browser shows an error. `dist` still has `bundle.js`, compiled with `"module": "amd"`: every file in it is an AMD `define(…)` call, which needs an extra loader library. The browser alone gives `Uncaught ReferenceError: define is not defined`. Switch the config:

```jsonc
"target": "es6",                     // es6 or higher
"module": "es2015",                  // keep import & export as they are
// "outFile": "./dist/bundle.js",    // comment it out: not supported with ES modules
```

- **`es2015`** is the code word for **ES6**, the ECMAScript version that introduced ES modules. You tell TypeScript: **don't transform** the imports, keep them as they are; modern browsers understand them.
- Make sure the `target` is **ES6 or higher**.
- Comment `outFile` out again: with `es2015` it's an error (`TS6082`, [§4](#outfile-concatenate-into-one-file)).

`dist` is then a replication of your `src` folder, with JavaScript files: `dist/app.js`, `dist/components/project-input.js`, …. In `index.html`, load `app.js` again:

```html
<script src="dist/app.js" defer></script>
```

Reload, still an error:

```
Uncaught SyntaxError: Cannot use import statement outside a module
```

Modern browsers support this syntax, but you have to **tell** them that you want to use it: on the script tag that loads a file with import statements, remove `defer` and add **`type="module"`**:

```html
<script type="module" src="dist/app.js"></script>
```

Save and reload: the application works again.

> **Note:** a `type="module"` script is **deferred** automatically, so `defer` isn't needed. It also only works when the page comes from a server (`npm start`): opened straight from the disk (`file://…`), the browser blocks module scripts (a CORS error).

### The browser loads the files

Open the network tab of the dev tools and reload: there are a bunch of requests, all the JavaScript files. The **browser** requests them automatically when it encounters the imports: it starts with `app.js`, sees the import of `project-input.js`, so the next request goes to `project-input.js`, the same for `project-list.js`; in `project-input.js` it sees the import of `base-component.js`, so it requests that one too, and so on.

You take advantage of that, and you have another way of splitting your files, with an extra advantage: you **clearly state what you need** from each file, and if you omit an import, **TypeScript yells at you**, which it doesn't do with namespaces. Without the `DragTarget` and `ProjectItem` imports in `project-list.ts`:

```
error TS2304: Cannot find name 'DragTarget'.
error TS2552: Cannot find name 'ProjectItem'. Did you mean 'ProjectList'?
```

That's why this approach is the instructor's **recommendation**, and the **de-facto standard** way of importing and exporting.

> **Note:** TypeScript removes imports that are only used as **types** from the compiled JavaScript ([§11](#11-understanding-type-imports)). `drag-drop.ts` only has interfaces, so no compiled file imports `drag-drop.js`, and the browser never downloads it.

### Imports without a file extension?

If you worked with TypeScript in other projects, an Angular project for example, you might be used to **not** adding a file extension. You can omit it once you add a build tool like **webpack** (later in the course). As long as you rely on the **browser** to import the files, you need the extension: TypeScript doesn't change the path, so `'./base-component'` stays `'./base-component'` in the JavaScript, and the browser requests a file that doesn't exist.

> **Note:** with `"module": "NodeNext"` ([§8](#8-configuring-tsconfigjson-for-es-modules)), in an ES module project (`"type": "module"` in `package.json`), TypeScript even requires the extension: `error TS2835: Relative import paths need explicit file extensions in ECMAScript imports when '--moduleResolution' is 'node16' or 'nodenext'. Did you mean './base-component.js'?`

---

## 8. Configuring `tsconfig.json` for ES Modules

When working with ES modules, strongly consider a `tsconfig.json` like this one, or one based on it (a text lecture):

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
    "module": "NodeNext", // Supports both ESM & CJS modules / imports; Consider using ESNext for frontend projects
    "outDir": "dist", // Store compiled files in "dist" folder
    "sourceMap": true, // Enables source maps for easier debugging
    "lib": ["ES2022", "DOM", "DOM.Iterable"] // Or without "dom" libs when building for Node
  }
}
```

It's the example config of [Section 3](TS_S03.md#8-an-example-tsconfigjson), where each option is explained; the `module` comment adds "Consider using ESNext for frontend projects". For most projects, set `module` to:

| `"module"` | When |
|---|---|
| `"NodeNext"` | you build a **Node.js** application |
| `"ESNext"` | you build for the **browser** |

Depending on your project setup, build tool and target environment, other settings can be used.

> **Warning!** As in Section 3, the course's version also has `"target": "ES2022"` **above** `"compilerOptions"`. At the top level, it's silently ignored: compiler options only work inside `"compilerOptions"` (the real `"target": "es2022"` is in there).

---

## 9. Import & Export Syntax Variations

There are some variations of the import and export syntax that you should be aware of.

### Grouping imports: `import * as`

`project-input.ts` imports two things from the validation file. You can **group** them into one object, and use `.Validatable` and `.validate` on it. Useful when you want to avoid a **name clash** (say, there's another function named `validate` in this file), or to make clear that the things belong to some kind of package. Instead of the curly braces, use a **star** (import **everything** from that file), **`as`**, and an **alias** of your choice:

```ts
import * as Validation from '../util/validation.js';

const titleValidatable: Validation.Validatable = {
  value: enteredTitle,
  required: true
};
// ...
if (
  !Validation.validate(titleValidatable) ||
  !Validation.validate(descriptionValidatable) ||
  !Validation.validate(peopleValidatable)
) {
  // ...
}
```

Everything that file exports is grouped under this name, and accessed with the **dot notation**, everywhere in the file: `Validation.Validatable`, `Validation.validate(…)`.

> **Note:** a `namespace` can also be exported from an ES module (`export namespace Test { … }`, then `import { Test } from './test.js'` and `Test.TestCls`), but you don't need it there: a module already has its own scope, and `import * as` gives you the same `Name.thing` access.

### Aliases: `as`

`as` also works inside the curly braces. Want `autobind` with a capital character at the beginning?

```ts
import { autobind as Autobind } from '../decorators/autobind.js';

// ...
  @Autobind
  private submitHandler(event: Event) {
    // ...
  }
```

- It renames **this import**, and only in **this file**: not in the original file.
- In this file, use the alias (`@Autobind`): `autobind` isn't known here.
- Another way to avoid name clashes, if you had another thing named `autobind` in the same file.

### Default exports

A file that exports only **one** thing can make it the **default export** (there are lots of such files here; take `base-component.ts`). Add the keyword **`default`**:

```ts
// components/base-component.ts
export const something = '...';

export default abstract class Component<T extends HTMLElement, U extends HTMLElement> {
  // ...
}
```

- **Named export** (`export class …`): you import it **by name**, in curly braces, with the **exact** name.
- **Default export** (`export default …`): tells JavaScript that this is the main, the **default** export of the file.
- You can **mix** named and default exports in the same file (`something` above), but there's only **one** default export per file: `error TS2528: A module cannot have multiple default exports.`

Import a default export **without curly braces** and **without a star**, with **any name** you choose, which doesn't have to match the name in the exporting file:

```ts
// components/project-input.ts
import Cmp from './base-component.js';           // the default export, named Cmp here

export class ProjectInput extends Cmp<HTMLDivElement, HTMLFormElement> {
  // ...
}
```

- It tells JavaScript "I want the default export of that file", so it only works if the file **has** one.
- In this file, it's `Cmp`: `Component` isn't known here, because it's not imported by that name.
- Named exports are still imported by name: `import { something } from './base-component.js';`. Both in one line: `import Cmp, { something } from './base-component.js';`.
- Curly braces for a default export → `error TS2614: Module '"./base-component.js"' has no exported member 'Component'. Did you mean to use 'import Component from "./base-component.js"' instead?`

`project-item.ts` and `project-list.ts` import the default too; there, the instructor names it `Component`, for simplicity:

```ts
import Component from './base-component.js';
```

### Named or default?

Default exports can be nice if you only have **one thing per file**. The instructor prefers **named exports**:

- you get **auto-completion**;
- you enforce a **clear naming pattern**: another developer who imports your class has to use **your** name, which typically is good, because it lets you enforce naming conventions across a team or organization.

But you should be aware of default exports as well.

---

## 10. How Does Code in Modules Execute?

`project-state.ts` doesn't just export a class or an interface, like the other files: it exports a **constant**, created in that file:

```ts
export const projectState = ProjectState.getInstance();
```

It's imported in several files: `project-list.ts` and `project-input.ts`. Does the code in this file run once per import statement, or once for the entire app?

It runs **once**, when the file is imported for the **first time** by any other file. If another file imports the same file again, it does **not** run again. Validate it with a `console.log` in `project-state.ts`:

```ts
console.log('RUNNING');
```

`RUNNING` is printed **once**, even though two files import `project-state.js`, and never a second time, no matter what you do. So all files share the **same** `projectState` object.

That's how modules behave, and something you have to know so that you can plan your app appropriately.

---

## 11. Understanding `type` Imports

One more syntax feature related to ES modules and TypeScript. Look at this import in `project-list.ts`:

```ts
import { DragTarget } from '../models/drag-drop.js';
```

`DragTarget` is an **interface**, which enforces the existence of certain functions. An interface is by definition a **TypeScript-only** feature: once compiled, nothing is left of it, there's no JavaScript equivalent. When you import an interface, or a type defined with the `type` keyword, you can **annotate** the import with the **`type`** keyword:

```ts
import { type DragTarget } from '../models/drag-drop.js';   // this thing is a type
import type { DragTarget } from '../models/drag-drop.js';   // everything in the braces is a type
```

- In front of one name: that thing is a type.
- If you **only** import types or interfaces from a source, put it in front of the curly braces: all the things between them are types.

In most projects, adding this annotation is **not necessary** and not recommended. But depending on the build tool you use, it helps the tool understand what's a type and what's an actual thing that must be turned into JavaScript code. Depending on your project setup, it can make the compilation step a bit more efficient, or it may even be **required** to compile or run the project. If you need it, the project setup's documentation typically tells you. It simply adds extra information for TypeScript and for build tools.

What ends up in the compiled JavaScript:

| Import | Default settings | With `"verbatimModuleSyntax": true` |
|---|---|---|
| `import { DragTarget } from '../models/drag-drop.js';` | removed (only used as a type) | ❌ `error TS1484: 'DragTarget' is a type and must be imported using a type-only import when 'verbatimModuleSyntax' is enabled.` |
| `import { type DragTarget } from '../models/drag-drop.js';` | removed | `import {} from '../models/drag-drop.js';` (the file is still loaded) |
| `import type { DragTarget } from '../models/drag-drop.js';` | removed | removed |

> **Note:** an example of a setup where it's required: the TypeScript template of today's **Vite** (`npm create vite`, the build tool of the next section) turns on `verbatimModuleSyntax`.

> **Warning!** Only mark things you use as **types**. Classes and enums are also values: `import type { Project } …`, then `new Project(…)` → `error TS1361: 'Project' cannot be used as a value because it was imported using 'import type'.`

---

## 12. Wrap Up: Namespaces or ES Modules?

Using modules is a super useful and important feature: it lets you write more **maintainable** and **manageable** code. Having it all in one file is a mess, and not an option for anything but really tiny projects. Namespaces and ES modules are both way better: every file on its own stays relatively **small** and manageable, and you still end up with the entire big application.

- The clear recommendation: **ES modules**. You get the extra **type safety**, and every file **has to** clearly specify what it wants. With namespaces, it's enough if **one** file imports something that another file also needs. The downside: if the file that imports it is removed, the other file breaks too, without you noticing, at least not before you run the code.
- Use **namespaces** in smaller projects, or if for some reason you can't use ES modules, and you can't use a bundler that translates such modules into non-module code that works in all browsers.

### Why bundle anyway

The way the modules are used here, they only work in **modern browsers**, because we rely on the browser to import all these files. You also want applications that run in older browsers (Internet Explorer 9, for example): there, this syntax isn't supported, so the app wouldn't run.

And: every file the browser downloads is an extra **round trip**. In the network tab's **waterfall** chart, the little white box at the beginning of every block is the time it takes to set up the HTTP request. The files are very small, but every request still takes this extra setup time. So **fewer requests** are a good idea anyway, regardless of browser support.

A bundling tool like **webpack** solves both: it bundles everything into **one** JavaScript file. During development, you have the multi-file, strongly typed experience; when you ship the code, there's one file only.

> **Note:** the lecture says "in the next course section". In the current version of the course, the next section (15) is about **Vite**, and webpack is section 16. Browser support matters less today: every current browser supports `<script type="module">` (Internet Explorer is retired). The number of requests still matters.

> **Note:** a `namespace` with code in it is TypeScript syntax that **generates** JavaScript. Projects that only allow TypeScript syntax that can simply be **deleted** (`"erasableSyntaxOnly": true`, on in today's Vite template) report it: `error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.` The same goes for `enum`s and constructor parameter properties (`constructor(public id: string)`), both used in `models/project.ts`.

### Useful resources

- JavaScript modules overview (CommonJS vs AMD vs RequireJS vs ES6 modules): `https://medium.com/computed-comparisons/commonjs-vs-amd-vs-requirejs-vs-es6-modules-2e814b114a0b`
- More on ES modules (MDN): `https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules`

---

## 13. The Finished Code & the Compiled JavaScript

The finished ES module version (course repo: `code/14-modules-namespaces/`). The class bodies are the same as in the single `app.ts`; each file has its imports at the top and `export`s what other files use.

### `index.html` & `tsconfig.json`

```html
<head>
  <!-- ... -->
  <link rel="stylesheet" href="app.css" />
  <script type="module" src="dist/app.js"></script>
</head>
```

The finished `tsconfig.json` turns on the options of the starting project ([§1](#the-starting-project)), with these two lines for `module` and `outFile`:

```jsonc
"module": "es2015",
// "outFile": "./dist/bundle.js",
```

### Who imports what

| File | Imports | Exports |
|---|---|---|
| `app.ts` | `ProjectInput`, `ProjectList` | — |
| `components/base-component.ts` | — | `something`, **default** `Component` |
| `components/project-input.ts` | the default as `Cmp`, `* as Validation`, `autobind as Autobind`, `projectState` | `ProjectInput` |
| `components/project-item.ts` | `Draggable`, `Project`, the default as `Component`, `autobind` | `ProjectItem` |
| `components/project-list.ts` | `DragTarget`, `Project`, `ProjectStatus`, the default as `Component`, `autobind`, `projectState`, `ProjectItem` | `ProjectList` |
| `decorators/autobind.ts` | — | `autobind` |
| `models/drag-drop.ts` | — | `Draggable`, `DragTarget` |
| `models/project.ts` | — | `ProjectStatus`, `Project` |
| `state/project-state.ts` | `Project`, `ProjectStatus` | `ProjectState`, `projectState` |
| `util/validation.ts` | — | `Validatable`, `validate` |

### The files

```ts
// src/app.ts
import { ProjectInput } from './components/project-input.js';
import { ProjectList } from './components/project-list.js';

new ProjectInput();
new ProjectList('active');
new ProjectList('finished');
```

```ts
// src/components/project-input.ts
import Cmp from './base-component.js';
import * as Validation from '../util/validation.js';
import { autobind as Autobind } from '../decorators/autobind.js';
import { projectState } from '../state/project-state.js';

// ProjectInput Class
export class ProjectInput extends Cmp<HTMLDivElement, HTMLFormElement> {
  // ... uses Validation.Validatable, Validation.validate(…), @Autobind, projectState.addProject(…)
}
```

```ts
// src/components/project-item.ts
import { Draggable } from '../models/drag-drop.js';
import { Project } from '../models/project.js';
import Component from './base-component.js';
import { autobind } from '../decorators/autobind.js';

// ProjectItem Class
export class ProjectItem extends Component<HTMLUListElement, HTMLLIElement>
  implements Draggable {
  // ...
}
```

```ts
// src/components/project-list.ts
import { DragTarget } from '../models/drag-drop.js';
import { Project, ProjectStatus } from '../models/project.js';
import Component from './base-component.js';
import { autobind } from '../decorators/autobind.js';
import { projectState } from '../state/project-state.js';
import { ProjectItem } from './project-item.js';

// ProjectList Class
export class ProjectList extends Component<HTMLDivElement, HTMLElement>
  implements DragTarget {
  // ...
}
```

```ts
// src/state/project-state.ts
import { Project, ProjectStatus } from '../models/project.js';

// Project State Management
type Listener<T> = (items: T[]) => void;

class State<T> {
  protected listeners: Listener<T>[] = [];

  addListener(listenerFn: Listener<T>) {
    this.listeners.push(listenerFn);
  }
}

export class ProjectState extends State<Project> {
  // ...
}

export const projectState = ProjectState.getInstance();
```

```ts
// src/models/project.ts
export enum ProjectStatus {
  Active,
  Finished
}

export class Project {
  constructor(
    public id: string,
    public title: string,
    public description: string,
    public people: number,
    public status: ProjectStatus
  ) {}
}
```

```ts
// src/decorators/autobind.ts
// autobind decorator
export function autobind(_: any, _2: string, descriptor: PropertyDescriptor) {
  const originalMethod = descriptor.value;
  const adjDescriptor: PropertyDescriptor = {
    configurable: true,
    get() {
      const boundFn = originalMethod.bind(this);
      return boundFn;
    }
  };
  return adjDescriptor;
}
```

`models/drag-drop.ts` is in [§7](#export) and the top of `components/base-component.ts` in [§9](#default-exports). `util/validation.ts` has `export interface Validatable { … }` and `export function validate(validatableInput: Validatable) { … }`.

### What's left in the compiled JavaScript

- `dist` mirrors `src`: one `.js` file per `.ts` file.
- The `import`/`export` lines stay as they are (`"module": "es2015"`), with the paths you wrote.
- Imports used only as **types** are gone:

  ```js
  // dist/components/project-item.js (after the __decorate helper)
  import Component from './base-component.js';
  import { autobind } from '../decorators/autobind.js';
  export class ProjectItem extends Component {
  ```

  ```js
  // dist/components/project-list.js (after the __decorate helper)
  import { ProjectStatus } from '../models/project.js';
  import Component from './base-component.js';
  import { autobind } from '../decorators/autobind.js';
  import { projectState } from '../state/project-state.js';
  import { ProjectItem } from './project-item.js';
  export class ProjectList extends Component {
  ```

  `Draggable` and `DragTarget` (interfaces) and `Project` (only a type annotation in these two files) disappear. `ProjectStatus` stays, because `project-list.ts` uses its values (`ProjectStatus.Active`). In `project-state.js`, both `Project` and `ProjectStatus` stay: it runs `new Project(…)`.
- `dist/models/drag-drop.js` is only `export {};`, and no file imports it. The browser loads **9** files: `app.js`, `project-input.js`, `project-list.js`, `base-component.js`, `validation.js`, `autobind.js`, `project-state.js`, `project.js` and `project-item.js`.

---

## 14. Cheat Sheet

| | Namespaces | ES modules |
|---|---|---|
| What | a TypeScript feature | the official JavaScript feature |
| Group the code | `namespace App { … }` in every file | nothing: each file is a module |
| Share something | `export` inside the namespace | `export` / `export default` |
| Use another file | `/// <reference path="../models/project.ts" />` (top of the file, `.ts`) | `import { Project } from '../models/project.js';` (`.js`) |
| Scope | scripts: one global scope, one `App` object | each file has its own scope |
| A missing dependency | compiles; may crash at runtime | ❌ compile error |
| `tsconfig.json` | `"module": "amd"` + `"outFile": "./dist/bundle.js"` (TypeScript 5; deprecated in 6, removed in tsc 7) | `"module": "es2015"` (`"ESNext"` for the browser, `"NodeNext"` for Node.js), no `outFile` |
| `index.html` | `<script src="dist/bundle.js" defer>` | `<script type="module" src="dist/app.js">` |
| The browser loads | one file (`bundle.js`) | every imported `.js` file |
| Use it for | small projects, or when ES modules aren't possible | ✅ everything else: the de-facto standard |

```ts
// ===== NAMESPACES (TypeScript only) =====
// models/project.ts
namespace App {
  export class Project { /* … */ }              // export → usable in the other `namespace App` blocks
  const helper = 1;                             // no export → only in this block
}

// components/project-list.ts
/// <reference path="../models/project.ts" />   // 3 slashes, top of the file, relative path, .ts
namespace App {                                 // same name → same namespace
  new Project(/* … */);                         // compiled: new App.Project(…)
}

// ===== ES MODULES (JavaScript) =====
// exporting
export class ProjectItem { /* … */ }                       // named export
export const projectState = ProjectState.getInstance();    // the file runs once: one shared object
export default abstract class Component { /* … */ }       // default export: max. one per file

// importing
import { ProjectItem } from './project-item.js';                    // named: exact name, braces, .js
import { Project, ProjectStatus } from '../models/project.js';      // several things: commas
import Cmp from './base-component.js';                              // default: any name, no braces
// or: import Cmp, { something } from './base-component.js';        // default + named
import * as Validation from '../util/validation.js';               // everything: Validation.validate(…)
import { autobind as Autobind } from '../decorators/autobind.js';   // alias, only in this file
import type { DragTarget } from '../models/drag-drop.js';           // types only: removed from the JS
// or: import { type DragTarget } from '../models/drag-drop.js';    // one name as a type
```

| Situation | Result |
|---|---|
| A namespace member used from another namespace (without a dot) | `error TS2304: Cannot find name 'Draggable'.` |
| Unused constants inside a namespace (`noUnusedLocals`) | `error TS6133: 'prjInput' is declared but its value is never read.` |
| Only `app.js` loaded, not the other namespace files | `TypeError: Cannot read properties of undefined (reading 'Active')` |
| `outFile` with `commonjs` or `es2015` | `error TS6082: Only 'amd' and 'system' modules are supported alongside --outFile.` |
| `amd` / `outFile` in TypeScript 6 | `TS5107` / `TS5101`: deprecated (`"ignoreDeprecations": "6.0"`) |
| `amd` / `outFile` in tsc 7 | `TS5108` / `TS5102`: removed |
| A missing reference puts code too late in the bundle | no compile error; `TypeError: Cannot read properties of undefined (reading 'addListener')` |
| A class used at the top level before its code in the bundle | `error TS2449: Class 'ProjectInput' used before its declaration.` |
| An AMD bundle loaded without a loader | `ReferenceError: define is not defined` |
| A file with `import` loaded without `type="module"` | `SyntaxError: Cannot use import statement outside a module` |
| A missing ES import | `error TS2304: Cannot find name 'DragTarget'.` |
| Curly braces for a default export | `error TS2614: … has no exported member 'Component'. Did you mean to use 'import Component from …' instead?` |
| Two default exports in one file | `error TS2528: A module cannot have multiple default exports.` |
| An `import type` used as a value | `error TS1361: 'Project' cannot be used as a value because it was imported using 'import type'.` |
| A type imported without `type` (`verbatimModuleSyntax`) | `error TS1484: 'DragTarget' is a type and must be imported using a type-only import …` |
| No file extension (`NodeNext`, ES module project) | `error TS2835: Relative import paths need explicit file extensions …` |
| `namespace` with code, `enum`, parameter properties (`erasableSyntaxOnly`) | `error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.` |

**Summary:** to split code across files, TypeScript offers **namespaces** (TypeScript only: `namespace App { … }` in every file, **`export`** what other files need, **`/// <reference path="…" />`** at the top of the file that uses it, and **`outFile`** + `"module": "amd"` to bundle everything into one `bundle.js`: TypeScript 5, deprecated in 6, removed in tsc 7) and **ES modules** (JavaScript: **`export`** and **`import { … } from './file.js'`**, `"module": "es2015"`, **`<script type="module">`**, the browser loads every imported file). References only decide the **order** of the code in the bundle, so a missing one gives **no compile error, only a runtime error**, while a missing ES import is a **compile error**: that's why ES modules are the recommended standard. Variations: **`import * as X`**, **`{ a as B }`**, **`export default`** (one per file, imported with any name, no braces); a module's code **runs once**, however often it's imported; **`import type`** marks type-only imports, which disappear from the JavaScript; and a bundler still helps with **fewer requests** and older browsers.
