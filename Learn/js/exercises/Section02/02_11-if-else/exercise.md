# 02.11 — if / else: Library book returns

> **Main topic:** `if` / `else`, and "declare outside, assign inside" — [JS_S02.md §11](../../../md/JS_S02.md#11-if--else)
> **Also uses:** functions (S03 §2), DOM: `value`, click events, `classList` (S07 §2, §3, §8)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A library desk needs a small tool for returned books: is the book late, and how much does the reader pay? You build the rules one `if` at a time, in a function, then connect it to a form on the page. You train `if` alone, `if / else`, and a variable declared before the block and filled inside it.

## Revise first (10 min)

- [S02 §11 if / else](../../../md/JS_S02.md#11-if--else): the syntax, and the `century` example (declare outside, assign inside).
- [S03 §2 Functions](../../../md/JS_S03.md#2-functions): parameters, `return`.
- [S07 §2–3](../../../md/JS_S07.md#2-selecting--manipulating-elements): `.value` of an input (always a string), and `addEventListener('click', …)`.

## Starting point

- `script.js`: 2 constants, `FEE_PER_DAY` and `MAX_FEE`, and one `// TODO Task N` marker per task.
- `index.html`: a return form with `#title` (text), `#days` (number), `#member` (checkbox), a `.btn-return` button, and an empty `.result` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. It has the classes `.late` (red result) and `.on-time` (green result).

**The rules of the library:**
1. A book is late when `daysLate` is more than `0`.
2. The fee is `daysLate × FEE_PER_DAY`.
3. Members pay half.
4. The fee is never more than `MAX_FEE`. When the fee is cut to `MAX_FEE`, the message ends with ` (max)`. Apply this rule **after** the member rule.

## Tasks

### Task 1 — One book

Create `const bookTitle = 'Dune';` and `const daysLate = 4;`. With one `if / else`, log:

- late: `"Dune" is 4 days late.`
- not late: `"Dune" is back on time. Thank you!`

Change `daysLate` to `0` and check the other message. Then set it back to `4`.

### Task 2 — Declare outside, assign inside

Under Task 1, declare `let fee;` with **no value**. With one `if / else`, give it `daysLate × FEE_PER_DAY` or `0`. **After** the block, log:

```
Fee: 8 DH
```

Answer in a comment: why must `fee` be declared **before** the `if`, and not inside the blocks?

### Task 3 — The function

Write `returnBook(title, daysLate, isMember)`. It **returns** one string (it doesn't log):

- on time: `"<title>": on time. Thank you!`
- late: `"<title>": <n> days late → fee <fee> DH`, with `day` instead of `days` when `n` is `1`, and ` (max)` at the end when rule 4 applies.

Call it 7 times and log each result:

| Call | Result |
|---|---|
| `returnBook('Dune', 0, false)` | `"Dune": on time. Thank you!` |
| `returnBook('Dune', 4, false)` | `"Dune": 4 days late → fee 8 DH` |
| `returnBook('Dune', 4, true)` | `"Dune": 4 days late → fee 4 DH` |
| `returnBook('Emma', 1, false)` | `"Emma": 1 day late → fee 2 DH` |
| `returnBook('The Hobbit', 15, false)` | `"The Hobbit": 15 days late → fee 20 DH (max)` |
| `returnBook('The Hobbit', 15, true)` | `"The Hobbit": 15 days late → fee 15 DH` |
| `returnBook('The Hobbit', 25, true)` | `"The Hobbit": 25 days late → fee 20 DH (max)` |

### Task 4 — The desk form

When the user clicks `.btn-return`:
1. read the title, the days (convert them to a number) and the checkbox (`document.querySelector('#member').checked` gives `true` or `false`)
2. show `returnBook(…)` in `.result`
3. give `.result` the class `.late` when the book is late, or `.on-time` when it isn't. Remove the other class, so the result never has both.

| Title | Days | Member | Page shows |
|---|---|---|---|
| `Dune` | `0` | ☐ | `"Dune": on time. Thank you!` in green |
| `Dune` | `4` | ☑ | `"Dune": 4 days late → fee 4 DH` in red |
| `Emma` | `1` | ☐ | `"Emma": 1 day late → fee 2 DH` in red |
| `The Hobbit` | `15` | ☐ | `"The Hobbit": 15 days late → fee 20 DH (max)` in red |

Try `4` then `0` on the same book: the color must change from red to green.

## Rules

- Only `if` and `if / else`. No `else if`, no ternary `? :` (§21), no `switch` (§19).
- `returnBook` returns a string. It never logs and never touches the page.
- The numbers `2` and `20` are never typed in your code: use `FEE_PER_DAY` and `MAX_FEE`.
- In Task 4, the click handler **reuses** `returnBook`. Don't write the fee rules a second time.
- Change the color only with `classList`, never with `.style`.

## Expected result

**Console:**

```
"Dune" is 4 days late.
Fee: 8 DH
"Dune": on time. Thank you!
"Dune": 4 days late → fee 8 DH
"Dune": 4 days late → fee 4 DH
"Emma": 1 day late → fee 2 DH
"The Hobbit": 15 days late → fee 20 DH (max)
"The Hobbit": 15 days late → fee 15 DH
"The Hobbit": 25 days late → fee 20 DH (max)
```

**Page:** the 4 rows of the Task 4 table give the text and color shown.

## Done when

- [ ] Task 1: both messages checked with `0` and `4`
- [ ] Task 2: `let fee;` outside, assigned inside, logged after, and the "why" comment
- [ ] Task 3: the 7 calls give the 7 results
- [ ] Task 4: the form shows the result with the right color, and the color changes back
- [ ] Rules: only `if` / `if-else`, the function returns, no typed `2` or `20`

## Bonus (optional)

Rule 5: a reader who returns a book **more than 60 days** late is blocked. Add it to `returnBook`, with no new parameter: `returnBook('Dune', 61, false)` must return `"Dune": 61 days late → fee 20 DH (max) · account blocked 🔒`. Still only `if` and `if / else`.

## Hints

<details><summary>Task 2</summary>

`let` is block-scoped: a variable declared inside `{ }` doesn't exist after the `}`. See the `century` example in [§11](../../../md/JS_S02.md#11-if--else).

</details>

<details><summary>Task 3</summary>

Use one `let message;` at the top of the function, and one `return message;` at the end.
In the late branch, compute the fee in steps: start with `let fee = …`, then `if (isMember) …`, then `if (fee > MAX_FEE) { … }`. The ` (max)` text can start as `''` and change only inside that last `if`.
For `day` / `days`, one more `let` with an `if / else`.

</details>

<details><summary>Task 4</summary>

`Number(document.querySelector('#days').value)`: `.value` is always a string ([S07 §2](../../../md/JS_S07.md#2-selecting--manipulating-elements)).
`classList.add`, `classList.remove` ([S07 §8](../../../md/JS_S07.md#8-working-with-classes)).

</details>
