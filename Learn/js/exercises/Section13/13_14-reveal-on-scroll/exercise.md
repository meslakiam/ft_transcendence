# 13.14 — Revealing elements on scroll: the café's story

> **Main topic:** sections start hidden with a class (`opacity: 0` + `translateY`), the CSS animates, JS only removes the class; one observer for **all** sections (`threshold: 0.15`); the callback loops over **all** entries, ignores the ones not intersecting, removes the class on `entry.target` and `unobserve`s it; the hidden class is added **from JS**, so the page still shows its content if JS fails — [JS_S13.md §14](../../../md/JS_S13.md#14-revealing-elements-on-scroll)
> **Also uses:** `IntersectionObserver` (S13 §13), `forEach` (S11 §3)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → page + console

## Goal

The café tells its story in 5 dated sections. Each one rises and fades in when you scroll to it, only once. Then try the variant where sections hide again when they leave the screen.

## Revise first (5 min)

- [S13 §14 Revealing Elements on Scroll](../../../md/JS_S13.md#14-revealing-elements-on-scroll): the CSS, the callback, and why the class is added from JS.

## Starting point

- `index.html` / `style.css`: finished. A full-screen hero, then 5 `.section`s. The CSS has `.section--hidden` (invisible and 8rem lower) and a 1s transition on `.section`. **No** section has the hidden class in the HTML.
- `script.js`: `allSections` selected, a `REPEAT` switch (for Task 4), and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Hide the sections from JS

Add `section--hidden` to every section from JS. Reload: only the hero is visible, the story is gone (for now).

Then, as a test, remove the `<script>` tag from `index.html` and reload: what do you see? Put it back. In a comment: why add the hidden class in JS rather than in the HTML?

### Task 2 — Reveal them with an observer

One observer, `root: null`, `threshold: 0.15`, observing every section. The callback:

1. loops over **all** entries;
2. skips the ones that are not intersecting;
3. removes `section--hidden` from that entry's section;
4. stops observing that section.

Scroll down: each section rises as it comes in.

Why loop over all entries here, when the sticky nav only took the first one?

### Task 3 — Which one?

In the callback, log the year of each revealed section (its `<h2>`):

```
Revealed: 1998
Revealed: 2004
Revealed: 2012
Revealed: 2020
Revealed: Today
```

Scroll back up and down again: no new logs. Why?

### Task 4 — Hide again on the way back (`REPEAT`)

When `REPEAT` is `true`: do **not** unobserve; instead, add `section--hidden` back when a section stops intersecting. Set `REPEAT = true`, scroll down and up: sections fade out and in every time. When `REPEAT` is `false`, Task 2–3's behaviour stays exactly the same.

What's the cost of this variant? (Think: does the observer ever stop working?)

## Rules

- One observer for all 5 sections.
- No `section--hidden` in `index.html`.

## Expected result

- On load: the hero only; each section rises and fades in when 15 % of it is on screen.
- Console: `Revealed: 1998` ... `Revealed: Today`, each once (with `REPEAT = false`).
- With `REPEAT = true`: sections disappear when they leave the screen and come back when they return.

## Done when

- [ ] Task 1: hidden from JS, and the "no JS" test done and explained
- [ ] Task 2: one observer, all entries, `unobserve`
- [ ] Task 3: each section logged once
- [ ] Task 4: the `REPEAT` variant, and its cost explained

## Bonus (optional)

Make the first section appear with no scrolling on a very tall screen (DevTools device toolbar, height 1400px). Does your code already handle it? (The observer calls the callback once at the start for every observed element.)

## Hints

<details><summary>Task 2</summary>

Several sections can cross the threshold in the same moment (a fast scroll, or at load), so `entries` can hold more than one.

</details>

<details><summary>Task 4</summary>

An `if / else` on `entry.isIntersecting`: remove the class when true; when false, add it back only if `REPEAT` is on. The `unobserve` happens only when `REPEAT` is off.

</details>
