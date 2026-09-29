# 13.01 — How the DOM really works: the DOM family tree

> **Main topic:** the DOM is an API made of **node types that inherit from each other**: `EventTarget` → `Node` (and `Window`) → `Element` / `Text` / `Comment` / `Document` → `HTMLElement` → one type per tag (`HTMLButtonElement`...); that's why every element has `addEventListener`, `cloneNode` and `closest`; the DOM is a **Web API**, not part of JavaScript — [JS_S13.md §1](../../../md/JS_S13.md#1-how-the-dom-really-works)
> **Also uses:** `childNodes` / `children` (S13 §9, a first look), `forEach` (S11 §3), `typeof` (S02 §5)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console

## Goal

Look behind the elements of a small café page: which type each one is, which "family" it belongs to, and which methods it gets from which level of the chain.

## Revise first (10 min)

- [S13 §1 How the DOM Really Works](../../../md/JS_S13.md#1-how-the-dom-really-works): the diagram, and what each level brings.

## Starting point

- `index.html` / `style.css`: finished. An `<h1>`, a `<p class="intro">` that holds text **and an HTML comment**, a `<div>` and a `<button>`.
- `script.js`: the 4 elements selected, a `methods` array of 4 method names, and one `// TODO Task N` marker per task.

`x.constructor.name` gives the name of the type an object was made from (S14 explains how). Here it's just a way to read the type.

## Tasks

### Task 1 — One type per element

Log the type name of `btn`, `box`, `title`, `document` and `window`:

```
btn: HTMLButtonElement · box: HTMLDivElement · title: HTMLHeadingElement · document: HTMLDocument · window: Window
```

### Task 2 — Not only elements

Log how many `childNodes` and how many `children` the `.intro` paragraph has, then the type name of each child node:

```
intro: 3 childNodes · 0 children
Text, Comment, Text
```

Why 0 children? Keep the Text node and the Comment node in 2 variables (`textNode`, `commentNode`) for Task 3.

### Task 3 — Who has which method?

For each of `window`, `document`, `btn`, `textNode`, `commentNode`: check each name of `methods` with `typeof obj[name] === 'function'`, and log ✅ or ❌:

```
window: addEventListener ✅ · cloneNode ❌ · closest ❌ · querySelector ❌
document: addEventListener ✅ · cloneNode ✅ · closest ❌ · querySelector ✅
btn: addEventListener ✅ · cloneNode ✅ · closest ✅ · querySelector ✅
textNode: addEventListener ✅ · cloneNode ✅ · closest ❌ · querySelector ❌
commentNode: addEventListener ✅ · cloneNode ✅ · closest ❌ · querySelector ❌
```

Using the diagram, explain in a comment:

1. Why does **everything** have `addEventListener`?
2. Why does `window` have no `cloneNode`?
3. Why does a text node have `cloneNode` but no `closest`?

### Task 4 — The chain of a `<button>`

In a comment, write the chain of a `<button>` from the top (`EventTarget`) down to `HTMLButtonElement`, and next to each level one method or property it brings (from the lesson). Then check one: log `btn.textContent` (from `Node`) and `btn.classList` (from `Element`).

### Task 5 — The DOM is not JavaScript

Run the script **outside** the browser: `node script.js`. Read the error. In a comment: what does it prove about the DOM?

## Rules

- Task 3: a loop over the objects and the `methods` array: no 20 typed `console.log` lines.
- Don't change `index.html`.

## Expected result

```
btn: HTMLButtonElement · box: HTMLDivElement · title: HTMLHeadingElement · document: HTMLDocument · window: Window
intro: 3 childNodes · 0 children
Text, Comment, Text
window: addEventListener ✅ · cloneNode ❌ · closest ❌ · querySelector ❌
document: addEventListener ✅ · cloneNode ✅ · closest ❌ · querySelector ✅
btn: addEventListener ✅ · cloneNode ✅ · closest ✅ · querySelector ✅
textNode: addEventListener ✅ · cloneNode ✅ · closest ❌ · querySelector ❌
commentNode: addEventListener ✅ · cloneNode ✅ · closest ❌ · querySelector ❌
```

(then Task 4's `textContent` and `classList`; and in Node: `ReferenceError: document is not defined`)

## Done when

- [ ] Task 1: 5 type names
- [ ] Task 2: text and comment nodes found, "0 children" explained
- [ ] Task 3: the ✅ / ❌ table, and 3 answers from the diagram
- [ ] Task 4: the chain of a button written down
- [ ] Task 5: the Node error explained

## Bonus (optional)

`methods` has 4 names. Add `'click'` (a method of `HTMLElement`: it clicks the element from code). Who has it now? Try `btn.click()` after adding a click listener on `btn`.

## Hints

<details><summary>Task 2</summary>

`childNodes` has **every** node (text and comments too); `children` only has **elements**. The comment sits between 2 pieces of text.

</details>

<details><summary>Task 3</summary>

An array of pairs like `['window', window]` lets you log the name and test the object. Inside, `map` over `methods` to build the ✅ / ❌ parts, then `join(' · ')`.

</details>
