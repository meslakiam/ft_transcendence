# 10.12 — Challenge #2 (closures): Photo wall

> **Main topic:** the idea behind Challenge #2: an IIFE runs once and is gone, but the event handlers created inside it keep its variables (elements, counters) in their closures, and use them much later — [JS_S10.md §12](../../../md/JS_S10.md#12-challenge-2--closure-thinking)
> **Also uses:** IIFE (S10 §9), closures (S10 §10–11), click events and `style` (S07 §3, §5), bubbling (S13 §6)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A photo wall has a title, a page click counter, and a like button on each photo. All the setup code runs **once**, inside an IIFE, and leaves nothing in the global scope. Yet every click, minutes later, still finds the right element and the right counter. You build it, check that nothing leaked, and explain why it works.

## Revise first (10 min)

- [S10 §12 Challenge #2](../../../md/JS_S10.md#12-challenge-2--closure-thinking): the code and "why it works".
- [S10 §11](../../../md/JS_S10.md#11-more-closure-examples): a function created inside a scope closes over it.

## Starting point

- `index.html`: an `h1.title`, a `.page-clicks` line, and 3 `.post` elements, each with a `.btn-like` button and a `.likes` counter. It loads `script.js` with `defer`.
- `script.js`: `'use strict';` and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — The IIFE and the title color

Write an IIFE. Inside it:
1. select the title **once** into a `const`, and make it `crimson` (inline style)
2. add a click listener on `document.body` that makes the title `royalblue`

Click anywhere: the title turns blue.

### Task 2 — A private page click counter

Inside the same IIFE, declare `let clicks = 0;` and select `.page-clicks` once. In the body click handler, add 1 and show `Clicks on the page: <clicks>`.

### Task 3 — One private counter per post

Still inside the IIFE, loop over the `.post` elements (`for-of`). In the loop body, for **each** post:
- declare `let likes = 0;`
- select this post's `.btn-like` and `.likes` (search **inside** the post, not the whole page)
- the button's click handler adds 1 to `likes` and shows it

Click Merzouga's like twice and Toubkal's once:

| Post | `.likes` |
|---|---|
| Merzouga | `2` |
| Essaouira | `0` |
| Toubkal | `1` |

and the page counter says `Clicks on the page: 3`. Write in a comment why a click on a like button **also** counts as a page click.

### Task 4 — Nothing leaked

After the IIFE, log the types of the names you used inside it:

```
typeof clicks: undefined · typeof likes: undefined
```

Also check in the console that `document.querySelector('.title').style.color` is `'royalblue'` after a click.

### Task 5 — Explain it

In a comment:
1. When the IIFE finished, its execution context left the call stack. How can the body handler still use `clicks` and the title element?
2. There are 3 `likes` variables. Where does each one live, and how does each button find its own?
3. Open DevTools → Elements → select a like button → **Event Listeners** → click → expand the handler: find the closure in `[[Scopes]]`.

## Rules

- All the code is inside **one** IIFE, except the 2 logs of Task 4.
- Each element is selected once; handlers never call `querySelector`.
- No global variables for counters.

## Expected result

**Page:** after a click anywhere, the title is blue. After 2 likes on Merzouga and 1 on Toubkal: `2`, `0`, `1`, and `Clicks on the page: 3`.

**Console:**

```
typeof clicks: undefined · typeof likes: undefined
```

## Done when

- [ ] Task 1: an IIFE, the title selected once, 2 colors
- [ ] Task 2: a private click counter
- [ ] Task 3: 3 independent like counters
- [ ] Task 4: nothing leaked
- [ ] Task 5: 3 answers, and the closure seen in DevTools

## Bonus (optional)

Make a like button **toggle**: first click likes (`1`), second click unlikes (`0`), and the button text switches between `❤️ Like` and `💔 Unlike`. Still one private variable per post, no global.

## Hints

<details><summary>Task 1</summary>

It's the shape of the challenge in [§12](../../../md/JS_S10.md#12-challenge-2--closure-thinking): the select, the first color and the listener all go inside the IIFE; the handler uses the `const` from the IIFE, it doesn't select again.

</details>

<details><summary>Task 3</summary>

`post.querySelector('.btn-like')` searches only inside that post. `let likes` inside the loop body is a new variable for every turn, and each handler is created in its own turn.

</details>

<details><summary>Task 3 (bubbling)</summary>

A click on a button also happens on all its parents, up to `<body>`: it "bubbles" ([S13 §6](../../../md/JS_S13.md#6-event-propagation-bubbling--capturing)).

</details>
