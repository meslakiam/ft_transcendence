# 17.04 — Top-level `await` (ES2022)

> **Main topic:** in a **module**, `await` works at the top level, outside any async function (in a normal script it's a SyntaxError); it **blocks the rest of the module**; a real use: getting the value of an async function without `.then`; a module with a top-level `await` also blocks **every module that imports it** — [JS_S17.md §4](../../../md/JS_S17.md#4-top-level-await-es2022)
> **Also uses:** `fetch` + `json` (S16 §7), async functions (S16 §17–19), `reduce` (S11 §11), modules (S17 §2–3)
> **Time:** ~30 min · **Run:** open `index.html` with **Live Server** → page + console

## Goal

Load the café menu from a JSON file with `await` right at the top of a module, get the cheapest item from an async function, and see how one slow module makes the whole app wait.

## Revise first (10 min)

- [S17 §4 Top-Level await](../../../md/JS_S17.md#4-top-level-await-es2022): the example, the ⚠️, and the "blocks the importing module too" part.

## Starting point

- `index.html`: loads `script.js` as a module; an empty `.menu` list (the CSS styles `.menu__item`).
- `menu.json`: 5 items (`name`, `price` in DH).
- `slow.js`: a `wait(seconds)` helper and a `// TODO`.
- `script.js`: the list selected, and `// TODO` markers.

`performance.now()` gives the milliseconds since the page started loading.

## Tasks

### Task 1 — `await` at the top level

Log `Start fetching`, then `await` a `fetch('menu.json')` and its `json()` **outside any function**. Log the number of items, then `Something`:

```
Start fetching
Menu items: 5
Something
```

Did `Something` wait for the file?

### Task 2 — The value of an async function

`getCheapest` (async): fetches the menu and returns `{ name, price }` of the cheapest item. Log `getCheapest()` directly, then log the result of `await getCheapest()`:

```
Promise {<pending>}
{name: 'Msemen', price: 8}
```

Which one is cleaner than `.then(...)`?

### Task 3 — Only in modules

Remove `type="module"` from the script tag for a moment and reload. Read the error. Put it back.

### Task 4 — Import the slow module

In `slow.js`: log `slow.js: warming up the kitchen…`, `await wait(3)` at the top level, export `kitchenReady = true`, log `slow.js: done`.

In `script.js`, import `kitchenReady` (at the top), and make the **first** log of `script.js` say when it started:

```
slow.js: warming up the kitchen…
slow.js: done
script.js starts after 3 s · kitchen ready: true
Start fetching
...
```

In a comment: why did `script.js` wait, even though its own code has no `wait`? What would a slow `fetch` at the top of a module do to a big app?

### Task 5 — Show the menu

Render the menu items into `.menu` (name on the left, `12 DH` on the right).

## Rules

- Tasks 1–2: no `.then`, and no async wrapper function around the top-level code.

## Expected result

```
slow.js: warming up the kitchen…
slow.js: done
script.js starts after 3 s · kitchen ready: true
Start fetching
Menu items: 5
Something
Promise {<pending>}
{name: 'Msemen', price: 8}
```

Page (after 3 s): Mint tea 12 DH, Nous-nous 14 DH, Msemen 8 DH, Harira 20 DH, Orange juice 15 DH.

## Done when

- [ ] Task 1: `await` outside a function, and it blocks the module
- [ ] Task 2: the value of an async function with top-level `await`
- [ ] Task 3: the error in a normal script
- [ ] Task 4: a slow module blocks the one that imports it
- [ ] Task 5: the menu on the page

## Bonus (optional)

Make `slow.js` fail: `await Promise.reject(new Error('Oven broken'))`. What happens to `script.js`? Can you catch it there?

## Hints

<details><summary>Task 2</summary>

Inside `getCheapest`, `reduce` can keep the item with the lower price as the accumulator.

</details>

<details><summary>Task 4</summary>

Round `performance.now() / 1000` to get whole seconds.

</details>
