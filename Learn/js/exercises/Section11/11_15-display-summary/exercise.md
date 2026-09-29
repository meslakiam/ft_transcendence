# 11.15 — Bankist step (`calcDisplaySummary`): Seller dashboard

> **Main topic:** the idea behind Bankist's `calcDisplaySummary`: several chains on the same array (`filter` → `reduce`, `filter` → `map` → `filter` → `reduce`), each for one number of a summary, and an `updateUI` function that refreshes everything at once — [JS_S11.md §15](../../../md/JS_S11.md#15-bankist-calcdisplaysummary)
> **Also uses:** chaining (S11 §14), `Math.abs` (07.04), click events (S07 §3)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → page

## Goal

A marketplace shows each seller a dashboard: total sales, total refunds, the platform's fees, and what the seller really earns. The fee is a percentage of each sale, but the platform only charges it when it's **at least 10 DH** (small sales are free). Each number is one chain on the transactions array; `updateUI` shows them all, and 2 buttons switch between sellers.

## Revise first (10 min)

- [S11 §15 Bankist: calcDisplaySummary](../../../md/JS_S11.md#15-bankist-calcdisplaysummary): the 3 chains and `updateUI`.

## Starting point

- `index.html`: `.shop-name`, `.net`, the 3 summary values (`.sum-in`, `.sum-out`, `.sum-fees`), and 2 buttons (`.btn-seller1`, `.btn-seller2`). It loads `script.js` with `defer`.
- `script.js`: 2 seller objects (`shop`, `feeRate` in %, `transactions`: sales are positive, refunds negative), the labels selected, and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — Sales

Write `calcDisplaySummary(seller)`. First chain: the sum of the sales (positive transactions). Show it in `.sum-in`: `4300 DH`.

### Task 2 — Refunds

Second chain: the sum of the refunds, shown as a **positive** number in `.sum-out`: `420 DH`.

### Task 3 — Platform fees

Third chain, on the sales only: turn each sale into its fee (`sale × feeRate / 100`), keep only the fees of at least 10 DH, and add them up. Show it in `.sum-fees`: `207.5 DH`.

Store the 3 results on the seller object (`seller.sales`, `seller.refunds`, `seller.fees`): Task 4 needs them.

### Task 4 — Net earnings and `updateUI`

Net = sales − refunds − fees. Write `updateUI(seller)`: it shows the shop name (`🏪 Atlas Crafts`), calls `calcDisplaySummary`, and shows the net in `.net`. Call it for `seller1` on load.

### Task 5 — Switch sellers

The 2 buttons call `updateUI` with their seller.

| Seller | Net | Sales | Refunds | Fees |
|---|---|---|---|---|
| Atlas Crafts | `3672.5 DH` | `4300 DH` | `420 DH` | `207.5 DH` |
| Sahara Spices | `571 DH` | `640 DH` | `45 DH` | `24 DH` |

Write in a comment: for Sahara Spices, which sales were free of fees, and why?

## Rules

- Each summary number is **one** chain on `seller.transactions`.
- `calcDisplaySummary` and `updateUI` read only their parameter, never `seller1` directly.
- Every button goes through `updateUI`.

## Expected result

**Page:** the 2 rows of the Task 5 table: Atlas Crafts on load, then each seller when its button is clicked.

## Done when

- [ ] Task 1: sales with `filter` → `reduce`
- [ ] Task 2: refunds shown positive
- [ ] Task 3: fees with a 4-step chain and the 10 DH rule
- [ ] Task 4: net and `updateUI`
- [ ] Task 5: 2 sellers, one function, and the free sales explained

## Bonus (optional)

Add a 4th tile: the **average sale** (sum of sales ÷ number of sales), with 2 decimals. One chain, using the average trick of §13.

## Hints

<details><summary>Task 3</summary>

The same shape as the interest chain of [§15](../../../md/JS_S11.md#15-bankist-calcdisplaysummary): `filter` (sales) → `map` (to fees) → `filter` (≥ 10) → `reduce`.

</details>

<details><summary>Task 5</summary>

8% of 120 is 9.6, under 10.

</details>
