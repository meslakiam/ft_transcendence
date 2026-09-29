# 17.14 — Let's fix some bad code: part 2

> **Main topic:** making the code **functional**: `Object.freeze` for immutable data (shallow!), a **pure** `addOrder(state, limits, ...)` that returns a new array (or the same state) instead of pushing, `checkOrders` with `map` + spread (new objects only for flagged entries), `logBigOrders` with `filter` → `map` → `join` (the separator only between items); every call gives a **new state**; some side effects (logging) stay, in few places — [JS_S17.md §14](../../../md/JS_S17.md#14-lets-fix-some-bad-code-part-2)
> **Also uses:** declarative and functional principles (S17 §13), spread (S09 §3), ternaries (S02 §21)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Take the clean code of part 1 (17.12) and remove every mutation: frozen data, pure functions that return new states, and array methods instead of loops. Same results, and the original `orders` is never touched.

## Revise first (10 min)

- [S17 §14 Let's Fix Some Bad Code: Part 2](../../../md/JS_S17.md#14-lets-fix-some-bad-code-part-2): the final code and "What changed" (4 points).

## Starting point

- `script.js`: the result of part 1 (it works, but `addOrder` and `checkOrders` change `orders`), and `// TODO` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Freeze the data

Wrap `orders` and `orderLimits` in `Object.freeze`. Run it: which line throws now, and why is that **good** news?

### Task 2 — A pure `addOrder`

`addOrder(state, limits, amount, item, waiter = 'karim')`:

- `getLimit(limits, waiter)` also gets the limits as a parameter;
- don't change the parameter `waiter`: make a `cleanWaiter`;
- return a **new** array with the new order, or the **same** `state` when it's over the limit.

Chain the 3 calls: `orders` → `orders1` → `orders2` → `orders3`.

### Task 3 — `checkOrders` with `map`

`checkOrders(state, limits)` returns a new array: a **new** object with `flag: 'needs manager'` for the orders over the limit, the same object for the others. Store it in `finalOrders`.

### Task 4 — `logBigOrders` with `filter` + `map` + `join`

`logBigOrders(state, bigLimit)`: filter the big ones, map to the emoji, join with `' / '`, log it. (Still impure: `console.log` is a side effect, and that's fine.)

### Task 5 — Prove it

```
🎂 / 🎉 / 🎈
6 → 7 → 8 → 8 · same after Youssef: true
Flagged: Wedding cake 🎂, Party menu 🎉
Original still has no flags: true
TypeError: Cannot add property 6, object is not extensible
```

(Line 2: the lengths of `orders`, `orders1`, `orders2`, `orders3`, and whether `orders3` is the very same array as `orders2`. Line 5: try to `push` into `orders` in a `try...catch`.)

Then do `orders[0].amount = 9999` and log it. It works: why? What would you need to protect it?

## Rules

- No `push`, no `=` on an order's property, no loops (except the Task 5 test on purpose).
- Every function gets what it needs as parameters: no reading of the global `orders` / `orderLimits` inside.

## Expected result

```
🎂 / 🎉 / 🎈
6 → 7 → 8 → 8 · same after Youssef: true
Flagged: Wedding cake 🎂, Party menu 🎉
Original still has no flags: true
TypeError: Cannot add property 6, object is not extensible
```

(then the `9999` line: `Object.freeze` is shallow.) The output of `logBigOrders` has no trailing space any more.

## Done when

- [ ] Task 1: frozen data, and the error explained
- [ ] Task 2: a pure `addOrder`, 3 new states
- [ ] Task 3: `checkOrders` with `map` and spread
- [ ] Task 4: `filter` + `map` + `join`
- [ ] Task 5: 5 lines match, and the shallow freeze explained

## Bonus (optional)

`addOrder` has 5 parameters: more than the lesson's "max 3". Group `amount`, `item` and `waiter` into one object parameter (`{ amount, item, waiter = 'karim' }`). Is it easier to read at the call site?

## Hints

<details><summary>Task 2</summary>

A ternary returns either `[...state, { amount, item, waiter: cleanWaiter }]` or `state` itself.

</details>

<details><summary>Task 5</summary>

When the juice is refused, `addOrder` returns `state` unchanged: `orders3 === orders2` checks that it's the **same** array, not a copy.

</details>
