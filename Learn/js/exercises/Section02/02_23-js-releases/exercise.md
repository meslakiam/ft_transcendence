# 02.23 — JS Releases (ES5, ES6+, ESNext): Modernize an old shop script

> **Main topic:** the JS versions, backwards compatibility ("don't break the web"), transpiling and polyfilling — [JS_S02.md §23](../../../md/JS_S02.md#23-js-releases-es5-es6-esnext)
> **Also uses:** array methods `forEach` / `reduce` / `at` (S11), `??` / `?.` / destructuring (S09), prototypes and `this` (S14 §5, S08), IIFE and `call` (S10), Babel and polyfills (S17 §10)
> **Time:** ~75 min · **Run:** open `index.html` in Chrome → console

## Goal

A shop still runs a script written in 2012, in ES5. You find out which version each modern feature comes from, rewrite the old script in modern JS with the same output, then do the opposite job by hand: turn modern code into ES5, like Babel does. Last, you write a real polyfill for a method that old browsers don't have. You train what "ES6+", "transpile" and "polyfill" really mean.

## Revise first (10 min)

- [S02 §23 JS Releases](../../../md/JS_S02.md#23-js-releases-es5-es6-esnext): the timeline, backwards compatibility, and the table of support.
- [S17 §10 Babel and Polyfilling](../../../md/JS_S17.md#10-configuring-babel-and-polyfilling): **transpiling vs polyfilling**.
- [S14 §5 Prototypes](../../../md/JS_S14.md#5-prototypes): a method on `Array.prototype` is shared by every array.

## Starting point

- `old-shop.js`: the 2012 script, in ES5. It runs inside an IIFE (`(function () { … })();`), so its `var`s don't leak into the global scope. **Don't change this file.** It already prints its 8 lines.
- `script.js`: one `// TODO Task N` marker per task. Under Task 3 there is a **modern snippet** to turn into ES5. Under Task 4 there are 2 lines that **remove** `Array.prototype.at`, to act like an old browser.
- `index.html`: a timeline of the versions (just for the look). It loads `old-shop.js`, then `script.js`, both with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — Which version?

Fill the table in `script.js` (as comments). All the answers are somewhere in your notes: search the md files for `ES20`. For each feature, write:
- the version: `ES6 (2015)`, `ES2017`, `ES2018`, … `ES2024`
- **transpile** (Babel can rewrite it as ES5 syntax) or **polyfill** (it's a function or method that must be added to old browsers)

| # | Feature | Example |
|---|---|---|
| 1 | `let` / `const` | `const x = 1;` |
| 2 | template literals | `` `Hi ${name}` `` |
| 3 | arrow functions | `x => x * 2` |
| 4 | classes | `class Shop {}` |
| 5 | `async` / `await` | `await fetch(url)` |
| 6 | spread on objects | `{ ...customer }` |
| 7 | `flat` | `[[1], [2]].flat()` |
| 8 | nullish coalescing | `a ?? b` |
| 9 | optional chaining | `order.delivery?.city` |
| 10 | numeric separators | `1_000_000` |
| 11 | `at` | `cart.at(-1)` |
| 12 | `Object.groupBy` | `Object.groupBy(cart, fn)` |

### Task 2 — Modernize the 2012 script

In `script.js`, rewrite `old-shop.js` in modern JS. Same data, same output, but the header line is `--- ES6+ ---`. Use:
- `const` (and `let` only if a value really changes)
- an arrow function `lineTotal`, with **destructuring** in its parameter
- template literals, no `+` between strings
- `forEach` for the lines, `reduce` for the total (no classic `for` loop)
- `??` for the coupon, `.at(-1)` for the last item

```
--- ES6+ ---
Shop: Souk Online
Argan oil x2: 240 DH
Mint tea x3: 105 DH
Tajine pot x1: 250 DH
Customer: Amina · coupon: none
Last item: Tajine pot
Total: 595 DH
```

The console now shows the ES5 block, then your ES6+ block: apart from the header, they must be the same, line by line.

Answer in a comment: `old-shop.js` still works perfectly in a 2026 browser. Which rule of §23 makes that true?

### Task 3 — Be Babel

Under `// TODO Task 3` there is a modern snippet. It prints:

```
Order #2048 → Fès · fee 40 DH
Order #2049 → unknown city · fee 40 DH
```

Below it, rewrite the snippet **by hand in ES5**, inside its own IIFE (like `old-shop.js`, so the names don't clash). The ES5 version prints the same 2 lines. In ES5 there is: no `const` / `let`, no arrow function, no template literal, no `?.`, no `??`, no `**`.

Then answer in a comment: `a ?? b` and `a || b` are not the same. Give one value of `a` where they give different results, and explain why your ES5 version must check `null` **and** `undefined`.

### Task 4 — Write a polyfill

The 2 lines under `// TODO Task 4` delete `Array.prototype.at`, so arrays act like in a browser from before 2022. Below them:

1. Log `` `Before the polyfill: ${typeof [].at}` ``.
2. Write the polyfill: **only if** `Array.prototype.at` doesn't exist, add a function to it that takes an `index` and returns the element. A negative index counts from the end.
3. Test it on `const prices = [10, 20, 30];` and compare with the real method, saved in `realAt`:

```
Before the polyfill: undefined
at(0): 10 · at(-1): 30 · at(5): undefined
Same as the real one: true
```

The last line compares `prices.at(-1)` with `realAt.call(prices, -1)`.

Answer in a comment: why must the polyfill be a regular `function`, and not an arrow function?

### Task 5 — Backwards, not forwards

Answer these 4 questions in comments:
1. `typeof null` has been `'object'` since 1995, and everybody knows it's a bug. Why is it never fixed?
2. A browser from 2015 loads a file with `const city = order?.city;`. What happens to the **whole file**? Which word from §23 describes this?
3. Why can Babel rewrite `??` as ES5, but not `.at()`?
4. What does **ESNext** mean?

## Rules

- Don't change `old-shop.js` or the 2 lines that delete `at`.
- Task 2: no `var`, no `function` keyword, no `+` between strings, no classic `for` loop.
- Task 3 (your ES5 version): only ES5. No `let`, `const`, `=>`, backticks, `?.`, `??`, `**`, destructuring.
- Task 4: feature detection first (`if (!Array.prototype.at)`), then the polyfill.

## Expected result

```
--- ES5 ---
Shop: Souk Online
Argan oil x2: 240 DH
Mint tea x3: 105 DH
Tajine pot x1: 250 DH
Customer: Amina · coupon: none
Last item: Tajine pot
Total: 595 DH
--- ES6+ ---
Shop: Souk Online
Argan oil x2: 240 DH
Mint tea x3: 105 DH
Tajine pot x1: 250 DH
Customer: Amina · coupon: none
Last item: Tajine pot
Total: 595 DH
Order #2048 → Fès · fee 40 DH
Order #2049 → unknown city · fee 40 DH
Order #2048 → Fès · fee 40 DH
Order #2049 → unknown city · fee 40 DH
Before the polyfill: undefined
at(0): 10 · at(-1): 30 · at(5): undefined
Same as the real one: true
```

## Done when

- [ ] Task 1: 12 features with version and transpile/polyfill (check with the last hint)
- [ ] Task 2: the ES6+ block matches the ES5 block, and the "which rule" answer
- [ ] Task 3: the ES5 version prints the same 2 lines, and the `??` vs `||` answer
- [ ] Task 4: the polyfill passes the 3 lines, and the "why not arrow" answer
- [ ] Task 5: 4 answers
- [ ] Rules: ES5 only in Task 3, no `var` in Task 2

## Bonus (optional)

Write a polyfill for `Array.prototype.findLast` (ES2023, S11 §17) the same way: delete it, detect it, add it. Test: `[5, 12, 8, 130, 44].findLast(n => n > 10)` → `44`. Then check a real project: in a Parcel project from S17, add a `"browserslist"` to `package.json` and build. Does the bundle still contain `??`?

## Hints

<details><summary>Task 2</summary>

`const lineTotal = ({ price, qty }) => price * qty;` takes the whole item and picks the 2 properties it needs. `reduce((sum, item) => …, 0)` ([S11 §11](../../../md/JS_S11.md#11-reduce)).

</details>

<details><summary>Task 3</summary>

`o.delivery?.city` → "if `o.delivery` is not `null` and not `undefined`, take `.city`, else `undefined`". `x ?? 'y'` → "if `x` is not `null` and not `undefined`, `x`, else `'y'`". Both are ternaries in ES5. `2 ** 3` is `Math.pow(2, 3)`.
For `??` vs `||`: think of the falsy values that are **not** `null` or `undefined` ([§14](../../../md/JS_S02.md#14-truthy--falsy-values)).

</details>

<details><summary>Task 4</summary>

Inside the function, `this` is the array the method is called on (`prices`), because it's called as `prices.at(…)` (S08). An arrow function has no own `this` ([S03 §4](../../../md/JS_S03.md#4-arrow-functions)).
For a negative index: `this[this.length + index]`.

</details>

<details><summary>Task 5</summary>

1. "Don't break the web". 2. A `SyntaxError` stops the whole file before any line runs: JS is not **forwards** compatible. 3. Syntax vs functions: re-read "Transpiling vs polyfilling" in [S17 §10](../../../md/JS_S17.md#10-configuring-babel-and-polyfilling).

</details>

<details><summary>Check your Task 1 table</summary>

1–4: ES6 (2015), transpile · 5: ES2017, transpile (plus `regenerator-runtime`) · 6: ES2018, transpile · 7: ES2019, polyfill · 8–9: ES2020, transpile · 10: ES2021, transpile · 11: ES2022, polyfill · 12: ES2024, polyfill

</details>
