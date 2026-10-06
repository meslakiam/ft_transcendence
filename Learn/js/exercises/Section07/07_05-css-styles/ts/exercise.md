# 07.05 TS — Typed Styles: Card designer, typed

> **TS part of:** [07.05 — Manipulating CSS Styles](../exercise.md) (the same card designer; do the JS part first)
> **Main topic:** `element.style` is a `CSSStyleDeclaration`: every CSS property in camelCase, checked by name, every value a **string**, and it only exists on an `HTMLElement` — [TS_S15.md §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project), [TS_S02.md §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as)
> **Also uses:** `string | null` (TS_S02 §11), typed `querySelectorAll<…>` (TS_S15 §5), the DOM node types (JS S13 §1), `getComputedStyle` & `getAttribute` (JS S13 §3)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page + console

## Goal

You build the card designer again. The 3 rules of the JS part (camelCase names, string values with units, inline vs the CSS file) meet the `CSSStyleDeclaration` type: a misspelled property is an error with the right name suggested, a number with no unit is refused, and `style` doesn't even exist until you select the card as an `HTMLElement`. You also find the one mistake the types can't see: a string with no unit. You train letting the DOM types check your styling code.

## Revise first (10 min)

- [JS S07 §5 Manipulating CSS Styles](../../../../md/JS_S07.md#5-manipulating-css-styles): the 3 bullet points.
- [JS S13 §1 How the DOM Really Works](../../../../md/JS_S13.md#1-how-the-dom-really-works): `Element` → `HTMLElement`.
- [JS S13 §3 Styles, Attributes & Classes](../../../../md/JS_S13.md#3-styles-attributes--classes): `getComputedStyle`, `getAttribute`.
- [TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project): `querySelector<HTMLDivElement>(…)!`.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `DEFAULTS` (the values of `style.css`), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the designer of the JS part (`../style.css`): the sliders `#width`, `#radius`, `#font` with their `.width-value`, `.radius-value`, `.font-value` spans, the color pickers `#bg` and `#color`, `.btn-reset`, the `article.card`, and `pre.inline-css`. All the inputs are inside `.controls`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_05-css-styles/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `style`, checked by name

1. Select the card with `document.querySelector('.card')!` and write `card.style.backgroundColor = '#fde68a';`. Run `tsc`: write the error. Look at the chain of [JS S13 §1](../../../../md/JS_S13.md#1-how-the-dom-really-works): which type has `style`? Select the card as an `HTMLElement` instead.
2. Write `card.style.background-color = '#fde68a';` (with the dash): write what `tsc` says. Then `card.style.backgroundColour = '#fde68a';`: write the error.
3. Fix it. The card turns yellow. Where did the color go (Elements tab), and did `style.css` change? Remove the yellow line.

### Task 2 — Inline vs the CSS file

Hover over `card.style` and over `getComputedStyle(card)`: the same type! Then, **before** you set any style, log the 2 lines of the JS part:

```
style.borderRadius: ""
computed borderRadius: 12px
```

Write in a comment why both are the same type, but only one sees the `12px` of the CSS file.

### Task 3 — Units

1. Write `card.style.width = 360;` (a number): write the error. In the JS part, this line ran: what happened?
2. Write `card.style.width = '360';` (a string, no unit), and log `` `Width after '360': "${card.style.width}"` ``. Run `tsc`: what does it say? Reload: did the card change?
3. Write `'360px'` and log again:

```
Width after '360': ""
Width after '360px': 360px
```

4. Answer in a comment: which mistake did TypeScript catch, and which one could it not catch? Why? Then remove these test lines.

### Task 4 — The live designer

1. Select the 5 inputs as `HTMLInputElement`s, and the 3 spans.
2. Write `applyStyles(): void` like the JS part: 5 inline styles from the 5 inputs (`width`, `borderRadius`, `fontSize` in `px`, `backgroundColor`, `color`), and the 3 slider values in their spans.
3. Select all the inputs of `.controls` with `querySelectorAll<HTMLInputElement>('.controls input')`, hover over the result, and attach `applyStyles` to each one's `input` event with **one** `for` loop.

### Task 5 — Show and reset the inline style

1. At the end of `applyStyles()`, write the card's `style` attribute into `.inline-css`. Hover over `card.getAttribute('style')`: why can it be `null`?
2. `.btn-reset`, like the JS part: the 5 inline styles back to `''`, the inputs and spans back to `DEFAULTS`, and `(no inline style)` in `.inline-css`. Write `DEFAULTS.width` into the width input directly once: write the error, then convert it.

## Rules

- Style names in camelCase, values as strings with their unit.
- Every element is selected with its real type. No `any`, no `as`.
- `applyStyles` is the only function that sets styles from the inputs. One `for` loop attaches the listeners.
- Never change `style.css`.

## Expected result

`tsc` prints nothing. **Console:**

```
style.borderRadius: ""
computed borderRadius: 12px
Width after '360': ""
Width after '360px': 360px
```

(Remove the Task 3 test lines at the end, like the JS part.)

**Page:** the same as the JS part: the card follows the 5 controls live, `.inline-css` shows the 5 properties, and **Reset** brings back the CSS file's card (300px, 12px corners, 18px text, white with dark text), the sliders at 300, 12, 18, and `(no inline style)`.

## Done when

- [ ] Task 1: the `Element` error, the dash and `backgroundColour` errors, and where the style went
- [ ] Task 2: the 2 types, the 2 lines, and why only one sees the CSS file
- [ ] Task 3: the number error, the unit TypeScript can't check, and the 2 lines
- [ ] Task 4: one `applyStyles`, typed inputs, one loop, a live card
- [ ] Task 5: `string | null` explained, a full reset, and the number-in-input error
- [ ] Rules: camelCase, string values with units, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add a **Copy CSS** button that writes a CSS rule built from the 5 input values into `.inline-css`. Write the 5 property names of the rule in a typed object first: `const cssNames: Record<'width' | 'radius' | 'font' | 'bg' | 'color', string> = { width: 'width', radius: 'border-radius', … };` ([TS_S07 §9](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type)). What does `tsc` say if you forget one key?

## Hints

<details><summary>Task 1</summary>

`querySelector('.card')` gives an `Element`, and `style` belongs to `HTMLElement`, one step lower in the chain. `querySelector<HTMLElement>('.card')!` (the card is an `<article>`, whose type is just `HTMLElement`). With the dash, the line is a subtraction on the left of `=`, which isn't valid code at all.

</details>

<details><summary>Task 2</summary>

`getComputedStyle` gives a `CSSStyleDeclaration` too, but filled with the final values after all the CSS. `style` only holds the `style="…"` attribute of the element ([JS S13 §3](../../../../md/JS_S13.md#3-styles-attributes--classes)).

</details>

<details><summary>Task 3</summary>

Every property of `CSSStyleDeclaration` is typed `string`: a number is refused. But for TypeScript, `'360'` and `'360px'` are both just strings: it doesn't know CSS. The browser ignores a value it doesn't understand, silently.

</details>

<details><summary>Task 5</summary>

`getAttribute` returns `null` when the element has no such attribute: before any style is set, the card has no `style` attribute. `widthInput.value = String(DEFAULTS.width);`.

</details>
