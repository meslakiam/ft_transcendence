# 13.11 — Passing arguments to event handlers: the menu fade

> **Main topic:** a handler only receives the **event**; `handler.bind(value)` returns a new function where `this` is `value`, which smuggles in an extra value; `mouseover` / `mouseout` (they bubble up to the nav); the "bind with one argument only sets `this`" bug, and the other fix `bind(null, arg)` where the event comes **last**; an object to pass several values — [JS_S13.md §11](../../../md/JS_S13.md#11-passing-arguments-to-event-handlers)
> **Also uses:** `bind` (S10 §7), `closest` (S13 §9), inline styles (S13 §3)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → page + console

## Goal

When the mouse is over a menu link, the other links and the logo fade to half opacity; when it leaves, everything comes back. One handler function does both jobs; the only difference is the opacity value you pass to it.

## Revise first (10 min)

- [S13 §11 Passing Arguments to Event Handlers](../../../md/JS_S13.md#11-passing-arguments-to-event-handlers): `handleHover`, the bug, fixes A and B.
- [S10 §7 bind](../../../md/JS_S10.md#7-bind): `bind(thisArg, ...args)`.

## Starting point

- `index.html` / `style.css`: finished. A `.nav` with a `.nav__logo` and 4 `.nav__link` (the last one is a button-style link). The CSS already animates `opacity` and `transform`.
- `script.js`: `nav` selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — One handler, the opacity in `this`

Write `handleHover(e)` (a **regular** function):

- if `e.target` has the class `nav__link`: find its siblings (all links of the same nav, through `closest('.nav')`) and the logo;
- set the opacity of every link **except** the hovered one, and of the logo, to `this`.

Attach it twice: `mouseover` with `bind(0.5)`, `mouseout` with `bind(1)`.

Why `mouseover` / `mouseout` and not `mouseenter` / `mouseleave`?

### Task 2 — The bug

Write a second version `hoverEffect(e, opacity)` that uses the **parameter** `opacity` instead of `this`, and attach it with `hoverEffect.bind(0.5)` (comment out Task 1's 2 lines first). Hover: nothing fades. Log `opacity` inside: what is it? Explain in a comment, then comment Task 2 out.

### Task 3 — A real argument with `bind(null, ...)`

Write `fadeOthers(opacity, e)`: the opacity is the **first** parameter, the event the **last**. Attach it with `bind(null, 0.5)` and `bind(null, 1)`. It works like Task 1. Keep this version.

### Task 4 — Several values in one object

Change Task 3's handler so it gets an object `{ opacity, scale }` as its first argument: the other links fade to `opacity`, and the **hovered** link grows with `transform: scale(...)`. Attach with `{ opacity: 0.4, scale: 1.15 }` on `mouseover` and `{ opacity: 1, scale: 1 }` on `mouseout`.

## Rules

- One handler function per version, used for both events.
- No global variable for the opacity: it comes through `bind`.

## Expected result

- Hover **Pastries**: Teas, Terrace, Book a table and the logo fade (0.4); Pastries grows a little.
- Move to **Terrace**: Pastries comes back, Terrace grows, the rest fade.
- Leave the nav: everything at full opacity, normal size.
- Task 2's version (commented out) did nothing, and you explained why.

## Done when

- [ ] Task 1: one handler, the opacity in `this`, `mouseover` explained
- [ ] Task 2: the bug reproduced and explained
- [ ] Task 3: `bind(null, value)` with the event last
- [ ] Task 4: an object passes 2 values

## Bonus (optional)

The fade runs again and again while the mouse moves inside the same link (children and bubbling). Log a counter to see it. Does it matter here? Why not?

## Hints

<details><summary>Task 1</summary>

Inside the handler, `this` is the number you gave to `bind`. Loop over the links with `forEach` and skip the one that is `e.target`.

</details>

<details><summary>Task 2</summary>

`bind(0.5)` with one argument only sets `this`. The browser still calls the function with just the event, so the 2nd parameter gets nothing.

</details>

<details><summary>Task 3</summary>

`bind(null, 0.5)` presets the **first** parameter. The browser's event is added after the preset arguments, so it lands in the last parameter.

</details>
