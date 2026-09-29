# 13.02 — Selecting, creating & deleting elements: Café Atlas

> **Main topic:** `document.documentElement` / `head` / `body`; `querySelectorAll` (a **static** NodeList) vs `getElementsByTagName` / `getElementsByClassName` (a **live** HTMLCollection); `getElementById` (no `#`); `createElement` + `classList` + `innerHTML`; `prepend` / `append` / `before` / `after` **move** an element, `cloneNode(true)` copies it; `insertAdjacentHTML`; `remove()` and the old `parentElement.removeChild()` — [JS_S13.md §2](../../../md/JS_S13.md#2-selecting-creating--deleting-elements)
> **Also uses:** spread on a collection (S11 §24), `map` / `join` (S11 §8), click events (S07)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → page + console

## Goal

On the Café Atlas page: see the difference between static and live lists of elements, build a cookie banner from nothing, move it and copy it, add links and menu items with HTML strings, and remove the banners when the visitor clicks **Got it!**.

## Revise first (10 min)

- [S13 §2 Selecting, Creating & Deleting Elements](../../../md/JS_S13.md#2-selecting-creating--deleting-elements): static vs live, the 4 insert methods, "an element is unique", the 4 positions of `insertAdjacentHTML`.

## Starting point

- `index.html` / `style.css`: finished. A `.header` (with `.nav__links`), a `#menu` section with 5 `.menu__item`, a `#specials` section, a `.footer`. The CSS already styles `.banner` and `.banner__close` (you create them).
- `script.js`: only `// TODO Task N` markers: you select everything yourself.

## Tasks

### Task 1 — The 3 special elements

No selector needed:

```
html: HTML · head children: 5 · body children: 3
```

(`tagName` of the whole document, and the number of `children` of the head and the body.)

### Task 2 — Static vs live

Select the menu items twice: with `querySelectorAll('.menu__item')` and with `getElementsByClassName('menu__item')`. Also select all `li` tags with `getElementsByTagName`. Log the 3 lengths, remove the **Harira** item (last one) with `remove()`, and log them again:

```
Before: static 5 · live 5 · li tags 7
After removing Harira: static 5 · live 4 · li tags 6
```

Then in the console: try `forEach` on both lists. Which one fails, and how do you get array methods on it?

### Task 3 — `getElementById`

Log the `<h2>` text of the `specials` section:

```
Specials title: Today's special
```

### Task 4 — Create the banner

Create a `div` in memory, give it the class `banner`, and set its HTML to the text `We use cookies to remember your favourite tea.` followed by a `<button class="banner__close">Got it!</button>`. It is not on the page yet: check with `document.querySelectorAll('.banner').length` (`0`).

### Task 5 — One element, one place

1. Insert the banner with each of the 4 methods, one after the other: `header.before(banner)`, `header.after(banner)`, `header.append(banner)`, `header.prepend(banner)`. Reload after each change and look where it lands (inside or outside the header? first or last?). Keep **only** `prepend` at the end.
2. Log how many banners exist after calling both `append` and then `prepend`:

   ```
   Banners after append + prepend: 1
   ```

3. Put a **copy** of the banner just before the footer, and log again:

   ```
   Banners after clone: 2
   ```

### Task 6 — `insertAdjacentHTML`

1. Add a `Contact` link (same markup as the other nav items, `href="#contact"`) at the **end** of `.nav__links`.
2. Add `Coffee — 10 DH` (a `menu__item`) at the **start** of the `.menu` list.
3. Log again:

   ```
   After insertAdjacentHTML: static 5 · live 5 · nav links 3
   ```

   The static list still says 5, but its content is **wrong**. What does it still hold, and what is missing? (Log the texts of both lists with spread + `map`.)

### Task 7 — Delete

1. Click **Got it!** in the top banner: remove it with `remove()`.
2. Click **Got it!** in the copy near the footer: remove it the old way, through its parent.

Did the copy get the click listener of the original? (Try it: `cloneNode` copies the HTML, not the listeners.)

## Rules

- Task 4: `createElement`, not `insertAdjacentHTML`.
- Task 5: the same `banner` variable for `append` and `prepend` (no new element).
- Task 7: each banner closes only itself.

## Expected result

Console:

```
html: HTML · head children: 5 · body children: 3
Before: static 5 · live 5 · li tags 7
After removing Harira: static 5 · live 4 · li tags 6
Specials title: Today's special
Banners after append + prepend: 1
Banners after clone: 2
After insertAdjacentHTML: static 5 · live 5 · nav links 3
```

Page: a dark banner at the top of the orange header, and another just above the footer; a `Contact` link in the nav; `Coffee — 10 DH` first in the menu; no Harira. Each **Got it!** removes its own banner.

## Done when

- [ ] Task 1: the 3 special elements
- [ ] Task 2: static vs live seen, and the `forEach` question answered
- [ ] Task 3: `getElementById` without `#`
- [ ] Task 4: a banner created in memory
- [ ] Task 5: the 4 insert methods tried; moved, then cloned
- [ ] Task 6: 2 `insertAdjacentHTML`, and the stale static list explained
- [ ] Task 7: `remove()` and `removeChild()`, one listener per banner

## Bonus (optional)

Set the banner's `textContent` instead of `innerHTML` with the same string. What do you see on the page, and why is `textContent` safer for text typed by users?

## Hints

<details><summary>Task 2</summary>

The HTMLCollection has no `forEach`: spread it into `[...]` first. The NodeList has `forEach`.

</details>

<details><summary>Task 5</summary>

`cloneNode(true)`: `true` copies the children too (the text and the button). Without it, you'd get an empty `div`.

</details>

<details><summary>Task 7</summary>

Each banner has its own button: select it **inside** that banner (`banner.querySelector(...)`), not in the whole document.

</details>
