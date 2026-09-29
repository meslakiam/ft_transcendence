# 07.05 — Manipulating CSS Styles: Card designer

> **Main topic:** `el.style.property = 'value'`: camelCase names, values as strings **with units**, and inline styles that live on the element, not in the CSS file — [JS_S07.md §5](../../../md/JS_S07.md#5-manipulating-css-styles)
> **Also uses:** `input` events and `value` (S07 §2–3), `getComputedStyle` and `getAttribute` (S13 §3), `for` loop over a NodeList (S03 §15)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → page + console

## Goal

A small design tool lets you change a profile card with sliders and color pickers. Each control writes one inline style on the card. You meet the 3 rules of §5 by breaking them (a dash in the name, a number with no unit, reading a style the CSS file set), then build the live designer and a reset button that gives the control back to the CSS file.

## Revise first (10 min)

- [S07 §5 Manipulating CSS Styles](../../../md/JS_S07.md#5-manipulating-css-styles): the 3 bullet points.
- [S13 §3 Styles, Attributes & Classes](../../../md/JS_S13.md#3-styles-attributes--classes): `style` only reads inline styles, `getComputedStyle` reads the real value, `getAttribute`.

## Starting point

- `index.html`: the controls (`#width`, `#radius`, `#font` sliders with their `.width-value`, `.radius-value`, `.font-value` spans; `#bg` and `#color` color pickers; a `.btn-reset` button), the `.card`, and a `pre.inline-css`. All the inputs are inside `.controls`. It loads `script.js` with `defer`.
- `style.css`: finished. `.card` has `width: 300px`, `border-radius: 12px`, `font-size: 18px`, `color: #222222` and `background-color: #ffffff`. The card's text sizes use `em`, so they follow the card's `font-size`.
- `script.js`: `DEFAULTS` (the same values as the CSS file), and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — camelCase names

1. Select the card. Write `card.style.background-color = '#fde68a';` and reload. Write the error in a comment, and how JavaScript read that line.
2. Fix it with the camelCase name. The card turns yellow.
3. Open the **Elements** tab and look at the `<div class="card" …>` line. Where did the color go? Open `style.css`: did it change?

Remove the yellow line when you're done.

### Task 2 — Inline vs the CSS file

**Before** you set any style on the card, log:

```
style.borderRadius: ""
computed borderRadius: 12px
```

- line 1 reads `card.style.borderRadius`, inside `""`
- line 2 reads it with `getComputedStyle(card)`

Write in a comment why `style` doesn't see the `12px` of the CSS file.

### Task 3 — Units

1. Write `card.style.width = 360;` (a number), then log `` `Width after 360: "${card.style.width}"` ``. The card doesn't change, and there's no error!
2. Now write `'360px'` and log again:

```
Width after 360: ""
Width after '360px': 360px
```

Write in a comment what the browser does with a value it doesn't understand. Then remove these test lines: the card goes back to 300px.

### Task 4 — The live designer

Write `applyStyles()`. It reads the 5 inputs and sets 5 inline styles on the card: `width`, `borderRadius`, `fontSize` (the 3 sliders, in `px`), `backgroundColor` and `color` (the 2 pickers, already strings like `'#fde68a'`). It also writes the 3 slider values into their `-value` spans.

Call `applyStyles()` every time **any** input inside `.controls` changes (`input` event). Select them all with one `querySelectorAll` and a `for` loop: don't write 5 `addEventListener` lines.

Move the sliders and pickers: the card follows live.

### Task 5 — Show and reset the inline style

1. At the end of `applyStyles()`, write the card's `style` **attribute** into `.inline-css` (`card.getAttribute('style')`). The browser may write colors as `rgb(…)`: that's normal.
2. `.btn-reset`:
   - set the 5 inline styles back to `''`: the card goes back to the CSS file
   - put the inputs back to the `DEFAULTS` values, and the spans too
   - show `(no inline style)` in `.inline-css`

After a reset, the Elements tab shows `style=""` (or no `style`) on the card, and the card looks exactly like at the start.

## Rules

- Style names in camelCase, values as strings. Every length has its unit (`px`).
- `applyStyles` is the only function that sets styles from the inputs. The listeners only call it.
- One `for` loop attaches the listeners.
- Never change `style.css`.

## Expected result

**Console:**

```
style.borderRadius: ""
computed borderRadius: 12px
Width after 360: ""
Width after '360px': 360px
```

(Remove the Task 3 test lines at the end: the lines stay in your notes, not in the final page.)

**Page:**
- width 380, corners 30, font 22, a dark background and a light text → the card is wider, rounder, with bigger text, and `.inline-css` shows the 5 properties
- **Reset** → the card is back to 300px, 12px corners, 18px text, white with dark text; the sliders show 300, 12, 18; the box shows `(no inline style)`

## Done when

- [ ] Task 1: the dash error explained, the camelCase fix, and where the style went
- [ ] Task 2: `""` vs `12px`, and why
- [ ] Task 3: the unit test, and what the browser does with a bad value
- [ ] Task 4: one `applyStyles`, one loop, a live card
- [ ] Task 5: the style attribute shown, and a full reset
- [ ] Rules: camelCase, units, no CSS file changes

## Bonus (optional)

Add a **"Copy CSS"** button that writes a ready-to-paste CSS rule into `.inline-css`, like `.card { width: 380px; border-radius: 30px; … }`. Build it from the 5 input values, not from `getAttribute`, so the colors stay as hex.

## Hints

<details><summary>Task 1</summary>

JavaScript reads `card.style.background - color = …`: a subtraction on the left of `=`. You can't assign to a subtraction.

</details>

<details><summary>Task 2</summary>

`el.style` is only the element's own `style="…"` attribute (inline). The CSS file is somewhere else. `getComputedStyle(el)` gives the final value, after all the CSS ([S13 §3](../../../md/JS_S13.md#3-styles-attributes--classes)).

</details>

<details><summary>Task 3</summary>

An invalid CSS value is ignored, silently, like in a CSS file.

</details>

<details><summary>Task 4</summary>

`card.style.width = `${document.querySelector('#width').value}px`;`. The loop: `const inputs = document.querySelectorAll('.controls input');` then `inputs[i].addEventListener('input', applyStyles);` (no `()`).

</details>

<details><summary>Task 5</summary>

`card.style.width = '';` removes that inline style. For the inputs: `document.querySelector('#width').value = DEFAULTS.width;`.

</details>
