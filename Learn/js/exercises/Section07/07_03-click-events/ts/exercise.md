# 07.03 TS — Typed Event Handlers: Café cup counter, typed

> **TS part of:** [07.03 — Handling Click Events](../exercise.md) (the same cup counter; do the JS part first)
> **Main topic:** `addEventListener` checks the function you pass: its parameter must accept the **event**, so passing a call (`resetCounter()`) or a function that wants a number (`addCups`) is a compile error; and the element type decides the event type (`PointerEvent` on a button) — [TS_S05.md §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks), [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types)
> **Also uses:** `void` (TS_S02 §10), typed `querySelector` (TS_S15 §5), `textContent` takes strings (07.02 TS), `Number()` (JS S02 §13), functions are values (JS S03 §3)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page (+ console)

## Goal

You build the café's cup counter again. This time TypeScript checks every handler you give to `addEventListener`. The classic `()` bug of the JS part (the handler runs once on load, then never) becomes a compile error, and so does passing `addCups` directly, a bug the JS part only avoided because you knew it. You also see that the event a handler receives gets a more precise type when the element has one. And you meet a timing bug that no type can see. You train reading the type `addEventListener` expects.

## Revise first (10 min)

- [TS_S05 §3 Where it saves a lot: callbacks](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks): the `event` parameter is inferred.
- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types) and [`void`](../../../../../ts/md/TS_S02.md#the-void-type).
- [JS S07 §3 Handling Click Events](../../../../md/JS_S07.md#3-handling-click-events).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `GOAL` (50) and the state `let cups = 0;`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the counter of the JS part (`../style.css`): `.count`, `.message`, the buttons `.btn-add`, `.btn-remove`, `.btn-reset`, `.btn-small`, `.btn-medium`, `.btn-large`, the input `#amount` and `.btn-bulk`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_03-click-events/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The first click, and the event's type

1. Select `.btn-add` with `document.querySelector('.btn-add')!` and add a click listener with an **anonymous** arrow function that takes the event as `e` and logs `☕ +1 clicked`. Hover over `e` and write its type.
2. Change the selection to `document.querySelector<HTMLButtonElement>('.btn-add')!` and hover over `e` again. Write the new type. It's the same click: why does the element type change what TypeScript knows about the event?
3. Make it useful: the handler adds 1 to `cups` and writes it into `.count`. Answer in a comment: who calls your handler, and when?

### Task 2 — One function to update the page

1. Write `updateDisplay(): void` like the JS part: it writes `cups` into `.count`, and the message into `.message`:

| `cups` | `.message` |
|---|---|
| `0` | `No cups sold yet` |
| 1 to `GOAL − 1` | `<GOAL − cups> cups to reach today's goal` |
| `GOAL` or more | `🎉 Daily goal reached!` |

2. Write `cups` into `textContent` as a number once: write the error, then convert it.
3. Call `updateDisplay()` once on load, and in your `.btn-add` handler.

### Task 3 — A named handler, and the `()` bug

1. Write `resetCounter` as a function **expression**: it sets `cups` to `0` and calls `updateDisplay()`. Hover over it: what does it return?
2. Attach it to `.btn-reset` **with** `()`: `addEventListener('click', resetCounter())`. Run `tsc` and write the error (the last line is the important one).
3. Answer in a comment: in the JS part, this line ran with no error. What did it really do? Why can TypeScript see the bug?
4. Pass it without `()`.

### Task 4 — Remove, but not below 0

`.btn-remove` removes 1 cup, but `cups` never goes under `0`, like the JS part.

### Task 5 — Boxes: one function, 3 buttons

1. Write `addCups(n: number): void`: it adds `n` cups and updates the page.
2. Attach it **directly** to `.btn-small`: `addEventListener('click', addCups)`. Run `tsc` and write the error (look at "Types of parameters").
3. Answer in a comment: in JavaScript, what would `n` be when the user clicks, and what would `cups` become?
4. Attach the 3 box buttons with anonymous functions that call `addCups(4)`, `addCups(6)` and `addCups(12)`.

### Task 6 — Read the input at the right moment

1. Select `#amount` as an `HTMLInputElement`. Like the JS part, first read `Number(…value)` into a `const` **outside** the handler, and use it inside. Run `tsc`: what does it say? Type `40`, click **Add**: nothing is added. Write why TypeScript couldn't see this bug.
2. Fix it: read the value **inside** the handler.
3. If the amount is not a positive number, don't change `cups`, show `Enter a number of cups`. After a good amount, clear the input.

## Rules

- `cups` is the only place where the number lives. Only `updateDisplay` writes `.count`.
- Every element is selected with its real type (`HTMLButtonElement`, `HTMLInputElement`, …) and `!`.
- Named handlers are passed **without** `()`. No `onclick` in the HTML.
- No `any`. Every function that returns nothing has the return type `void`.

## Expected result

`tsc` prints nothing. **Page**, clicks in this order (the same as the JS part):

| Action | `.count` | `.message` |
|---|---|---|
| Page load | `0` | `No cups sold yet` |
| **+1 cup** × 3 | `3` | `47 cups to reach today's goal` |
| **−1 cup** | `2` | `48 cups to reach today's goal` |
| **−1 cup** × 5 | `0` | `No cups sold yet` |
| **Large box** | `12` | `38 cups to reach today's goal` |
| **Medium box** | `18` | `32 cups to reach today's goal` |
| **Add** with an empty input | `18` | `Enter a number of cups` |
| type `40`, **Add** | `58` | `🎉 Daily goal reached!` (the input is empty again) |
| **Small box** | `62` | `🎉 Daily goal reached!` |
| **Reset** | `0` | `No cups sold yet` |

**Console:** `☕ +1 clicked` from Task 1 (remove that log when you're done).

## Done when

- [ ] Task 1: the 2 event types, and why they differ
- [ ] Task 2: `updateDisplay` with the 3 messages, and the number-in-`textContent` error
- [ ] Task 3: the `resetCounter()` error, and what the JS line really did
- [ ] Task 4: never below 0
- [ ] Task 5: the `addCups` error, the JS answer, and 3 anonymous wrappers
- [ ] Task 6: the "read too early" bug TypeScript can't see, fixed, and the invalid input
- [ ] Rules: state in `cups`, typed elements, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, press **Enter** in the input to add the amount too. Give the bulk handler a name and attach it twice: to the button's `click` **and** the input's `keydown`. Your handler needs `e.key`, so its parameter is a `KeyboardEvent`... but the `click` sends a `PointerEvent`. What does `tsc` say? Solve it with 2 small handlers that both call one `addFromInput(): void`.

## Hints

<details><summary>Task 1</summary>

`addEventListener` on a plain `Element` only knows the general `Event`. On an `HTMLButtonElement`, TypeScript knows that a `'click'` gives a `PointerEvent` (a special kind of `MouseEvent`, [TS_S05 §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks)). The browser calls your function, later, at each click.

</details>

<details><summary>Task 3</summary>

`resetCounter()` **calls** the function right away and passes its **result**: `void`, not a function. `addEventListener` wants something it can call later.

</details>

<details><summary>Task 5</summary>

The browser always calls a handler with the event as the first argument. `addCups` wants a `number` there: the 2 function types don't fit ([TS_S02 §10](../../../../../ts/md/TS_S02.md#function-types)). An anonymous wrapper `() => addCups(4)` takes no parameter, so it fits.

</details>

<details><summary>Task 6</summary>

A `number` read at load is still a valid `number`: the type is right, only the **time** is wrong. TypeScript checks types, not when your code runs.

</details>
