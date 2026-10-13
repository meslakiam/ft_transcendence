# 02.05 — String Interpolation: Book of the Day

> **Main topic:** data in class properties, shown with string interpolation `{{ }}` — [NG_S02_2.md §2](../../../md/NG_S02_2.md#2-storing-data-in-a-component-class) · [§3](../../../md/NG_S02_2.md#3-string-interpolation)
> **Also uses:** imports between files (S02.1 §3), expressions in templates (S02.2 §4), `private` / `protected` (S02.2 §3)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The library's "Book of the day" card has only placeholder words in capitals. You store the book's data in the `BookCard` class and show it in the template with string interpolation, including two small expressions. Then you switch to tomorrow's book with **one** change in the class, and the whole card follows. You train the most basic link between a component's class and its template.

## Revise first (10 min)

- [§2 Storing Data in a Component Class](../../../md/NG_S02_2.md#2-storing-data-in-a-component-class): a property is a name, `=` and a value, without `let` or `const`.
- [§3 String Interpolation](../../../md/NG_S02_2.md#3-string-interpolation): `{{ }}`, the dot notation, and the **v22** note about `private` and `protected`.
- [§4 Property Binding](../../../md/NG_S02_2.md#4-property-binding), only the point about **JavaScript expressions**: they work inside `{{ }}` too.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/book-data.ts`: two book objects, `BOOK_OF_THE_DAY` and `TOMORROWS_BOOK`. Don't change this file.
- `src/app/book-card/book-card.html`: the card, with words in CAPITALS where the values go (`LIBRARY`, `TITLE`, `AUTHOR`, …).
- `src/app/book-card/book-card.ts`: the `BookCard` class, empty, with a `TODO`.
- `book-card.css` and the rest: finished.
- `answers.md`: two blanks for Task 4.

## Tasks

### Task 1 — Store the data in the class

In `BookCard`, create three properties:

| Property | Value |
|---|---|
| `book` | `BOOK_OF_THE_DAY` (import it from `book-data.ts`) |
| `libraryName` | `'Riverside Library'` |
| `currentYear` | `2026` |

Nothing changes on the page yet.

### Task 2 — Show the values

In `book-card.html`, replace these placeholders with string interpolation (remove the `TODO` comment too):

| Placeholder | Value |
|---|---|
| `LIBRARY` | the library name |
| `TITLE`, `AUTHOR`, `GENRE`, `YEAR`, `PAGES`, `COPIES` | the matching value of `book` |

Example: `by AUTHOR` becomes `by J.R.R. Tolkien` on the page.

Then try a mistake on purpose: next to the author, add `{{ book.publisher }}`. Save and read the terminal: copy the error **code** into `answers.md`. The book object has no `publisher`, and Angular checks your template like TypeScript code. Remove it again.

### Task 3 — Two expressions

The last two placeholders need a value that isn't stored anywhere: compute it **inside** the `{{ }}`.

| Placeholder | What it shows | Example |
|---|---|---|
| `AGE` | how many years ago the book came out: `currentYear` minus the book's year | `89` |
| `GENRE-IN-CAPITALS` | the genre in capital letters (strings have a `toUpperCase()` method) | `FANTASY` |

### Task 4 — Tomorrow's book

1. Make the card show `TOMORROWS_BOOK`, by changing **only one line** of `book-card.ts` (plus the import). Check every value on the card: they all changed. Then switch back to `BOOK_OF_THE_DAY`.
2. Put `private` in front of `libraryName` and save. Does the build complain? Does the page still show the name? Write both answers in `answers.md`.
3. Angular 22 projects mark the members that only the template uses as `protected`. Change `private` to `protected`. The page doesn't change.

## Rules

- Only string interpolation in the template: no `[…]` bindings, no getters, no methods in the class.
- No value typed by hand in the template: every value comes from a property (`89` and `FANTASY` are computed).
- Don't change `book-data.ts`.

## Expected result

The card shows:

```
📚 Book of the day at Riverside Library
The Hobbit
by J.R.R. Tolkien
Genre       Fantasy  FANTASY
Published   1937 · 89 years ago
Length      310 pages
                         3 copies on the shelf
```

With `TOMORROWS_BOOK` (Task 4, step 1), the same card shows: `Dune`, `by Frank Herbert`, `Science fiction  SCIENCE FICTION`, `1965 · 61 years ago`, `412 pages` and `2 copies on the shelf`.

At the end: `book` is `BOOK_OF_THE_DAY` again, and `libraryName` is `protected`.

## Done when

- [x] Task 1: the three properties exist in `BookCard`
- [x] Task 2: no word in CAPITALS left on the card, and the `publisher` error code is written down
- [x] Task 3: `89 years ago` and `FANTASY` are computed in the template
- [x] Task 4: tomorrow's book showed with one changed line, and the `private` answers are written
- [x] Rules: only `{{ }}` in the template, `book-data.ts` unchanged

## Bonus (optional)

Under the copies line, show how many pages all the copies on the shelf have together: `{{ book.pages * book.copies }} pages in total` (`930` for The Hobbit). Then think: is this still "simple" template code? The next exercise moves this kind of computation into the class.

## Hints

<details><summary>Task 1</summary>

The import goes at the top of `book-card.ts`. The data file is one folder up, so the path starts with `../`. See the `DUMMY_USERS` import in [§2](../../../md/NG_S02_2.md#2-storing-data-in-a-component-class).

</details>

<details><summary>Task 2</summary>

In the template you write `book.title`, not `this.book.title`. If the editor doesn't suggest `book` when you type, check that the property is in the class and the file is saved.

</details>

<details><summary>Task 3</summary>

Inside `{{ }}` you can write `a - b`, or call a method on a value: `value.method()`.

</details>

<details><summary>Task 4</summary>

Which property holds the book object? Change its value, and the import line. For `private`: read the **v22** note in [§3](../../../md/NG_S02_2.md#3-string-interpolation).

</details>
