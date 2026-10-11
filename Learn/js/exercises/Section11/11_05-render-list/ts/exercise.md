# 11.05 TS — A Typed Render Function: My library loans, typed

> **TS part of:** [11.05 — Bankist step (`displayMovements`)](../exercise.md) (the same loans, rows and buttons; do the JS part first)
> **Main topic:** `displayLoans(loans: Readonly<Loan[]>, sort = false)`: the readonly parameter makes an in-place `sort` a compile error, so only a copy can be sorted; the row status is a literal union, the CSS class a template literal type built from it, and the DOM's own `InsertPosition` type checks `insertAdjacentHTML`; and a `null` check doesn't reach inside a function **declaration** — [TS_S10.md §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types), [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)
> **Also uses:** literal types (TS_S02 §8), `Record` (TS_S07 §9), narrowing with `throw` (TS_S02 §11), default parameters (TS_S05 §4), typed DOM elements (TS_S15 §5)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page

## Goal

You write the library's render function again, with types that protect the page. The loans become a `Loan[]`, each row gets a `LoanStatus`, and the class names in the HTML come from a template literal type, so a missing dash in `loan-row__type--overdue` is a compile error, not an unstyled row. The rule "never sort the loans in place" becomes a type: the function receives a `Readonly<Loan[]>`. Along the way you meet a real TypeScript trap: the `null` check of the container doesn't count inside a function declaration. You train typing a function that builds HTML from data.

## Revise first (10 min)

- [TS_S10 §11 Template literal types](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types).
- [TS_S10 §15 `Readonly<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones) and [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type).
- [TS_S02 §11 Type narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if).
- [JS S11 §5 Bankist: DOM Setup & displayMovements](../../../../md/JS_S11.md#5-bankist-dom-setup--displaymovements).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `nadiaLoans` and `omarLoans` of the JS part, **without** types, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the library page of the JS part (`../style.css`): `.loans` with 2 placeholder rows, `.btn-nadia`, `.btn-omar`, `.btn-sort`. It loads `dist/app.js`. The row markup and the table of the 3 types are in the [JS part](../exercise.md#starting-point).

## Compile and run

```bash
cd Learn/js/exercises/Section11/11_05-render-list/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html`. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Select and clear the container

Select `.loans` and the 3 buttons with their element types, and `throw` if one is missing. Hover over the container's `textContent` and `innerHTML`, and write their types. Empty the container like the JS part.

### Task 2 — `displayLoans`

1. Create `type Loan = { title: string; daysLeft: number };` and type both loan arrays.
2. Write `displayLoans` as a function **declaration** first: `function displayLoans(loans: Loan[]): void { … }`, clearing the container and adding one row per loan with `forEach` (all rows `ok` for now). Run `tsc`: write the error inside it. The container was checked for `null` above, so why?
3. Make it a `const` arrow function written **after** the check: the error is gone.
4. Break it on purpose, one at a time, and write each error: `insertAdjacentHtml` (lower-case `tml`), then the position `'beforend'`. Hover over `insertAdjacentHTML`: what is `InsertPosition`?

### Task 3 — 3 types of rows

1. Create `type LoanStatus = 'ok' | 'due-today' | 'overdue';` and `` type TypeClass = `loan-row__type--${LoanStatus}`; ``. Hover over `TypeClass`.
2. Write `statusOf(daysLeft: number): LoanStatus`, a `const LABELS: Record<LoanStatus, string>` (`'OK'`, `'DUE TODAY'`, `'OVERDUE'`), and `daysText(daysLeft: number): string`.
3. In `displayLoans`, build `const typeClass: TypeClass` from the status. Write it with only one dash before the status once: write the error. Then call your status variable `status` once: write the error (like `top` in 09.18).

```
1 OK          Dune            5 days left
2 OVERDUE     The Alchemist   2 days late
3 OK          Sapiens         12 days left
4 DUE TODAY   Atomic Habits   due today
5 OVERDUE     Clean Code      7 days late
```

### Task 4 — `afterbegin` vs `beforeend`

Like the JS part, try `'afterbegin'`, then go back to `'beforeend'`.

### Task 5 — Sort without mutating

1. Change the first parameter to `loans: Readonly<Loan[]>`, add `sort = false`, and write `loans.sort(…)` once: write the error. Sort a `slice` copy instead (fewest days left first).
2. `.btn-sort` toggles a `sorted` variable and displays the list again; after each click, log `nadiaLoans[0].title` (still `Dune`).

```
1 OVERDUE     Clean Code      7 days late
2 OVERDUE     The Alchemist   2 days late
3 DUE TODAY   Atomic Habits   due today
4 OK          Dune            5 days left
5 OK          Sapiens         12 days left
```

### Task 6 — Data in, not globals

Like the JS part, `.btn-nadia` and `.btn-omar` set `let currentLoans: Readonly<Loan[]>`, reset `sorted`, and display; **Sort** sorts the member on screen.

```
1 OK          The Hobbit      3 days left
2 OVERDUE     Deep Work       1 days late
```

## Rules

- No `any`, no `as`, no `!`.
- `displayLoans` reads only its parameters and takes a `Readonly<Loan[]>`. Every type class is a `TypeClass`.
- The rows come from the code; don't edit `index.html`.

## Expected result

`tsc` prints nothing.

**Page:** on load, Nadia's 5 books in the order of the array (the Task 3 table). **Sort** → the sorted table of Task 5; **Sort** again → the original order. **Omar** → his 2 books; **Sort** works on his list too. The console shows `Dune` after each sort click.

## Done when

- [ ] Task 1: typed elements, and the types of `textContent` / `innerHTML`
- [ ] Task 2: `Loan`, the declaration error and why, the arrow fix, the 2 `insertAdjacentHTML` errors
- [ ] Task 3: `LoanStatus`, `TypeClass`, `LABELS`, the dash and `status` errors
- [ ] Task 4: `afterbegin` vs `beforeend`
- [ ] Task 5: the readonly `sort` error, a sorted copy, `Dune` unchanged
- [ ] Task 6: 2 members, one function
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `1 day late` / `1 day left`, then add a **Return** button per row that removes the book with `splice`. Which parameter type must change for `splice` to compile, and why is that the right moment to think about who may change the data?

## Hints

<details><summary>Task 2</summary>

A function **declaration** is hoisted: it could be called before the line with the `null` check, so TypeScript doesn't use that check inside it. A `const` arrow function only exists after its line, which comes after the check, so the narrowed type is kept.

</details>

<details><summary>Task 3</summary>

`` `loan-row__type--${loanStatus}` `` with a `LoanStatus` gives exactly the 3 class names of `style.css`. `status` is already a global of the browser (`window.status`), and this file is a script.

</details>

<details><summary>Task 5</summary>

`readonly Loan[]` has no `sort` (it changes the array). `loans.slice()` returns a normal `Loan[]` copy, which you may sort: `.sort((a, b) => a.daysLeft - b.daysLeft)`.

</details>
