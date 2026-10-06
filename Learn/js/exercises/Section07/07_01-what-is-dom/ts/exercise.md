# 07.01 TS — The DOM's Types: Recipe page inspector, typed

> **TS part of:** [07.01 — What is the DOM?](../exercise.md) (the same recipe page; do the JS part first)
> **Main topic:** the DOM types TypeScript ships in `lib: ["dom"]` (`Document`, `Element`, `HTMLHeadingElement`, `HTMLCollection`, `NodeListOf<…>`): what `querySelector` gives for a tag and for a class, and the `null` at the top of the tree — [TS_S03.md §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#inferred-null-the-form-example)
> **Also uses:** narrowing with `if` / `while` (TS_S02 §11), `!` (TS_S02 §11), `?.` (TS_S02 §11), the DOM node types (JS S13 §1), Web APIs (JS S08 §2)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` by **double-clicking** it (not Live Server) → console, then `node dist/app.js` in a terminal

## Goal

You inspect the recipe page again, but this time you read the **types** TypeScript gives to every DOM value. You find out that the DOM classes of JS Section 13 (`Element`, `HTMLElement`, `HTMLHeadingElement`…) are exactly the types TypeScript uses, why `querySelector('h1')` and `querySelector('.step-final')` don't give the same type, and why `null` is how your "walk up the tree" loop stops. Last, you remove the DOM types from the project and watch `document` disappear, before the code even runs. You train reading DOM types before you use them.

## Revise first (10 min)

- [TS_S03 §3 `lib`](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows): the DOM library, and the error without it.
- [TS_S02 §11 Inferred `null`](../../../../../ts/md/TS_S02.md#inferred-null-the-form-example) and [narrowing](../../../../../ts/md/TS_S02.md#type-narrowing-with-if).
- [JS S13 §1 How the DOM Really Works](../../../../md/JS_S13.md#1-how-the-dom-really-works): the chain of node types.
- [JS S07 §1 What is the DOM?](../../../../md/JS_S07.md#1-what-is-the-dom).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`, `lib` with `"dom"`). You change `lib` in Task 5, then put it back.
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the recipe page of the JS part (`../style.css`). It loads `dist/app.js`.

**Why not Live Server?** Like the JS part: Live Server adds its own `<script>` to `<body>`, which would change your Task 3 result.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_01-what-is-dom/ts
tsc            # src/app.ts → dist/app.js
```

Double-click `index.html` and open the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `document`, the entry point

1. Hover over `document`, `document.title` and `document.querySelector('h2')`, and write the 3 types.
2. Log the 3 lines of the JS part. For the heading, first try `document.querySelector('h2').textContent` with no check: write the error. Then use `?.`.

```
typeof document: object
Title: Lemon Tagine — Souk Kitchen (TS)
First h2: Ingredients
```

### Task 2 — A tag or a class?

1. Hover over these 5 calls and write their types: `querySelector('h1')`, `querySelector('ol')`, `querySelector('.step-final')`, `querySelectorAll('li')`, `querySelectorAll('section')`.
2. Answer in a comment: why can TypeScript give `HTMLHeadingElement` for `'h1'`, but only `Element` for `'.step-final'`? (Does TypeScript read `index.html`?)
3. Find `Element` and `HTMLElement` in the chain of [JS S13 §1](../../../../md/JS_S13.md#1-how-the-dom-really-works). Which one is more specific?
4. Log the 2 lines of the JS part:

```
typeof h1: object
Sections: 2 · list items: 7
```

### Task 3 — Walk the tree

1. **Down:** hover over `document.body.children` and write its type. Loop over it, `push` each `tagName` into a `string[]`, and log:

```
Body children: HEADER, MAIN, FOOTER
```

2. **Up:** `let current = document.querySelector('.step-final');`. Hover over `current` and over `current.parentElement` (inside a check). Write a `while` loop that pushes `current.tagName` and moves to `parentElement`. Write `while (true)` first, with `current.tagName` inside: write the error. Then use a condition that ends the loop.

```
Path: LI < OL < SECTION < MAIN < BODY < HTML
```

3. Answer: which value stops the loop, and where did TypeScript show it to you **before** you ran the code?

### Task 4 — The DOM is not the HTML file

1. Change the text of the `h1` to `🍋 Lemon Tagine (serves 4)`. First without any check: write the error. Then fix it, once with an `if` and once with `!` (keep one).
2. Answer in a comment: if the `h1` were missing from the page, what would happen with your `if`, and what with `!`?
3. Like the JS part: compare the page source (**Ctrl + U**) and the **Elements** tab. Which one shows `(serves 4)`?

### Task 5 — The DOM is not JavaScript

1. In `tsconfig.json`, change `lib` to `["es2022"]` (no `"dom"`). Add `setTimeout(() => {}, 0);` and `fetch('recipe.json');` at the end of `app.ts` for a moment. Run `tsc` and write the errors: which names, which codes?
2. Answer: of the names TypeScript doesn't know anymore, which ones are part of JavaScript itself? (Hint: none.) Where do they come from?
3. Delete the 2 lines, put `"dom"` back, run `tsc`. Then run `node dist/app.js` in the terminal: write the first line and the error. TypeScript found this problem with `lib` before anything ran: how?

## Rules

- Every value comes from the page through `document`. Don't type `Ingredients`, `7`, `HEADER`…
- No `any`. No `as`.
- Task 3: loops (`for` and `while`), no array methods except `push` and `join`.
- `tsconfig.json` is back to `["es2022", "dom"]` at the end.

## Expected result

`tsc` prints nothing. **Browser console** (double-click `index.html`):

```
typeof document: object
Title: Lemon Tagine — Souk Kitchen (TS)
First h2: Ingredients
typeof h1: object
Sections: 2 · list items: 7
Body children: HEADER, MAIN, FOOTER
Path: LI < OL < SECTION < MAIN < BODY < HTML
```

**Page:** the title reads `🍋 Lemon Tagine (serves 4)`.

**Terminal** (`node dist/app.js`): `typeof document: undefined`, then `ReferenceError: document is not defined`.

## Done when

- [ ] Task 1: the 3 types, the "possibly null" error, and the 3 lines
- [ ] Task 2: the 5 types, the tag-vs-class answer, the chain of S13 §1, and the 2 lines
- [ ] Task 3: `HTMLCollection`, the 2 lines, the `while (true)` error, and the answer about `null`
- [ ] Task 4: the error, `if` vs `!`, and the source vs Elements answer
- [ ] Task 5: the errors without `"dom"`, where those names come from, and the Node error
- [ ] Rules: no typed values, no `any`, no `as`, `tsc` gives 0 errors

## Bonus (optional)

`document.body.children` is an `HTMLCollection`, and `document.querySelectorAll('li')` is a `NodeListOf<HTMLLIElement>`. Hover over `document.body.childNodes` too. Then log `childNodes.length` and `children.length` like the JS bonus, and explain with the types: which one can contain `Text` nodes ([JS S13 §1](../../../../md/JS_S13.md#1-how-the-dom-really-works))?

## Hints

<details><summary>Task 1</summary>

`querySelector` returns `null` when nothing matches ([TS_S02 §11](../../../../../ts/md/TS_S02.md#inferred-null-the-form-example)). `?.` stops at `null` and gives `undefined`; here the `h2` exists, so you get its text. `textContent` itself is a `string | null`, and a template literal accepts both.

</details>

<details><summary>Task 2</summary>

TypeScript doesn't open your HTML file. But a tag name like `'h1'` always means a heading element, whatever the page: the DOM types have a list of tags and their types. A class like `.step-final` could be on any element, so TypeScript only knows "some `Element`".

</details>

<details><summary>Task 3</summary>

`parentElement` is typed `HTMLElement | null`: the `null` is the parent of `<html>`. `while (current)` (or `!== null`) narrows `current` inside the loop ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)).

</details>

<details><summary>Task 4</summary>

`if (h1) { … }` skips the change when there's no heading. `!` promises it's there: if it's not, the line crashes at runtime ([TS_S02 §11](../../../../../ts/md/TS_S02.md#the--operator-this-is-not-null), the warning).

</details>

<details><summary>Task 5</summary>

Without `"dom"`, TypeScript only knows the JavaScript language ([TS_S03 §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)). `console`, `document`, `setTimeout` and `fetch` are given by the environment ([JS S08 §2](../../../../md/JS_S08.md#2-the-javascript-engine--runtime)). `typeof` never throws, even on a name that doesn't exist.

</details>
