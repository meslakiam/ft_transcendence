# 03.02 TS — Typed Functions: Smoothie bar, typed

> **TS part of:** [03.02 — Functions](../exercise.md) (the same smoothie bar; do the JS part first)
> **Main topic:** parameter types, return types and `void`, and the argument count checked before the code runs — [TS_S02.md §4](../../../../../ts/md/TS_S02.md#4-types-for-function-parameters), [TS_S02.md §10](../../../../../ts/md/TS_S02.md#10-functions-return-types-void-never--function-types)
> **Also uses:** `noImplicitAny` (TS_S03 §6), optional parameters (TS_S02 §14), default parameters (TS_S05 §4), literal types (TS_S02 §8), `Number()` (JS S02 §13)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the 4 functions of the smoothie bar again, this time with types. Every edge case the JS part tested at runtime (a missing argument, an extra argument, a function that returns nothing, numbers that arrive as strings) becomes a **compile error** here, before the page runs. You also find the 2 places where TypeScript **can't** help, and handle them yourself. You train reading a function's type: what it takes, and what it gives back.

## Revise first (10 min)

- [TS_S02 §4 Types for Function Parameters](../../../../../ts/md/TS_S02.md#4-types-for-function-parameters) and [§10 Return types, `void`](../../../../../ts/md/TS_S02.md#10-functions-return-types-void-never--function-types).
- [TS_S03 §6 `noImplicitAny`](../../../../../ts/md/TS_S03.md#example-noimplicitany): a parameter with no type is an error.
- [TS_S02 §14 Optional Parameters](../../../../../ts/md/TS_S02.md#optional-parameters) and [TS_S05 §4 Default Function Parameters](../../../../../ts/md/TS_S05.md#4-default-function-parameters).
- [JS S03 §2 Functions](../../../../md/JS_S03.md#2-functions): parameters vs arguments, `return`.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 2 constants `BASE_PRICE` and `PRICE_PER_FRUIT`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the smoothie bar page of the JS part (`../style.css`). It loads `dist/app.js`.

**The price** (the same as the JS part): `BASE_PRICE` + (number of fruits × `PRICE_PER_FRUIT`).

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_02-functions/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — No parameters, no return

1. Write `printMenu()` as a function declaration, with **no** return type. It logs the 2 menu lines. Call it twice:

```
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
```

2. Hover over `printMenu` and write its full type. Where does the `void` come from?
3. Add the call `printMenu('Kiwi');` on purpose. Run `tsc` and write the error. In the JS part, what happened to an extra argument? Delete the call.

### Task 2 — Parameters need a type

1. Write `makeSmoothie(bananas, strawberries)` with **no** types first. It returns `Smoothie with <bananas> bananas and <strawberries> strawberries.`. Run `tsc` and write the errors.
2. Give both parameters the type `number`. Hover over `makeSmoothie` and write its type: you never wrote the return type, but TypeScript knows it.
3. Log 2 calls:

```
Smoothie with 2 bananas and 5 strawberries.
Smoothie with 0 bananas and 3 strawberries.
```

### Task 3 — Too few, too many

1. Add `console.log(makeSmoothie(4));` and `console.log(makeSmoothie(1, 1, 99));`. Run `tsc` and write both errors. In the JS part, these 2 calls ran and printed something strange: compare.
2. Delete the `99` call. The customer may really order bananas only, so the second argument should be **optional**. Try `strawberries?: number` first: `tsc` accepts `makeSmoothie(4)`, but run it and look at the output. Write why TypeScript let it through.
3. Use a **default value** of `0` instead of the `?`. Hover over `makeSmoothie` and write its type now (look at the `?`). The call logs:

```
Smoothie with 4 bananas and 0 strawberries.
```

### Task 4 — The return type protects the callers

1. Write `calcPrice(bananas: number, strawberries: number): number`. This time, **write** the return type.

`calcPrice(2, 5)` → `31` · `calcPrice(0, 3)` → `19`

Log both.

2. Break it on purpose, **one change at a time**. Run `tsc`, write the error, then undo:
   - return the text `` `${…} DH` `` instead of the number
   - remove the word `return` (keep the formula)
3. Put `console.log('Price computed');` **after** the `return` line, like the JS part. Run `tsc`: what does it say? Look at the line in VS Code. Write both, then delete the line.

### Task 5 — `void`: a function that returns nothing

1. Write `logOrder(customer: string, bananas: number, strawberries: number): void`. It logs one line, using `makeSmoothie` and `calcPrice`:

```
Order for Sara: Smoothie with 2 bananas and 5 strawberries. Price: 31 DH
```

2. `const result = logOrder('Sara', 2, 5);` Hover over `result` and write its type. Log `result` and `typeof result`:

```
undefined undefined
```

3. Add `result.toUpperCase();` on purpose. Run `tsc`, write the error, delete the line.
4. Add `return makeSmoothie(bananas, strawberries);` at the end of `logOrder`. Run `tsc`, write the error, undo.

### Task 6 — Numbers from a form

The next order comes from a form: `const bananasText = '3';` and `const strawberriesText = '1';`.

1. Call `logOrder('Yassine', bananasText, strawberriesText)`. Run `tsc` and write the error.
2. In the JS part, the string arguments gave a wrong price with one formula, and the right price **by luck** with the other. Answer: what does TypeScript do with your formula? Does it matter which one you wrote?
3. Convert with `Number()` in the call:

```
Order for Yassine: Smoothie with 3 bananas and 1 strawberries. Price: 22 DH
```

## Rules

- Function declarations only (`function name() {}`).
- Every parameter has a type. No `any`.
- `calcPrice` and `logOrder` have a written return type. `printMenu` and `makeSmoothie` keep the inferred one.
- `makeSmoothie` and `calcPrice` **return** their result, they never log. `logOrder` logs and returns nothing.
- Never type a result (`31`, `22`…): use `BASE_PRICE` and `PRICE_PER_FRUIT`.

## Expected result

`tsc` prints nothing. **Console:**

```
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
Smoothie with 2 bananas and 5 strawberries.
Smoothie with 0 bananas and 3 strawberries.
Smoothie with 4 bananas and 0 strawberries.
31
19
Order for Sara: Smoothie with 2 bananas and 5 strawberries. Price: 31 DH
undefined undefined
Order for Yassine: Smoothie with 3 bananas and 1 strawberries. Price: 22 DH
```

## Done when

- [ ] Task 1: `printMenu` and its `void` type, and the extra-argument error
- [ ] Task 2: the 2 `implicitly has an 'any' type` errors, then the typed `makeSmoothie` and its inferred return type
- [ ] Task 3: both argument-count errors, the `?` answer, and the default value with its type
- [ ] Task 4: `calcPrice` with its return type, the 2 errors, and the "after `return`" answer
- [ ] Task 5: `logOrder` returns `void`, and both `void` errors
- [ ] Task 6: the string error, the "which formula" answer, and the `Number()` call
- [ ] Rules: no `any`, return vs log in the right functions, `tsc` gives 0 errors

## Bonus (optional)

The bar wants `1 banana` and `1 strawberry` for 1, like the JS bonus. Write `fruitText(count: number, fruit: Fruit): string`, where `type Fruit = 'banana' | 'strawberry';`. It adds an `s` except when `count` is `1`. Use it twice in `makeSmoothie`. Then call `fruitText(2, 'kiwi')` once: write the error. Is `'mango'` a fruit for this type? Add it to `Fruit` so the menu and the type agree.

## Hints

<details><summary>Task 1</summary>

A function with no `return` statement returns nothing: TypeScript infers `void` ([TS_S02 §10](../../../../../ts/md/TS_S02.md#the-void-type)). A function with no parameters accepts **no** arguments: TypeScript counts them.

</details>

<details><summary>Task 2</summary>

With `strict`, a parameter with no type and no default value is an error, not a silent `any` ([TS_S03 §6](../../../../../ts/md/TS_S03.md#example-noimplicitany)). The return type is inferred from what you `return`: a template literal is always a `string`.

</details>

<details><summary>Task 3</summary>

With `?`, the parameter is `number | undefined` ([TS_S02 §14](../../../../../ts/md/TS_S02.md#optional-parameters)), and a template literal accepts **any** value inside `${}`, even `undefined`. A default value makes the parameter optional **and** gives it a value ([TS_S05 §4](../../../../../ts/md/TS_S05.md#4-default-function-parameters), the note).

</details>

<details><summary>Task 4</summary>

With a written return type, TypeScript checks **every** `return` in the function, and also checks that there **is** one ([TS_S02 §10](../../../../../ts/md/TS_S02.md#return-value-types)). Code after `return` is not a type error: `tsc` doesn't report it.

</details>

<details><summary>Task 5</summary>

`void` = "returns nothing" ([TS_S02 §10](../../../../../ts/md/TS_S02.md#the-void-type)). A value of type `void` has no methods, so TypeScript doesn't let you use it as a string.

</details>

<details><summary>Task 6</summary>

It's the calculator bug of [TS_S01 §2](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo): the type of the parameter is checked, not the formula inside the function.

</details>
