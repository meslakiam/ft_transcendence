# 13.08 — Event delegation: the café guide

> **Main topic:** one listener per element is slow and misses elements added later; **event delegation** = (1) **one** listener on a common parent, (2) a **matching strategy** on `e.target` to know what was clicked (and ignore the rest); `preventDefault` + `getAttribute('href')` + `scrollIntoView` for page navigation — [JS_S13.md §8](../../../md/JS_S13.md#8-event-delegation-page-navigation)
> **Also uses:** `insertAdjacentHTML` (S13 §2), `classList` (S13 §3), `scrollIntoView` (S13 §4), guard clauses (S10)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → page + console

## Goal

The café guide has a sticky menu of links to its sections. Make them scroll smoothly, first with one listener per link, then with one listener for all of them, and see why the second way also works for a link that's added **after** the page loaded.

## Revise first (10 min)

- [S13 §8 Event Delegation: Page Navigation](../../../md/JS_S13.md#8-event-delegation-page-navigation): the "❌ one listener per link" code, the 2 steps, the guard clause.

## Starting point

- `index.html` / `style.css`: finished. A sticky `.toc` nav with 3 `.toc__link` (`href="#teas"`...), a `.btn-add` button, and 3 sections inside `.content`. The CSS has `toc__link--active`.
- `script.js`: `toc`, `btnAdd`, `content` selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — One listener per link (the slow way)

Select all `.toc__link` and give **each** one a click listener: prevent the default jump, read the link's `href` **attribute** (`'#teas'`, not the full URL), and scroll smoothly to that section. Log `3 listeners added` after the loop.

Why `getAttribute('href')` and not `this.href`?

### Task 2 — A link added later

On a click on **+ Add "Events"**:

1. add a new section at the end of `.content`: `id="events"`, a title `Events` and the text `Live oud music every Friday night.`;
2. add a new link `Events` (`href="#events"`, class `toc__link`) **before** the add button (`insertAdjacentHTML('beforebegin', ...)` on the button);
3. hide the add button (it works once).

Click the new **Events** link. Does it glide, or jump? Why?

### Task 3 — Delegation

Comment out Task 1. Put **one** click listener on `.toc`:

1. matching strategy first: if the clicked element does not have the class `toc__link`, return;
2. then the same job as in Task 1 (with `e.target` instead of `this`).

Log `delegated: #pastries` (the `href`) on each click. Now try all 4 links, **including Events**: they all glide.

### Task 4 — Why the matching strategy matters

Comment out the guard clause for a moment and click the empty space of the nav (or its title). Read the error in the console, then explain in a comment what happened step by step. Put the guard back.

### Task 5 — The active link

In the delegated handler: remove `toc__link--active` from every link, then add it to the clicked one. It works for **Events** too, without any new listener.

## Rules

- At the end (Tasks 3–5), there is **one** listener for all the links.
- No listener is added when a new link is created.

## Expected result

- Clicking **Teas / Pastries / Terrace** glides to the section, and the clicked link turns orange.
- **+ Add "Events"** adds a 4th link and a 4th section; the button disappears.
- **Events** glides too, and turns orange, with no extra listener.
- Clicking empty space in the nav does nothing (no error).
- Console: `delegated: #teas`, `delegated: #events`...

## Done when

- [ ] Task 1: one listener per link, `getAttribute('href')` explained
- [ ] Task 2: a link and a section added later, and why it jumps with Task 1
- [ ] Task 3: one delegated listener with a guard clause
- [ ] Task 4: the error without the guard explained
- [ ] Task 5: the active link works for every link

## Bonus (optional)

Change the Teas link to `<a class="toc__link" href="#teas">🍵 <span>Teas</span></a>`. Click the word **Teas**: nothing happens. Why? Fix the matching strategy with `closest` (S13 §9–10).

## Hints

<details><summary>Task 2</summary>

With Task 1, the listeners were added **once**, to the 3 links that existed at that moment. The new link has none, so the browser does its default job: jump to `#events`.

</details>

<details><summary>Task 4</summary>

Without the guard, `e.target` can be the `<nav>` itself: its `href` attribute is `null`. What does `document.querySelector(null)` return, and what happens when you call a method on that?

</details>

<details><summary>Task 5</summary>

`toc.querySelectorAll('.toc__link')` inside the handler finds the links that exist **now**, Events included.

</details>
