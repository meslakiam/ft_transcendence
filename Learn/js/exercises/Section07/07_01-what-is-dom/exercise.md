# 07.01 — What is the DOM?: Recipe page inspector

> **Main topic:** the DOM as a tree of node objects built from the HTML, `document` as the entry point, and the DOM as a Web API (not part of JavaScript) — [JS_S07.md §1](../../../md/JS_S07.md#1-what-is-the-dom)
> **Also uses:** `querySelector` / `querySelectorAll` (S07 §2), `children` and `parentElement` (S13 §9), `while` loop (S03 §18)
> **Time:** ~45 min · **Run:** open `index.html` by **double-clicking** it (not Live Server) → console, then `node script.js` in a terminal

## Goal

You inspect a recipe page from JavaScript. You draw its DOM tree, find elements and see that each one is an object, walk the tree down and up, and prove 2 facts from the lesson: the DOM is **not** the HTML file, and the DOM is **not** part of JavaScript.

## Revise first (10 min)

- [S07 §1 What is the DOM?](../../../md/JS_S07.md#1-what-is-the-dom): the tree, nodes, `document`, and the ⚠️ note about Web APIs.
- [S13 §1 How the DOM Really Works](../../../md/JS_S13.md#1-how-the-dom-really-works) and [S13 §9 DOM Traversing](../../../md/JS_S13.md#9-dom-traversing): `children`, `parentElement`.
- [S08 §2](../../../md/JS_S08.md#2-the-javascript-engine--runtime): the JS runtime = engine + Web APIs.

## Starting point

- `index.html`: a recipe page: a `header`, a `main` with 2 `section`s (a `ul` of ingredients, an `ol` of steps, the last step has the class `.step-final`), and a `footer`. It loads `script.js` with `defer`.
- `style.css`: finished.
- `script.js`: the start of a tree to complete (Task 1), and one `// TODO Task N` marker per task.

**Why not Live Server?** Live Server adds its own `<script>` at the end of `<body>` to reload the page. That extra element would change your Task 4 result.

## Tasks

### Task 1 — Draw the tree

Read `index.html` and complete the tree in the comment of `script.js`, in the same style as the lesson, down to every `<li>`. Show the classes of the elements that have one (`<header.site-header>`, `<section.ingredients>`…).

Then open DevTools → **Elements** and compare: is your tree the same as the one the browser shows?

### Task 2 — `document`, the entry point

Log these 3 lines. The title comes from `document.title`; the heading comes from the page:

```
typeof document: object
Title: Lemon Tagine — Souk Kitchen
First h2: Ingredients
```

Answer in a comment: why does `document.querySelector('h2')` give **Ingredients** and not **Steps**?

### Task 3 — Every element is an object

1. Select the `h1` and store it in a `const`. Log its type.
2. Count the `section` elements and the `li` elements with `querySelectorAll(…).length`.

```
typeof h1: object
Sections: 2 · list items: 7
```

In a comment: the `li` count includes both lists. Why?

### Task 4 — Walk the tree

Every element has a `tagName` property: its tag in upper case (`'LI'`, `'BODY'`…).

1. **Down:** loop over `document.body.children` (it has `length` and indexes, like an array), `push` each `tagName` into an array, and log it joined:

```
Body children: HEADER, MAIN, FOOTER
```

2. **Up:** start at `.step-final`. With a `while` loop, `push` the `tagName` of the current element, then move to its `parentElement`, until there is no parent anymore. Log:

```
Path: LI < OL < SECTION < MAIN < BODY < HTML
```

Write in a comment: what is the `parentElement` of `<html>`? How did your loop know when to stop?

### Task 5 — The DOM is not the HTML file

1. Change the text of the `h1` to `🍋 Lemon Tagine (serves 4)`. The page shows the new title.
2. Press **Ctrl + U** (view page source). Then look at the **Elements** tab.
3. Write in a comment: which one shows `(serves 4)`, and why? What did JavaScript really change?

### Task 6 — The DOM is not JavaScript

Open a terminal in this folder and run `node script.js`.

1. Write in a comment what the first line prints, and the error that comes right after (type and message).
2. Explain: Node.js runs the same JavaScript engine as Chrome (V8). So why is `document` missing?
3. In the **browser** console, type `typeof setTimeout` and `typeof fetch`. Where do these come from, JavaScript or the browser? (See S08 §2.)

## Rules

- Tasks 2–5: every value comes from the page through `document`. Don't type `Ingredients`, `7`, `HEADER`…
- Task 4: loops (`for` and `while`), no array methods except `push` and `join`.
- Don't change `index.html`.

## Expected result

**Browser console** (double-click `index.html`):

```
typeof document: object
Title: Lemon Tagine — Souk Kitchen
First h2: Ingredients
typeof h1: object
Sections: 2 · list items: 7
Body children: HEADER, MAIN, FOOTER
Path: LI < OL < SECTION < MAIN < BODY < HTML
```

**Page:** the title reads `🍋 Lemon Tagine (serves 4)`.

**Terminal** (`node script.js`): the first line prints `typeof document: undefined` (`typeof` never throws), then the next line stops with `ReferenceError: document is not defined`.

## Done when

- [ ] Task 1: the full tree, checked against the Elements tab
- [ ] Task 2: 3 lines from `document`, and the "why Ingredients" answer
- [ ] Task 3: `typeof h1`, the 2 counts, and why both lists count
- [ ] Task 4: children down, path up, and when the loop stops
- [ ] Task 5: the source vs Elements answer
- [ ] Task 6: the Node error, and where `document`, `setTimeout` and `fetch` come from
- [ ] Rules: no typed values

## Bonus (optional)

Remove the closing `</li>` of the first ingredient in `index.html` (on a copy!), reload, and look at the Elements tab. The browser fixed your HTML while building the DOM. Then try `document.body.childNodes.length` vs `document.body.children.length` in the console and explain the difference (S13 §9: text nodes).

## Hints

<details><summary>Task 2</summary>

`querySelector` returns the **first** element that matches, in the order of the document, from top to bottom.

</details>

<details><summary>Task 3</summary>

`querySelectorAll('li')` searches the whole page, whatever the parent.

</details>

<details><summary>Task 4</summary>

`document.body.children[i].tagName`. For the path: `let el = document.querySelector('.step-final');` then `while (el) { …; el = el.parentElement; }`. When `el` becomes `null`, the condition is falsy.

</details>

<details><summary>Task 5</summary>

The page source is the file the server sent. The Elements tab shows the **DOM**, the live tree the browser built from that file, which JavaScript can change.

</details>

<details><summary>Task 6</summary>

The DOM belongs to the **Web APIs** that the browser gives to the engine. Node.js gives other APIs (files, network…), not the DOM ([S07 §1](../../../md/JS_S07.md#1-what-is-the-dom)).

</details>
