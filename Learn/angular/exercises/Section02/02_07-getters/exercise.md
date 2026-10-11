# 02.07 — Getters: Pizza Roma Order

> **Main topic:** getters for computed values — [NG_S02_2.md §6](../../../md/NG_S02_2.md#6-getters-for-computed-values)
> **Also uses:** string interpolation (S02.2 §3), property binding (S02.2 §4), template literals and the ternary operator (JavaScript)
> **Time:** ~50 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The order summary needs values that aren't stored anywhere: the image path, a title like `3 × Large Margherita`, the subtotal, the delivery cost, the total and a hint about free delivery. You compute each one in a **getter**, and the template only shows getter names. Then you switch to another order, and every value is computed again. You train keeping the template simple and putting the logic in the class.

## Revise first (10 min)

- [§6 Getters for Computed Values](../../../md/NG_S02_2.md#6-getters-for-computed-values): `get name() { return …; }`, `this.` inside the class, no `()` in the template.
- [§4 Property Binding](../../../md/NG_S02_2.md#4-property-binding): `[src]` and `[alt]`.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/order-data.ts`: two orders (`ORDER` and `SMALL_ORDER`) and two prices: `DELIVERY_FEE` (4 €) and `FREE_DELIVERY_FROM` (30 €). Don't change this file.
- `src/app/order-summary/order-summary.ts`: the `OrderSummary` class, with `order = ORDER;` and a `TODO` where the getters go.
- `src/app/order-summary/order-summary.html`: the summary, with words in CAPITALS where the values go, and an empty `<img />`.
- `public/assets/pizzas/`: `margherita.svg` and `funghi.svg`.

The shop's delivery rule: if the pizzas cost **30 € or more**, delivery is **free**. Otherwise it costs **4 €**.

## Tasks

### Task 1 — The image

Write a getter `imagePath` that returns `assets/pizzas/` followed by the order's `image`. Bind the `<img>`'s `src` to it.

### Task 2 — The title

Write a getter `title` that returns the quantity, `×`, the size and the pizza name, with spaces: `3 × Large Margherita`. Use it in two places: in the `<h2>` (replacing `TITLE`) and as the image's `alt`.

Then try a mistake on purpose: write `{{ title() }}` in the `<h2>`. Copy the error **code** from the terminal into `answers.md`, then remove the `()`.

### Task 3 — The prices

Write three getters that return **numbers**:

| Getter | Returns | For `ORDER` |
|---|---|---|
| `subtotal` | unit price × quantity | `36` |
| `deliveryCost` | `0` if `subtotal` is 30 or more, otherwise `4` (use the two constants from `order-data.ts`) | `0` |
| `total` | `subtotal` + `deliveryCost` | `36` |

A getter can use another getter: inside the class, with `this.` and without `()`.

Show `subtotal` and `total` in place of `SUBTOTAL` and `TOTAL`.

### Task 4 — The texts

Write two getters that return **strings**:

| Getter | Returns | For `ORDER` | For `SMALL_ORDER` |
|---|---|---|---|
| `deliveryText` | `Free 🎉` when the delivery cost is 0, otherwise the cost and ` €` | `Free 🎉` | `4 €` |
| `hint` | `You get free delivery!` when delivery is free, otherwise how much more is needed | `You get free delivery!` | `Add 10 € more for free delivery` |

Show them in place of `DELIVERY` and `HINT`.

### Task 5 — Another order

Change `order` to `SMALL_ORDER` (and the import). Don't touch the template or the getters. Check that every value on the page matches the **Expected result** for `SMALL_ORDER`. Then set it back to `ORDER`.

## Rules

- The template only uses getter names and `order.customer`: no `+`, `*`, `?` or `:` in the template.
- No getter is called with `()` in the template.
- Never type `36`, `30` or `4` in the class: use `this.order` and the two constants.
- Don't change `order-data.ts`.

## Expected result

With `ORDER`:

```
3 × Large Margherita
Order for Nadia
Pizzas      36 €
Delivery    Free 🎉
Total       36 €
You get free delivery!
```

The image shows the margherita, with `alt="3 × Large Margherita"`.

With `SMALL_ORDER` (Task 5):

```
2 × Medium Funghi
Order for Omar
Pizzas      20 €
Delivery    4 €
Total       24 €
Add 10 € more for free delivery
```

## Done when

- [ ] Task 1: the image shows, from the `imagePath` getter
- [ ] Task 2: the title shows in the `<h2>` and the `alt`, and the TS error code for `title()` is written down
- [ ] Task 3: `subtotal`, `deliveryCost` and `total` are numbers, and `total` uses the other two
- [ ] Task 4: both texts change with the delivery cost
- [ ] Task 5: `SMALL_ORDER` shows the right values, without changes in the template
- [ ] Rules: no math or ternary in the template, no hard-coded prices in the class

## Bonus (optional)

Write a getter `isFreeDelivery` that returns `true` or `false`, and use it in `deliveryCost`, `deliveryText` and `hint` instead of repeating the comparison. Does the page still show the same values for both orders?

## Hints

<details><summary>Task 1</summary>

It's the `imagePath` getter from [§6](../../../md/NG_S02_2.md#6-getters-for-computed-values), with `this.order` instead of `this.selectedUser`.

</details>

<details><summary>Task 2</summary>

A template literal makes this easy: `` `${…} × ${…} ${…}` ``. The error message says what a getter is not.

</details>

<details><summary>Task 3</summary>

Import `DELIVERY_FEE` and `FREE_DELIVERY_FROM` in the same import line as `ORDER`. `deliveryCost` is a ternary: `condition ? 0 : DELIVERY_FEE`.

</details>

<details><summary>Task 4</summary>

`hint` needs `FREE_DELIVERY_FROM - this.subtotal` when delivery isn't free. You can write the getter with an `if` and two `return`s, or with a ternary.

</details>
