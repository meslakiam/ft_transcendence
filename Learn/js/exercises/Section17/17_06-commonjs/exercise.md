# 17.06 — CommonJS modules

> **Main topic:** CommonJS is the module system **Node.js** used for most of its history (and many npm packages still use it): export with `exports.name = ...`, import with `const { name } = require('./file.js')`; one file = one module; it works in Node.js, **not** in the browser (`require` and `exports` don't exist there) — [JS_S17.md §6](../../../md/JS_S17.md#6-commonjs-modules)
> **Also uses:** destructuring (S09 §2), ES modules for comparison (S17 §3)
> **Time:** ~20 min · **Run:** in a terminal in this folder: `node main.js` (then `index.html` in Chrome for Task 4)

## Goal

Write a tiny cart module the Node.js way, run it with `node`, compare it with ES modules, and see why it can't run in the browser as it is.

## Revise first (5 min)

- [S17 §6 CommonJS Modules](../../../md/JS_S17.md#6-commonjs-modules): the export / import lines and the notes.

## Starting point

- `cart.js` and `main.js`: `// TODO` markers.
- `index.html` / `style.css`: a simple page that loads `main.js` as a normal script (for Task 4).

## Tasks

### Task 1 — Private data and exports (`cart.js`)

First line: log `cart.js loaded`. A private `cart` array and `shippingCost = 10`. Export with `exports.`:

- `addToCart(product, quantity)`: push it, add `quantity × 2` to the shipping cost, log `2 mint tea added to the cart (shipping 14 DH)`;
- `getCart()`: returns a string like `2 mint tea, 3 msemen`.

### Task 2 — Require it (`main.js`)

First line: log `main.js starts`. Then destructure the 2 functions from `require('./cart.js')`, add 2 mint teas and 3 msemen, and log the cart. Run `node main.js`:

```
main.js starts
cart.js loaded
2 mint tea added to the cart (shipping 14 DH)
3 msemen added to the cart (shipping 20 DH)
Cart: 2 mint tea, 3 msemen
```

Compare with 17.02 / 17.03: there, `Exporting module` came **before** the first line of the importing file. Here, `main.js starts` comes first. Why? (Is `require` hoisted like `import`?)

### Task 3 — Required twice?

`require('./cart.js')` a second time into another variable. Is its `getCart` the same function? Did `cart.js loaded` print twice?

```
Same object both times: true
```

### Task 4 — The browser

Open `index.html` in Chrome and read the console error. In a comment: why does it fail there, and what would you need to use this module in a browser app? (Think about S17 §9.)

## Rules

- No `import` / `export` in this exercise: CommonJS only.

## Expected result

```
main.js starts
cart.js loaded
2 mint tea added to the cart (shipping 14 DH)
3 msemen added to the cart (shipping 20 DH)
Cart: 2 mint tea, 3 msemen
Same object both times: true
```

In the browser: `Uncaught ReferenceError: require is not defined`.

## Done when

- [ ] Task 1: a CommonJS module with private data
- [ ] Task 2: `require` + destructuring, order compared with ES modules
- [ ] Task 3: a module is loaded once and cached
- [ ] Task 4: why the browser can't run it

## Bonus (optional)

Replace the 2 `exports.x = ...` lines with one `module.exports = { addToCart, getCart };`. Same result? Then try `exports = { addToCart, getCart };` instead: what breaks, and why?

## Hints

<details><summary>Task 2</summary>

`require` is a normal function call: it runs where you write it, in order, like any line.

</details>
