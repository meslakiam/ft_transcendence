# 13.12 — Sticky navigation with the scroll event

> **Main topic:** the naive sticky nav: read where section 1 starts, listen to `scroll` on `window`, and add / remove a `sticky` class by comparing `window.scrollY` with that position; and why the lesson says the scroll event is **bad for performance** (it fires for every little move) — [JS_S13.md §12](../../../md/JS_S13.md#12-sticky-navigation-the-scroll-event)
> **Also uses:** `getBoundingClientRect` + `scrollY` (S13 §4), `classList` (S13 §3)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → page + console

## Goal

The café's menu bar should stick to the top of the screen once the visitor scrolls past the big header. Build it the simple way, count how many times the scroll event fires, and find a hidden bug in the simple way.

## Revise first (5 min)

- [S13 §12 Sticky Navigation: The Scroll Event](../../../md/JS_S13.md#12-sticky-navigation-the-scroll-event): the code and the warning.

## Starting point

- `index.html` / `style.css`: finished. A full-screen `.header` with the `.nav` inside, 3 sections, and a fixed `.counter` badge at the bottom right. The CSS has `.nav.sticky` (fixed, white).
- `script.js`: `nav`, `section1`, `counterValue` selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Where does section 1 start?

When the script runs, read section 1's rectangle and keep it in `initialCoords`. Log its `top`.

### Task 2 — Sticky on scroll

Listen to `scroll` on `window`: if `window.scrollY` is more than `initialCoords.top`, add `sticky` to the nav, else remove it. Scroll down past the header and back up.

### Task 3 — Count the scroll events

In the same handler, add 1 to a counter and show it in `.counter__value`. Reload, then turn the mouse wheel **one** notch. How many events? Scroll from the top to the bottom of the page: how many now?

In a comment: why is this bad, especially on a phone? (Your handler runs that many times.)

### Task 4 — The reload bug

Scroll to the middle of section 2, and **reload** the page: Chrome keeps your scroll position. Now scroll up to the header: does the nav stop being sticky at the right place?

Log `initialCoords.top` again after that reload: why is it wrong? Fix it by storing the section's position **in the page** (Task 6 of 13.04: the rectangle `top` + `window.scrollY`).

## Rules

- One scroll listener.
- The limit is read from the page, not typed as a number of pixels.

## Expected result

- Past the header, the nav turns white and stays on top; back at the header, it goes back to normal.
- The counter badge jumps by several numbers for one wheel notch, and by hundreds for a full scroll.
- After Task 4, reloading in the middle of the page does not break the limit.

## Done when

- [ ] Task 1: the starting point of section 1 read
- [ ] Task 2: sticky on / off with `scrollY`
- [ ] Task 3: the scroll events counted, the performance problem explained
- [ ] Task 4: the reload bug found and fixed

## Bonus (optional)

The nav "jumps" when it becomes fixed: the header loses the nav's height, so the page moves up a bit. Can you see it? (The next exercise, with the Intersection Observer, uses the nav height to make the switch smooth.)

## Hints

<details><summary>Task 3</summary>

A `let count = 0` outside the handler; inside, add 1 and write it on the page.

</details>

<details><summary>Task 4</summary>

`getBoundingClientRect().top` is measured from the **window**. If the page is already scrolled when you read it, `top` is small (or negative), not the section's distance from the top of the page.

</details>
