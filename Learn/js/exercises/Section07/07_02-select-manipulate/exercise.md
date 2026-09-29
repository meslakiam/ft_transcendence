# 07.02 — Selecting & Manipulating Elements: Gym class board

> **Main topic:** `querySelector`, `getElementById`, `querySelectorAll`, reading and writing `textContent` and `value` — [JS_S07.md §2](../../../md/JS_S07.md#2-selecting--manipulating-elements)
> **Also uses:** `Number()` (S02 §13), `for` loop (S03 §15), `trim` (S09 §21)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A gym's front screen shows the day's classes and the member who just checked in. When the page loads, your script finds the elements in every way the lesson shows, reads what's on the page, fixes the check-in data, and updates the free spots of each class. There are **no events** here: all the code runs once, on load. You train selecting the right element and knowing what type you get back.

## Revise first (10 min)

- [S07 §2 Selecting & Manipulating Elements](../../../md/JS_S07.md#2-selecting--manipulating-elements): the 3 ways to select, `textContent` vs `value`, and the note "always a string".
- [S02 §13](../../../md/JS_S02.md#13-type-conversion--coercion): `'2' + 1`.

## Starting point

- `index.html`: the board: `h1.gym-name`, `p#today`, 2 inputs (`#member` with the value `'  Salma  '`, with spaces; `#guests` with the value `2`), a `p.welcome`, 4 `li.class-card` (each has `.class-name`, `.class-time` and `.spots`), and `p.summary`. It loads `script.js` with `defer`.
- `script.js`: the `booked` array (places booked in each class, same order as the cards), and one `// TODO Task N` marker per task.
- `style.css`: finished.

## Tasks

### Task 1 — 5 ways to select

Log these 5 lines:

```
h1: FitZone
Same element: true
#today and getElementById: true
First class: Yoga
Classes: 4 · third: Boxing
```

1. select the `h1` **by tag**, store it in `const h1`, and log its text
2. compare it (`===`) with the element selected **by class** `.gym-name`
3. compare `#today` selected with `querySelector` and with `getElementById` (careful: no `#` there)
4. `querySelector('.class-name')`: which of the 4 names do you get?
5. `querySelectorAll('.class-name')`: log its `length` and the text of index `2`

Answer in a comment: in step 2 and 3, why is the result `true`? Two different selectors, one object?

### Task 2 — Read, then write text

Log the text of `h1` before and after you change it to `FitZone Rabat`. Also write `Monday, 28 September` into `#today`.

```
Before: FitZone
After: FitZone Rabat
```

### Task 3 — Inputs give strings

1. Log the value of `#guests` and its type.
2. The party size is the member + the guests. Log it **without** converting, then **with** `Number()`:

```
Guests value: 2 (string)
Wrong party size: 21
Party size: 3
```

3. The member's name has spaces around it. Read `#member`, remove the spaces with `trim()`, and write in `.welcome`:

`Welcome Salma! Party of 3 🏋️`

### Task 4 — Write into inputs

1. Put the cleaned name back into `#member` (the input now shows `Salma` with no spaces).
2. Set `#guests` to the **number** `0`, then read it back and log its value and type:

```
Guests reset to: 0 (string)
```

Write in a comment: you gave a number, you got a string. Why?

### Task 5 — Update every card

Select all the `.spots` elements. With a `for` loop over them (a NodeList has `length` and indexes):
- spots left = the number in the element − `booked[i]`
- write the spots left back into the element, or `FULL` when there are `0` left
- add up all the spots left

Then write the total in `.summary`: `Free spots today: 12`.

The cards now show `7`, `FULL`, `5`, `FULL`.

### Task 6 — When nothing matches

The board has no `.trainer` element. Log what `querySelector` and `querySelectorAll` give for it:

```
.trainer: null
All .trainer: 0
```

Then write `document.querySelector('.trainer').textContent = 'Coach Omar';`, reload, and write the error in a comment. Why does `querySelectorAll` never cause this error? Comment the line out.

## Rules

- Every value you log or write comes from the page or from `booked`: don't type `Salma`, `2`, `12`, `12 spots`…
- Numbers read from the page are converted with `Number()` before any math.
- Task 5: one `for` loop over the NodeList, no copy-paste of 4 blocks.
- No events in this exercise: the code runs once when the page loads.

## Expected result

**Console:**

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

- [ ] Task 1: 5 selections, and the "one object" answer
- [ ] Task 2: text read before and after, and `#today` written
- [ ] Task 3: the string problem shown and fixed, and the welcome line
- [ ] Task 4: both inputs written, and the "number in, string out" answer
- [ ] Task 5: one loop updates the 4 cards and the summary
- [ ] Task 6: `null` vs `0`, and the error written down
- [ ] Rules: no typed values, `Number()` before math

## Bonus (optional)

Each `.class-time` holds a time like `18:00`. Find the **next** class after `12:00`, and write `Next class: Boxing at 18:00` into `.summary` under the total. Compare the times as text (`'18:00' > '12:00'`): why does that work here, when `'9' > '10'` didn't in S02?

## Hints

<details><summary>Task 1</summary>

`querySelector` returns the element **object** from the DOM tree. Two selectors that match the same element give you the same object, so `===` is `true`.

</details>

<details><summary>Task 3</summary>

`.value` of an input is **always** a string, even for `type="number"` ([§2](../../../md/JS_S07.md#2-selecting--manipulating-elements)).

</details>

<details><summary>Task 5</summary>

`const spots = document.querySelectorAll('.spots');` then `spots[i].textContent`. `textContent` is a string too: convert it before you subtract.

</details>

<details><summary>Task 6</summary>

`querySelector` returns `null` when nothing matches, and `null` has no properties. `querySelectorAll` returns an empty NodeList: it's still an object, with `length` = `0`.

</details>
