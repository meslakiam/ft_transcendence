# 02.19 — Child Components Talk Back: My Grocery Cart

> **Main topic:** list items that emit typed events, and a parent that updates its array — [NG_S02_4.md §9](../../../md/NG_S02_4.md#9-component-communication-completing-tasks)
> **Also uses:** object inputs (S02.4 §6), `@for` / `@if` (S02.4 §1–2), getters (S02.2 §6), `filter` / `find` / `reduce` and `toFixed` (JS S11, S02)
> **Time:** ~60 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

Every line of the cart is a `CartItem` component with three buttons: **−**, **+** and **✕**. The buttons are in the child, but the cart's data lives in the parent (`App`). So the child only **tells** the parent what happened ("increase p1", "remove p4"), and the parent changes the array. The quantities, the line totals and the cart total all follow. You train the up-and-down flow of data between components: data goes down with inputs, events come up with outputs.

## Revise first (10 min)

- [§9 Component Communication: Completing Tasks](../../../md/NG_S02_4.md#9-component-communication-completing-tasks): the `complete` output, `$event`, and `filter` to remove an item.
- [§6 Passing Task Data](../../../md/NG_S02_4.md#6-passing-task-data-to-the-taskcomponent): one input with the whole object.
- [Part 3, §7 Typing the EventEmitter](../../../md/NG_S02_3.md#7-typing-the-eventemitter).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/cart-data.ts`: the `CartLine` interface and `CART` (4 lines). Don't change this file.
- `src/app/app.ts` + `app.html`: `App` has `items = CART`, a `@for` with one empty `<app-cart-item />` per line, and a `TOTAL` placeholder.
- `src/app/cart-item/`: the `CartItem` component. Its class is empty, and its template has words in CAPITALS and four buttons.
- All the CSS: finished.

## Tasks

### Task 1 — The line comes in

1. Give `CartItem` a required input `line` of type `CartLine`, and set it from the `@for` in `app.html`.
2. In `cart-item.html`, replace `EMOJI`, `NAME`, `PRICE` (with 2 decimals: `1.20`) and `QUANTITY`.
3. Write a getter `lineTotal`: the price × the quantity, with 2 decimals (`2.40`). Show it in place of `LINE-TOTAL`.

### Task 2 — The events go out

In `CartItem`, create three outputs that each emit the line's `id` (a string): `remove`, `increase` and `decrease`. Write one method per output (`onRemove()`, `onIncrease()`, `onDecrease()`), and call them from the **✕**, **+** and **−** buttons.

### Task 3 — The parent changes the data

In `App`, write three methods that each receive an `id: string`, and listen to the three events in `app.html` (pass `$event`):

| Method | What it does |
|---|---|
| `onRemove(id)` | replaces `items` with a new array **without** that line (`filter`) |
| `onIncrease(id)` | finds the line (`find`) and adds 1 to its `quantity` |
| `onDecrease(id)` | finds the line: if its quantity is `1`, removes the line (call `onRemove`); otherwise takes 1 away |

`find` may return `undefined`: check the result before you change it.

### Task 4 — The total and the empty cart

1. Write a getter `total` in `App`: the sum of price × quantity of every line (`reduce`), with 2 decimals. Show `Total: 11.80 €` in place of `TOTAL`.
2. When the cart is empty, show `<p class="empty">Your cart is empty</p>` **instead of** the `<ul>`.

## Rules

- `CartItem` never changes `line`: it only emits ids.
- `App` never reaches into a `CartItem`: it only reacts to events.
- Every output is typed (`<string>`), and every handler parameter too.
- Don't change `cart-data.ts`.

## Expected result

Each line looks like: `🥖  Baguette / 1.20 € each   −  2  +   2.40 €  ✕`.

| You do | Lines (quantity → line total) | Total |
|---|---|---|
| (start) | Baguette **2** → `2.40 €` · Goat cheese **1** → `4.50 €` · Apples **5** → `3.00 €` · Milk **2** → `1.90 €` | `Total: 11.80 €` |
| + on Baguette | Baguette **3** → `3.60 €` | `Total: 13.00 €` |
| − on Goat cheese (quantity 1) | the Goat cheese line disappears | `Total: 8.50 €` |
| ✕ on Milk | the Milk line disappears | `Total: 6.60 €` |
| − on Apples | Apples **4** → `2.40 €` | `Total: 6.00 €` |
| ✕ on Apples, then ✕ on Baguette | the dashed box `Your cart is empty` | `Total: 0.00 €` |

## Done when

- [ ] Task 1: each line shows its data and its line total
- [ ] Task 2: the three buttons emit the line's id through three typed outputs
- [ ] Task 3: remove, increase and decrease work, and quantity 1 − removes the line
- [ ] Task 4: the total follows every click, and the empty box shows at the end
- [ ] Rules: the child only emits, the parent only reacts

## Bonus (optional)

Add a **Clear cart** button under the total, shown only when the cart isn't empty: it empties `items` in one click. Then add a line count to the title: `🛒 My cart (4)`. Does it follow when you remove lines?

## Hints

<details><summary>Task 1</summary>

`[line]="item"` in the loop. A number has a `toFixed(2)` method that returns a string with 2 decimals: you can call it inside `{{ }}` or in a getter.

</details>

<details><summary>Task 2</summary>

It's the `complete` output of [§9](../../../md/NG_S02_4.md#9-component-communication-completing-tasks), three times: `@Output() remove = new EventEmitter<string>();` and `this.remove.emit(this.line.id);`.

</details>

<details><summary>Task 3</summary>

`(remove)="onRemove($event)"`. In `onIncrease`, `find` gives you the **same** object that's in the array: changing its `quantity` changes the data the child shows.

</details>

<details><summary>Task 4</summary>

`reduce((sum, item) => sum + item.price * item.quantity, 0)`. For the empty cart: `@if (items.length === 0) { … } @else { <ul> … </ul> }`.

</details>
