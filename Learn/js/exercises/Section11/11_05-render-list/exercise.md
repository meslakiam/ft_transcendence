# 11.05 — Bankist step (`displayMovements`): My library loans

> **Main topic:** the idea behind Bankist's `displayMovements`: clear a container with `innerHTML = ''`, build one HTML row per element with `forEach` and a template literal, insert it with `insertAdjacentHTML`, pass the data **in** as a parameter, and sort a **copy** for display — [JS_S11.md §5](../../../md/JS_S11.md#5-bankist-dom-setup--displaymovements)
> **Also uses:** `forEach` (S11 §3), `slice` (S11 §1), `sort` (S11 §22), default parameters (S10 §1), `Math.abs` (07.04)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → page

## Goal

A library app shows a member's borrowed books: which are fine, which are due today, which are late. The rows are built from an array of objects, never typed in the HTML. You write the display function, give it a sort option that doesn't change the data, and reuse it for a second member just by passing another array.

## Revise first (10 min)

- [S11 §5 Bankist: DOM Setup & displayMovements](../../../md/JS_S11.md#5-bankist-dom-setup--displaymovements): the function and the 3 bullet points.

## Starting point

- `index.html`: a `.loans` container with 2 **placeholder** rows, 2 member buttons (`.btn-nadia`, `.btn-omar`) and a `.btn-sort` button. It loads `script.js` with `defer`.
- `script.js`: `nadiaLoans` (5 books) and `omarLoans` (2), `containerLoans` selected, and one `// TODO Task N` marker per task.
- `style.css`: finished. It styles the row markup below, with 3 type classes.

**The markup of one row:**

```html
<div class="loan-row">
  <div class="loan-row__type loan-row__type--overdue">2 OVERDUE</div>
  <div class="loan-row__title">The Alchemist</div>
  <div class="loan-row__days">2 days late</div>
</div>
```

| `daysLeft` | type class | type text | days text |
|---|---|---|---|
| more than 0 | `loan-row__type--ok` | `<n> OK` | `<daysLeft> days left` |
| 0 | `loan-row__type--due-today` | `<n> DUE TODAY` | `due today` |
| less than 0 | `loan-row__type--overdue` | `<n> OVERDUE` | `<positive days> days late` |

(`<n>` is the row number, starting at 1.)

## Tasks

### Task 1 — Clear the placeholders

Log `containerLoans.textContent` and `containerLoans.innerHTML` once, and write in a comment the difference. Then empty the container with `innerHTML = ''`.

### Task 2 — `displayLoans`

Write `displayLoans(loans)`: it clears the container, then, with `forEach`, adds one row per loan with `insertAdjacentHTML('beforeend', html)`. For now, every row uses the `ok` type. Call it with `nadiaLoans`.

### Task 3 — 3 types of rows

Pick the type class, the type text and the days text from the table above. The page now shows:

```
1 OK          Dune            5 days left
2 OVERDUE     The Alchemist   2 days late
3 OK          Sapiens         12 days left
4 DUE TODAY   Atomic Habits   due today
5 OVERDUE     Clean Code      7 days late
```

### Task 4 — `afterbegin` vs `beforeend`

Change `'beforeend'` to `'afterbegin'` and reload. Write in a comment how the order changed, and when you'd want it (Bankist uses it for the newest movements). Then go back to `'beforeend'`.

### Task 5 — Sort without mutating

Add a second parameter `sort = false`. When it's `true`, display a **sorted copy** (fewest days left first); the original array keeps its order. `.btn-sort` toggles the sort each click, with a state variable `sorted`:

```
1 OVERDUE     Clean Code      7 days late
2 OVERDUE     The Alchemist   2 days late
3 DUE TODAY   Atomic Habits   due today
4 OK          Dune            5 days left
5 OK          Sapiens         12 days left
```

After the click, log `nadiaLoans[0].title`: still `Dune`.

### Task 6 — Data in, not globals

`.btn-nadia` and `.btn-omar` display each member's loans. Remember who is shown in a `currentLoans` variable, so **Sort** sorts the member on screen. Omar's list:

```
1 OK          The Hobbit      3 days left
2 OVERDUE     Deep Work       1 days late
```

(Yes, `1 days late`: fix it in the bonus.)

## Rules

- `displayLoans` reads only its parameters: never `nadiaLoans` inside it.
- The loans arrays are never sorted in place.
- The rows come from JS; don't edit `index.html`.

## Expected result

**Page:** on load, Nadia's 5 books in the order of the array (the Task 3 table). **Sort** → the sorted table of Task 5; **Sort** again → the original order. **Omar** → his 2 books; **Sort** works on his list too.

## Done when

- [ ] Task 1: `textContent` vs `innerHTML`, and the placeholders cleared
- [ ] Task 2: `displayLoans` with `forEach` and `insertAdjacentHTML`
- [ ] Task 3: 3 types from the data
- [ ] Task 4: `afterbegin` vs `beforeend`
- [ ] Task 5: a sort toggle on a copy
- [ ] Task 6: 2 members, one function

## Bonus (optional)

Write `1 day late` / `1 day left` when the number is 1. Then add a **Return** button on each row that removes that book from the member's array (find its index, `splice`) and displays the list again.

## Hints

<details><summary>Task 1</summary>

`textContent` gives only the text; `innerHTML` gives the HTML tags too. Setting `innerHTML = ''` removes all the children.

</details>

<details><summary>Task 3</summary>

Compute the 3 values before the template literal (with `if / else` or ternaries), then use them in it. `Math.abs(-2)` → `2`.

</details>

<details><summary>Task 5</summary>

It's the `movs` line of `displayMovements` in [§5](../../../md/JS_S11.md#5-bankist-dom-setup--displaymovements), comparing `daysLeft` instead of plain numbers: `slice()` makes the copy, so `sort` changes only the copy.

</details>

<details><summary>Task 6</summary>

Each member button sets `currentLoans`, resets `sorted` to `false`, and calls `displayLoans(currentLoans)`. The sort button uses `currentLoans`.

</details>
