# 08.09 TS — Losing `this`, with Types: Library members, typed

> **TS part of:** [08.09 — `this` in Practice](../exercise.md) (the same members and card; do the JS part first)
> **Main topic:** a `Member` type whose methods declare `this: Member`: TypeScript then catches a method called **without** its object and checks the object you give to `bind` (`strictBindCallApply`) — but a method handed to `setTimeout` or `addEventListener` still loses `this` with no error, so the arrow wrapper and `bind` stay your job — [TS_S03.md §6](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on), [TS_S11.md §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind)
> **Also uses:** function types for methods (TS_S02 §10), object type aliases (TS_S02 §9), `bind` (JS S10 §7), `setTimeout` (JS S12 §11), typed DOM elements (TS_S15 §5)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You rebuild the library members of the JS part with a `Member` type that says, for each method, which object `this` must be. Then you reproduce the 3 ways to lose `this`. TypeScript catches the first one (the method taken out of its object) and even checks `bind`. But the timer and the event listener lose `this` exactly like in JavaScript, with no error: you find out why, and fix them the same way as the JS part. You train knowing which `this` bugs the compiler covers, and which ones you still guard by hand.

## Revise first (10 min)

- [JS S08 §9 this in Practice](../../../../md/JS_S08.md#9-this-in-practice) and [JS S10 §7 bind](../../../../md/JS_S10.md#7-bind).
- [TS_S03 §6 The options `strict` turns on](../../../../../ts/md/TS_S03.md#the-options-strict-turns-on): `noImplicitThis`, `strictBindCallApply`.
- [TS_S02 §10 Function types for methods](../../../../../ts/md/TS_S02.md#function-types-for-methods).
- [TS_S11 §9](../../../../../ts/md/TS_S11.md#9-a-decorator-based-solution-autobind): the `this` "parameter" (the `this: any` part).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `CURRENT_YEAR`, the `sara` object (data only, with a TODO where the methods go), the `omar` object, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the member card of the JS part (`../style.css`): `.m-name`, `.m-status` and `.btn-renew`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_09-this-practice/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A type with 3 methods

1. Create `type Member`: `name`, `joined`, `renewals`, and 3 methods, each with a `this` "parameter": `calcYears(this: Member): number`, `greet(this: Member): void`, `renew(this: Member): void`.
2. Give `sara` the type `Member` and add the 3 methods of the JS part (`calcYears` with the `function` syntax). Hover over `this` inside `calcYears`: you didn't write its type in the object, where does it come from?
3. Log `` `${sara.name}: ${sara.calcYears()} years` ``:

```
Sara: 7 years
```

### Task 2 — Borrowing

1. Write `omar.calcYears = sara.calcYears;` like the JS part: write the error.
2. Give `omar` the type `Member` and the 3 methods **in its literal**, taken from `sara` (`calcYears: sara.calcYears`, …): no copy of the code. Log:

```
Omar: 2 years
Same function: true
```

### Task 3 — Lost #1: the method taken out

1. `const years = sara.calcYears;` then `years();`. Run `tsc`: write the error. In the JS part, this was a runtime `TypeError`. Delete the call.
2. Fix it with `bind`: `saraYears` from `sara.calcYears`, with `this` fixed to `sara`. Hover over `saraYears`: where did the `this` go?
3. Bind it to `{ name: 'X' }` once: write the error (the last line). Undo.

```
Bound: 7 years
```

### Task 4 — Lost #2: a timer callback

1. Write `setTimeout(sara.greet, 1000);`. Run `tsc`: what does it say? Reload: after 1 second, write the console error.
2. Answer in a comment: `greet` declares `this: Member`, so why didn't TypeScript complain? (Hover over `setTimeout` and read the type of its first parameter.)
3. Fix it with an **arrow wrapper**, like the JS part:

```
Hi Sara, member for 7 years
```

### Task 5 — Lost #3: an event listener

1. Attach `sara.renew` **directly** to `.btn-renew`. Run `tsc`: what does it say? Click the button: what does the card say?
2. Inside `renew`, TypeScript says `this` is a `Member`. What is it really, when the button calls it?
3. Fix it (arrow wrapper **or** `bind`). Click twice: `Sara: renewed 2×`.
4. Answer in a comment: of the 3 ways to lose `this`, how many did TypeScript catch?

## Rules

- Every method declares its `this` in `Member`, and reads its data with `this`, never with `sara.`.
- `omar` never gets a copy of the code: only the same functions.
- No `any`. The final file compiles, and the bad calls are deleted after you wrote their result down.

## Expected result

`tsc` prints nothing. **Console:**

```
Sara: 7 years
Omar: 2 years
Same function: true
Bound: 7 years
Hi Sara, member for 7 years
```

**Page:** 2 clicks on **Renew membership** → `Sara: renewed 2×`.

What you wrote down: `TS2339` (Task 2), `TS2684` and `TS2769` (Task 3, at compile time), and 2 bugs TypeScript didn't see: `TypeError: this.calcYears is not a function` (Task 4) and `: renewed NaN×` (Task 5).

## Done when

- [ ] Task 1: `Member` with 3 `this`-typed methods, and where `this`'s type comes from
- [ ] Task 2: the assignment error, and `omar` with shared methods
- [ ] Task 3: `TS2684`, `bind` and its type, and the wrong-object error
- [ ] Task 4: the timer bug TypeScript misses, why, and the arrow fix
- [ ] Task 5: the listener bug TypeScript misses, fixed, and the "how many" answer
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Replace the arrow wrappers with a habit TypeScript can check: give `Member` a method `renewLater(): void` that uses `setTimeout(() => this.renew(), 1000)` inside it. Hover over `this` inside the arrow: what type is it, and why is it safe here (08.10)?

## Hints

<details><summary>Task 1</summary>

`sara` has the type `Member`, so each method in its literal gets the `this` type that `Member` declares for it.

</details>

<details><summary>Task 3</summary>

With `this: Member`, every call must have a `Member` before the dot. `years()` has nothing: `this` would be `void`. `bind(sara)` returns a new function that doesn't need an object anymore: its type has no `this`. The object you give to `bind` is checked against `Member` (`strictBindCallApply`).

</details>

<details><summary>Task 4</summary>

`setTimeout` accepts a `TimerHandler`: a string or **any** `Function`. That type is too wide to check `this`, so the bug only shows when the timer calls `greet` without an object.

</details>

<details><summary>Task 5</summary>

`addEventListener` has a form that accepts a plain listener `(evt: Event) => void`, which says nothing about `this`, so TypeScript doesn't compare it with `this: Member`. At runtime, the browser calls your function with `this` = the button.

</details>
