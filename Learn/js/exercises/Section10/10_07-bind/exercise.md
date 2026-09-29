# 10.07 — `bind`: Café Luna loyalty card

> **Main topic:** `bind` returns a **new** function with `this` fixed (it doesn't call it), the classic fix for methods used as event listeners, preset arguments, and partial application with `bind(null, …)` — [JS_S10.md §7](../../../md/JS_S10.md#7-bind)
> **Also uses:** click events (S07 §3), `this` in listeners (S08 §8), `repeat` (S09 §22), `Math.min` (S12 §2), functions returning functions (S10 §5)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A café's loyalty card is one object with methods: it counts stamps and draws itself on the page. As soon as you give its methods to the buttons, `this` becomes the button and everything breaks. `bind` fixes it, and also lets 2 buttons share the same method with a different preset number. Then you use `bind` for partial application on a tax function, and compare it with a function factory.

## Revise first (10 min)

- [S10 §7 bind](../../../md/JS_S10.md#7-bind): `bookEW`, `bookEW23`, the `buyPlane` listener, `addVAT`, `addTaxRate`, and the table.

## Starting point

- `index.html`: `.stamps`, `.message`, and 3 buttons: `.btn-stamp`, `.btn-double`, `.btn-reset`. It loads `script.js` with `defer`.
- `script.js`: the `loyalty` object (`shop`, `stamps`, `max`) with a TODO for its methods, and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — The card's methods

Add 3 methods to `loyalty` (shorthand), all using `this`:
- `render()`: writes `☕` × stamps then `○` for the rest into `.stamps`; writes `Free coffee unlocked! 🎉` into `.message` when the card is full, else `<n> more for a free coffee`
- `addStamps(n)`: adds `n` stamps, but never more than `max` (`Math.min`), then renders
- `reset()`: back to 0 stamps, then renders

Call `loyalty.render()` when the page loads: `○○○○○` · `5 more for a free coffee`.

### Task 2 — The listener bug

Attach `.btn-stamp` **directly**: `addEventListener('click', loyalty.addStamps)`. Click it. Write the error in a comment, and explain the 2 things that went wrong: what was `this`, and what was `n`?

### Task 3 — `bind` with preset arguments

Fix the buttons with `bind`, and preset the number of stamps:
- `.btn-stamp` → `addStamps` bound to `loyalty`, with `n` preset to `1`
- `.btn-double` → the same method, with `n` preset to `2`
- `.btn-reset` → `reset` bound to `loyalty`

| Click | `.stamps` | `.message` |
|---|---|---|
| *(page load)* | `○○○○○` | `5 more for a free coffee` |
| +1 stamp | `☕○○○○` | `4 more for a free coffee` |
| Double day +2 | `☕☕☕○○` | `2 more for a free coffee` |
| Double day +2 | `☕☕☕☕☕` | `Free coffee unlocked! 🎉` |
| +1 stamp | `☕☕☕☕☕` | `Free coffee unlocked! 🎉` |
| Reset | `○○○○○` | `5 more for a free coffee` |

Write in a comment: the browser still passes the event object when it calls your bound function. Where does it go now?

### Task 4 — Partial application with `null`

`const addTax = (rate, value) => value + value * rate;`. Create `addVAT` with `bind`, presetting the rate to `0.2`. `this` isn't used, so pass `null`:

```
addTax(0.1, 200): 220 · addVAT(100): 120 · addVAT(35): 42
```

Why must `rate` be the **first** parameter of `addTax` for this to work?

### Task 5 — The same with a function that returns a function

Write `addTaxRate(rate)`, which returns a function of `value` (S10 §5). Create `addVAT2 = addTaxRate(0.2)`:

```
addVAT2(100): 120 · addVAT2(35): 42
```

### Task 6 — `call` vs `apply` vs `bind`

Fill the table of §7 in a comment, from memory: does it call the function now? how are the arguments given? what does it return?

## Rules

- The card's data changes only through its methods.
- Every listener is a **bound** method, no arrow wrappers (that's the other fix, not this exercise's).
- `render` is the only method that writes to the page.

## Expected result

**Console:**

```
addTax(0.1, 200): 220 · addVAT(100): 120 · addVAT(35): 42
addVAT2(100): 120 · addVAT2(35): 42
```

**Page:** the 6 rows of the Task 3 table.

The Task 2 error: `TypeError: this.render is not a function`.

## Done when

- [ ] Task 1: 3 methods with `this`
- [ ] Task 2: the listener bug explained (`this` and `n`)
- [ ] Task 3: 3 bound listeners, 2 with preset arguments
- [ ] Task 4: `bind(null, 0.2)`, and why the order of parameters matters
- [ ] Task 5: the factory version
- [ ] Task 6: the table

## Bonus (optional)

Add a second card object `teaCard` for a tea house (`max: 8`), and make **one** extra button give it a stamp, reusing `loyalty.addStamps` with `bind` (not a copy of the method). What else must change so `render` draws the tea card in its own elements?

## Hints

<details><summary>Task 2</summary>

In a listener, `this` is the element, and the first argument is the **event object**. So `this.stamps` is `undefined`, `n` is a `MouseEvent`, and `this.render` doesn't exist on a button.

</details>

<details><summary>Task 3</summary>

`loyalty.addStamps.bind(loyalty, 1)`: `this` = `loyalty`, first argument fixed to `1`. The browser's event object becomes an extra argument that `addStamps` simply ignores.

</details>

<details><summary>Task 4</summary>

Preset arguments fill the parameters **from the left**. To fix the rate, it has to be first.

</details>

