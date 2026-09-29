# 07.07 — Project 2 patterns: Product quick view

> **Main topic:** the patterns of the *Modal Window*: select once, show / hide with the `.hidden` class, the same handler on many buttons with a loop, close with the ×, the overlay and **Escape** (only when it's open) — [JS_S07.md §7](../../../md/JS_S07.md#7-project-2--modal-window)
> **Also uses:** `classList` (S07 §8), `keydown` and `e.key` (S07 §9), objects in an array (S03 §8, §11), `let` in loops (S03 §15)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → page (+ console)

## Goal

An online shop shows 4 products. **Quick view** opens a window over the page with the product's details, and **Delivery info** opens a second window. Both close with their ×, with a click on the dark overlay, or with the Escape key. You rebuild the modal pattern for a real shop, with one new difficulty: each button must know **which** product it opens.

## Revise first (10 min)

- [S07 §7 Project 2 — Modal Window](../../../md/JS_S07.md#7-project-2--modal-window): the HTML, `.hidden`, `openModal` / `closeModal`, the `for` loop over the buttons, and the Escape check.
- [S07 §8](../../../md/JS_S07.md#8-working-with-classes): `classList.add / remove / contains`.

## Starting point

- `index.html`: a `.btn-delivery` button, 4 `.product` cards (each with a `.btn-view` button, in the same order as `products`), a `.lightbox.hidden` (with `.btn-close`, `.lightbox__emoji`, `.lightbox__name`, `.lightbox__price`, `.lightbox__desc`), a `.modal-delivery.hidden` (with `.btn-close-delivery`), and an `.overlay.hidden`. It loads `script.js` with `defer`.
- `script.js`: `'use strict';` and the `products` array (name, emoji, price, description).
- `style.css`: finished. `.hidden` hides an element; `body.no-scroll` stops the page behind from scrolling.

## Tasks

### Task 1 — Select once

Store in `const` variables: the lightbox, the delivery window, the overlay, and **all** the `.btn-view` buttons (one `querySelectorAll`). Log:

```
Quick view buttons: 4
```

### Task 2 — Open the right product

1. Write `openLightbox(index)`: it fills the 4 lightbox elements from `products[index]` (the price as `250 DH`), then shows the lightbox **and** the overlay by removing `.hidden`.
2. With a `for` loop over the buttons, give each one a click handler that calls `openLightbox` with **its own** index.

Click **Quick view** on the Tajine pot: the lightbox shows 🍲, `Tajine pot`, `250 DH` and `Hand-painted clay from Safi. Serves 4.`

3. Try it with `var i` instead of `let i` in the loop header. Click any **Quick view**: write the error in a comment, and why every button now uses the same index. Put `let` back.

### Task 3 — Close it, 3 ways

Write `closeModal()`: it adds `.hidden` to the lightbox and the overlay. It runs:
- on a click on `.btn-close`
- on a click on the overlay
- on **Escape**, but only if the lightbox is open (`contains`)

Pass `closeModal` to the listeners, without `()`.

### Task 4 — A second window, the same functions

`.btn-delivery` opens `.modal-delivery`, and `.btn-close-delivery` closes it. Don't write a second pair of functions:
1. Change `openModal` into `openModal(modal)`, which shows **the window you give it** and the overlay. `openLightbox` fills the content, then calls `openModal(lightbox)`.
2. `closeModal()` hides **both** windows and the overlay (hiding a window that's already hidden changes nothing).
3. The overlay and Escape close whatever is open. For Escape, check the **overlay** with `contains`: it's open whenever a window is open.

### Task 5 — Lock the page behind

While a window is open, the page behind must not scroll: `openModal` adds `no-scroll` to `<body>`, `closeModal` removes it.

Then press Escape when nothing is open, and check in the Elements tab that nothing changes. Log `Closed with Escape` inside your Escape branch, to see it runs only when a window was open.

## Rules

- Every element is selected once, at the top.
- Show and hide **only** with `classList` and `.hidden`: no `.style`.
- One `for` loop attaches the 4 Quick view listeners.
- One `openModal` and one `closeModal` for both windows.
- The lightbox content comes from `products`, never from the text of the cards.

## Expected result

**Console:**

```
Quick view buttons: 4
Closed with Escape
```

(`Closed with Escape` appears once for each time you close a window with Escape.)

**Page:**

| Action | What you see |
|---|---|
| Page load | the 4 products, no window |
| **Quick view** on Tajine pot | dark overlay, lightbox: 🍲 `Tajine pot` `250 DH` `Hand-painted clay from Safi. Serves 4.`; the page behind doesn't scroll |
| Click on the overlay | everything closes, the page scrolls again |
| **Quick view** on Argan oil, then **Escape** | the lightbox shows Argan oil, then closes; `Closed with Escape` in the console |
| **Escape** again | nothing happens, nothing logged |
| **Delivery info** | the delivery window over the overlay |
| its **×** | everything closes |
| **Quick view** on Leather pouf, then its **×** | opens with `690 DH`, then closes |

## Done when

- [ ] Task 1: elements selected once, 4 buttons found
- [ ] Task 2: each button opens its product, and the `var` bug explained
- [ ] Task 3: 3 ways to close, Escape only when open
- [ ] Task 4: one `openModal(modal)` and one `closeModal` for both windows
- [ ] Task 5: the page is locked while a window is open
- [ ] Rules: `classList` only, one loop, content from `products`

## Bonus (optional)

Add **←** and **→** keys (`ArrowLeft`, `ArrowRight`) to go to the previous / next product while the lightbox is open. After the last product comes the first one again. You'll need a `let currentIndex` in the state, set by `openLightbox`.

## Hints

<details><summary>Task 2</summary>

`btnsView[i].addEventListener('click', function () { openLightbox(i); });`. With `let`, each turn of the loop has its own `i`, and each handler remembers its own. With `var`, there is only **one** `i` for the whole loop, and when you click, the loop is long finished: `i` is `4`. `products[4]` is `undefined`.

</details>

<details><summary>Task 3</summary>

`document.addEventListener('keydown', function (e) { if (e.key === 'Escape' && !lightbox.classList.contains('hidden')) closeModal(); });`, like the lesson.

</details>

<details><summary>Task 4</summary>

`openModal(modal)` works on its parameter: `modal.classList.remove('hidden')`. The delivery button needs a small anonymous function: `function () { openModal(delivery); }`.

</details>

<details><summary>Task 5</summary>

`document.body.classList.add('no-scroll')`. `document.body` is the `<body>` element.

</details>
