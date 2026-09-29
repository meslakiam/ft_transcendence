# 03.02 — Functions: Smoothie bar

> **Main topic:** writing and calling functions, parameters vs arguments, `return`, and a function with no `return` — [JS_S03.md §2](../../../md/JS_S03.md#2-functions)
> **Also uses:** template literals (S02 §10), `Number()` (S02 §13)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A smoothie bar needs small reusable pieces of code: print the menu, describe a smoothie, compute its price, log a full order. You write each one as a function, call it many times with different arguments, and test the edge cases: a missing argument, an extra argument, code after `return`, and a function that returns nothing.

## Revise first (10 min)

- [S03 §2 Functions](../../../md/JS_S03.md#2-functions): the anatomy (name, parameters, body, `return`), parameters vs arguments, and the 5 bullet points under it.

## Starting point

- `script.js`: 2 constants, `BASE_PRICE` and `PRICE_PER_FRUIT`, and one `// TODO Task N` marker per task.
- `index.html`: the smoothie bar menu (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

## Tasks

### Task 1 — A function with no parameters

Write `printMenu()`. It takes nothing, returns nothing, and logs 2 lines. Call it **twice** (the menu is shown when the bar opens, and again when a customer asks):

```
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
```

Answer in a comment: the bar adds Kiwi to the menu. How many lines of code do you change? What would it be without the function? That's **DRY**.

### Task 2 — Parameters and `return`

Write `makeSmoothie(bananas, strawberries)`. It **returns** (doesn't log) a string. Store the first result in a `const`, then log it. Log the second one directly:

`makeSmoothie(2, 5)` → `Smoothie with 2 bananas and 5 strawberries.`
`makeSmoothie(0, 3)` → `Smoothie with 0 bananas and 3 strawberries.`

In a comment, label one **parameter** and one **argument** from your code.

### Task 3 — Too few, too many arguments

Log these 2 calls, and write in a comment what happens to the missing argument and to the extra one:

`makeSmoothie(4)` → `Smoothie with 4 bananas and undefined strawberries.`
`makeSmoothie(1, 1, 99)` → `Smoothie with 1 bananas and 1 strawberries.`

### Task 4 — Code after `return`

Write `calcPrice(bananas, strawberries)`: it returns `BASE_PRICE` + (number of fruits × `PRICE_PER_FRUIT`). Put `console.log('Price computed');` **after** the `return` line, inside the function.

`calcPrice(2, 5)` → `31` · `calcPrice(0, 3)` → `19`

Log both. `Price computed` never shows up: write why in a comment. Then delete that line.

### Task 5 — A function that returns nothing

Write `logOrder(customer, bananas, strawberries)`. It **logs** one line (using `makeSmoothie` and `calcPrice`), and has **no** `return`:

```
Order for Sara: Smoothie with 2 bananas and 5 strawberries. Price: 31 DH
```

Then store what it returns: `const result = logOrder('Sara', 2, 5);` and log `result` and its type:

```
undefined undefined
```

Write in a comment why a function can **log** something and still **return** `undefined`.

### Task 6 — Built-in functions are functions too

The next order comes from a form, so the numbers are strings: `'3'` and `'1'`. Call `logOrder('Yassine', …)` with `Number('3')` and `Number('1')` as the arguments:

```
Order for Yassine: Smoothie with 3 bananas and 1 strawberries. Price: 22 DH
```

Then try it once **without** `Number()`, and write in a comment what the price becomes and why. Depending on how you wrote the formula in `calcPrice`, it's either very wrong or still right: explain which one you got.

## Rules

- `makeSmoothie` and `calcPrice` **return** their result. They never log.
- `logOrder` logs and returns nothing. It reuses the 2 other functions.
- Never type a result (`31`, `22`…). Use `BASE_PRICE` and `PRICE_PER_FRUIT`.
- Function declarations only (`function name() {}`). The other 2 ways are for the next exercises.

## Expected result

```
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
🥤 Smoothie Bar — menu
Banana · Strawberry · Mango
Smoothie with 2 bananas and 5 strawberries.
Smoothie with 0 bananas and 3 strawberries.
Smoothie with 4 bananas and undefined strawberries.
Smoothie with 1 bananas and 1 strawberries.
31
19
Order for Sara: Smoothie with 2 bananas and 5 strawberries. Price: 31 DH
undefined undefined
Order for Yassine: Smoothie with 3 bananas and 1 strawberries. Price: 22 DH
```

(The Task 6 test without `Number()` is not in the final output.)

## Done when

- [ ] Task 1: `printMenu` called twice, and the DRY answer
- [ ] Task 2: `makeSmoothie` returns the string, and a parameter and an argument are labeled
- [ ] Task 3: the missing and the extra argument are explained
- [ ] Task 4: `calcPrice` returns the price, and why the line after `return` never runs
- [ ] Task 5: `logOrder` logs, returns `undefined`, and the "log vs return" answer
- [ ] Task 6: the order with `Number()`, and the test without it
- [ ] Rules: return vs log in the right functions

## Bonus (optional)

`Smoothie with 1 bananas` is not good English. Make `makeSmoothie` write `1 banana` and `1 strawberry` for 1, and the plural for anything else. Write a small helper function `fruitText(count, singular, plural)` and call it twice inside `makeSmoothie`.

## Hints

<details><summary>Task 2</summary>

**Parameters** are the names in the definition, **arguments** are the values in the call ([S03 §2](../../../md/JS_S03.md#2-functions)).

</details>

<details><summary>Task 3</summary>

A parameter works like a local variable. If no argument fills it, it's like `let x;` with no value.

</details>

<details><summary>Task 4</summary>

`return` gives back a value **and** leaves the function at once.

</details>

<details><summary>Task 6</summary>

If your formula has `bananas + strawberries`, two strings are joined, not added ([S02 §13](../../../md/JS_S02.md#13-type-conversion--coercion)): `'3' + '1'` is `'31'`, then `'31' * 3` is `93`. If your formula multiplies each fruit first (`bananas * PRICE_PER_FRUIT + …`), `*` converts the strings to numbers before any `+`, so the price stays right, by luck.

</details>
