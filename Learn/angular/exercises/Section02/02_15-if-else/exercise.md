# 02.15 — Conditional Content with `@if`: Pizza Order Tracker

> **Main topic:** `@if`, `@else if` and `@else` — [NG_S02_4.md §2](../../../md/NG_S02_4.md#2-conditional-content-with-if--else)
> **Also uses:** optional properties and union types (S02.3 §9), event binding (S02.2 §7)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The order tracker follows a pizza from "placed" to "delivered" (or "cancelled"). The class already knows the order's status, and its buttons already change it. Your job is the template: show the right message for each status, show each button only when it makes sense, show the courier only once there is one, and show the customer's note, or a fallback when there's none. You train rendering markup **only under certain conditions**, and letting TypeScript know what's defined inside an `@if` block.

## Revise first (10 min)

- [§2 Conditional Content with `@if` & `@else`](../../../md/NG_S02_4.md#2-conditional-content-with-if--else): the syntax, the `@else` block, the **Tip** about `@else if`, and why no `?` or `!` is needed inside the block.
- [§9 in Part 3: Possibly Undefined Values](../../../md/NG_S02_3.md#9-typescript-possibly-undefined-values--union-types).

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/order-data.ts`: the types (`OrderStatus`, `Order` with an optional `note`, `Courier`) and the data (`ORDER`, `ORDER_WITHOUT_NOTE`, `COURIER`). Don't change this file.
- `src/app/app.ts`: **finished**. `status` starts as `'placed'`. `onNextStep()` moves it forward (`placed` → `baking` → `on-the-way` → `delivered`) and sets `courier` when the pizza leaves. `onCancel()` sets `'cancelled'`. `courier` is optional: it's `undefined` at first.
- `src/app/app.html`: the order's number and pizza, four `TODO` comments, and the two buttons, always visible for now.
- `app.css`: finished. It styles `.status`, `.courier`, `.note`, `.next` and `.cancel`.

In this exercise you only change `app.html` (and `app.ts` in Task 4, one line).

## Tasks

### Task 1 — One message per status

Replace the Task 1 `TODO` with one `@if` / `@else if` / … / `@else` chain. Each block holds one `<p class="status">`:

| `status` | Message |
|---|---|
| `'placed'` | `📝 Order received. We'll start soon.` |
| `'baking'` | `🔥 Your pizza is in the oven.` |
| `'on-the-way'` | `🛵 Your pizza is on the way!` |
| `'delivered'` | `✅ Delivered. Enjoy your meal!` |
| anything else (`'cancelled'`) | `❌ Order cancelled.` |

Click **Next step** three times and watch the message change.

### Task 2 — Buttons only when they make sense

Wrap each button in its own `@if`:

- **Next step** shows as long as the order is neither `'delivered'` nor `'cancelled'`.
- **Cancel order** shows only while the order is `'placed'` (you can't cancel a pizza that's in the oven).

### Task 3 — The courier

Replace the Task 3 `TODO` with a block that shows `<p class="courier">Your courier: Yanis · 📞 0611 22 33 44</p>`, built from `courier.name` and `courier.phone`, **only when** `courier` is set.

Inside the block, write `courier.name`: no `?.`, no `!`.

Then try it outside the block: add `<p>{{ courier.name }}</p>` just above the buttons, save, and write the error **code** and **message** in `answers.md`. Remove it again.

### Task 4 — The note

Replace the Task 4 `TODO`: when the order has a note, show `<p class="note">Note: Please ring twice</p>` (from `order.note`); otherwise show `<p class="note">No note for this order.</p>`.

To test the second case, change `order = ORDER;` to `order = ORDER_WITHOUT_NOTE;` in `app.ts` (and its import), check the page (`🍕 Diavola`, `No note for this order.`), then change it back.

## Rules

- Only `@if`, `@else if` and `@else`: no `*ngIf`, no ternaries for whole blocks of markup.
- No `?.` and no `!` on `courier` in the template.
- Don't change `onNextStep()`, `onCancel()` or `order-data.ts`.

## Expected result

| You do | Message | Courier | Buttons |
|---|---|---|---|
| (start) | `📝 Order received. We'll start soon.` | — | Next step, Cancel order |
| Next step | `🔥 Your pizza is in the oven.` | — | Next step |
| Next step | `🛵 Your pizza is on the way!` | `Your courier: Yanis · 📞 0611 22 33 44` | Next step |
| Next step | `✅ Delivered. Enjoy your meal!` | `Your courier: Yanis · 📞 0611 22 33 44` | (none) |
| reload, then Cancel order | `❌ Order cancelled.` | — | (none) |

The note line shows `Note: Please ring twice` the whole time (and `No note for this order.` for `ORDER_WITHOUT_NOTE`).

When you inspect the page, the hidden parts are **not in the DOM at all**: no empty `<p>`, no hidden button.

## Done when

- [ ] Task 1: the five messages show at the right time
- [ ] Task 2: each button shows only when it makes sense
- [ ] Task 3: the courier shows from "on the way" on, and the error outside `@if` is written down
- [ ] Task 4: the note and its fallback both work
- [ ] Rules: no `?.` or `!` on `courier`, `app.ts` back to `ORDER`

## Bonus (optional)

Under the message, show `Ready in about 20 minutes` while the pizza is `'placed'` or `'baking'`, and `Arriving in about 10 minutes` while it's `'on-the-way'`. Use one `@if` with `||` for the first case, and an `@else if` for the second. Nothing shows in the other cases.

## Hints

<details><summary>Task 1</summary>

`@if (status === 'placed') { … } @else if (status === 'baking') { … } … @else { … }`. Write `@else if`, with the `@`, and the condition in parentheses.

</details>

<details><summary>Task 2</summary>

"Neither delivered nor cancelled": `status !== 'delivered' && status !== 'cancelled'`.

</details>

<details><summary>Task 3</summary>

`@if (courier) { … }`: inside the block, TypeScript (with Angular's help) knows that `courier` is defined ([§2](../../../md/NG_S02_4.md#2-conditional-content-with-if--else)). Outside the block, it's `Courier | undefined`.

</details>

<details><summary>Task 4</summary>

An empty or missing `note` is falsy, so `@if (order.note)` is enough.

</details>
