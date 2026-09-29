# 12.12 — Bankist step: the logout timer, as a café Wi-Fi session

> **Main topic:** the Bankist logout timer on a new app: a `tick` function that shows `mm:ss` (`Math.trunc(time / 60)`, `time % 60`, `padStart`), logs out at 0 and **then** decreases `time`; `tick()` called once, then `setInterval(tick, 1000)`; the function returns the id; a **global** timer variable so the timer can be reset on activity and never runs twice — [JS_S12.md §12](../../../md/JS_S12.md#12-bankist-logout-timer)
> **Also uses:** `find` (S11 §17), `%` (S12 §3), form `submit` + `preventDefault` (S11 §18), `classList` (S07)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome

## Goal

A café gives each table a Wi-Fi code. After connecting, the guest has 30 seconds of **idle** time: every page they load resets the countdown; at `00:00` they are disconnected. Another table can connect on the same screen, and only one countdown may ever run.

## Revise first (10 min)

- [S12 §12 Bankist: Logout Timer](../../../md/JS_S12.md#12-bankist-logout-timer): `startLogOutTimer`, why `time--` comes after the check, why `tick` is called once before `setInterval`, and the `if (timer) clearInterval(timer)` line.

## Starting point

- `index.html` / `style.css`: finished. `.message`, a `.connect` form with `.connect__code`, and a `.session` box (hidden with `hidden`) with `.welcome`, `.timer`, `.pages__count`, `.btn-browse`, `.btn-disconnect`.
- `script.js`: `guests` (2 codes), `SESSION_SECONDS = 30`, the elements selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — `startSessionTimer`

Write `startSessionTimer()` like `startLogOutTimer`:

- `let time = SESSION_SECONDS;`
- a `tick` function: show `mm:ss` in `.timer`; if `time` is `0`, stop the interval, hide `.session` and show `Session expired. Type your code again.` in `.message`; then `time--`;
- call `tick()` once, start the interval, and **return** its id.

### Task 2 — Connect

On submit of the form: find the guest whose `code` matches the input (uppercase it first, so `mint24` works too).

- Found: show `.session`, `Connected: Table 4` in `.welcome`, `Enjoy the Wi-Fi ☕` in `.message`, reset the pages count to `0`, empty the input, and start the timer (keep its id in a global `let timer`).
- Not found: `Wrong code` in `.message`.

The timer shows `00:30` at once (not after 1 second), then `00:29`, `00:28`...

### Task 3 — Activity resets the timer

A click on **Load a page** adds 1 to the pages count and restarts the countdown from `00:30`.

### Task 4 — One timer only

Connect with `MINT24`, wait until about `00:20`, then connect with `ATLAS7`. The welcome says `Connected: Table 7`, and the timer starts again from `00:30` and counts down **smoothly**.

Remove your "stop the old timer" line for a moment and try again: what do you see on the timer? Put the line back.

### Task 5 — Disconnect

**Disconnect** stops the timer, hides `.session`, and shows `See you soon 👋`.

## Rules

- `time--` comes **after** the `0` check, so `00:00` is shown before logging out.
- One global `timer` variable; every start first stops the old one.
- `startSessionTimer` returns the id; the caller keeps it.

## Expected result

| Action | What you see |
|---|---|
| Code `XYZ` | `Wrong code` |
| Code `mint24` | session shown, `Connected: Table 4`, timer `00:30` at once, then counting down |
| Load a page (at ~`00:18`) | pages `1`, timer back to `00:30` |
| Code `ATLAS7` (at ~`00:20`) | `Connected: Table 7`, pages `0`, timer `00:30`, counting down smoothly |
| Wait until the end | `00:00` shows, then the session hides and `Session expired. Type your code again.` |
| Connect again, then Disconnect | session hidden, `See you soon 👋`, no timer running |

## Done when

- [ ] Task 1: `tick` with `mm:ss`, logout at 0, `time--` last, id returned
- [ ] Task 2: connect with `find`, timer shown at once
- [ ] Task 3: activity restarts the countdown
- [ ] Task 4: switching table never runs 2 timers (and you saw what happens if it does)
- [ ] Task 5: disconnect stops everything

## Bonus (optional)

1. In the last 10 seconds, make `.timer` blink or turn orange (add a class when `time <= 10`; add it to the CSS).
2. Why can `tick` use `clearInterval(timer)` in the lesson even though `const timer = setInterval(...)` comes **after** the first `tick()` call? (Think: when does `tick` read `timer` for the first time?)

## Hints

<details><summary>Task 1</summary>

Minutes: `time` divided by 60 without decimals; seconds: the remainder by 60. Both as strings with `padStart(2, 0)`.

</details>

<details><summary>Task 3</summary>

Restart = the same 2 lines as in the lesson's transfer and loan handlers: stop the old interval, then keep the id of a new one.

</details>

<details><summary>Task 4</summary>

With 2 intervals, each one has its own `time`: the screen shows one, then the other, every second.

</details>
