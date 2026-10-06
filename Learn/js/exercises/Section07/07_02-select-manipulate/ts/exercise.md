# 07.02 TS — Element Types: Gym class board, typed

> **TS part of:** [07.02 — Selecting & Manipulating Elements](../exercise.md) (the same gym board; do the JS part first)
> **Main topic:** what each way of selecting **returns** (`HTMLHeadingElement`, `Element`, `HTMLElement`, `NodeListOf<Element>`, all with `| null` except the list), `value` only on an input type, and `textContent` / `value` that only accept strings — [TS_S02.md §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as), [TS_S15.md §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project)
> **Also uses:** `null` & `!` (TS_S02 §11), DOM globals in a script (TS_S05 §7), the DOM node types (JS S13 §1), `Number()` (JS S02 §13), `trim` (JS S09 §21)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You run the gym's front screen again, and before each line you check what type you're holding. TypeScript shows that the 3 ways of selecting don't give the same type, that only an `HTMLInputElement` has a `value`, and that the page only takes **strings**: the "number in, string out" surprise of the JS part becomes a compile error, and so does the `null` crash of `.trainer`. You also meet a name the browser already took. You train choosing the right element type when you select.

## Revise first (10 min)

- [TS_S02 §12 Type Casting with `as`](../../../../../ts/md/TS_S02.md#12-type-casting-with-as): `Property 'value' does not exist on type 'HTMLElement'`.
- [TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project): `querySelector<HTMLDivElement>('#app')!` (the `main.ts` part).
- [TS_S05 §7 Name clashes](../../../../../ts/md/TS_S05.md#name-clashes): the global `name`.
- [JS S07 §2 Selecting & Manipulating Elements](../../../../md/JS_S07.md#2-selecting--manipulating-elements).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `booked` array of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the board of the JS part (`../style.css`): `h1.gym-name`, `p#today`, `input#member` (value `'  Salma  '`), `input#guests` (value `2`), `p.welcome`, 4 `li.class-card` (each with `.class-name`, `.class-time`, `.spots`), and `p.summary`. It loads `dist/app.js`.

There are **no events** here, like the JS part: the code runs once, on load.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_02-select-manipulate/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — 5 ways to select, 5 types

1. Hover over the 5 calls of the JS part and write their types: `querySelector('h1')`, `querySelector('.gym-name')`, `querySelector('#today')`, `getElementById('today')`, `querySelectorAll('.class-name')`.
2. Answer in a comment: `querySelector('#today')` and `getElementById('today')` find the **same** object. Why don't they have the same type? Which one is more precise?
3. Log the 5 lines of the JS part (the `h1` with `!`: the page always has it):

```
h1: FitZone
Same element: true
#today and getElementById: true
First class: Yoga
Classes: 4 · third: Boxing
```

### Task 2 — Read, then write text

Like the JS part, log the `h1` text before and after you change it to `FitZone Rabat`, and write `Monday, 28 September` into `#today`:

```
Before: FitZone
After: FitZone Rabat
```

### Task 3 — Inputs give strings

1. Select `#guests` with `querySelector('#guests')!` and read its `value`: write the error. Then change the selection to give the element type: `querySelector<HTMLInputElement>('#guests')!`. Hover over its `value`.
2. Write `const partySize: number = guestsEl.value + 1;` (your names): write the error. In the JS part, it gave `21`.
3. Log the 3 lines of the JS part (the wrong one is a **string**: TypeScript allows it in a log, because `string + number` is a valid string):

```
Guests value: 2 (string)
Wrong party size: 21
Party size: 3
```

4. Select `#member` with `getElementById` and `as HTMLInputElement`. Store its trimmed value in `const name`: write the error. Why is `name` already taken? Rename it, then write the welcome line in `.welcome`:

`Welcome Salma! Party of 3 🏋️`

### Task 4 — Write into inputs

1. Put the cleaned name back into `#member`.
2. Set `#guests` to the **number** `0`: write the error. In the JS part, what did the browser do with the number? Write `'0'` instead, and log the value and its type:

```
Guests reset to: 0 (string)
```

### Task 5 — Update every card

Like the JS part, loop over the `.spots` elements (a `NodeListOf<Element>`): spots left = the number in the element − `booked[i]`, written back, or `FULL` at `0`; add up the spots left; write `Free spots today: 12` into `.summary`.

Write the spots left into `textContent` as a number once: write the error, then convert it.

The cards now show `7`, `FULL`, `5`, `FULL`.

### Task 6 — When nothing matches

1. Log what `querySelector` and `querySelectorAll` give for `.trainer`:

```
.trainer: null
All .trainer: 0
```

2. Write `document.querySelector('.trainer').textContent = 'Coach Omar';`: write the error. In the JS part, you got a `TypeError` at runtime: compare. Delete the line.
3. Answer: why does `querySelectorAll` never need this check?

## Rules

- Every value you log or write comes from the page or from `booked`: don't type `Salma`, `2`, `12`…
- No `any`. `!` only on elements the page always has. `as` only for `#member` (Task 3).
- Numbers read from the page are converted with `Number()` before any math, and turned back into strings before you write them.
- No events: the code runs once.

## Expected result

`tsc` prints nothing. **Console:**

```
h1: FitZone
Same element: true
#today and getElementById: true
First class: Yoga
Classes: 4 · third: Boxing
Before: FitZone
After: FitZone Rabat
Guests value: 2 (string)
Wrong party size: 21
Party size: 3
Guests reset to: 0 (string)
.trainer: null
All .trainer: 0
```

**Page:** the title is `FitZone Rabat`, the date `Monday, 28 September`, the welcome line `Welcome Salma! Party of 3 🏋️`, the inputs show `Salma` and `0`, the cards show `7`, `FULL`, `5`, `FULL`, and the summary says `Free spots today: 12`.

## Done when

- [ ] Task 1: the 5 types, the `#today` answer, and the 5 lines
- [ ] Task 2: text read before and after, and `#today` written
- [ ] Task 3: the `value` error, `HTMLInputElement`, the `partySize` error, the 3 lines, the `name` clash, and the welcome line
- [ ] Task 4: the number-in-input error, and the line
- [ ] Task 5: one loop updates the 4 cards, and the number-in-`textContent` error
- [ ] Task 6: `null` vs `0`, and the "possibly null" error found before running
- [ ] Rules: no `any`, strings in and out of the page, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, find the next class after `12:00` and add `Next class: Boxing at 18:00` to the summary. Select the times with `querySelectorAll('.class-time')`, and the names with `querySelectorAll('.class-name')`. Their `textContent` is `string | null`: how do you compare `'18:00' > '12:00'` with a value that might be `null`?

## Hints

<details><summary>Task 1</summary>

With a tag (`'h1'`), TypeScript knows the element type. With a class or an id, `querySelector` only knows "an `Element`", and `getElementById` "an `HTMLElement`" (the next step in the chain of [JS S13 §1](../../../../md/JS_S13.md#1-how-the-dom-really-works)). `querySelectorAll` always gives a list, maybe empty: never `null`.

</details>

<details><summary>Task 3</summary>

`value` exists on input elements only ([TS_S02 §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as)): `querySelector<HTMLInputElement>(…)` or `as HTMLInputElement` tells TypeScript which element it is. Your file is a script, so it shares the browser's global names: the DOM declares `name` (the window's name) ([TS_S05 §7](../../../../../ts/md/TS_S05.md#name-clashes)).

</details>

<details><summary>Task 5</summary>

`textContent` and `value` are typed `string` (with `| null` for `textContent`): a number is refused. `String(spotsLeft)` or a template literal turns it into text. `Number(el.textContent)` accepts the `null` too (it gives `0`): TypeScript can't warn you about that.

</details>

<details><summary>Task 6</summary>

`querySelector` gives `Element | null`, so using it directly is `TS2531` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#inferred-null-the-form-example)). An empty list has a `length` of `0` and loops 0 times.

</details>
