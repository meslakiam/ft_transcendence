# 08.07 — Hoisting in Practice: The disappearing cart

> **Main topic:** real bugs caused by `var` hoisting, `const` / `let` turning a silent bug into a clear error, `var` creating properties on `window`, and the best practices that avoid all of it — [JS_S08.md §7](../../../md/JS_S08.md#7-hoisting-in-practice)
> **Also uses:** TDZ (S08 §6), strict mode (S03 §1), truthy / falsy (S02 §14)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

An online shop's startup script greets the user with `undefined` and **empties their cart on every visit**, and there is no error to explain why. You find out that every line is doing exactly what hoisting says, then you make the bug visible with `const`, and fix it for good with the lesson's best practices. Last, you meet 2 side effects of `var` on the `window` object.

## Revise first (10 min)

- [S08 §7 Hoisting in Practice](../../../md/JS_S08.md#7-hoisting-in-practice): the variables, the functions, the `deleteShoppingCart` bug, `window.x`, and the best practices.
- [S08 §6](../../../md/JS_S08.md#6-hoisting--the-tdz): the table.

## Starting point

- `script.js`: the shop's startup code, **given with its bug**, and 2 `// TODO` markers. There is no `'use strict';` yet, on purpose.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Read the bug

Before you run, write in a comment what each of the 3 first lines will do, using the hoisting table. Then run:

```
Welcome back, undefined!
🗑️ Cart cleared!
Uncaught TypeError: showBadge is not a function
```

Explain in comments:
1. why the name is `undefined` and not an error
2. why the cart is cleared, when there are 3 items (this is the lesson's `numProducts` bug)
3. why `clearCart()` works but `showBadge()` doesn't, when both are written below their call

### Task 2 — Make the bug loud

Add `'use strict';` as the first line, and change the 3 `var` to `const`, **without moving** any line. Run:

```
Uncaught ReferenceError: Cannot access 'userName' before initialization
```

Write in a comment why this is **better** than Task 1, even though the page now shows less.

### Task 3 — Fix it with the best practices

Reorganize the file, **without changing** what each line does:
1. declarations first: the 2 `const` variables, then the functions (make `showBadge` a function declaration too)
2. then the code that uses them

```
Welcome back, Imane!
🛒 3 items
```

The cart is not cleared anymore. Change `itemsInCart` to `0`: now `🗑️ Cart cleared!` shows up **and is correct**. Put `3` back.

### Task 4 — `var` and `window`

Go back to the Task 1 version for a moment (undo, or use a copy): the 3 `var` lines, no strict mode. In the **console**, type:
- `window.userName` and `window.itemsInCart`
- then with your Task 3 version (`const`): the same 2 lines

Write in a comment what you see in each version, and why a `var` at the top level is a problem when a page loads many scripts.

### Task 5 — The `name` trap

In the console of your final page, type these 3 lines one by one:

```js
var name = 42;
name
typeof name
```

Chrome shows `'42'` and `'string'`. Write in a comment what happened: `window` already had a property called `name`, and `var` at the top level **writes into `window`**. Would `let name = 42` have the same problem?

## Rules

- Task 2: only change `var` → `const` and add strict mode; don't move lines.
- Task 3: `const` / `let` only, declarations before use, functions declared before they are called.
- The final file prints the 2 lines of Task 3, with no error.

## Expected result

**Final console:**

```
Welcome back, Imane!
🛒 3 items
```

**Console tests:** with `var`, `window.userName` is `'Imane'` and `window.itemsInCart` is `3`; with `const`, both are `undefined`. `var name = 42` gives the **string** `'42'`.

## Done when

- [ ] Task 1: the 3 lines explained with hoisting
- [ ] Task 2: the loud error, and why it's better
- [ ] Task 3: the reorganized file prints the 2 right lines
- [ ] Task 4: `window` properties with `var` vs `const`
- [ ] Task 5: the `name` trap explained

## Bonus (optional)

Search the Elements tab or MDN for other properties that already exist on `window` (`status`, `top`, `length`…). Try `var top = 'hello';` in the console of a fresh page, then log `top`: it didn't change, and there was no error! Now try `let top = 'hello';`: what happens? Why is that better than the silent `var`?

## Hints

<details><summary>Task 1</summary>

At the time of line 2, `itemsInCart` is hoisted with the value `undefined`, which is falsy, so `!itemsInCart` is `true`. `clearCart` is a function declaration: fully hoisted. `showBadge` is a `var`: hoisted as `undefined`, and `undefined()` is not a function.

</details>

<details><summary>Task 2</summary>

A wrong result with no error can stay hidden for months. An error stops the code on the exact line, with a clear message.

</details>

<details><summary>Task 4</summary>

A top-level `var` becomes a property of the global object, so every script (and every library) shares it and can overwrite it ([§7](../../../md/JS_S08.md#7-hoisting-in-practice), the last lines of code).

</details>

<details><summary>Task 5</summary>

`window.name` is a special browser property that always stores a string. `let` and `const` at the top level create variables in a separate global scope, not on `window`.

</details>
