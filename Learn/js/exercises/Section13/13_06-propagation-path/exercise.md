# 13.06 — Event propagation: the path of a click

> **Main topic:** an event travels in 3 phases: **capturing** (from `document` down to the parent), **target**, **bubbling** (back up to `document`); handlers listen to target + bubbling by default, and to capturing with `addEventListener(type, fn, true)`; `e.target` (where it started) vs `e.currentTarget` (where the handler is, `=== this`); `e.stopPropagation()`; some events (`focus`, `mouseenter`...) don't bubble — [JS_S13.md §6](../../../md/JS_S13.md#6-event-propagation-bubbling--capturing)
> **Also uses:** regular functions and `this` (S08), checkboxes' `checked` (S07)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → page (and console)

## Goal

A bell inside a flat, inside a building, on a street. Follow one click from the top of the document down to the bell and back up, written line by line in a trace on the page. Then change the path: listen while capturing, stop it half-way, and meet an event that doesn't bubble.

## Revise first (10 min)

- [S13 §6 Event Propagation](../../../md/JS_S13.md#6-event-propagation-bubbling--capturing): the 3 phases, the 4 key points, `target` vs `currentTarget`.

## Starting point

- `index.html` / `style.css`: finished. `.street` > `.building` > `.flat` > `.bell`, a `.form` with an input, a `.stop` checkbox, `.btn-clear`, and an empty `.trace` list.
- `script.js`: the elements selected and 3 helpers:
  - `nameOf(el)` → `'bell'`, `'flat'`... or `'document'`;
  - `record(text)` → adds a line to the trace (and the console);
  - `fromStreet(e)` → `true` if the click happened inside the street (so the `document` handlers can ignore clicks on the checkbox or the Clear button).

## Tasks

### Task 1 — The bell and its 3 parents

Add a `click` listener to `bell`, `flat`, `building` and `street`. Each one records:

```
flat · target: bell · current: flat
```

(the handler's element, then `nameOf(e.target)` and `nameOf(e.currentTarget)`). Use **regular** functions, and in the flat's handler also log `this === e.currentTarget` to the console once.

Before you click: write in a comment the order you expect. Then click **Ring**.

### Task 2 — `document`, in both phases

Add 2 listeners on `document`: one in the **capturing** phase, one in the default (bubbling) phase. They record `document (capturing) · target: bell` and `document (bubbling) · target: bell`. They do nothing when `fromStreet(e)` is `false`.

One click on **Ring** gives:

```
1. document (capturing) · target: bell
2. bell · target: bell · current: bell
3. flat · target: bell · current: flat
4. building · target: bell · current: building
5. street · target: bell · current: street
6. document (bubbling) · target: bell
```

`e.target` is the same in every line: why?

### Task 3 — A click that doesn't start at the bell

Clear, then click the flat's blue area (**not** the bell):

```
1. document (capturing) · target: flat
2. flat · target: flat · current: flat
3. building · target: flat · current: building
4. street · target: flat · current: street
5. document (bubbling) · target: flat
```

Why doesn't the bell's handler run? (The lesson: the event travels through **ancestors**, never children.)

### Task 4 — Capturing on the building

Add `true` as the 3rd argument of the **building**'s listener, click **Ring**, and write down the new order. Where did the building's line move? Then remove the `true` again.

### Task 5 — `stopPropagation`

In the flat's handler: if the `.stop` checkbox is checked, call `e.stopPropagation()`. Check it and click **Ring**:

```
1. document (capturing) · target: bell
2. bell · target: bell · current: bell
3. flat · target: bell · current: flat
```

Which listeners never got the event? Why does the lesson say "use sparingly"?

### Task 6 — Events that don't bubble

1. Listen to `focus` on the **form** (default phase), and record `form saw focus (bubbling)`. Click the input: nothing!
2. Add a second `focus` listener on the form, **capturing**, recording `form saw focus (capturing)`. Click outside, then the input again:

   ```
   form saw focus (capturing)
   ```

## Rules

- Regular functions for the 4 element handlers (so `this` works).
- The `document` handlers ignore clicks outside the street with `fromStreet`.
- Task 4 ends with the building back in the bubbling phase.

## Expected result

- **Ring** → the 6 lines of Task 2.
- Blue area of the flat → the 5 lines of Task 3.
- **Ring** with the checkbox checked → the 3 lines of Task 5.
- Focus the input → only `form saw focus (capturing)`.

## Done when

- [ ] Task 1: 4 handlers, the order predicted first
- [ ] Task 2: `document` in both phases, 6 lines
- [ ] Task 3: why the bell is skipped
- [ ] Task 4: capturing moves a handler up the list
- [ ] Task 5: `stopPropagation` behind the checkbox
- [ ] Task 6: `focus` doesn't bubble, but can be captured

## Bonus (optional)

Add a `mouseenter` listener on `street` and a `mouseover` one on `street`, each recording a line. Move the mouse from outside to the bell. How many lines does each give, and which `e.target`s do you see?

## Hints

<details><summary>Task 2</summary>

The capturing one gets `true` as its 3rd argument. Both start with a guard clause that returns early when `fromStreet(e)` is `false`.

</details>

<details><summary>Task 4</summary>

A capturing listener runs on the way **down**, so it comes before the target and before any bubbling listener.

</details>
