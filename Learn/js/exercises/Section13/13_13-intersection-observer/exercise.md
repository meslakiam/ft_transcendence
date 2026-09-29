# 13.13 — The Intersection Observer API: sticky nav without the scroll event

> **Main topic:** `new IntersectionObserver(callback, { root, threshold, rootMargin })` + `observe(el)`; `root: null` = the viewport; `threshold` (a number or an array); the callback gets `(entries, observer)` and runs when a threshold is crossed **going in and going out**; `entry.isIntersecting`, `entry.intersectionRatio`; the sticky nav observes the **header** with `rootMargin: -navHeight px` read from `getBoundingClientRect().height`; `unobserve` / `disconnect` — [JS_S13.md §13](../../../md/JS_S13.md#13-the-intersection-observer-api)
> **Also uses:** destructuring (S09 §1), template literals (S02 §10), `classList` (S13 §3)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → page + console

## Goal

Same café page as 13.12, same sticky menu bar, but **no scroll event at all**: the browser tells you when the header leaves the screen. First, play with the observer on section 1 to see when it calls you.

## Revise first (10 min)

- [S13 §13 The Intersection Observer API](../../../md/JS_S13.md#13-the-intersection-observer-api): the options table, the callback, the sticky nav code.

## Starting point

- `index.html` / `style.css`: the page of 13.12 (full-screen `.header` with the `.nav`, 3 sections, a `.counter` badge that now counts observer calls). `.nav.sticky` is in the CSS.
- `script.js`: `nav`, `header`, `section1`, `counterValue` selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — An experiment on section 1

Observe `section1` with `root: null` and `threshold: [0, 0.2]`. The callback logs, for each entry: `isIntersecting` and `intersectionRatio` (rounded to 2 decimals). Scroll slowly down to section 1, then past it, then back up.

In a comment: when exactly does it log? How many entries does it get each time? What does `isIntersecting` say when section 1 is leaving? Then comment Task 1 out.

### Task 2 — Sticky nav: observe the header

Observe `header` with `root: null`, `threshold: 0`. The callback takes the first entry (destructure it): if the header is **not** intersecting, add `sticky` to the nav; else remove it. Start with `rootMargin: '-90px'`.

### Task 3 — The margin comes from the nav

Replace `'-90px'` with the nav's real height: read it with `getBoundingClientRect().height` and build the string with a template literal. Log the height. Then, in `style.css`, change the nav's padding to `30px 28px` and reload: the switch still happens just as the nav would cover the section. Put the padding back.

Why a **negative** margin? (What happens without it?)

### Task 4 — Count the calls

In the sticky callback, add 1 to a counter and show it in `.counter__value`. Scroll from the top to the bottom and back. How many calls, compared with the hundreds of scroll events in 13.12?

### Task 5 — Stop observing

In the console, call your header observer's `unobserve(header)` (or `disconnect()`), then scroll: what changes? Reload to get it back.

## Rules

- No `scroll` listener in this exercise.
- No hard-coded pixel value at the end (Task 3).

## Expected result

- Task 1 (before you comment it out): logs only when section 1 crosses 0% or 20% visible, in both directions.
- The nav turns white and fixed just as the header's bottom goes under it, and comes back at the top.
- The counter shows only a few calls: 1 at load, then 1 each time the header crosses the line.
- After `unobserve`, the nav no longer changes.

## Done when

- [ ] Task 1: the callback's timing and entries explained
- [ ] Task 2: sticky nav with an observer on the header
- [ ] Task 3: `rootMargin` computed from the nav's height, and why negative
- [ ] Task 4: calls counted and compared with 13.12
- [ ] Task 5: `unobserve` / `disconnect` tried

## Bonus (optional)

Why does the lesson observe the **header** and not section 1 (as the scroll version did)? Try observing section 1 with `threshold: 0`: when does the nav become sticky then?

## Hints

<details><summary>Task 1</summary>

With 2 thresholds, the callback runs whenever the visible part of section 1 crosses 0 % or 20 %, in either direction. `entries` holds one entry per observed element that crossed.

</details>

<details><summary>Task 2</summary>

Only one element and one threshold: `const [entry] = entries;` gives the only entry.

</details>

<details><summary>Task 3</summary>

A negative `rootMargin` shrinks the viewport box by that many pixels at the top and bottom, so "the header left the box" happens earlier: exactly one nav height earlier.

</details>
