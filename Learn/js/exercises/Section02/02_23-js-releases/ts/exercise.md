# 02.23 TS — `target`, `lib` & a Typed Polyfill: Modernize Souk Online with TypeScript

> **TS part of:** [02.23 — JS Releases](../exercise.md) (the same 2012 shop, the same polyfill)
> **Main topic:** TypeScript as the tool of the JS part: `checkJs` checks old JavaScript, `target` rewrites new syntax (transpiling), and `lib` + an interface + a polyfill handle a missing method — [TS_S03.md §3–4](../../../../../ts/md/TS_S03.md#3-language--environment-target--lib), [TS_S05.md §8](../../../../../ts/md/TS_S05.md#8-how-the-code-gets-compiled-es6-vs-es5)
> **Also uses:** declaration merging (TS_S06 §12), `declare` (TS_S17 §6), `typeof` in a type (TS_S10 §2), object types & destructuring with a type (TS_S02 §9, TS_S05 §7), `??` / `?.` (TS_S02 §11, §15), transpiling vs polyfilling (JS S17 §10)
> **Time:** ~75 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

In the JS part, you learned what Babel and polyfills do. TypeScript does a big part of that job too. First it **checks the old 2012 JavaScript** file and finds 2 bugs in it, one of them invisible in the output (the first step of moving a real project to TypeScript). Then you rewrite the shop in TypeScript, and set an old `target` to watch `tsc` rewrite `??`, `?.` and `**` like Babel. Last, you see what TypeScript does **not** do: add a missing method. You tell it the truth with `lib`, then write a typed polyfill for `at`. You train the 2 options that connect TypeScript to the JavaScript versions: `target` and `lib`.

## Revise first (10 min)

- [TS_S03 §3 `target` & `lib`](../../../../../ts/md/TS_S03.md#3-language--environment-target--lib) and [§4 `allowJs` & `checkJs`](../../../../../ts/md/TS_S03.md#javascript-support-allowjs--checkjs).
- [TS_S05 §8](../../../../../ts/md/TS_S05.md#8-how-the-code-gets-compiled-es6-vs-es5): what an older target does, and the note "TypeScript rewrites syntax; it doesn't add built-in functions".
- [TS_S06 §12 Declaration merging](../../../../../ts/md/TS_S06.md#declaration-merging) and [TS_S08 §2](../../../../../ts/md/TS_S08.md#2-a-generic-type-you-already-know): `Array<T>` is an interface.
- [TS_S17 §6 Using `declare`](../../../../../ts/md/TS_S17.md#a-global-variable-from-an-html-file): a global variable from an HTML `<script>`.
- [JS S17 §10](../../../../md/JS_S17.md#10-configuring-babel-and-polyfilling): transpiling vs polyfilling.

## Starting point

- `tsconfig.json`: `src/` → `dist/`, `strict`, `noEmitOnError`, `target` / `lib` `es2022`, and **`allowJs`**: the `.js` file is part of the project and is copied to `dist/`. You change some options in the tasks.
- `src/legacy/old-shop.js`: the 2012 shop of the JS part, in ES5. It has **2 bugs**.
- `src/shop.ts` and `src/polyfill.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the timeline page of the JS part (`../style.css`). It loads `dist/legacy/old-shop.js`, `dist/polyfill.js`, then `dist/shop.js`, all with `defer`. In `<head>` there's also a small inline script inside an HTML comment: you turn it on in Task 4.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_23-js-releases/ts
tsc            # src/legacy/old-shop.js, src/polyfill.ts, src/shop.ts → dist/
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — TypeScript checks the 2012 JavaScript

1. Run `tsc` and open the page. The ES5 block prints `NaN` prices, and `tsc` said nothing: it doesn't check `.js` files yet.
2. In `tsconfig.json`, add `"checkJs": true` (inside `compilerOptions`, under `allowJs`). Run `tsc`, and write the errors in a comment at the top of `old-shop.js`: how many lines, and how many different bugs?
3. Fix the 2 bugs (only them, keep it ES5). The ES5 block now prints `Total: 595 DH`.
4. Answer in the same comment: one of the 2 bugs didn't change the output at all. Which one, and when would a customer notice it?

### Task 2 — The shop in TypeScript (in `shop.ts`)

Rewrite the 2012 shop in modern TypeScript, with the same data:

- `type CartItem` (`name`, `price`, `qty`) and `type Customer` (`name`, and a `coupon` that is a string **or** `null`)
- `cart` and `customer` with these types
- `lineTotal`: an arrow function that **destructures** `price` and `qty` from a `CartItem` in its parameter list, typed, and returns a number
- `forEach` for the lines, `reduce` for the total, template literals, `??` for the coupon
- the last item with `cart.at(-1)`: hover over it, then write the line so it compiles (a cart can be empty)

```
--- TS ---
Shop: Souk Online
Argan oil x2: 240 DH
Mint tea x3: 105 DH
Tajine pot x1: 250 DH
Customer: Amina · coupon: none
Last item: Tajine pot
Total: 595 DH
```

Apart from the header, the 2 blocks are the same, line by line.

### Task 3 — `tsc` as your Babel

1. Add the order snippet of the JS part, typed (in `shop.ts`):
   - `type Order`: an `id` (number), and an **optional** `delivery` object with a `city` (string)
   - `getCity(o: Order): string`: the city with `?.`, or `'unknown city'` with `??`
   - `const fee = 2 ** 3 * 5;`
   - log both orders (`2048` delivered to `'Fès'`, `2049` with no delivery):

```
Order #2048 → Fès · fee 40 DH
Order #2049 → unknown city · fee 40 DH
```

2. Set `"target": "es2015"` and run `tsc`. Open `dist/shop.js`: in the Task 3 comment, write what `**`, `?.` and `??` became.
3. Which line of `shop.ts` didn't change at all, even though it uses ES2015 features? Why? (tsc 7's oldest target is ES2015: [TS_S03 §3](../../../../../ts/md/TS_S03.md#target-which-javascript-version-is-produced), the note.)

Keep `es2015` for the rest of the exercise: the shop's customers have browsers from 2016.

### Task 4 — TypeScript doesn't polyfill (in `polyfill.ts`)

1. In `index.html`, remove the comment marks around the inline `<script>` in `<head>`. It saves the real `at` in `realAt`, then deletes `Array.prototype.at`: the page now acts like a 2016 browser. Reload: the TS block stops with a red error. Write it, and why `tsc` said nothing (`lib` is still `es2022`).
2. Set `"lib": ["es2015", "dom"]`: TypeScript now knows only what those browsers have. Run `tsc` and write the error. Now `tsc` tells the truth, before the page runs.
3. Write the polyfill in `polyfill.ts`:
   - tell TypeScript that arrays **have** `at`: an `interface Array<T>` with the method `at(index: number): T | undefined` (declaration merging adds it to the built-in interface)
   - tell TypeScript that the global `realAt` exists: `declare var realAt` with the type of `Array.prototype.at` (use `typeof`)
   - log `` `Before the polyfill: ${typeof [].at}` ``
   - **only if** `Array.prototype.at` doesn't exist, add it: a `function` that takes `index` and returns the element; a negative index counts from the end
4. Test it on `const prices = [10, 20, 30];`, and compare with the real method:

```
Before the polyfill: undefined
at(0): 10 · at(-1): 30 · at(5): undefined
Same as the real one: true
```

The last line compares `prices.at(-1)` with `realAt.call(prices, -1)`.

5. Write the polyfill once as an arrow function, on purpose. Run `tsc` and write the error, then go back to `function`. Why must it be a `function`?

### Task 5 — Transpile or polyfill?

Answer in the Task 5 comment of `polyfill.ts`:

1. Which `tsconfig.json` option is about **syntax** (TypeScript can rewrite it), and which one is about **built-in methods** (TypeScript can only describe them)?
2. With `target` `es2015` and `lib` `es2022`, `tsc` compiled `cart.at(-1)` without a word, and the page crashed. Why is that combination dangerous?
3. `interface Array<T> { at(…) }` and `declare var realAt` make no JavaScript at all. What do they do, and what happens if you write them **without** the polyfill or the inline script?

## Rules

- `old-shop.js`: fix only the 2 bugs, keep it ES5.
- `shop.ts`: no `var`, no `function` keyword, no `+` between strings, no classic `for` loop, no `any`.
- `polyfill.ts`: feature detection first (`if (!Array.prototype.at)`), then the polyfill. No `any`.
- The final `tsconfig.json`: `target` `es2015`, `lib` `["es2015", "dom"]`, `allowJs` and `checkJs` on, 0 errors.

## Expected result

`tsc` prints nothing. **Console** (the inline script is on):

```
--- ES5 ---
Shop: Souk Online
Argan oil x2: 240 DH
Mint tea x3: 105 DH
Tajine pot x1: 250 DH
Customer: Amina · coupon: none
Last item: Tajine pot
Total: 595 DH
Before the polyfill: undefined
at(0): 10 · at(-1): 30 · at(5): undefined
Same as the real one: true
--- TS ---
Shop: Souk Online
Argan oil x2: 240 DH
Mint tea x3: 105 DH
Tajine pot x1: 250 DH
Customer: Amina · coupon: none
Last item: Tajine pot
Total: 595 DH
Order #2048 → Fès · fee 40 DH
Order #2049 → unknown city · fee 40 DH
```

## Done when

- [ ] Task 1: `checkJs` on, the errors written down, the 2 bugs fixed, and the "silent bug" answer
- [ ] Task 2: `CartItem`, `Customer`, typed destructuring, `.at(-1)` handled, and the TS block matches the ES5 block
- [ ] Task 3: `Order`, `getCity`, the 2 order lines, and what `es2015` did to `**`, `?.`, `??`
- [ ] Task 4: the runtime error, the `lib` error, the typed polyfill, the 3 test lines, and the arrow-function error
- [ ] Task 5: 3 answers
- [ ] Rules: the final `tsconfig.json`, 0 errors

## Bonus (optional)

Do the same for `Array.prototype.findLast` (ES2023, [JS S11 §17](../../../../md/JS_S11.md#17-find-findlast-findindex-findlastindex)): delete it in the inline script, add its signature to your `interface Array<T>` (`findLast(fn: (item: T) => boolean): T | undefined`), and write the polyfill. Test: `[5, 12, 8, 130, 44].findLast((n) => n > 10)` → `44`. Which part of TypeScript makes `n` a `number` in that call?

## Hints

<details><summary>Task 1</summary>

`checkJs` turns on type checking in `.js` files: there are no annotations, but TypeScript **infers** the types of `cart` and `customer` from their values ([TS_S03 §4](../../../../../ts/md/TS_S03.md#javascript-support-allowjs--checkjs)). One misspelled name can give several error lines.

</details>

<details><summary>Task 2</summary>

A type for a destructured parameter goes **after** the whole pattern: `({ price, qty }: CartItem): number => …` ([TS_S05 §7](../../../../../ts/md/TS_S05.md#renaming-with-a-colon), the warning). `cart.at(-1)` is `CartItem | undefined`: use `?.` and `??`, like the coupon.

</details>

<details><summary>Task 3</summary>

`**` is ES2016, `?.` and `??` are ES2020: newer than the target, so `tsc` writes older code that does the same. Arrow functions and template literals are ES2015.

</details>

<details><summary>Task 4</summary>

`declare var realAt: typeof Array.prototype.at;`: `typeof` in a type gives the type of a value ([TS_S10 §2](../../../../../ts/md/TS_S10.md#typescripts-typeof)). In a script (no `import`/`export`), `interface Array<T> { … }` merges with the built-in interface ([TS_S06 §12](../../../../../ts/md/TS_S06.md#declaration-merging)). Inside the polyfill, `this` is the array the method is called on: a regular `function` gets its own `this`, an arrow function takes the `this` around it (here: the global one).

</details>

<details><summary>Task 5</summary>

Read the note under the ES5 output in [TS_S05 §8](../../../../../ts/md/TS_S05.md#target-es5), and [JS S17 §10](../../../../md/JS_S17.md#10-configuring-babel-and-polyfilling). Types are promises TypeScript trusts ([TS_S17 §6](../../../../../ts/md/TS_S17.md#a-global-variable-from-an-html-file), the warning).

</details>
