# 10.05 TS — The Types of Function Factories: Function factories, typed

> **TS part of:** [10.05 — Functions Returning Functions](../exercise.md) (the same factories; do the JS part first)
> **Main topic:** a factory's type shows both levels, `(percent: number) => (price: number) => number`; a return type on the factory types the inner function's parameters; you get the inner function's type back with `ReturnType<typeof makeDiscount>` or `typeof greetAr` (the TypeScript twin of the JS `typeof`, which only says `'function'`); and passing both arguments at once doesn't compile — [TS_S10.md §4](../../../../../ts/md/TS_S10.md#4-another-great-use-case-for-typeof-function-types), [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)
> **Also uses:** function types (TS_S02 §10), return types (TS_S02 §10), arrow functions with types (TS_S05 §3), argument count (TS_S05 §4)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You build the 3 factories again and read their types: each one is "a function that takes a setting and returns a function". You type the inner function once, through the factory's return type, and then derive that inner type instead of writing it again: `typeof greetAr` and `ReturnType<typeof makeDiscount>`. The mistake `makeDiscount(20, 200)` (2 arguments for 2 levels) doesn't compile. You train reading nested function types, and deriving types from functions you already have.

## Revise first (10 min)

- [TS_S10 §2 TypeScript's `typeof`](../../../../../ts/md/TS_S10.md#typescripts-typeof) and [§4 `typeof` for function types](../../../../../ts/md/TS_S10.md#4-another-great-use-case-for-typeof-function-types).
- [TS_S10 §15 `ReturnType<F>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types).
- [JS S10 §5 Functions Returning Functions](../../../../md/JS_S10.md#5-functions-returning-functions).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the factories page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_05-returning-functions/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `makeGreeting`, and 2 kinds of `typeof`

1. Write `makeGreeting(greeting: string): (name: string) => string` with function expressions, like the JS part. Don't type the inner `name`: hover over it. Where did its type come from?
2. Create `greetAr` and `greetFr`. Then `type Greeter = typeof greetAr;` and hover over `Greeter`. Put both greeters in a `Greeter[]` and log them in a loop, then the direct call and the JS `typeof`:

```
Salam, Nadia!
Bonjour, Nadia!
Hi, Lina!
typeof greetAr: function
```

Answer in a comment: what does each `typeof` give you, and when does each one run?

### Task 2 — The same with arrows

Write `makeGreetingArrow` in one line, an arrow returning an arrow, with typed parameters. Hover over it. Call `makeGreetingArrow('Hola', 'Omar')` once: write the error. Then the right call:

```
Hola, Omar!
```

### Task 3 — `makeDiscount`

1. Write the arrow `makeDiscount(percent: number)` that returns an arrow taking a `price: number` and returning a `number`.
2. Create `type PriceRule = ReturnType<typeof makeDiscount>;` and hover over it. Give `ramadanDeal` and `blackFriday` the type `PriceRule`.
3. Call `ramadanDeal('200')` once: write the error. Then like the JS part:

```
200 DH → Ramadan 160 DH · Black Friday 100 DH
90 DH → Ramadan 72 DH · Black Friday 45 DH
```

### Task 4 — `makeValidator`

Write the arrow `makeValidator(min: number, max: number)`, returning `(n: number) => boolean`. Call `makeValidator(18)` once: write the error. Then:

```
age 17: false · age 30: true · rating 5: true · rating 6: false
```

### Task 5 — How does it remember?

Like the JS part, explain how `ramadanDeal` still knows `percent`. Then hover over `ramadanDeal`: does its type say anything about the `20` it remembers?

## Rules

- No `any`, no `as`.
- Factories return functions; they never log. The returned functions return their results.
- No `if` in the validators: one boolean expression.

## Expected result

`tsc` prints nothing. **Console:**

```
Salam, Nadia!
Bonjour, Nadia!
Hi, Lina!
typeof greetAr: function
Hola, Omar!
200 DH → Ramadan 160 DH · Black Friday 100 DH
90 DH → Ramadan 72 DH · Black Friday 45 DH
age 17: false · age 30: true · rating 5: true · rating 6: false
```

## Done when

- [ ] Task 1: the inner `name` typed by the return type, `Greeter`, the 2 `typeof`s
- [ ] Task 2: the arrow factory's type, the 2-arguments error
- [ ] Task 3: `PriceRule` from `ReturnType`, the `'200'` error
- [ ] Task 4: the validator factory, the missing-argument error
- [ ] Task 5: the closure, invisible in the type
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write the 3-level `makePriceTag(currency: string)(rate: number)(amount: number)` that returns `'<amount × rate> <currency>'`. Hover over it, then over `makePriceTag('EUR')`. `makePriceTag('EUR')(0.092)(500)` → `46 EUR`.

## Hints

<details><summary>Task 1</summary>

The return type `(name: string) => string` tells TypeScript what the returned function looks like, so the function you return gets its parameter type from there. The JS `typeof` runs in the browser and gives a string (`'function'`); the TypeScript `typeof` is only in types, and gives the full function type ([TS_S10 §2](../../../../../ts/md/TS_S10.md#typescripts-typeof)).

</details>

<details><summary>Task 3</summary>

`ReturnType<F>` takes a function **type**, so give it `typeof makeDiscount`, not `makeDiscount` itself. The result is the type of the inner arrow.

</details>

<details><summary>Task 5</summary>

`(price: number) => number`: the type describes how to call the function, not the variables it keeps from where it was created.

</details>
