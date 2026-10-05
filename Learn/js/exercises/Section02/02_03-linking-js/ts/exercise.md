# 02.03 TS — From `.ts` to `<script>`: Bus 42 stop screen, with modules

> **TS part of:** [02.03 — Linking a JS File](../exercise.md) (the same stop screen)
> **Main topic:** the page loads the **compiled** `.js`, and ES modules in TypeScript (`export`, `import … from './file.js'`, `type="module"`) — [TS_S01.md §3](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling), [TS_S14.md §7](../../../../../ts/md/TS_S14.md#7-using-es-modules)
> **Also uses:** `module` in `tsconfig.json` (TS_S14 §8), `null` & narrowing (TS_S02 §11), type aliases (TS_S02 §9), ES modules (JS S17 §2–3), `textContent` (JS S07 §2)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` with **Live Server** → console + page

## Goal

In the JS part you linked files and broke the page on purpose: wrong order, wrong place, wrong file name. Here you do the same with TypeScript. First you link the wrong file (the `.ts` one). Then you split the code into two **modules**, so the browser loads them in the right order by itself, and a missing import becomes a **compile error**. Last, you meet the one mistake `tsc` doesn't catch (a missing `.js` in an import), and the `null` that TypeScript makes you handle.

## Revise first (10 min)

- [TS_S01 §3](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling): the browser can't run `.ts`. Load the compiled `.js`.
- [TS_S14 §7 Using ES Modules](../../../../../ts/md/TS_S14.md#7-using-es-modules): `export`, `import { … } from './file.js'` (with `.js`), `type="module"`, "The browser loads the files", "Imports without a file extension?".
- [TS_S14 §8](../../../../../ts/md/TS_S14.md#8-configuring-tsconfigjson-for-es-modules): `"module": "ESNext"` for the browser.
- [JS S17 §3](../../../../md/JS_S17.md#3-exporting-and-importing-in-es6-modules): module scripts are deferred, and need a server.
- [TS_S02 §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing): `null` and narrowing with `if`.

## Starting point

- `tsconfig.json`: finished. `"module": "esnext"` keeps the `import` / `export` lines as they are in `dist/`.
- `src/app.ts`: the 4 stop values and the 3 `console.log` lines are already written (this exercise is about the files, not the logic), and one `// TODO Task N` marker per task.
- `index.html`: the stop screen, with **no** `<script>` tag yet. The marker `<!-- TODO Task 1 -->` in `<head>` shows where it goes.

Open the page with **Live Server** for the whole exercise: from Task 2 on, module scripts don't work from `file://` (the browser blocks them).

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_03-linking-js/ts
tsc            # src/*.ts → dist/*.js
```

Then reload the Live Server page. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Link the wrong file, then the right one

1. In `<head>`, add `<script defer src="src/app.ts"></script>` (the TypeScript file, on purpose). Open the page with Live Server. The console shows a red error. Write it in the Task 1 comment, and answer: why can't the browser run `src/app.ts`?
2. Run `tsc`. Change the tag to load `dist/app.js` (still `defer`). Reload: the 3 lines show.

### Task 2 — Two modules

1. Create `src/data.ts`. **Move** the type alias and the 4 constants into it, and `export` the 4 constants.
2. At the top of `src/app.ts`, import the 4 constants from `./data.js`. `app.ts` keeps only the import and the 3 `console.log` lines.
3. Remove `minutesBetween` from the import on purpose and run `tsc`. Write the error. In the JS part, the same mistake (a value that isn't there) was a runtime error. Put the import back.
4. Run `tsc` and reload, with the tag still a classic `<script defer>`. The console shows a red error. Write it down.
5. Fix the tag: `<script type="module" src="dist/app.js"></script>` (no `defer`). Reload: the 3 lines are back.
6. Open the **Network** tab and reload. Which `.js` files does the browser download, and in which order? Write it down. You load **one** file in the HTML: who asks for the other one?

### Task 3 — The trap `tsc` doesn't catch

1. In the import, change `'./data.js'` to `'./data'` (no extension). Run `tsc`: write what it says.
2. Reload. The screen and the console stay empty. Find the red line in the console and the failed request in the Network tab. Write both.
3. Answer: why didn't `tsc` find this mistake? Put `.js` back.

### Task 4 — Show it on the page: the `null` case

1. Write `setText(selector: string, text: string): void`. It finds the element with `document.querySelector`. If there's **no** element, it throws an `Error` with the message `Element not found: <selector>`. Else it sets the element's `textContent`.
2. Before you add the `if`, try `el.textContent = text;` alone and run `tsc`. Write the error (code + message).
3. Fill the screen, every number and name from the imported constants:

| Selector | Text |
|---|---|
| `.line` | `Line 42 · Central Station` |
| `.next-bus` | `7 min` |
| `.after` | `then 22 min` |

4. Test the error: call `setText('.nextbus', '7 min')` once (a typo), reload, read the red error in the console. Then undo.
5. Answer in the Task 4 comment: a module script runs after the HTML is parsed, so the elements exist. Why does TypeScript still say "possibly null"?

## Rules

- `index.html` has exactly **one** `<script>` tag at the end: `type="module"`, loading `dist/app.js`. Never a `.ts` file.
- The 4 constants live **only** in `data.ts`. `app.ts` imports them.
- Imports end with `.js`.
- No `!` and no `as` in `setText`: handle `null` with an `if`.
- Never type `22`. Compute it.

## Expected result

`index.html` loads one file: `<script type="module" src="dist/app.js"></script>`. The Network tab shows `app.js`, then `data.js`.

**Console:**

```
🚌 Line 42 — Central Station
Next bus in 7 min
The one after in 22 min
```

**Page:** the screen shows `Line 42 · Central Station`, the big `7 min`, and `then 22 min` under it.

## Done when

- [ ] Task 1: the `.ts` error is written down, and `dist/app.js` is linked
- [ ] Task 2: two modules, the missing-import error, the classic-script error, and the Network order
- [ ] Task 3: the extension trap: what `tsc` said, what the browser said, and why
- [ ] Task 4: `setText` with the `null` check, the "possibly `null`" error written down, the page filled
- [ ] Rules: one module tag, constants only in `data.ts`, `.js` in the imports

## Bonus (optional)

Move `type Minutes = number;` into `data.ts` as an **export**, and use it in `app.ts` for a new `const walkToStop: Minutes = 3;` (log `Walk to the stop: 3 min`). Import it with `import type` ([TS_S14 §11](../../../../../ts/md/TS_S14.md#11-understanding-type-imports)). Run `tsc` and look at the import line in `dist/app.js`: is `Minutes` in it? Why not?

## Hints

<details><summary>Task 1</summary>

The error depends on how the file is served. Live Server sends a `.ts` file as a **video** type (`video/mp2t`), so Chrome refuses to run it. If the browser did run it, it would stop at the first type annotation with a `SyntaxError` ([TS_S01 §3](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling)).

</details>

<details><summary>Task 2</summary>

`export const lineNumber = 42;` in `data.ts`, `import { lineNumber, … } from './data.js';` in `app.ts`: `.js`, not `.ts`, because the import line is copied as it is into `dist/app.js` ([TS_S14 §7](../../../../../ts/md/TS_S14.md#import)). A file with `import` must be loaded with `type="module"` (see the error table in [TS_S14 §14](../../../../../ts/md/TS_S14.md#14-cheat-sheet)).

</details>

<details><summary>Task 3</summary>

TypeScript doesn't change the path in an import. Read "Imports without a file extension?" in [TS_S14 §7](../../../../../ts/md/TS_S14.md#imports-without-a-file-extension). Which file does the browser ask the server for?

</details>

<details><summary>Task 4</summary>

`querySelector` returns `Element | null` ([TS_S05 §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks), the `button` example). After `if (!el) { throw … }`, TypeScript knows `el` is an `Element` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)). For question 5: does TypeScript read your `index.html`?

</details>
