# 03.03 TS — Function Types: Currency converter, typed

> **TS part of:** [03.03 — Function Declarations vs Expressions](../exercise.md) (the same converter; do the JS part first)
> **Main topic:** a function is a value, so it has a type: the **function type** `(amount: number) => number`, written once with a type alias and used for variables and arrays — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types)
> **Also uses:** block scope of `const` (TS_S05 §2), type aliases (TS_S02 §9), arrays of a custom type (TS_S02 §6), hoisting (JS S03 §3), `toFixed` (JS S02 §12)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the converter of the JS part again: one function declaration, one function expression. First you see which hoisting mistakes TypeScript finds before the page runs (and the one it misses). Then you give the "functions are values" idea a type: you read function types when you hover, write a `Converter` type once, and use it to check every function you store in a variable or in an array. You train reading and writing function types, the types you'll meet in every callback.

## Revise first (10 min)

- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types): the parts of `(msg: string) => void`, and why it's not an arrow function.
- [TS_S05 §2 Block scope](../../../../../ts/md/TS_S05.md#the-difference-block-scope): a `const` only exists after its line.
- [JS S03 §3 Function Declarations vs Expressions](../../../../md/JS_S03.md#3-function-declarations-vs-expressions): hoisting, and "functions are values".

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 2 rates and one `// TODO Task N` marker per task, with blanks for your answers. **The Task 2 marker is above the Task 1 marker**, like in the JS part.
- `index.html`: the converter card of the JS part (`../style.css`). It loads `dist/app.js`.

All amounts are shown with **2 decimals** (`toFixed(2)`).

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_03-declaration-vs-expression/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — One of each, typed

Under `// TODO Task 1`:
- write `madToEur(amount: number)` as a function **declaration**: it returns `amount × EUR_RATE`
- write `madToUsd` as a function **expression** stored in a `const`, with a typed `amount`: it returns `amount × USD_RATE`

Log:

```
100 MAD = 9.20 EUR
100 MAD = 10.00 USD
```

Hover over `madToEur` and over `madToUsd`, and write what VS Code shows. One is shown as a function, the other as a constant with a **function type**: which part of the type is the parameter list, and which part is the return type?

### Task 2 — Call them before they exist

Under `// TODO Task 2` (above your functions), log `250 MAD` in EUR with `madToEur`, and `250 MAD` in USD with `madToUsd`.

1. Run `tsc`. Write the errors for the `madToUsd` line (codes + messages). In the JS part, this was a runtime error: compare.
2. Why is there **no** error for the `madToEur` line?
3. Delete the USD line. Run `tsc`, reload: the first line of the console is `250 MAD = 23.00 EUR`.
4. Now move the EUR line **above the 2 rates** (the very top of the file), like step 4 of the JS part. Run `tsc`: what does it say? Reload: what does the browser say? Write both, and why TypeScript can't see this one. Then move the line back under `// TODO Task 2`.

### Task 3 — A type for "a converter"

1. Under `// TODO Task 3`, create the type alias `Converter`: a function that takes an `amount` (a number) and returns a number.
2. Store `madToUsd` in `const convert: Converter` (**no** `()`). Log 3 lines, in this order: `typeof madToEur` and `typeof madToUsd` on one line, then `250 MAD` in USD with `convert`, then `convert === madToUsd`:

```
function function
250 MAD = 25.00 USD
true
```

3. Add ``const toText: Converter = function (amount: number) { return `${amount} MAD`; };`` on purpose. Run `tsc` and write the error (both lines). Delete it.

### Task 4 — The forgotten `()`

1. Log `` `Result: ${madToEur}` `` like the JS part. Run `tsc`: what does it say? Reload and look at the output. Write why TypeScript let it through.
2. Now write it the way you would when you want 2 decimals: `` `Result: ${madToEur.toFixed(2)}` `` (still no call). Run `tsc` and write the error.
3. Fix it so it logs `Result: 92.00` for `1000` MAD.

### Task 5 — Functions in an array

1. Create `const converters = [madToEur, madToUsd];` with **no** type. Hover over `converters` and write the inferred type. Why are there parentheses around the function type?
2. Give it the type `Converter[]`. Using **only** the array (not the names), log:

```
40 MAD = 3.68 EUR
40 MAD = 4.00 USD
```

3. Add a third element, ``(amount: number) => `${amount}` ``, on purpose. Run `tsc`, write the error, then delete it.

## Rules

- `madToEur` is a declaration, `madToUsd` is a function expression. Don't change their kind.
- Every parameter has a type. No `any`.
- The function type `(amount: number) => number` is written **once**, in `Converter`.
- Task 5 uses `converters[0]` and `converters[1]`, never the function names.
- Never type a converted amount (`9.20`, `23.00`…). Compute it.

## Expected result

`tsc` prints nothing. **Console:**

```
250 MAD = 23.00 EUR
100 MAD = 9.20 EUR
100 MAD = 10.00 USD
function function
250 MAD = 25.00 USD
true
Result: 92.00
40 MAD = 3.68 EUR
40 MAD = 4.00 USD
```

## Done when

- [ ] Task 1: one declaration, one expression, the 2 lines, and the 2 hover types
- [ ] Task 2: the `madToUsd` errors, the "why not `madToEur`" answer, and the `EUR_RATE` case TypeScript misses
- [ ] Task 3: `Converter`, `convert`, the 3 lines, and the `toText` error
- [ ] Task 4: the template literal TypeScript accepts, the `toFixed` error, and the fix
- [ ] Task 5: the inferred array type, `Converter[]`, the 2 lines, and the error
- [ ] Rules: no `any`, the function type written once, `tsc` gives 0 errors

## Bonus (optional)

Store the converters by currency instead of by index: `const byCurrency: Record<'EUR' | 'USD', Converter> = { … };` ([TS_S07 §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type), the note). Write `convertTo(currency: 'EUR' | 'USD', amount: number): string` that returns `40 MAD = 3.68 EUR`. Then leave out `USD` in the object once: write the error. Call `convertTo('GBP', 40)`: write the error too. Which one is safer to read, `converters[1]` or `byCurrency.USD`?

## Hints

<details><summary>Task 1</summary>

A function type looks like an arrow function, but it's a **type**: on the left of `=>` the parameters, on the right the return type ([TS_S02 §10](../../../../../ts/md/TS_S02.md#function-types)). For `madToUsd`, the value is stored in a `const`, so VS Code shows the type of that constant.

</details>

<details><summary>Task 2</summary>

TypeScript knows that a `const` doesn't exist before its line ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope)): the same rule that gives the browser's `ReferenceError`. A function **declaration** is hoisted ([JS S03 §3](../../../../md/JS_S03.md#3-function-declarations-vs-expressions)). For step 4: TypeScript checks the body of `madToEur` where it's written, and `EUR_RATE` is declared in the file. It doesn't follow the call to find out **when** the body runs.

</details>

<details><summary>Task 3</summary>

`type Converter = (amount: number) => number;`. The function you assign must take a number and **return** a number: the parameter names don't have to match ([TS_S02 §10](../../../../../ts/md/TS_S02.md#function-types)).

</details>

<details><summary>Task 4</summary>

Anything can go inside `${}`, a function too: the template literal turns it into text, so there's nothing wrong **for the types**. As soon as you use the value as a number (call `toFixed`, store it in a `number`), TypeScript sees that it's a function.

</details>

<details><summary>Task 5</summary>

Without the parentheses, `(amount: number) => number[]` would mean "a function that returns an array of numbers". It's the same idea as the parentheses in `(string | number)[]` ([TS_S02 §6](../../../../../ts/md/TS_S02.md#arrays-explicit), the warning).

</details>
