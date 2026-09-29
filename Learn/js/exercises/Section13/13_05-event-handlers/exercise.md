# 13.05 — Types of events & event handlers: Café events lab

> **Main topic:** `addEventListener(type, fn)` / `removeEventListener(type, fn)` (needs a **named** function); listening only once, or only for a while (`setTimeout` + remove); the old `onclick = fn` property (only **one** handler: a second one overwrites it); never `onclick="..."` in the HTML; `mouseenter` (no bubbling) vs `mouseover` (bubbles, fires again for children) — [JS_S13.md §5](../../../md/JS_S13.md#5-types-of-events--event-handlers)
> **Also uses:** `setTimeout` (S12 §11), `keydown` + `e.key` (S07), `classList` (S13 §3)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A small "events lab" on the café page: a promo that shows once, a lucky button that works only in the first 5 seconds, a button with 2 handlers, an old-school button to modernise, and a card that shows the difference between `mouseenter` and `mouseover`.

## Revise first (10 min)

- [S13 §5 Types of Events & Event Handlers](../../../md/JS_S13.md#5-types-of-events--event-handlers): the 3 ways to attach a handler, why `addEventListener` wins, and `mouseenter` vs `mouseover`.

## Starting point

- `index.html` / `style.css`: finished. `.promo` + `.toast` (hidden), `.btn-lucky` + `.lucky-msg`, `.btn-order`, `.btn-old` (it has an `onclick` **attribute**), `.order-log`, and a `.card` with 3 children plus 2 counters.
- `script.js`: every element selected, a `logOrder(text)` helper that adds a line to `.order-log`, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Only the first time

When the mouse **enters** `.promo`, show the toast (remove `hidden`) and log `Promo seen`. It must happen only the **first** time: the handler removes itself.

### Task 2 — Only for 5 seconds

A click on **Lucky cup** shows `🍀 You won a free tea!` in `.lucky-msg`. After 5 seconds from page load, remove the listener and show `Too late, the lucky cup is gone`.

### Task 3 — On-property vs `addEventListener`

1. Set `btnOrder.onclick` to a function that calls `logOrder('onclick A')`, then set it **again** to one that calls `logOrder('onclick B')`.
2. Add 2 listeners with `addEventListener`: `logOrder('listener 1')` and `logOrder('listener 2')`.

One click on **Order a tea** adds:

```
• onclick B
• listener 1
• listener 2
```

Where did `onclick A` go?

### Task 4 — No more HTML attributes

`.btn-old` has an `onclick="..."` attribute in the HTML. Delete it from `index.html` and do the same job in JS (with `logOrder('old button, new way')` instead of the `alert`). Why is the HTML attribute a bad idea?

### Task 5 — `mouseenter` vs `mouseover`

On `.card`, listen to **both** `mouseenter` and `mouseover`: each one adds 1 to its own counter on the page. Move the mouse into the card, then over its 3 children, then out and in again.

Which counter grows faster, and why? (Think: which one bubbles from the children?)

### Task 6 — Close with Escape

When the toast is visible and the user presses **Escape**, hide it again (listen on `document`, check `e.key`).

## Rules

- Task 1: `removeEventListener` with the **same named** function.
- Task 2: the listener is really removed (not just ignored with a flag).
- Tasks 3–5: no HTML attributes left in `index.html`.

## Expected result

| Action | What you see |
|---|---|
| Hover the promo (1st time) | the green toast appears, console `Promo seen` |
| Hover it again | nothing new in the console |
| Lucky cup in the first 5 s | `🍀 You won a free tea!` |
| After 5 s | `Too late, the lucky cup is gone`, clicks do nothing |
| Order a tea | `onclick B`, `listener 1`, `listener 2` |
| Old-school button | `old button, new way` in the log, no alert |
| Mouse over the card's children | the `mouseover` counter grows much faster than `mouseenter` |
| Escape | the toast hides |

## Done when

- [ ] Task 1: a handler that removes itself
- [ ] Task 2: a listener removed after 5 s
- [ ] Task 3: the overwritten `onclick` explained
- [ ] Task 4: the HTML attribute moved into JS
- [ ] Task 5: `mouseenter` vs `mouseover` counted and explained
- [ ] Task 6: Escape closes the toast

## Bonus (optional)

`addEventListener` has an options object: `{ once: true }` removes the listener after its first run. Redo Task 1 with it. Which version do you find clearer?

## Hints

<details><summary>Task 1</summary>

Store the handler in a `const` first. Inside it, the last line removes the same `const` for the same event type.

</details>

<details><summary>Task 5</summary>

`mouseover` fires on the child you enter, then **bubbles up** to the card, so the card's handler runs again for every child. `mouseenter` does not bubble.

</details>
