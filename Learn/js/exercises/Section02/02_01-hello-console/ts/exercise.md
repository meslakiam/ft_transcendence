# 02.01 TS — Your First TypeScript File: Café Luna order, typed

> **TS part of:** [02.01 — Hello World & the Console](../exercise.md) (the same café order; do the JS part first)
> **Main topic:** compiling with `tsc`, and errors found **before** the code runs — [TS_S01.md §2–3](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo)
> **Also uses:** type inference & parameter types (TS_S02 §3–4), literal types & type aliases (TS_S02 §8–9), `noEmitOnError` (TS_S03 §5), `toFixed` (JS S02 §12), `Number()` (JS S02 §13)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the café order of the JS part again, but in TypeScript: you compile it with `tsc`, and the browser runs the compiled JavaScript. You meet the bug of the JS part (`totl`) again, and two new ones (a price that is a string, a typo in a status). This time the compiler finds them **before** the page runs. You train the TypeScript workflow: write `.ts`, compile, read the compiler's errors, run the `.js`.

## Revise first (10 min)

- [TS_S01 §2 Why TypeScript?](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo): the calculator bug, a value from an input is a string.
- [TS_S01 §3 Compiling](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling): the browser can't run `.ts`. The HTML loads the compiled `.js`.
- [TS_S02 §3 Type Inference](../../../../../ts/md/TS_S02.md#3-type-inference) and [§8 Literal types](../../../../../ts/md/TS_S02.md#literal-types).
- [TS_S03 §5 Emit](../../../../../ts/md/TS_S03.md#5-emit-the-output-files) (`noEmitOnError`) and [§9 Compiling the project](../../../../../ts/md/TS_S03.md#9-compiling-the-project-with-tsc) (plain `tsc`, no file name).

## Starting point

- `tsconfig.json`: finished. It compiles `src/` into `dist/`, with `strict` and `noEmitOnError` on. Each line has a comment.
- `src/app.ts`: one `console.log`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the café page of the JS part. It uses `../style.css` and loads **`dist/app.js`**. There is no `dist/` folder yet: `tsc` creates it.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_01-hello-console/ts
tsc            # reads tsconfig.json: src/app.ts → dist/app.js
```

No output means no errors. Then open `index.html` in Chrome and open the console. After each change in `src/app.ts`: run `tsc` again, then reload the page.

## Tasks

### Task 1 — Compile and run

1. Run `tsc`. A `dist/` folder appears, with `app.js` and `app.js.map`.
2. Open `dist/app.js` next to `src/app.ts`. `tsc` added one line at the top. Write it in the Task 1 comment.
3. Open `index.html`, open the console: it shows `☕ TypeScript is running`.
4. Answer in the comment: which file does `index.html` load, and why can't it load `src/app.ts`?

### Task 2 — The receipt: inferred types and one typed function

1. Create the order with `const`, and **no** type annotations (TypeScript infers them):

| Name | Value |
|---|---|
| `cafeName` | `'Café Luna'` |
| `orderNumber` | `12` |
| `lattePrice` | `3.5` |
| `croissantPrice` | `2` |
| `juicePrice` | `4.25` |
| `total` | the sum of the 3 prices (compute it) |

2. Hover over `cafeName` and `total` in VS Code. Write what TypeScript shows for each one, and why `cafeName` is not just `string`.
3. Write the function `formatPrice(price: number): string`. It returns the price with 2 decimals, then ` DH`.

`formatPrice(3.5)` → `'3.50 DH'` · `formatPrice(9.75)` → `'9.75 DH'`

4. Print the receipt, one `console.log` per line, every price through `formatPrice`:

```
☕ Café Luna — Order #12
Latte: 3.50 DH
Croissant: 2.00 DH
Orange juice: 4.25 DH
Total: 9.75 DH
```

### Task 3 — The `totl` bug, found before the code runs

Add this line **exactly** as written. The typo is on purpose: it's the bug of the JS part.

```ts
console.log(`Change from 20: ${formatPrice(20 - totl)}`);
```

1. Run `tsc`. Write down the **file(line,col)**, the **code** (`TSxxxx`) and the **message**.
2. Reload the page. The console shows the same lines as before: no change line, and no red error. Look at `dist/app.js`: is the new line in it? Write why.
3. Answer: in the JS part, when did you find this bug? And here?
4. Fix the typo, run `tsc`, reload. The console now ends with:

```
Change from 20: 10.25 DH
```

### Task 4 — Money typed in a form is a string

In a real app, the amount the customer pays comes from an `<input>`, and `.value` is always a **string**. Pretend with this line: `const paidText = '20';`.

You want this line:

```
Paid: 20.00 DH · Change: 10.25 DH
```

1. Build it first with `paidText` as it is: `formatPrice(paidText)` for the paid amount, and `formatPrice(paidText - total)` for the change. Run `tsc`: you get **2 errors**. Write both (code + message).
2. In the JS part, `'20' - 9.75` gives `10.25` (coercion). Answer in a comment: why is it still good that TypeScript refuses it?
3. Fix it: convert **once**, right after `paidText`, into `const paid = Number(paidText);`, and use `paid`. Run `tsc` and check the line.

### Task 5 — Open or closed: a literal type

1. Create the type alias `CafeStatus`: only `'open'` or `'closed'`.
2. Write `welcome(status: CafeStatus): void`:
   - `'open'` → `alert` with `Welcome to Café Luna! Your order #12 is ready ☕` (a template literal with `cafeName` and `orderNumber`)
   - `'closed'` → `console.error` with `Sorry, Café Luna is closed.`
3. Call `welcome('open')` at the end of the file. Check the popup.
4. Break it on purpose, **one change at a time**. Run `tsc`, write the error, then undo:
   - call `welcome('Open')` (capital `O`)
   - inside `welcome`, compare `status` with `'opne'` instead of `'open'`
5. Answer in a comment: what does plain JavaScript do in these 2 cases?

## Rules

- Don't change `tsconfig.json` (except in the bonus).
- No `any`.
- Type annotations only where TypeScript can't infer: the parameter and return type of `formatPrice`, the `CafeStatus` type, the `status` parameter.
- Template literals for every text with a value in it.
- Never type a result (`9.75`, `10.25`). Compute it.
- Every amount is printed with `formatPrice`.

## Expected result

`tsc` prints nothing (0 errors). When you reload the page, the console shows exactly this:

```
☕ TypeScript is running
☕ Café Luna — Order #12
Latte: 3.50 DH
Croissant: 2.00 DH
Orange juice: 4.25 DH
Total: 9.75 DH
Change from 20: 10.25 DH
Paid: 20.00 DH · Change: 10.25 DH
```

Then the popup `Welcome to Café Luna! Your order #12 is ready ☕` shows.

## Done when

- [ ] Task 1: `dist/` is created, and the 2 answers are written
- [ ] Task 2: the hover types are written, `formatPrice` is typed, and the 5 receipt lines match
- [ ] Task 3: the `totl` error is written down (place, code, message), with the `dist/` answer, then fixed
- [ ] Task 4: both errors are written down, and the line uses `paid = Number(paidText)`
- [ ] Task 5: `CafeStatus` and `welcome` work, and both errors are written down
- [ ] Rules: no `any`, no typed results, `tsc` gives 0 errors

## Bonus (optional)

In `tsconfig.json`, set `"noEmitOnError": false`. Put the `totl` typo back and run `tsc`. The error is still reported, but what is different in `dist/app.js`? Reload the page and read the console. Write which setting is safer, then set it back to `true` and fix the typo.

## Hints

<details><summary>Task 1</summary>

`strict` turns on `alwaysStrict` ([TS_S03 §6](../../../../../ts/md/TS_S03.md#6-type-checking-strict), the table). For the second answer, look at the `<script>` tag in `index.html` and at what a type annotation would do in a browser ([TS_S01 §3](../../../../../ts/md/TS_S01.md#3-installing--using-typescript-compiling)).

</details>

<details><summary>Task 2</summary>

A `const` can never get another value, so TypeScript can infer the **value itself** as the type ([TS_S10 §2](../../../../../ts/md/TS_S10.md#2-using-typeof), "`const` vs `let`"). `toFixed(2)` returns a string ([JS S02 §12](../../../../md/JS_S02.md#12-challenge-2--bmi-message)).

</details>

<details><summary>Task 3</summary>

Look for `noEmitOnError` in `tsconfig.json` and in [TS_S03 §5](../../../../../ts/md/TS_S03.md#5-emit-the-output-files). The page still loads the **old** `dist/app.js`.

</details>

<details><summary>Task 4</summary>

It's the calculator bug of [TS_S01 §2](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo). Think of `+`: `'20' + 9.75` doesn't subtract or add, it joins the strings. If you always convert first, `-` and `+` both work.

</details>

<details><summary>Task 5</summary>

`type CafeStatus = …` with a union of 2 literal types ([TS_S02 §8–9](../../../../../ts/md/TS_S02.md#9-type-aliases-custom-types)). A comparison that can never be true is error `TS2367` ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions), the note).

</details>
