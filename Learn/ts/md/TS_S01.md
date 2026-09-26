# TS Section 01 — Getting Started (Quick Revision)

> Sources: my `Section-01-getting-started/` (`index.html`, `calculator.ts`, `calculator.js`, `app.css`, lecture transcript `s01`), instructor's `attachments/01-getting-started/demo-app/` (the buggy JavaScript version), `other/typescript-slides.pdf` (slides p. 1–5). Skipped lectures that are not about TypeScript: welcome, learning community, what the course covers, how to get the most out of it.

**The section:** what TypeScript is (**JavaScript + syntax for types**), why it's useful (it **catches wrong value types before the code runs**, shown with a price calculator that has a bug), and how to use it: the browser can't run `.ts` files, so we **install the TypeScript compiler** and **compile** `.ts` to `.js` with `tsc`.

---

## Table of Contents

1. [What Is TypeScript?](#1-what-is-typescript)
2. [Why Would You Use TypeScript? (the calculator demo)](#2-why-would-you-use-typescript-the-calculator-demo)
3. [Installing & Using TypeScript (compiling)](#3-installing--using-typescript-compiling)
4. [Editor & Project Setup](#4-editor--project-setup)
5. [Cheat Sheet](#5-cheat-sheet)

---

## 1. What Is TypeScript?

The official TypeScript website says: **TypeScript is JavaScript with syntax for types.**

**TypeScript is a JavaScript superset** = an **extension** to the JavaScript language:

- The **core syntax and features are the same** as JavaScript. All your JavaScript knowledge still applies.
- **Extra features are added**, all related to types.
- Most importantly: **strict and static typing**:
  - you **can't use every value type in every place**;
  - you can **define which value type you expect** in certain places.

```ts
function deriveFinalPrice(inputPrice: number) {   // ← `: number` is TypeScript, NOT JavaScript
  // ...
}

deriveFinalPrice('15');    // ❌ error in the IDE: a string is not a number
deriveFinalPrice(+'15');   // ✅ converted to a number → the error goes away
```

So TypeScript code looks almost exactly like JavaScript code. You still write JavaScript, just **enhanced with some extra type features**. That's why learning TypeScript is not difficult if you know JavaScript.

---

## 2. Why Would You Use TypeScript? (the calculator demo)

### The website

A basic website with 3 files:

| File | What it does |
|---|---|
| `index.html` | a `<form>` with **one input** (`name="price"`) and a button, a `<p id="final-price">` for the result, and `<script src="calculator.js" defer>` |
| `calculator.js` | listens to the form's `submit` event, reads the price, adds **19% tax**, shows the final price |
| `app.css` | styles |

### The bug (JavaScript version)

The instructor's `calculator.js`:

```js
function deriveFinalPrice(inputPrice) {
  const finalPrice = inputPrice + inputPrice * 0.19;
  const outputEl = document.getElementById('final-price');
  outputEl.textContent = 'Final Price: ' + finalPrice + ' €';
}

const formEl = document.querySelector('form');

formEl.addEventListener('submit', function (event) {
  event.preventDefault();
  const fd = new FormData(event.currentTarget);
  const inputPrice = fd.get('price');
  deriveFinalPrice(inputPrice);           // ❌ inputPrice is a STRING
});
```

Enter **15** → the page shows **`Final Price: 152.85 €`**. With 19% tax it should be **17.85**.

**Why:**

- In JavaScript, **every value you get from an input field is a string**. That's just how the web and JavaScript work. So `inputPrice` is `'15'`, not `15`.
- `inputPrice * 0.19` → `2.85` (`*` converts the string to a number).
- `'15' + 2.85` → **`'152.85'`**: if one side of `+` is a string (even one that looks like a number), JavaScript treats both values as strings and **concatenates** them into a longer string.

This happens with or without TypeScript. It's a JavaScript problem. The fix is to use the right value type: **convert the input to a number** before using it.

### The same code in TypeScript

The file is renamed to `calculator.ts`. The most important change is the **type annotation**:

```ts
function deriveFinalPrice(inputPrice: number) {
  //                                ^^^^^^^^ type annotation
```

**Type annotation** = one of the most important features TypeScript adds to JavaScript. **You**, the developer, **explicitly define which kind of value you want** in a certain place (here: which kind of value the `inputPrice` parameter accepts).

Now TypeScript knows that `fd.get('price')` does **not** give back a number (its type is `FormDataEntryValue` = a `string` or a `File`), so passing it gives an error right in the editor:

```
error TS2345: Argument of type 'FormDataEntryValue' is not assignable to parameter of type 'number'.
  Type 'string' is not assignable to type 'number'.
```

= the type of the value we pass is **not** the type we expect. Convert it with `+` and the error is gone:

```ts
deriveFinalPrice(+inputPrice);   // ✅ number
```

### The main benefit

TypeScript **catches certain kinds of errors earlier**: you can detect and fix this bug **without even testing the website**. That can speed up your development a lot and helps you avoid unnecessary bugs. TypeScript "screams at you" if you pass the wrong kinds of values around.

### My `calculator.ts`

```ts
function deriveFinalPrice(inputPrice: number) {
  const finalPrice = inputPrice + inputPrice * 0.19;
  const outputEl = document.getElementById('final-price');
  if (outputEl === null) return;
  outputEl.textContent = 'Final Price: ' + finalPrice + ' €';
}

const formEl = document.querySelector('form')!;

formEl.addEventListener('submit', function (event) {
  event.preventDefault();
  const fd = new FormData(event.currentTarget as HTMLFormElement);
  const inputPrice = fd.get('price');
  if (inputPrice === null)
      return;
  deriveFinalPrice(+inputPrice);
});
```

The other TypeScript bits in this file are explained step by step later in the course. For now:

| Code | Why it's there | Error without it |
|---|---|---|
| `if (outputEl === null) return;` | `getElementById` can return `null` (no element with that id) | `'outputEl' is possibly 'null'.` |
| `querySelector('form')!` | `!` tells TypeScript "this is **not** `null`, I'm sure the form exists" | `'formEl' is possibly 'null'.` |
| `event.currentTarget as HTMLFormElement` | `as` tells TypeScript "treat this value as a form element" | `Argument of type 'EventTarget \| null' is not assignable to parameter of type 'HTMLFormElement \| undefined'.` |
| `if (inputPrice === null) return;` | `fd.get('price')` returns `null` if the form has no `price` field | `'inputPrice' is possibly 'null'.` |

(I got these error messages by compiling a copy of the file without those parts.)

---

## 3. Installing & Using TypeScript (compiling)

### The big disadvantage: you can't run TypeScript code directly

A `.ts` file **does not run in the browser**. It must be **compiled**: converted from TypeScript code to **pure JavaScript code**.

```
         TypeScript Code                                     JavaScript Code
┌─────────────────────────────────────┐  compilation  ┌─────────────────────────────┐
│ function calculate(input: number) { │ ────────────▶ │ function calculate(input) { │
│   return input + 10;                │     step      │   return input + 10;        │
│ }                                   │               │ }                           │
└─────────────────────────────────────┘               └─────────────────────────────┘
```

- **Exception:** runtimes with **built-in TypeScript support** (e.g. **Bun**, **Deno**), and tools for **Node.js** on the backend, can run TypeScript without an extra build step.
- To run TypeScript anywhere else (e.g. **the browser**), compile it to standard JavaScript first.

So TypeScript is not just about **writing** TypeScript code, it's also about **compiling** it.

### Installing the TypeScript compiler

The download area of the official TypeScript website explains how to install the **TypeScript compiler**, the tool that converts TypeScript code to JavaScript code.

1. Install **Node.js** (latest **LTS** version) from `nodejs.org`. It includes **npm**, the package manager.
2. Install TypeScript **globally** (usable in any project):

```bash
npm install -g typescript
```

- Same command on Windows, macOS and Linux.
- On macOS/Linux you might get a **permission error** → add `sudo` in front (`sudo npm install -g typescript`). Not needed on Windows.

Later in the course: how to add TypeScript to **individual projects**, and how to make compiling part of a **project build process**.

> **My setup:** I don't install it globally. `tsc` is a zsh alias that runs the compiler through Docker (`npm exec --package=typescript -- tsc`), because the host Node.js is v12. `tsc --version` → `Version 7.0.2`.

### Compiling a file

Open a terminal (the one inside VS Code, or the system one), `cd` into the project folder, and run `tsc` + the name of the TypeScript file:

```bash
cd Section-01-getting-started
tsc calculator.ts      # → creates calculator.js next to it
```

`tsc` = **T**ype**S**cript **C**ompiler. The command exists because TypeScript is installed.

**What changed in `calculator.js`?** It's pretty much the same code. The **TypeScript-only features were removed**, because they are not standard JavaScript and would not run in the browser (or in any other JavaScript environment):

| `calculator.ts` | `calculator.js` |
|---|---|
| `function deriveFinalPrice(inputPrice: number)` | `function deriveFinalPrice(inputPrice)` |
| `document.querySelector('form')!` | `document.querySelector('form')` |
| `new FormData(event.currentTarget as HTMLFormElement)` | `new FormData(event.currentTarget)` |
| — | `"use strict";` added at the top |

The `if (... === null) return;` checks and the `+` stay: they are normal JavaScript. `tsc` also re-formats the code (4-space indent, `if` bodies on their own line).

The **compiled `.js` file** is the one you load in the HTML, because it contains code the browser can execute:

```html
<script src="calculator.js" defer></script>
```

### Errors while compiling

If the TypeScript code has an error (e.g. remove the `+` in `deriveFinalPrice(+inputPrice)`):

- you get the error **in the editor** (very convenient: you catch it early), **and**
- you get the **same error when you compile**:

```
$ tsc calculator.ts
calculator.ts(16,20): error TS2345: Argument of type 'FormDataEntryValue' is not assignable to parameter of type 'number'.
  Type 'string' is not assignable to type 'number'.
```

Because you already see it in the editor, you can usually fix such problems **before you even start compiling**.

> **Warning!** (tested myself) By default, `tsc` **still writes the `.js` file** even when it reports an error. So the buggy JavaScript is still created. Read the `tsc` output; don't trust a `.js` file just because it exists.

For bigger projects with **many `.ts` files** you don't want to compile file by file by hand. The course shows later how to **automate** this.

---

## 4. Editor & Project Setup

- The course uses **Visual Studio Code** (`code.visualstudio.com`): free, all operating systems, and **great TypeScript support built in**. You **don't need any special extension** for this course.
- Many sections start with an **empty folder**, and we just add `.ts` files to try TypeScript features.
- Very often we **won't even compile** that code: if you do something that "makes TypeScript sad", VS Code shows the error right in the editor. The course uses this a lot.
- Some sections have a **prepared project setup**, attached to the lecture where the project starts (in the resources repo: `attachments/<section>/starting-project`).

---

## 5. Cheat Sheet

```ts
// TypeScript = JavaScript + syntax for types (a JavaScript SUPERSET)
// same core syntax & features + strict & static typing

// TYPE ANNOTATION: you define which kind of value you expect
function deriveFinalPrice(inputPrice: number) { /* ... */ }
deriveFinalPrice(inputPrice);    // ❌ TS2345: 'FormDataEntryValue' is not assignable to 'number'
deriveFinalPrice(+inputPrice);   // ✅ convert to a number first

// values from input fields are ALWAYS strings in JS
'15' + 15 * 0.19   // '152.85' → + with a string concatenates
 15  + 15 * 0.19   //  17.85

// null checks the compiler asks for (explained later in the course)
if (outputEl === null) return;               // getElementById can return null
const formEl = document.querySelector('form')!;          // ! = "not null, I'm sure"
new FormData(event.currentTarget as HTMLFormElement);    // as = "treat it as this type"
```

```bash
# the browser can't run .ts → COMPILE to .js
# (Bun and Deno have built-in TypeScript support)

npm install -g typescript     # needs Node.js (includes npm); maybe sudo on macOS/Linux
tsc calculator.ts             # → calculator.js: type features removed, "use strict" added
                              # errors show in the editor AND in tsc's output
                              # ⚠️ the .js file is still written even if there is an error
```

```html
<script src="calculator.js" defer></script>   <!-- load the COMPILED .js, never the .ts -->
```

**Summary:** TypeScript is JavaScript plus type features. With a **type annotation** like `inputPrice: number` you say which kind of value you expect, and TypeScript shows an error when you pass the wrong type (like the string from an input field), so you catch bugs before running the code. Browsers can't run `.ts` files, so you install the compiler (`npm install -g typescript`) and run `tsc file.ts` to get a `.js` file with the TypeScript-only syntax removed.
