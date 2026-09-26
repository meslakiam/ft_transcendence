# JS Section 17 — Modern JavaScript Development: Modules, Tooling and Functional JavaScript (Quick Revision)

> Sources: my `section-17-Modern-JS-Modules-Tooling/` (`script.js`, `shoppingCart.js`, `package.json`, `dist/`), instructor's `17-Modern-JS-Modules-Tooling/final/` (`script.js`, `shoppingCart.js`, `clean.js`), `theory-lectures-v2.3.pdf` (slides p. 229, 232–234, 237–238, 241–242). My `clean.js` is still the unchanged starter file, so §12 and §14 use the instructor's code.

**The section:** how real JavaScript projects are built today. We split the code into **ES6 modules** (`import`/`export`, top-level `await`), see the older ways (the **module pattern** and **CommonJS**), learn a bit of the **command line**, install packages with **npm**, bundle everything with **Parcel**, and make it work in old browsers with **Babel** and **polyfills**. The last part is about **clean code**, **declarative** code and **functional programming**, with a bad piece of code that we fix in two steps.

---

## Table of Contents

1. [An Overview of Modern JavaScript Development](#1-an-overview-of-modern-javascript-development)
2. [An Overview of Modules](#2-an-overview-of-modules)
3. [Exporting and Importing in ES6 Modules](#3-exporting-and-importing-in-es6-modules)
4. [Top-Level await (ES2022)](#4-top-level-await-es2022)
5. [The Module Pattern](#5-the-module-pattern)
6. [CommonJS Modules](#6-commonjs-modules)
7. [A Brief Introduction to the Command Line](#7-a-brief-introduction-to-the-command-line)
8. [Introduction to NPM](#8-introduction-to-npm)
9. [Bundling With Parcel and NPM Scripts](#9-bundling-with-parcel-and-npm-scripts)
10. [Configuring Babel and Polyfilling](#10-configuring-babel-and-polyfilling)
11. [Review: Writing Clean and Modern JavaScript](#11-review-writing-clean-and-modern-javascript)
12. [Let's Fix Some Bad Code: Part 1](#12-lets-fix-some-bad-code-part-1)
13. [Declarative and Functional JavaScript Principles](#13-declarative-and-functional-javascript-principles)
14. [Let's Fix Some Bad Code: Part 2](#14-lets-fix-some-bad-code-part-2)
15. [Cheat Sheet](#15-cheat-sheet)

---

## 1. An Overview of Modern JavaScript Development

Back in the day, we wrote all our code in **one script** (or a few). Today we divide the project into many **modules** that share data between them, and we also use **3rd-party packages**.

```
   DEVELOPMENT                    BUILD PROCESS                                 PRODUCTION
 ┌──────────────────┐
 │ MODULE           │      ┌────────────┐      ┌──────────────────────┐      ┌───────────────────┐
 │ MODULE           │ ───▶ │  BUNDLING  │ ───▶ │ TRANSPILING /        │ ───▶ │ JAVASCRIPT BUNDLE │
 │ 3RD-PARTY PACKAGE│      └────────────┘      │ POLYFILLING (Babel)  │      └───────────────────┘
 └──────────────────┘       join all modules   └──────────────────────┘
          ▲                 into one file       convert modern JS back to ES5
          │                                ▲
   3rd party modules               development tools
          └──────── NPM (Node Package Manager) ─────┘      tools: webpack  or  Parcel
```

**NPM** is **both a repository and a software** (the `npm` command, it comes with **Node.js**):

- It contains **open-source packages** to include **3rd-party code** in our own code (e.g. React, jQuery, Leaflet).
- It contains **development tools** that help build our applications (e.g. live-server, Parcel, Babel).

**The build process** turns our modules into one final **JavaScript bundle**:

1. **Bundling** — join all modules into **one file**. Why:
   - older browsers don't support modules at all;
   - it's better for performance to send **fewer files** to the browser;
   - the bundler also removes **unused code** and **compresses** our code.
2. **Transpiling / polyfilling** — convert all the modern JavaScript syntax and features back to **ES5**, so older browsers can run it too. This is done by **Babel**.

The bundle is what we send to **production** (the real users).

We don't do these steps by hand. We use a **build tool**:

| Tool | Notes |
|---|---|
| **webpack** | the most popular one, but needs a lot of configuration |
| **Parcel** | **zero configuration** — works out of the box. We use it in this course (§9) |

---

## 2. An Overview of Modules

**Module:**

- a **reusable piece of code** that **encapsulates implementation details**;
- usually a **standalone file**, but it doesn't have to be.

```js
import { rand } from './math.js';   // IMPORT  = a dependency of this module
const diceP1 = rand(1, 6, 2);       // ┐
const diceP2 = rand(1, 6, 2);       // ├ module code (hidden inside the module)
const scores = { diceP1, diceP2 };  // ┘
export { scores };                  // EXPORT  = the public API of this module
```

Like a class, a module has a **public API**: the things it **exports**. Other modules **import** them. The imported module is called a **dependency** of the importing one (the code can't work without it).

**Why modules?**

- **Compose software:** modules are small building blocks that we put together to build complex applications.
- **Isolate components:** modules can be developed in isolation, without thinking about the entire codebase.
- **Abstract code:** implement low-level code in modules and import these abstractions into other modules.
- **Organized code:** modules naturally lead to a more organized codebase.
- **Reuse code:** modules let us easily reuse the same code, even across multiple projects.

### Native JavaScript (ES6) modules

**ES6 modules** = modules stored in files, **exactly one module per file**.

| | ES6 module | Script |
|---|---|---|
| Top-level variables | **scoped to the module** | global |
| Default mode | **strict mode** | "sloppy" mode |
| Top-level `this` | **`undefined`** | `window` |
| Imports and exports | ✅ yes | 🚫 no |
| HTML linking | `<script type="module">` | `<script>` |
| File downloading | **asynchronous** | synchronous |

☝️ `import` and `export` **need to happen at the top level** of the file (not inside a function or an `if`). **Imports are hoisted!**

- Top-level variables are **private** to the module. The only way to share them is to **export** them.

### How ES6 modules are imported

```js
// index.js
import { rand } from './math.js';
import { showDice } from './dom.js';
const dice = rand(1, 6, 2);
showDice(dice);
```

```
                 Parsing index.js
                /                \
   Asynchronous downloading   Asynchronous downloading
          math.js                    dom.js
             │                          │
   Linking imports to         Linking imports to
     math.js exports            dom.js exports
             │                          │
     Execution math.js          Execution dom.js
                \                /
                Execution index.js
```

1. `index.js` is **parsed** (read, not executed yet). The engine finds the imports.
2. The imported modules are **downloaded asynchronously**.
3. The imports are **linked** to the exports of those modules.
4. The imported modules are **executed**.
5. Only **then** is `index.js` executed.

**Importing modules before execution:**

- Modules are **imported synchronously**: the code of `index.js` only runs after all its imports are downloaded and executed.
- This is possible thanks to **top-level ("static") imports**, which make the **imports known before execution**.
- This makes **bundling** and **dead code elimination** (removing code that is never used) possible.

**Live connection, NOT copies:** the imported `rand` is **not a copy** of the exported value. It points to the **same place in memory** as the export. If the value changes in `math.js`, `index.js` sees the new value (we prove it in §3).

---

## 3. Exporting and Importing in ES6 Modules

In the HTML, the script must be a **module**:

```html
<script type="module" defer src="script.js"></script>
```

- Module scripts are **deferred by default**, so `defer` changes nothing here.
- Modules only work through a **server** (Live Server, Parcel…). Opening `index.html` directly from the disk (`file://`) gives a **CORS error**.

### The exporting module

```js
// shoppingCart.js — exporting module
console.log('Exporting module');

export let shippingCost = 10;          // named export (written inline)
const cart = [];                       // NOT exported → private to this module

export function addToCart(product, quantity) {
  cart.push({ product, quantity });
  console.log(`${quantity} ${product} added to the cart`);
  shippingCost += quantity * 2;        // changes an exported variable
}

const totalPrice = 123;
const totalQuantity = 10;

export { totalPrice, totalQuantity as tq };   // export many at once, rename with `as`

export default addToCart;                     // ONE default export per module
```

There are **2 types of exports**:

| | Named exports | Default export |
|---|---|---|
| How | `export` in front of a declaration, or `export { a, b as c }` | `export default value` |
| How many | as many as we want | **one** per module |
| Name | the importer must use **the same name** (or rename with `as`) | **no name** — the importer chooses any name |
| Use it when | the module exports many things | the module exports **one** thing |

The instructor's default export is an anonymous function — the value is exported, not a name:

```js
export default function (product, quantity) {
  cart.push({ product, quantity });
  console.log(`${quantity} ${product} added to cart`);
}
```

⚠️ `export` must be **top-level**. Inside an `if` block or a function → **SyntaxError**.

### Way 1 — named imports

```js
// script.js — importing module
console.log('Importing module');
import { addToCart, totalPrice as price, tq } from './shoppingCart.js';

addToCart('dev book', 4);   // 4 dev book added to the cart
console.log(price, tq);     // 123 10
```

- The names in `{}` must match the **exported names**. Rename with `as` (on the export side *or* the import side).
- **Order of the logs:** `Exporting module` comes **first**, even though `console.log('Importing module')` is written above the import. **Imports are hoisted**: `shoppingCart.js` is executed before any code of `script.js`.
- The variables of a module are **scoped to it**. `console.log(cart)` in `script.js` → **ReferenceError** (`cart` is not exported).
- The `.js` extension is needed in the browser. Bundlers like Parcel also find the file without it.

### Way 2 — import everything (namespace import)

```js
import * as shoppingCart from './shoppingCart.js';

shoppingCart.addToCart('dev book', 10);
console.log(shoppingCart.totalPrice, shoppingCart.tq);   // 123 10
```

`import * as X` creates an **object** with **all the exports** as properties — it works like the **public API of a class**. (The default export is in `X.default`.)

### Way 3 — default import (+ named imports)

```js
import add, { shippingCost } from './shoppingCart.js';   // `add` = the default export, any name

console.log(shippingCost);   // 10
add('books', 4);
add('course', 5);
add('AI', 1);
console.log(shippingCost);   // 30   ← 10 + 8 + 10 + 2 — the NEW value!
```

- **Default import:** no `{}` and any name we like (`add`).
- We **can** mix default and named imports in one line, but in practice **don't mix them** — keep it simple.
- **Live connection:** `shippingCost` changed inside `shoppingCart.js`, and `script.js` sees the new value. Imports are **not copies** of the exports. The instructor shows the same with an exported array: `export const cart = []`, then after 3 `add(...)` calls, `console.log(cart)` in `script.js` shows the 3 items.
- Imported bindings are **read-only**. `shippingCost = 0` in `script.js` → **TypeError**. Only the module that exports a variable can change it.

---

## 4. Top-Level await (ES2022)

Since ES2022 we can use `await` **outside of an async function** — but **only in modules**. In a normal script it's a **SyntaxError**.

```js
// script.js — a module
console.log('Start fetching');
const res = await fetch('https://jsonplaceholder.typicode.com/posts');
const data = await res.json();
console.log(data);
console.log('Something');   // waits until the fetch is done
```

⚠️ Top-level `await` **blocks the execution of the entire module**. Useful, but use it carefully.

**A real use case** — getting the return value of an async function:

```js
const getLastPost = async function () {
  const res = await fetch('https://jsonplaceholder.typicode.com/posts');
  const data = await res.json();

  return { title: data.at(-1).title, text: data.at(-1).body };
};

const lastPost = getLastPost();
console.log(lastPost);                      // Promise {<pending>} — async functions return promises

// Not very clean
// lastPost.then(last => console.log(last));

const lastPost2 = await getLastPost();      // ✅ top-level await
console.log(lastPost2);                     // { title: '…', text: '…' }
```

**It blocks the importing module too.** If a module has a top-level `await`, every module that imports it **waits** until that `await` is done. My version, with our own country API:

```js
// shoppingCart.js
const response = await fetch('http://localhost:5000/countries/v5/names.common/portugal');
export const data = await response.json();
console.log('from shoppingCart', data.data.objects[0]);

// script.js
import { data } from './shoppingCart.js';
console.log('from script', data.data.objects[0]);   // runs only AFTER both awaits in shoppingCart.js are done
```

So one slow `fetch` at the top of a module can block the **whole application**.

---

## 5. The Module Pattern

Before ES6 modules, we built modules with an **IIFE** that **returns** the public API. Everything else stays private inside the function.

The instructor's version:

```js
const ShoppingCart2 = (function () {
  const cart = [];
  const shippingCost = 10;
  const totalPrice = 237;
  const totalQuantity = 23;

  const addToCart = function (product, quantity) {
    cart.push({ product, quantity });
    console.log(`${quantity} ${product} added to cart (shipping cost is ${shippingCost})`);
  };

  const orderStock = function (product, quantity) {
    console.log(`${quantity} ${product} ordered from supplier`);
  };

  return { addToCart, cart, totalPrice, totalQuantity };   // the public API
})();

ShoppingCart2.addToCart('apple', 4);
ShoppingCart2.addToCart('pizza', 2);
console.log(ShoppingCart2);
console.log(ShoppingCart2.shippingCost);   // undefined — private
```

- The IIFE runs **only once** and returns an object that we store in a variable.
- **Closures** (section 10) make it work: the IIFE is finished long ago, but `addToCart` still has access to `cart` and `shippingCost` — the variables of the place where it was **born**.

My version keeps the data in a `Map` and only exposes functions:

```js
const cart = (function () {
  const _cart = new Map();
  let _totalPrice = 0;

  function add(product, quantity, price) {
    if (_cart.has(product)) return false;

    _cart.set(product, { quantity, price });
    _totalPrice += price * quantity;
    return true;
  }

  function remove(product) {
    if (!_cart.has(product)) return false;
    const p = _cart.get(product);
    _totalPrice -= p.quantity * p.price;
    return true;
  }

  function addQuantity(product, quantity) {
    if (!_cart.has(product)) return false;

    const p = _cart.get(product);
    p.quantity += quantity;
    _totalPrice += p.price * quantity;
    return true;
  }

  function getTotalPrice() {
    return _totalPrice;
  }

  function getCart() {
    return new Map(_cart);   // a copy, so the caller can't change the private Map
  }

  return { add, remove, addQuantity, getTotalPrice, getCart };
})();

cart.add('book', 1, 20);
cart.add('course', 1, 10);
console.log(cart.getTotalPrice());   // 30
const m = cart.getCart();
m.delete('book');
console.log(m, cart.getCart());      // m has only 'course' — the private cart still has both
```

⚠️ **Bug in my `remove`:** it lowers the total price but never removes the product. Add `_cart.delete(product);` before `return true`.

⚠️ **`getCart` is only a shallow copy.** The new `Map` is a copy, but the `{ quantity, price }` objects inside are the **same objects**. So `cart.getCart().get('course').quantity = 99` changes the private cart (and the total price no longer matches). Use a deep copy: `return structuredClone(_cart);` (it works with Maps).

**Problems of the module pattern** (why ES6 added native modules):

- If we want **one module per file**, we need many `<script>` tags in the HTML, in the **right order**.
- All the module variables live in the **global scope**.
- We **can't bundle** them with a module bundler.

---

## 6. CommonJS Modules

Besides native ES modules and the module pattern, there are other module systems, like **AMD** and **CommonJS**. **CommonJS** is important: **Node.js** used it for almost all of its history (ES modules came to Node.js only recently). Most npm packages still use CommonJS, because npm was first made for Node.js.

```js
// Export
exports.addToCart = function (product, quantity) {
  cart.push({ product, quantity });
  console.log(`${quantity} ${product} added to cart (shipping cost is ${shippingCost})`);
};

// Import
const { addToCart } = require('./shoppingCart.js');
```

- This works in **Node.js**, **not in the browser** (`exports` and `require` don't exist there).
- Like ES modules, one file = one module.

> The instructor's file writes `export.addTocart` — it must be `exports` (with an **s**).

> **In my `package.json`** there is `"type": "commonjs"` (newer versions of `npm init` add it). It tells **Node.js** how to read `.js` files. Parcel still bundled my `import`/`export` code without problems.

---

## 7. A Brief Introduction to the Command Line

We need the terminal for npm and the build tools. In VS Code: *Terminal → New Terminal*.

| Command | What it does |
|---|---|
| `ls` | list the content of the current folder (`dir` on Windows) |
| `cd folder` | go into a folder |
| `cd ..` / `cd ../..` | go up one / two levels |
| `clear` | clear the console |
| `mkdir TEST` | create a folder |
| `touch index.html script.js` | create one or more files |
| `mv index.html ../` | move a file (here: to the parent folder) |
| `rm script.js` | delete a file |
| `rmdir TEST` | delete an **empty** folder |
| `rm -R TEST` | delete a folder **with all its content** |

Tips: **Tab** auto-completes file and folder names; **↑** shows the last commands.

---

## 8. Introduction to NPM

**Why NPM:** before, we included libraries with `<script>` tags in the HTML (or downloaded the files by hand). Problems:

- the library adds variables to the **global scope**;
- **updating** it means downloading a new version manually;
- there was **no single place** where all the packages live.

NPM solves all of this: it's a **repository** of packages + the **`npm` software** to install and manage them.

```bash
npm -v                # check that npm is installed (comes with Node.js)
npm init              # create package.json — the configuration of the project
npm install leaflet   # or: npm i leaflet
npm i lodash-es       # lodash as ES modules
npm i                 # install ALL the packages listed in package.json
```

> **On my machine** the host Node.js is too old, so `node`/`npm`/`npx` are zsh aliases that run in Docker (`node:lts`), from the project folder.

After `npm i leaflet`:

- a **`node_modules`** folder appears, with the package code (and the packages *it* depends on);
- `package.json` gets a `"dependencies"` entry;
- `package-lock.json` records the **exact versions** that were installed.

```json
{
  "name": "section17",
  "version": "1.0.0",
  "type": "commonjs",
  "scripts": {
    "start": "parcel index.html",
    "build": "parcel build index.html"
  },
  "dependencies": {
    "leaflet": "^1.9.4",
    "lodash-es": "^4.18.1"
  },
  "devDependencies": {
    "parcel": "^2.16.4"
  }
}
```

**Leaflet's main file uses CommonJS** (UMD), so in the video we **can't** import it in the browser without a module bundler (§9). (My newer Leaflet 1.9 also ships an ES module file: `dist/leaflet-src.esm.js`.)

**Lodash** = a library of useful functions for arrays, objects, functions, dates… `lodash-es` is the version written as **ES modules**, so we can import one function file directly:

```js
import cloneDeep from './node_modules/lodash-es/cloneDeep.js';

const state = {
  cart: [
    { product: 'bread', quantity: 5 },
    { product: 'pizza', quantity: 5 },
  ],
  user: { loggedIn: true },
};
const stateClone = Object.assign({}, state);   // SHALLOW copy
const stateDeepClone = cloneDeep(state);       // DEEP copy

state.user.loggedIn = false;
console.log(stateClone);       // user.loggedIn: false ⚠️ — the nested object is shared
console.log(stateDeepClone);   // user.loggedIn: true  ✅ — a real, independent copy
```

Deep-cloning a nested object by hand is hard — a good job for a library.

> **My version** imported `./node_modules/lodash-es/_addMapEntry.js`. Files that start with `_` are lodash's **private helpers** (marked `@private`), not part of its public API. It only does `map.set(pair[0], pair[1]); return map;` — it returns the map, so `.set(...).set(...)` can be chained after it.

**Never** copy or commit `node_modules` — it's huge, and `npm i` rebuilds it from `package.json`. (My repo's `.gitignore` already ignores `node_modules/`.)

---

## 9. Bundling With Parcel and NPM Scripts

Parcel is a **build tool** — a **dev dependency**: a tool to *build* the app, not code that ends up *in* the app.

```bash
npm i parcel --save-dev     # → "devDependencies" in package.json
npx parcel index.html       # npx runs the LOCAL parcel from node_modules
```

- The entry point is `index.html` (where `script.js` is included).
- Parcel starts a **dev server** at **`http://localhost:1234`** and puts the bundle in a **`dist`** folder.
- Now we can import packages by **name**, no path — Parcel finds them in `node_modules`. It also understands **CommonJS** packages like Leaflet.

```js
import { cloneDeep } from 'lodash-es';
```

⚠️ **Bug in the instructor's final code:** `import cloneDeep from 'lodash-es'` imports the **default** export of `lodash-es`, which is the **whole lodash** function `_`, not `cloneDeep`. `_(state)` returns a lodash wrapper object, not a clone. Use the named import `{ cloneDeep }` (or the file `'lodash-es/cloneDeep'`).

### Hot Module Replacement (HMR)

```js
if (module.hot) {
  module.hot.accept();
}
```

When we change a file, Parcel injects the new code **without reloading the page** — the **state is kept** (e.g. the cart keeps its items). `module` only exists in Parcel, not in the browser, so this code must be inside the `if`.

### NPM scripts

We can't write `parcel index.html` alone in the terminal (only global packages work like that). **npx** or **npm scripts** are the way to run local packages:

```json
"scripts": {
  "start": "parcel index.html",
  "build": "parcel build index.html"
}
```

```bash
npm run start      # or just: npm start  → development (dev server + HMR)
npm run build      # → final bundle for production
```

`npm run build` makes the bundle ready to deploy: **compressed**, **dead code removed**, and a **hash** in the file names (so browsers don't use an old cached file).

**Global vs local install:** `npm i parcel -g` installs a tool **globally** (usable in every folder). Prefer **local** installs with npx or npm scripts, so each project keeps its own, up-to-date version.

**What my `npm run build` produced** (`dist/workspace.a02f448e.js`, about 1 KB):

```js
let e, t;
let o = ((e = new Map()), (t = 0), { add: function (o, n, a) { … }, … });  // IIFE inlined, short names
…
(a.set('hello', 'world'), a).set('aa', 'aaa').set('zz', 'aaa')   // _addMapEntry inlined — the rest of lodash is gone
…
console.log('object');                                              // was: console.log(typeof test)
```

- Variable names shortened, spaces removed (minified). `dist/index.html` is minified too and points to the hashed file.
- From lodash, **only the used code** is kept — dead code elimination.
- `typeof []` is always `'object'`, so Parcel wrote the result directly.
- `let` stayed `let` → the code was **not** converted to ES5 (§10).
- The bigger `workspace.3c14d121.js` (31 KB) comes from the dev server: not minified, and with the HMR code inside.

### Parcel 1 (course) vs Parcel 2 (mine: 2.16.4)

| | Parcel 1 (video) | Parcel 2 |
|---|---|---|
| Script tag | the instructor removed `type="module"` | **keep `type="module"`**, or the error is *"Browser scripts cannot have imports or exports"* |
| `"main"` in `package.json` | no problem | Parcel 2 reads it as a **library output** → the build fails. Remove it (mine has none) |
| Transpiling | **Babel**, automatically, to ES5 | **SWC**, for the browsers in `"browserslist"` (in `package.json`). Mine has none → modern output |
| Cache folder | `.cache` | `.parcel-cache` |

> **Good practice:** `dist/` and `.parcel-cache/` are generated — add them to `.gitignore` like `node_modules/`.

---

## 10. Configuring Babel and Polyfilling

**Babel** is a JavaScript **compiler**: it **transpiles** modern code back to **ES5**, so old browsers (e.g. Internet Explorer) can run it.

- Babel works with **plugins** (one per feature, e.g. arrow functions) and **presets** (a bundle of plugins).
- **`@babel/preset-env`** = all the **final** ES features (stage 4 — part of the language). Experimental features are **not** included — e.g. private class fields were not final when the video was made, so `#greeting` stayed as it was.
- Parcel 1 used Babel **automatically**, with no configuration.

Test code from the instructor:

```js
class Person {
  #greeting = 'Hey';
  constructor(name) {
    this.name = name;
    console.log(`${this.#greeting}, ${this.name}`);
  }
}
const jonas = new Person('Jonas');

console.log('Jonas' ?? null);
console.log(cart.find(el => el.quantity >= 2));
Promise.resolve('TEST').then(x => console.log(x));
```

In the bundle: arrow functions → regular functions, `const` → `var`, `??` → a ternary check…

### Transpiling vs polyfilling

Babel can only transpile **ES6+ syntax** (arrow functions, classes, `const`, spread…). **New features** like `Array.prototype.find` or `Promise` **can't be transpiled** — they aren't syntax, they are functions that simply don't exist in old browsers. `cart.find(...)` stays `cart.find(...)` in the bundle.

**Polyfilling** = **recreating** the missing function (e.g. adding `find` to `Array.prototype`), so it exists in every browser.

```bash
npm i core-js regenerator-runtime
```

```js
import 'core-js/stable';                   // polyfill EVERYTHING
// import 'core-js/stable/array/find';     // or only what we use → smaller bundle
// import 'core-js/stable/promise';

// Polyfilling async functions
import 'regenerator-runtime/runtime';
```

- `core-js/stable` polyfills **all** the features, even the ones we don't use → a **bigger bundle**. Cherry-picking makes it smaller, but it's more work.
- **`regenerator-runtime`** is needed to polyfill **async functions**.

> **In my project** I didn't install `core-js` or `regenerator-runtime`, and Parcel 2 kept modern code (§9). For old browsers: add a `"browserslist"` to `package.json` and the polyfill imports above.

---

## 11. Review: Writing Clean and Modern JavaScript

From the slides — a summary of the good practices of the whole course.

**Readable code**

- Write code so that **others** can understand it.
- Write code so that **you** can understand it in 1 year.
- Avoid too "clever" and overcomplicated solutions.
- Use **descriptive variable names**: *what they contain*.
- Use **descriptive function names**: *what they do*.

**General**

- Use the **DRY** principle (refactor your code).
- **Don't pollute the global namespace**, encapsulate instead.
- **Don't use `var`**.
- Use **strong type checks** (`===` and `!==`).

**Functions**

- Generally, functions should do **only one thing**.
- Don't use **more than 3** function parameters.
- Use **default parameters** whenever possible.
- Generally, **return the same data type** as received.
- Use **arrow functions** when they make code more readable.

**OOP**

- Use **ES6 classes**.
- **Encapsulate** data and **don't mutate it from outside** the class.
- Implement **method chaining**.
- **Do not use arrow functions as methods** (in regular objects) — they don't get their own `this`.

**Avoid nested code**

- Use **early return** (guard clauses).
- Use the **ternary** (conditional) or **logical operators** instead of `if`.
- Use **multiple `if`** instead of `if`/`else if`.
- **Avoid `for` loops**, use **array methods** instead.
- Avoid **callback-based** asynchronous APIs.

**Asynchronous code**

- Consume promises with **async/await** for the best readability.
- Whenever possible, run promises **in parallel** (`Promise.all`).
- **Handle errors** and promise rejections.

---

## 12. Let's Fix Some Bad Code: Part 1

The starter `clean.js` works, but it's bad code. Part of it:

```js
var limits = {
  jonas: 1500,
  matilda: 100,
};

var add = function (value, description, user) {
  if (!user) user = 'jonas';
  user = user.toLowerCase();

  var lim;
  if (limits[user]) {
    lim = limits[user];
  } else {
    lim = 0;
  }

  if (value <= lim) {
    budget.push({ value: -value, description: description, user: user });
  }
};
```

What's wrong, and the fix:

| Problem | Fix |
|---|---|
| `var` everywhere | `const` (or `let` when it must change) + `'use strict'` |
| Names that say nothing: `limits`, `add`, `check`, `bigExpenses`, `el`, `lim` | `spendingLimits`, `addExpense`, `checkExpenses`, `logBigExpenses`, `entry`, `bigLimit` |
| The same 6-line `if`/`else` to get the limit, in 2 places (not DRY) | one helper, `getLimit`, with **optional chaining** + **nullish coalescing** |
| `if (!user) user = 'jonas'` | **default parameter** `user = 'jonas'` |
| `{ description: description, user: user }` | **enhanced object literal** `{ description, user }` |
| `+ ' / '` string building | **template literal** + **ternary** |

The code after Part 1 (rebuilt from the commented-out lines in the instructor's final `clean.js`):

```js
'use strict';

const budget = [
  { value: 250, description: 'Sold old TV 📺', user: 'jonas' },
  // … same entries …
];

const spendingLimits = {
  jonas: 1500,
  matilda: 100,
};

const getLimit = user => spendingLimits?.[user] ?? 0;

const addExpense = function (value, description, user = 'jonas') {
  user = user.toLowerCase();

  if (value <= getLimit(user)) {
    budget.push({ value: -value, description, user });
  }
};
addExpense(10, 'Pizza 🍕');
addExpense(100, 'Going to movies 🍿', 'Matilda');
addExpense(200, 'Stuff', 'Jay');   // Jay has no limit → 0 → not added

const checkExpenses = function () {
  for (const entry of budget)
    if (entry.value < -getLimit(entry.user)) entry.flag = 'limit';
};
checkExpenses();

const logBigExpenses = function (bigLimit) {
  let output = '';
  for (const entry of budget)
    output += entry.value <= -bigLimit ? `${entry.description.slice(-2)} / ` : ''; // Emojis are 2 chars
  output = output.slice(0, -2); // Remove last '/ '
  console.log(output);
};
logBigExpenses(1000);
```

It's much easier to read now, but it still **mutates** `budget` from inside the functions — Part 2 (§14) fixes that.

---

## 13. Declarative and Functional JavaScript Principles

### Imperative vs declarative code

Two fundamentally different ways of writing code (**paradigms**):

| Imperative | Declarative |
|---|---|
| The programmer explains **"HOW to do things"** | The programmer tells **"WHAT to do"** |
| We explain to the computer **every single step** it has to follow to get a result | We simply **describe** the way the computer should achieve the result |
| | The HOW (step-by-step instructions) gets **abstracted away** |
| Example: a **step-by-step recipe** of a cake | Example: a **description** of a cake |

```js
// IMPERATIVE
const arr = [2, 4, 6, 8];
const doubled = [];
for (let i = 0; i < arr.length; i++)
  doubled[i] = arr[i] * 2;
```

```js
// DECLARATIVE
const arr = [2, 4, 6, 8];
const doubled = arr.map(n => n * 2);
```

With `map`, we don't manage a counter, the length or an empty array — we only say *what* each element becomes.

### Functional programming (FP)

- A **declarative** programming paradigm.
- Based on the idea of writing software by combining many **pure functions**, avoiding **side effects** and **mutating** data.

Key words:

- **Side effect:** modification (mutation) of any data **outside** of the function — mutating external variables, logging to the console, writing to the DOM, etc.
- **Pure function:** a function **without side effects**. It does not depend on external variables. **Given the same inputs, it always returns the same outputs.**
- **Immutability:** state (data) is **never** modified! Instead, the state is **copied**, and the copy is mutated and returned.
- **Examples:** React and Redux are built on these ideas.

**Functional programming techniques**

- Try to **avoid data mutations**.
- Use built-in methods that **don't produce side effects**.
- Do data transformations with methods like **`.map()`, `.filter()` and `.reduce()`**.
- Try to avoid side effects in functions — of course, this is **not always possible**!

**Declarative syntax**

- Use array and object **destructuring**.
- Use the **spread operator** (`...`).
- Use the **ternary** (conditional) operator.
- Use **template literals**.

We don't have to go 100% functional — mixing OOP and FP ideas is normal. Use these principles where they make the code better.

---

## 14. Let's Fix Some Bad Code: Part 2

Now we make the code **functional**: immutable data, pure functions, and array methods instead of loops. The instructor's final `clean.js`:

```js
'use strict';

const budget = Object.freeze([
  { value: 250, description: 'Sold old TV 📺', user: 'jonas' },
  { value: -45, description: 'Groceries 🥑', user: 'jonas' },
  { value: 3500, description: 'Monthly salary 👩‍💻', user: 'jonas' },
  { value: 300, description: 'Freelancing 👩‍💻', user: 'jonas' },
  { value: -1100, description: 'New iPhone 📱', user: 'jonas' },
  { value: -20, description: 'Candy 🍭', user: 'matilda' },
  { value: -125, description: 'Toys 🚂', user: 'matilda' },
  { value: -1800, description: 'New Laptop 💻', user: 'jonas' },
]);

const spendingLimits = Object.freeze({
  jonas: 1500,
  matilda: 100,
});

const getLimit = (limits, user) => limits?.[user] ?? 0;

// Pure function :D
const addExpense = function (state, limits, value, description, user = 'jonas') {
  const cleanUser = user.toLowerCase();

  return value <= getLimit(limits, cleanUser)
    ? [...state, { value: -value, description, user: cleanUser }]
    : state;
};

const newBudget1 = addExpense(budget, spendingLimits, 10, 'Pizza 🍕');
const newBudget2 = addExpense(newBudget1, spendingLimits, 100, 'Going to movies 🍿', 'Matilda');
const newBudget3 = addExpense(newBudget2, spendingLimits, 200, 'Stuff', 'Jay');

const checkExpenses = (state, limits) =>
  state.map(entry =>
    entry.value < -getLimit(limits, entry.user)
      ? { ...entry, flag: 'limit' }
      : entry
  );

const finalBudget = checkExpenses(newBudget3, spendingLimits);
console.log(finalBudget);   // New Laptop 💻 and Toys 🚂 get flag: 'limit'

// Impure
const logBigExpenses = function (state, bigLimit) {
  const bigExpenses = state
    .filter(entry => entry.value <= -bigLimit)
    .map(entry => entry.description.slice(-2))
    .join(' / ');

  console.log(bigExpenses);
};

logBigExpenses(finalBudget, 500);   // 📱 / 💻
```

### What changed

**1. Immutability with `Object.freeze`**

- `Object.freeze(obj)` makes an object (or array) **immutable**: no adding, changing or deleting properties.
- `spendingLimits.jay = 200;` → does nothing. In **strict mode** (this file) it throws a **TypeError**; in sloppy mode it fails silently.
- `budget.push(...)` on the frozen array → **TypeError**. So `addExpense` **can't** mutate `budget` any more — it must return a **new** array.
- ⚠️ `Object.freeze` is **shallow**: it only freezes the **first level**. `budget[0].value = 10000` still works, because the objects inside the array are not frozen.

**2. `addExpense` is now a pure function**

- It gets **everything it needs as parameters** (`state`, `limits`) instead of reading the global `budget` and `spendingLimits`.
- It **doesn't mutate** anything: it returns a **new array** (`[...state, newEntry]`) or the **same** `state` if the expense is over the limit.
- It doesn't even change its own parameter: `const cleanUser = user.toLowerCase()` instead of `user = user.toLowerCase()`.
- Each call gives a **new state**: `budget` → `newBudget1` → `newBudget2` → `newBudget3`. The old versions never change.
- It has 5 parameters — more than the 3 from §11. Real FP fixes long parameter lists with techniques like **currying** and **composing** (not covered in the course).

**3. `checkExpenses` uses `map` instead of mutating in a loop**

- Before: `entry.flag = 'limit'` changed the objects inside `budget`.
- Now: `map` returns a **new array**. For flagged entries it creates a **new object** with spread: `{ ...entry, flag: 'limit' }`. The other entries are kept as they are.

**4. `logBigExpenses` uses `filter` + `map` + `join`**

- `filter` keeps the big expenses → `map` takes the emoji → `join(' / ')` puts the separator only **between** items. No `output.slice(0, -2)` hack.
- A `reduce` version was also tried: ``.reduce((str, cur) => `${str} / ${cur.description.slice(-2)}`, '')`` — but it gives a **leading** `" / "`. `join` is cleaner.
- This function is still **impure** — `console.log` is a side effect. That's fine: some side effects (logging, writing to the DOM) are always needed. Keep them in few, clear places.

---

## 15. Cheat Sheet

```js
// ES6 MODULES  <script type="module" src="script.js">  (deferred by default, needs a server)
// module: top-level vars scoped to module · strict mode · top-level this = undefined · async download

// EXPORT (top level only)
export const cart = [];                        // named, inline
export { totalPrice, totalQuantity as tq };    // named, many + rename
export default function (product, qty) {}      // ONE default per module

// IMPORT (hoisted — imported modules run FIRST)
import { addToCart, totalPrice as price } from './shoppingCart.js';
import * as ShoppingCart from './shoppingCart.js';   // ShoppingCart.addToCart(), .default
import add, { cart } from './shoppingCart.js';       // default (any name) + named — better not mix
// imports = LIVE connections, not copies · read-only in the importing module

// TOP-LEVEL AWAIT (ES2022, modules only) — blocks this module AND the modules that import it
const data = await (await fetch(url)).json();

// MODULE PATTERN (before ES6) — IIFE + closures
const Cart = (function () {
  const items = [];                          // private
  const add = item => items.push(item);
  return { add };                            // public API
})();

// COMMONJS (Node.js, not the browser)
exports.addToCart = function () {};
const { addToCart } = require('./shoppingCart.js');

// NPM
// npm init · npm i leaflet · npm i parcel --save-dev · npm i (all from package.json)
// never commit node_modules (also ignore dist/ and .parcel-cache/)
import { cloneDeep } from 'lodash-es';       // NOT `import cloneDeep from 'lodash-es'` (that's all of lodash)

// PARCEL
// npx parcel index.html  → dev server :1234 + dist/
// "scripts": { "start": "parcel index.html", "build": "parcel build index.html" }
// npm start · npm run build → minified, dead code removed, hashed file names
if (module.hot) module.hot.accept();         // HMR: update without reload, state kept
// Parcel 2: keep type="module", no "main" in package.json, SWC + browserslist instead of Babel

// BABEL + POLYFILLS
// transpiling = SYNTAX (arrow, const, class, ??) → ES5
// polyfilling = FEATURES (Array.prototype.find, Promise) → recreate them
import 'core-js/stable';                     // or 'core-js/stable/array/find'
import 'regenerator-runtime/runtime';        // async functions

// CLEAN CODE
// descriptive names · DRY · no var · === · ≤ 3 params · default params · one job per function
// guard clauses · ternary/logical ops · array methods > for loops · async/await · Promise.all

// DECLARATIVE + FUNCTIONAL
const doubled = arr.map(n => n * 2);         // WHAT, not HOW
const limits = Object.freeze({ jonas: 1500 });   // immutable — but only 1 level deep
const addExpense = (state, value) => [...state, { value }];   // pure: new array, no mutation
const flagged = state.map(e => (e.value < -100 ? { ...e, flag: 'limit' } : e));
const text = state.filter(e => e.value < -500).map(e => e.description).join(' / ');
// side effects (console.log, DOM) can't be avoided — keep them in few places
```

**Summary:** split code into ES6 modules (`import`/`export`, live connections, one module per file), install packages and tools with npm, and let Parcel bundle, minify and (with Babel/polyfills) convert the code for old browsers. Write clean, declarative code: descriptive names, small functions, array methods, and — from functional programming — pure functions that return new data instead of mutating it.
