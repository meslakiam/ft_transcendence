# 13.16 — Building a slider component: guest reviews

> **Main topic:** slides stacked with `position: absolute`, moved with `translateX(${100 * (i - current)}%)`; `nextSlide` / `prevSlide` that wrap around; dots created from the slides with `data-slide`, and handled with **event delegation** (they don't exist when the listener is added); keeping `curSlide` in sync; ← → keys; everything inside one function to keep variables out of the global scope — [JS_S13.md §16](../../../md/JS_S13.md#16-building-a-slider-component)
> **Also uses:** `insertAdjacentHTML` (S13 §2), `dataset` (S13 §3), `keydown` + short-circuiting (S09 §5), ternaries (S02 §21)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome

## Goal

A slider of 4 guest reviews: arrow buttons, dots under the slides, and the keyboard arrows all move it, and they always agree on which slide is showing.

## Revise first (10 min)

- [S13 §16 Building a Slider Component](../../../md/JS_S13.md#16-building-a-slider-component): the whole `slider` function, the `translateX` formula, and the building tip.

## Starting point

- `index.html` / `style.css`: finished. `.slider` holds 4 `.slide`s (absolute, on top of each other), `.slider__btn--left`, `.slider__btn--right`, and an empty `.dots` box. The CSS has `.dots__dot` and `.dots__dot--active` (you create the dots).
- `script.js`: only `// TODO Task N` markers.

**Building tip from the lesson:** while you work, remove `overflow: hidden` from `.slider` in the CSS, and add `transform: scale(0.4)` to it: you'll see all the slides side by side. Put both back at the end.

## Tasks

### Task 1 — A function around everything

Write `const slider = function () { ... }` and call it right after. Inside: select the slides, the 2 buttons and the dots box; `let curSlide = 0;` and `const maxSlide` from the number of slides.

### Task 2 — `goToSlide`

`goToSlide(slide)` moves every slide `i` to `translateX(${100 * (i - slide)}%)`. With `goToSlide(0)` the slides sit at `0%, 100%, 200%, 300%`; with `goToSlide(1)`: `-100%, 0%, 100%, 200%`. Check with the building tip.

### Task 3 — Next and previous, with wrap-around

`nextSlide()`: after the last slide comes the first. `prevSlide()`: before the first comes the last. Connect them to the 2 buttons.

### Task 4 — The dots

1. `createDots()`: for each slide, add `<button class="dots__dot" data-slide="i"></button>` to `.dots`.
2. `activateDot(slide)`: remove `dots__dot--active` from all dots, add it to the dot whose `data-slide` is `slide` (an attribute selector with the value).
3. One click listener on `.dots` (delegation): if a dot was clicked, go to its slide **and update `curSlide`**. Call `activateDot` everywhere the slide changes (buttons too).

Test the sync: click dot 3, then **→**: you must land on slide 4, not slide 2.

### Task 5 — The keyboard

On `document`, `keydown`: `ArrowLeft` → previous, `ArrowRight` → next. Write one with `if` and the other with `&&` short-circuiting, like the lesson.

### Task 6 — `init`

An `init()` function that calls `goToSlide(0)`, `createDots()` and `activateDot(0)`. Call it inside `slider`.

## Rules

- No global variables: everything lives inside `slider`.
- The number of slides is never typed: add a 5th slide in the HTML and everything (dots, wrap-around) must still work.
- One listener on the dots box, none on the dots.

## Expected result

- On load: Salma's review (orange), 4 dots with the first one white.
- **→** 3 times: Pierre, Yuki, Omar; once more: back to Salma. **←** from Salma: Omar.
- Dot 3 → Yuki, then **→** → Omar (not Pierre).
- Keyboard ← → work the same.
- A 5th slide added to the HTML gets a 5th dot and is part of the loop.

## Done when

- [ ] Task 1: everything wrapped in `slider()`
- [ ] Task 2: `goToSlide` with the formula
- [ ] Task 3: next / prev wrap around
- [ ] Task 4: dots created, activated, delegated, and `curSlide` in sync
- [ ] Task 5: arrow keys (one `if`, one `&&`)
- [ ] Task 6: `init()`, and a 5th slide works

## Bonus (optional)

Autoplay: move to the next slide every 5 seconds (`setInterval`, S12 §11), and restart the 5-second wait whenever the user clicks an arrow or a dot.

## Hints

<details><summary>Task 3</summary>

A ternary: if `curSlide` is the last index (`maxSlide - 1`), go to `0`, else add 1. Then call `goToSlide(curSlide)`.

</details>

<details><summary>Task 4</summary>

An attribute selector can check the value: `.dots__dot[data-slide="2"]` is the dot for slide 2. In the dots handler, `dataset.slide` is a string: turn it into a number before storing it in `curSlide`.

</details>
