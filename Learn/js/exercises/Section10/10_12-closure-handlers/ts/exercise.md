# 10.12 TS — Challenge #2, Typed: Photo wall, typed

> **TS part of:** [10.12 — Challenge #2 (closures)](../exercise.md) (the same photo wall; do the JS part first)
> **Main topic:** inside the IIFE, every element is selected once with its element type and checked for `null`, so the handlers created later use narrowed, typed constants from their closure; the "nothing leaked" check of the JS part becomes a compile error (`typeof clicks` outside the IIFE); and a misspelled style property doesn't compile — [TS_S02.md §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if), [TS_S15.md §5](../../../../../ts/md/TS_S15.md#the-project-folder)
> **Also uses:** an IIFE's private scope (10.09 TS), block scope (TS_S05 §2), `dom.iterable` (TS_S03 §8), `textContent` is a `string` (08.13 TS)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page + console

## Goal

You build the photo wall again, with all the setup in one IIFE. The elements are typed and checked once, at the start; the click handlers, created afterwards and called much later, can use them without any `null` check, because TypeScript keeps the narrowed type inside the closures. A typo in a CSS property and a number written into `textContent` are caught. And the JS part's last check, "did anything leak?", is done by the compiler for you. You train combining closures with narrowing.

## Revise first (10 min)

- [TS_S02 §11 Type narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if) (`if (!el) throw …`).
- [TS_S15 §5 The project folder](../../../../../ts/md/TS_S15.md#the-project-folder): `querySelector<HTMLDivElement>`.
- [JS S10 §12 Challenge #2](../../../../md/JS_S10.md#12-challenge-2--closure-thinking).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). Its `lib` also has `dom.iterable`, so `for-of` works on `querySelectorAll` lists in TypeScript 5 too (tsc 7's `dom` already includes it: [TS_S03 §8](../../../../../ts/md/TS_S03.md#8-an-example-tsconfigjson)).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the wall of the JS part (`../style.css`): `h1.title`, `.page-clicks`, and 3 `.post` elements with a `.btn-like` and a `.likes` each. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_12-closure-handlers/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The IIFE and the title color

1. Write the IIFE. Inside it, select the title and `.page-clicks` once, with their element types, and `throw` if one is missing.
2. Write `title.style.colour = 'crimson';` once: write the error. What would the JS part have done with this line? Fix it.
3. Add the body click listener that makes the title `royalblue`. Hover over `title` inside the handler: why isn't it "possibly null" there?

### Task 2 — A private page click counter

Like the JS part: `let clicks = 0;`, and the body handler shows `Clicks on the page: <clicks>`.

### Task 3 — One private counter per post

1. Loop over `document.querySelectorAll<HTMLElement>('.post')` with `for-of`. For each post: `let likes = 0;`, its `.btn-like` and `.likes` (searched **inside** the post, with their element types, checked for `null`), and a click handler.
2. Write `likesEl.textContent = likes;` once: write the error. Fix it.
3. Reload, click Merzouga's like twice and Toubkal's once:

| Post | `.likes` |
|---|---|
| Merzouga | `2` |
| Essaouira | `0` |
| Toubkal | `1` |

and `Clicks on the page: 3`. Why does a like also count as a page click?

### Task 4 — Nothing leaked

After the IIFE, write `console.log(typeof clicks, typeof likes);` once: write the errors. In the JS part, this line logged `undefined` twice when it ran. Which check is stronger? Remove the line.

### Task 5 — Explain it

Like the JS part, in comments: how the body handler still uses `clicks` and the title, where the 3 `likes` variables live, and the closure in DevTools → Event Listeners → `[[Scopes]]`.

## Rules

- No `any`, no `as`, no `!`.
- All the code is inside one IIFE. Each element is selected once, typed and checked; handlers never call `querySelector`.
- No global variables for counters.

## Expected result

`tsc` prints nothing.

**Page:** after a reload and 2 likes on Merzouga and 1 on Toubkal: `2`, `0`, `1`, `Clicks on the page: 3`, and the title is blue (`royalblue`); before any click it's `crimson`.

## Done when

- [ ] Task 1: typed elements checked once, the `colour` error, the narrowed `title` in the handler
- [ ] Task 2: a private click counter
- [ ] Task 3: 3 like counters, the `textContent` error
- [ ] Task 4: the leak check as a compile error
- [ ] Task 5: 3 answers, and the closure in DevTools
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, make each like button toggle (`1` / `0`, `❤️ Like` / `💔 Unlike`) with one private variable per post. Which type is the best fit for it: a `number` or a `boolean`?

## Hints

<details><summary>Task 1</summary>

After `if (!title || …) throw …`, `title` is an `HTMLHeadingElement` for the rest of the IIFE. It's a `const`, so it can't become `null` later: TypeScript keeps the narrowed type in the handlers created after the check. In JavaScript, `style.colour = …` just creates a new property that the browser ignores.

</details>

<details><summary>Task 4</summary>

`clicks` and `likes` only exist inside the IIFE (and the loop body). Outside, TypeScript doesn't find the names at all, which proves nothing leaked before the code even runs.

</details>
