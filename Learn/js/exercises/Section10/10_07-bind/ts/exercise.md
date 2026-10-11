# 10.07 TS — `bind`, Typed: Café Luna loyalty card, typed

> **TS part of:** [10.07 — `bind`](../exercise.md) (the same loyalty card and buttons; do the JS part first)
> **Main topic:** the listener bug of the JS part (a method given straight to `addEventListener`) doesn't compile: the event object can't be the `n: number` parameter; `bind` returns a function whose type TypeScript **computes**: `addStamps.bind(loyalty, 1)` is `() => void`, `addTax.bind(null, 0.2)` is `(value: number) => number`; and the preset values and the `this` object are checked (`strictBindCallApply`) — [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on), [TS_S11.md §8](../../../../../ts/md/TS_S11.md#the-javascript-solution-bind-in-the-constructor)
> **Also uses:** a `this` parameter (TS_S11 §9), function types for methods (TS_S02 §10), typed DOM elements (TS_S15 §5), functions returning functions (10.05 TS)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page + console

## Goal

You build the café's loyalty card again, with a `Card` type whose methods declare their `this`. Handing `loyalty.addStamps` straight to a button is refused before you click anything: TypeScript knows the browser will pass an event where a number is expected. `bind` fixes it, and its result has a precise type: the preset arguments disappear from the parameter list. The same goes for partial application with `bind(null, …)`, which you compare with a function factory: same type, different tools. You train reading the types `bind` produces.

## Revise first (10 min)

- [TS_S11 §8 The JavaScript solution: `bind` in the constructor](../../../../../ts/md/TS_S11.md#the-javascript-solution-bind-in-the-constructor) and [§9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind) (the `this: any` part).
- [TS_S03 §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `strictBindCallApply`.
- [JS S10 §7 bind](../../../../md/JS_S10.md#7-bind).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `loyalty` object of the JS part, **without** a type (a TODO for its methods), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the loyalty card page (`../style.css`): `.stamps`, `.message`, `.btn-stamp`, `.btn-double`, `.btn-reset`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_07-bind/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A typed card

1. Select `.stamps`, `.message` and the 3 buttons with their element types, and check them for `null` with one `throw`.
2. Create `type Card`: `shop`, `stamps`, `max`, and the 3 methods with a `this` parameter: `render(this: Card): void`, `addStamps(this: Card, n: number): void`, `reset(this: Card): void`. Give `loyalty` the type `Card`.
3. Write the 3 methods like the JS part, and call `loyalty.render()` on load: `○○○○○` · `5 more for a free coffee`.

### Task 2 — The listener bug, before any click

Write `btnStamp.addEventListener('click', loyalty.addStamps);` once. Run `tsc`: write the error (read its last 2 lines). Which of the 2 problems of the JS part does it name? Remove the line.

### Task 3 — `bind` with preset arguments

1. Fix the 3 buttons with `bind`, like the JS part (preset `1`, preset `2`, and `reset`). Hover over `loyalty.addStamps.bind(loyalty, 1)`: where did `n` go in its type?
2. Break it on purpose, one at a time, and write each error: `bind(loyalty, '1')`, then `bind(null, 1)`.

| Click | `.stamps` | `.message` |
|---|---|---|
| *(page load)* | `○○○○○` | `5 more for a free coffee` |
| +1 stamp | `☕○○○○` | `4 more for a free coffee` |
| Double day +2 | `☕☕☕○○` | `2 more for a free coffee` |
| Double day +2 | `☕☕☕☕☕` | `Free coffee unlocked! 🎉` |
| +1 stamp | `☕☕☕☕☕` | `Free coffee unlocked! 🎉` |
| Reset | `○○○○○` | `5 more for a free coffee` |

3. Answer in a comment: the browser still passes the event object to the bound function. Why does TypeScript accept a `() => void` as a click listener?

### Task 4 — Partial application with `null`

Write `addTax(rate: number, value: number): number` and `addVAT = addTax.bind(null, 0.2)`. Hover over `addVAT`:

```
addTax(0.1, 200): 220 · addVAT(100): 120 · addVAT(35): 42
```

Why must `rate` be the first parameter?

### Task 5 — The same with a function that returns a function

Write `addTaxRate(rate: number)` (it returns a function of `value`), and `addVAT2 = addTaxRate(0.2)`. Hover over `addVAT2`: is it the same type as `addVAT`?

```
addVAT2(100): 120 · addVAT2(35): 42
```

### Task 6 — `call` vs `apply` vs `bind`

Fill the table of the JS part in a comment, with one more column: what does TypeScript check for each one?

## Rules

- No `any`, no `as`, no `!`.
- The card's data changes only through its methods. `render` is the only method that writes to the page.
- Every listener is a **bound** method, no arrow wrappers.

## Expected result

`tsc` prints nothing. **Console:**

```
addTax(0.1, 200): 220 · addVAT(100): 120 · addVAT(35): 42
addVAT2(100): 120 · addVAT2(35): 42
```

**Page:** the 6 rows of the Task 3 table.

## Done when

- [ ] Task 1: typed elements, `Card` with `this` parameters, the 3 methods
- [ ] Task 2: the listener bug as a compile error
- [ ] Task 3: 3 bound listeners, the type of a bound method, the 2 errors
- [ ] Task 4: `bind(null, 0.2)` and its type
- [ ] Task 5: the factory version, the same type
- [ ] Task 6: the table, with what TypeScript checks
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add a `teaCard: Card` (`max: 8`) and give it a stamp from an extra button with `loyalty.addStamps.bind(teaCard, 1)`. It compiles: why is `teaCard` a valid `this`? What would `render` need to draw the tea card in its own elements?

## Hints

<details><summary>Task 2</summary>

A click listener is called with the event: `(evt: Event)`. Your method's first real parameter is `n: number`, so the types of the parameters don't match. The `this` problem is real too, but TypeScript stops at the first mismatch.

</details>

<details><summary>Task 3</summary>

`bind` fills `this` and the first parameters, so they disappear from the new function's type. A function that takes **fewer** parameters can always be called with more arguments: the event is simply ignored.

</details>

<details><summary>Task 5</summary>

Both are `(value: number) => number`: the type describes how to call the function, not how it was built.

</details>
