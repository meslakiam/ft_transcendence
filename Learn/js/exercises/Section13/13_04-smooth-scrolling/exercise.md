# 13.04 — Smooth scrolling: Café Atlas

> **Main topic:** `el.getBoundingClientRect()` gives the box **relative to the viewport** (it changes when you scroll); `window.scrollX` / `scrollY`; the viewport size with `document.documentElement.clientHeight` / `clientWidth`; the old way `window.scrollTo(left + scrollX, top + scrollY)` and its object form with `behavior: 'smooth'`; the modern way `el.scrollIntoView({ behavior: 'smooth' })` — [JS_S13.md §4](../../../md/JS_S13.md#4-smooth-scrolling)
> **Also uses:** click events (S07), template literals (S02 §10)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → page + console

## Goal

The café's home page is long. The **See the menu** button should glide down to the menu section, a **Back to top** button should glide back up, and you'll see why the old way needed some maths.

## Revise first (5 min)

- [S13 §4 Smooth Scrolling](../../../md/JS_S13.md#4-smooth-scrolling): the rectangle, the scroll values, the 3 versions of the scroll.

## Starting point

- `index.html` / `style.css`: finished. A full-screen hero with `.btn--scroll-to`, 2 tall sections, the `#menu` section with `.btn--where`, and a footer with `.btn--top`.
- `script.js`: the 3 buttons and the menu section selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Where is the menu, right now?

On a click on **See the menu**, log:

- the menu's rectangle (`getBoundingClientRect()`), and then just its `top`;
- the current scroll: `scrollX`, `scrollY`;
- the viewport size: `clientHeight`, `clientWidth`.

Click it at the very top of the page, then scroll down a bit **by hand** and click again. Which value changed: `top`, `scrollY`, or both? Why?

### Task 2 — The old way

Still in the click handler: scroll to the menu with `window.scrollTo(left, top)`. Try first with the rectangle's `left` and `top` **only**: it works from the top of the page, but not after you scrolled a bit. Fix it by adding the current scroll values.

### Task 3 — The old way, smooth

Replace it with the object form of `scrollTo` (`left`, `top`, `behavior: 'smooth'`).

### Task 4 — The modern way

Replace all of it with **one** line: `scrollIntoView` with smooth behaviour. Keep your Task 2–3 code as comments, to compare.

### Task 5 — Back to top

**Back to top** glides to the top of the page (`scrollTo` with an object; the top of the page is `0`).

### Task 6 — Absolute position

The **Where is this section?** button logs the menu's position **in the page** (not in the viewport): its rectangle `top` + `scrollY`:

```
Menu starts 1672px from the top of the page
```

(Your number depends on your screen.) Click it, scroll a bit, click again: is the number the same? Why?

## Rules

- No hard-coded pixel values: every position is read from the page.
- Task 4 is one line inside the handler.

## Expected result

- **See the menu** glides down to the menu from anywhere on the page.
- **Back to top** glides to the top.
- The console shows the rectangle and scroll values (Task 1), and the same absolute position every time (Task 6), whatever the scroll.

## Done when

- [ ] Task 1: the rectangle, scroll and viewport values logged, `top` vs `scrollY` explained
- [ ] Task 2: `scrollTo` with the maths, and why the maths is needed
- [ ] Task 3: the smooth object form
- [ ] Task 4: `scrollIntoView` in one line
- [ ] Task 5: back to top
- [ ] Task 6: the absolute position, the same from any scroll

## Bonus (optional)

Make the phone view work: open DevTools' device toolbar (the phone icon), pick a small phone, and check `clientWidth` and the absolute position again.

## Hints

<details><summary>Task 2</summary>

The rectangle's `top` is measured from the **top of the window**, not from the top of the page. Page position = window position + how far the page is already scrolled.

</details>

<details><summary>Task 6</summary>

When you scroll down 100px, `top` goes down by 100 and `scrollY` goes up by 100: the sum stays the same.

</details>
