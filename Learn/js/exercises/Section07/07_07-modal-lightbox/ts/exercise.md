# 07.07 TS — Typed Modals: Product quick view, typed

> **TS part of:** [07.07 — Project 2 patterns](../exercise.md) (the same shop, lightbox and delivery window; do the JS part first)
> **Main topic:** the modal pattern with types: a typed list of buttons, functions that take an **element** as a parameter (`openModal(modal: HTMLDivElement)`), the `KeyboardEvent` of `keydown`, and the 2 bugs types can't see (`var` in the loop, a misspelled key name) — [TS_S05.md §3](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks), [TS_S15.md §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project)
> **Also uses:** object type aliases (TS_S02 §9), `void` (TS_S02 §10), `let` vs `var` (TS_S05 §2), `classList` (JS S07 §8), `keydown` (JS S07 §9)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page (+ console)

## Goal

You build the shop's quick view and delivery window again, the modal pattern of the course. TypeScript knows that the 4 buttons are buttons, that `keydown` gives a `KeyboardEvent`, and that `openModal` only opens a `<div>`: passing it the wrong element is an error. But 2 of the classic modal bugs are invisible to it, and you find out why: the `var` in the loop, and a typo in a key name. You train knowing what the types guarantee in event code, and what you still test by hand.

## Revise first (10 min)

- [JS S07 §7 Project 2 — Modal Window](../../../../md/JS_S07.md#7-project-2--modal-window).
- [TS_S05 §3 Callbacks](../../../../../ts/md/TS_S05.md#where-it-saves-a-lot-callbacks): `'keydown'` → `KeyboardEvent`.
- [TS_S05 §2 `let` & `const`](../../../../../ts/md/TS_S05.md#the-difference-block-scope): `var` has no block scope.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `products` array of the JS part (no type yet), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the shop of the JS part (`../style.css`): `.btn-delivery`, 4 `.product` cards with a `.btn-view` each, `div.lightbox.hidden` (`.btn-close`, `.lightbox__emoji`, `.lightbox__name`, `.lightbox__price`, `.lightbox__desc`), `div.modal-delivery.hidden` (`.btn-close-delivery`), and `div.overlay.hidden`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_07-modal-lightbox/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Select once, with types

Store in `const` variables: the lightbox, the delivery window and the overlay (all `HTMLDivElement`), the 4 lightbox content elements, and **all** the `.btn-view` buttons with one `querySelectorAll`. Hover over the buttons list without `<HTMLButtonElement>`, then with it: write both types. Log:

```
Quick view buttons: 4
```

### Task 2 — Open the right product

1. Create `type Product` and give `products` the type `Product[]`.
2. Write `openLightbox(index: number): void`: it fills the lightbox from `products[index]` (the price as `250 DH`), then shows the lightbox and the overlay.
3. With a `for` loop over the buttons (`let i`), give each one a click handler that calls `openLightbox(i)`.
4. Change `let i` to `var i`. Run `tsc`: what does it say? Click any **Quick view**, and write the console error. Answer in a comment: why can't TypeScript see this bug? Put `let` back.

### Task 3 — Close it, 3 ways

1. Write `closeModal(): void` like the JS part, and attach it to `.btn-close` and to the overlay (without `()`).
2. Add a `keydown` listener on `document`. Hover over its event and over `e.key`, and write both types.
3. Escape closes the lightbox, but only when it's open (`contains`). Misspell it once as `'Escpe'`: what does `tsc` say? Press Escape: what happens? Write why TypeScript let it through. Fix it.

### Task 4 — A second window, the same functions

1. Like the JS part, change to `openModal(modal: HTMLDivElement): void`: it shows the window you give it and the overlay. `openLightbox` fills the content, then calls `openModal(lightbox)`.
2. `.btn-delivery` opens the delivery window, `.btn-close-delivery` closes it. `closeModal()` hides both windows and the overlay, and Escape checks the **overlay**.
3. Call `openModal` with the delivery **button** once, by mistake: write the error. Then call it with the overlay: does `tsc` complain? Why not?

### Task 5 — Lock the page behind

`openModal` adds `no-scroll` to `<body>`, `closeModal` removes it. Log `Closed with Escape` in your Escape branch, like the JS part.

## Rules

- Every element is selected once, at the top, with its type.
- Show and hide **only** with `classList` and `.hidden`.
- One `for` loop attaches the 4 Quick view listeners. One `openModal` and one `closeModal` for both windows.
- The lightbox content comes from `products`. No `any`.

## Expected result

`tsc` prints nothing. **Console:**

```
Quick view buttons: 4
Closed with Escape
```

(`Closed with Escape` appears once for each time you close a window with Escape.)

**Page:** the table of the JS part: Quick view on Tajine pot shows 🍲 `Tajine pot` `250 DH` `Hand-painted clay from Safi. Serves 4.` with the overlay and a locked page; the overlay, the × and Escape close it; Escape with nothing open does nothing; Delivery info opens its window; Leather pouf shows `690 DH`.

## Done when

- [ ] Task 1: elements selected once, the 2 list types, 4 buttons found
- [ ] Task 2: `Product`, `openLightbox`, the loop, and the `var` bug TypeScript can't see
- [ ] Task 3: 3 ways to close, `KeyboardEvent`, and the `'Escpe'` typo TypeScript can't see
- [ ] Task 4: one `openModal(modal: HTMLDivElement)`, the button error, and the overlay answer
- [ ] Task 5: the page is locked while a window is open
- [ ] Rules: typed elements, `classList` only, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add **←** and **→** to move between products while the lightbox is open, with `let currentIndex = 0;`. A key name can't be checked by TypeScript, so write the 3 key names once: `const KEYS = { close: 'Escape', previous: 'ArrowLeft', next: 'ArrowRight' } as const;` ([TS_S07 §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const)), and compare with `KEYS.next`. Now misspell `KEYS.nxt`: what does `tsc` say?

## Hints

<details><summary>Task 1</summary>

With a class selector, `querySelectorAll` gives `NodeListOf<Element>`; with `<HTMLButtonElement>`, every item is a button.

</details>

<details><summary>Task 2</summary>

With `var`, there's one `i` for the whole loop, and it's `4` when you click. `products[4]` has the type `Product` for TypeScript: an array type doesn't say how long the array is, and TypeScript doesn't run the loop to see when the handler is called.

</details>

<details><summary>Task 3</summary>

`e.key` is typed `string`, not a list of key names: any text fits. Comparing it with a misspelled key is valid code, it's just never `true`.

</details>

<details><summary>Task 4</summary>

An `HTMLButtonElement` is not an `HTMLDivElement`: the message names a property only `<div>` elements have. The overlay **is** a `<div>`: for TypeScript, any `HTMLDivElement` can be opened, even the wrong one.

</details>
