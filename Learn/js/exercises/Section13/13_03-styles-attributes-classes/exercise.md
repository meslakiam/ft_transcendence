# 13.03 — Styles, attributes & classes: Atlas Shop product card

> **Main topic:** `el.style.x = '...'` sets **inline** styles (camelCase, a string with the unit) and only reads inline styles back; `getComputedStyle(el)` reads the real values (strings with units → `Number.parseFloat`); CSS variables with `document.documentElement.style.setProperty`; standard attributes as properties vs `getAttribute` / `setAttribute`; `src` / `href` absolute vs as written; `data-*` → `dataset` in camelCase; `classList.add / remove / toggle / contains / replace`, and why not `className = ...` — [JS_S13.md §3](../../../md/JS_S13.md#3-styles-attributes--classes)
> **Also uses:** event delegation, a first look (S13 §8), `Number.parseFloat` (S12 §1)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome (with Live Server if you have it) → page + console

## Goal

A product card in an online shop: change its styles from JS, switch the whole colour theme with one CSS variable, read and write its attributes and `data-*` values, and mark it as featured, new, hot or sold out with classes.

## Revise first (10 min)

- [S13 §3 Styles, Attributes & Classes](../../../md/JS_S13.md#3-styles-attributes--classes): all 4 parts (styles, CSS variables, attributes, classes).

## Starting point

- `index.html` / `style.css`: finished. The `.product` card has 3 `data-*` attributes; its `<img>` has a **non-standard** `maker` attribute; the `.themes` buttons have `data-color`; the page uses `--color-primary` for all its accents. The CSS has `product--featured`, `product--new`, `product--hot`, `product--sold-out`.
- `img/amlou.svg`: the product picture.
- `script.js`: the elements selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Inline styles

Give `.note` a background `#37383d` and a text colour `#fff` from JS. Then log what `note.style` says about `color` and about `padding` (padding is set in the CSS file, not by you):

```
style.color: rgb(255, 255, 255) · style.padding: ""
```

Why is `padding` empty?

### Task 2 — Computed styles

1. Log the real padding with `getComputedStyle`: `computed padding: 14px`.
2. The **Make the note taller** button adds 30px to the note's **current** height each click (read the computed height, turn it into a number, add 30, set it back with `'px'`). Log the new height each time.

### Task 3 — A CSS variable for the theme

One listener on `.themes`: when a `.theme` button is clicked, set `--color-primary` on the root element to the button's `data-color`. Every accent of the page (border, title, link, buttons, badge) changes at once.

### Task 4 — Standard vs non-standard attributes

Log, for the image and the link:

```
alt: A jar of amlou · className: product__img
src property: http://127.0.0.1:5500/.../img/amlou.svg
src attribute: img/amlou.svg
maker property: undefined · maker attribute: Tighanimine cooperative
href property: http://127.0.0.1:5500/.../#reviews · href attribute: #reviews
```

(The start of the absolute URLs depends on how you opened the page.) Then change the `alt` with the property, and add an `origin="Agadir"` attribute with `setAttribute`. Check both in the Elements tab.

### Task 5 — Data attributes

```
id: A-204 · price: 85 (string) · price for 2: 170 · in stock: yes
```

Then set `dataset.discount = '10'` and look at the card in the Elements tab: which attribute appeared?

### Task 6 — Classes

1. Add `product--featured` **and** `product--new` in one call.
2. Toggle `product--sold-out` on, check it with `contains`, toggle it off, check again.
3. Replace `product--new` with `product--hot`.
4. Log the class list at each step:

```
product product--featured product--new
sold out: true
sold out: false
product product--featured product--hot
```

Finally, try `product.className = 'hot'` in the **console**: what happened to the card's design? Why does the lesson say "don't"?

## Rules

- Styles from JS only for Tasks 1–2; everything else with classes or the CSS variable.
- Task 3: one listener on `.themes`, not one per button.
- `data-*` values are read with `dataset`, not `getAttribute`.

## Expected result

Console (URLs depend on your server):

```
style.color: rgb(255, 255, 255) · style.padding: ""
computed padding: 14px
alt: A jar of amlou · className: product__img
src property: http://127.0.0.1:5500/.../img/amlou.svg
src attribute: img/amlou.svg
maker property: undefined · maker attribute: Tighanimine cooperative
href property: http://127.0.0.1:5500/.../#reviews · href attribute: #reviews
id: A-204 · price: 85 (string) · price for 2: 170 · in stock: yes
product product--featured product--new
sold out: true
sold out: false
product product--featured product--hot
```

Page: a dark note; the note grows by 30px per click; the theme buttons recolour the page; the card has a glow and a `🔥 HOT` badge.

## Done when

- [ ] Task 1: inline styles set and read back
- [ ] Task 2: a computed value parsed and increased
- [ ] Task 3: the theme changes through one CSS variable
- [ ] Task 4: properties vs attributes, absolute vs as written
- [ ] Task 5: `dataset` read and written
- [ ] Task 6: 4 class methods, and why not `className`

## Bonus (optional)

`note.style.setProperty('border', '3px solid gold')`: `setProperty` works on normal properties too. When would the string form (with the CSS name, not camelCase) be handy?

## Hints

<details><summary>Task 2</summary>

`getComputedStyle(note).height` is a string like `'49px'`: `Number.parseFloat` reads the number, then add 30 and the unit back.

</details>

<details><summary>Task 3</summary>

In the handler, `e.target` is the clicked element: check it has the `theme` class, then read its `dataset.color`.

</details>

<details><summary>Task 5</summary>

`data-price-mad` becomes `dataset.priceMad`; its value is a string, so convert it before multiplying.

</details>
