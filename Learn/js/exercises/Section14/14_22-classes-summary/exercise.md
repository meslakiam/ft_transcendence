# 14.22 — ES6 classes summary: the barista

> **Main topic:** every class feature of the section in one child class: `extends`, a public field, 2 private fields (one with no initial value), a static field, a constructor with `super()` first, a public method using a private field, a method using a private method and field, a getter / setter pair with validation, a static method using a static field; and the 4 facts: syntactic sugar, not hoisted, first-class, strict mode — [JS_S14.md §22](../../../md/JS_S14.md#22-es6-classes-summary)
> **Also uses:** everything of S14 §9–21
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Write one class that uses every feature of the lesson's summary slide, for a café barista. Then label each feature in your code, like the annotated slide.

## Revise first (10 min)

- [S14 §22 ES6 Classes Summary](../../../md/JS_S14.md#22-es6-classes-summary): the annotated `Student` class.

## Starting point

- `script.js`: `CURRENT_YEAR = 2026`, a finished `Employee` parent class, and `// TODO` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The `Barista` class

`Barista extends Employee`, with this checklist:

- [ ] public field `cafe = 'Café Atlas'`
- [ ] private field `#cupsMade = 0`
- [ ] private field `#signature` with no initial value
- [ ] static field `maxCupsPerShift = 200`
- [ ] constructor `(fullName, birthYear, startYear, signature)`: `super` first, then `startYear` and `#signature`
- [ ] `introduce()` logs `I'm Salma Idrissi, I make the best nous-nous at Café Atlas` (uses the private field)
- [ ] `makeCups(n)` calls a private `#grind()`, adds `n` to `#cupsMade`, and is chainable
- [ ] `getCupsMade()`
- [ ] getter / setter `rating`: stored in `_rating`; anything outside 0–5 becomes `0`
- [ ] static `printRules()` logs `Max 200 cups per shift` (uses the static field through `this`)

### Task 2 — Use every feature

Create Salma (born 1998, started 2021, signature `nous-nous`):

```
I'm Salma Idrissi, I make the best nous-nous at Café Atlas
Salma: 28 years old · 75 cups today
Rating: 5
Rating after 9: 0
Max 200 cups per shift
salma.maxCupsPerShift: undefined · cafe is own: true
```

(`makeCups(40)` then `makeCups(35)` in one chain; `calcAge` comes from `Employee`; set the rating to 5, then to 9.)

### Task 3 — Label the features

Next to each line of your class, write a short comment naming the feature (`// public field`, `// private method`...), like the slide. At the end of the file, list the 4 facts about classes from the lesson.

## Rules

- Every item of the checklist is used at least once in Task 2.
- `super(...)` is the first line of the constructor.

## Expected result

```
I'm Salma Idrissi, I make the best nous-nous at Café Atlas
Salma: 28 years old · 75 cups today
Rating: 5
Rating after 9: 0
Max 200 cups per shift
salma.maxCupsPerShift: undefined · cafe is own: true
```

## Done when

- [ ] Task 1: all 10 checklist items
- [ ] Task 2: 6 lines match
- [ ] Task 3: every line labelled, the 4 facts listed

## Bonus (optional)

`makeCups` should refuse to go over `Barista.maxCupsPerShift` in total: it logs `Shift limit reached` and adds nothing. Test with `makeCups(150).makeCups(60)`.

## Hints

<details><summary>Task 2</summary>

`salma.fullName.split(' ')[0]` gives the first name for the 2nd line.

</details>
