# 12.11 — Timers (`setTimeout` & `setInterval`): Tea house

> **Main topic:** `setTimeout(callback, ms, ...args)` runs the callback **once** later, and the code after it does **not** wait; extra arguments go to the callback; `clearTimeout(id)` cancels it; `setInterval(callback, ms)` runs it **again and again** until `clearInterval(id)` — [JS_S12.md §11](../../../md/JS_S12.md#11-timers-settimeout--setinterval)
> **Also uses:** spread (S09 §3), `padStart` (S09 §22), date getters (S12 §6), click events (S07)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A tea house page: a tea takes 3 seconds to brew and can be cancelled before it's ready, and a live clock in the corner can be stopped and started again.

## Revise first (10 min)

- [S12 §11 Timers](../../../md/JS_S12.md#11-timers-settimeout--setinterval): the pizza timer (args + cancel) and the clock.

## Starting point

- `index.html` / `style.css`: finished. `.clock` + `.btn-clock`, a `<select class="tea-select">` (values `mint`, `green`, `black`), a `.sugar` input, `.btn-brew`, `.btn-cancel`, and `.status`. The CSS has `status--wait`, `status--ready`, `status--cancel`.
- `script.js`: the elements selected, a `setStatus(text, type)` helper (it sets the text and the right class), and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Who logs first?

In this order in the code: log `'1. Order placed'`, start a timer of 2 seconds that logs `'2. Tea served'`, log `'3. Waiting...'`. Before you run it, write in a comment the order you **expect**. Then check:

```
1. Order placed
3. Waiting...
2. Tea served        (2 seconds later)
```

### Task 2 — Arguments for the callback

`const order = ['mint', 2];` Start a 1-second timer whose callback takes `(tea, sugar)`. Pass the 2 values as **extra arguments** of `setTimeout` (spread `order`):

```
Here is your mint tea with 2 sugars 🍵
```

### Task 3 — Brew a tea

On a click on **Brew**:

1. read the tea and the sugar (a number);
2. show `Brewing mint tea...` (type `wait`);
3. start a 3-second timer that shows `Your mint tea with 2 sugars is ready 🍵` (type `ready`). Pass the tea and the sugar as extra arguments, and **keep the timer id** in a variable the other handlers can see.

### Task 4 — Cancel

1. On a click on **Cancel**: cancel the timer and show `Order cancelled ❌` (type `cancel`). The "ready" message must **never** come after a cancel.
2. Like the spinach in the pizza example: right after starting the timer in Task 3, if the sugar is more than `5`, cancel it straight away and show `Too much sugar: order cancelled ❌` (type `cancel`).

### Task 5 — The clock

Show the time in `.clock` as `hh:mm:ss` (2 digits each) and update it every second with `setInterval`. Keep the interval id.

The clock shows `--:--:--` for 1 second at the start: why? Fix it by calling your update function **once** before `setInterval`.

### Task 6 — Stop and start the clock

The `.btn-clock` button stops the clock (`clearInterval`) and its text becomes `Start clock`. Clicked again, the clock starts again and the text becomes `Stop clock`.

## Rules

- Timer ids live in variables declared **outside** the handlers (`let`).
- Task 3: the tea and sugar reach the callback as `setTimeout` arguments, not read again inside the callback.
- Task 6: never 2 intervals running at the same time.

## Expected result

- Console, with both tasks in the file:

  ```
  1. Order placed
  3. Waiting...
  Here is your mint tea with 2 sugars 🍵    (after 1 s)
  2. Tea served                              (after 2 s)
  ```

- Brew mint with 2 sugars → yellow `Brewing mint tea...`, 3 s later green `Your mint tea with 2 sugars is ready 🍵`.
- Brew, then Cancel within 3 s → red `Order cancelled ❌`, and nothing else later.
- Brew black with 8 sugars → red `Too much sugar: order cancelled ❌` at once.
- The clock ticks every second; the button stops it, then starts it again.

## Done when

- [ ] Task 1: the order predicted, then explained
- [ ] Task 2: extra arguments with spread
- [ ] Task 3: a 3-second brew with arguments, id kept
- [ ] Task 4: cancel by button, and cancel on a condition
- [ ] Task 5: a clock with no empty first second
- [ ] Task 6: stop / start with one button, never 2 intervals

## Bonus (optional)

1. Click **Brew** twice quickly: 2 teas are brewing, and **Cancel** only stops the last one. Fix it: cancel the previous timer before starting a new one.
2. Show a countdown in the status while brewing: `Brewing mint tea... 3`, `2`, `1` (a `setInterval` next to the `setTimeout`, stopped when the tea is ready or cancelled).

## Hints

<details><summary>Task 1</summary>

`setTimeout` only **registers** the callback and moves on. The callback runs when the time is up, after all the code that's already running.

</details>

<details><summary>Task 3</summary>

Everything after the delay is handed to the callback, in the same order as its parameters.

</details>

<details><summary>Task 5</summary>

`setInterval` waits one full interval before the **first** call. Put the update in a named function, call it once, then give the same function to `setInterval`.

</details>

<details><summary>Task 6</summary>

A `let` for the interval id: after `clearInterval`, set it to `null`. The button checks it to know whether to stop or start.

</details>
