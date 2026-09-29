# 11.18 — Bankist step (login, transfer, loan, close): City Library

> **Main topic:** the ideas behind Bankist's features: log in with `find` + `?.`, keep the logged-in user in a **state** variable, move an item from one array to another after checks ("transfer"), grant something with `some` ("loan"), delete with `findIndex` + `splice` ("close"), a sort toggle, `e.preventDefault()` on form buttons — [JS_S11.md §18](../../../md/JS_S11.md#18-bankist-login-transfer-loan-close)
> **Also uses:** `find` / `findIndex` / `some` (S11 §17, §19), `toSorted` (S11 §25), `insertAdjacentHTML` (S11 §5), `classList` (S07 §8)
> **Time:** ~75 min · **Run:** open `index.html` in Chrome → page

## Goal

A city library runs a small app: members log in with their card and PIN, see their books and the library's stock, borrow a book, ask for a premium card, and can close their account. Every feature is one Bankist feature in disguise, so you practice the same patterns (state, `find`, checks before changing data, `updateUI`) on a new app you have to design yourself.

## Revise first (10 min)

- [S11 §18 Bankist: Login, Transfer, Loan, Close](../../../md/JS_S11.md#18-bankist-login-transfer-loan-close): the 4 handlers, the sort toggle, and the key ideas.
- [S11 §5](../../../md/JS_S11.md#5-bankist-dom-setup--displaymovements): rendering a list.

## Starting point

- `index.html`: a login form (`#login-card`, `#login-pin`, `.btn-login`), the `.welcome` text, and a hidden `.app` with: `.books` and `.stock` lists, a `.badge`, a `.btn-sort`, 3 forms (borrow: `#borrow-title` + `.btn-borrow`; premium: `.btn-premium`; close: `#close-card` + `#close-pin` + `.btn-close`), and a `.message`. It loads `script.js` with `defer`.
- `script.js`: `members` (2 members: name, card, PIN, books, return history, premium flag), `library.stock`, `MAX_BOOKS` (3), all the elements selected, and one `// TODO Task N` marker per task.
- `style.css`: finished. `.app.hidden` hides the app.

The buttons are inside `<form>` elements: a click on them **submits** the form and reloads the page, unless you call `e.preventDefault()`.

## Tasks

### Task 1 — `displayList` and `updateUI`

- `displayList(ul, items, sort = false)`: empties the `<ul>`, then adds one `<li>` per item (a sorted **copy** when `sort` is `true`)
- `updateUI(member)`: shows the member's books (sorted or not, from a `sorted` state variable), the library's stock, and `⭐ Premium member` in `.badge` if the member is premium (else empty)

### Task 2 — Login

Keep the logged-in member in `let currentMember`. On `.btn-login`:
1. `preventDefault`
2. find the member by card; if found **and** the PIN matches (use `?.` so a wrong card doesn't crash): show `Welcome back, <first name>`, show the app, clear the message, reset the sort, `updateUI`
3. else: show `Wrong card or PIN` and hide the app
4. always clear both inputs

### Task 3 — Borrow (the "transfer")

On `.btn-borrow`: read the title (trimmed), clear the input, then:
- not in the stock (`findIndex` gives `-1`) → `"<title>" is not available`
- the member already has `MAX_BOOKS` → `Limit reached: 3 books`
- else: remove it from the stock (`splice`), add it to the member's books, `Borrowed: <title>`, `updateUI`

### Task 4 — Premium card (the "loan")

On `.btn-premium`: granted if the member **once** returned a book at least 2 days early (a history value of `-2` or less): set `premium` to `true`, `Premium card granted ⭐`, `updateUI`. Else `Not yet: return a book 2 days early first`.

### Task 5 — Close the account

On `.btn-close`: if the card and PIN typed match the **logged-in** member, find their index in `members`, remove them with `splice`, hide the app, and show `📚 Account closed. Goodbye!`. Log the cards left: `Members left: C101`. Always clear the 2 inputs.

### Task 6 — Sort

`.btn-sort` toggles `sorted` and displays the books A–Z or in their real order. The member's `books` array itself never changes order.

## Rules

- State lives in `currentMember` and `sorted`; the page only displays it.
- Every change to the data is followed by `updateUI` (or `displayList` for the sort).
- Every form button calls `e.preventDefault()`.
- Look things up with `find` / `findIndex` / `some`: no loops.

## Expected result

Actions in this order:

| Action | What you see |
|---|---|
| Log in `C101` / `9999` | `Wrong card or PIN`, app hidden |
| Log in `C999` / `1111` | `Wrong card or PIN`, no error in the console |
| Log in `C101` / `1111` | `Welcome back, Nadia` · books: Sapiens, Dune · stock: The Hobbit, Atomic Habits, Deep Work, The Alchemist |
| Borrow `The Hobbit` | `Borrowed: The Hobbit` · books: Sapiens, Dune, The Hobbit · the stock loses it |
| Borrow `Deep Work` | `Limit reached: 3 books` |
| Borrow ` Harry Potter ` | `"Harry Potter" is not available` |
| Sort | books: Dune, Sapiens, The Hobbit |
| Sort again | books: Sapiens, Dune, The Hobbit |
| Premium | `Premium card granted ⭐` and the badge `⭐ Premium member` |
| Log in `C102` / `2222` | `Welcome back, Omar` · books: Clean Code · no badge |
| Premium | `Not yet: return a book 2 days early first` |
| Borrow `Deep Work` | `Borrowed: Deep Work` · stock: Atomic Habits, The Alchemist |
| Close with `C102` / `2222` | app hidden, `📚 Account closed. Goodbye!`, console: `Members left: C101` |
| Log in `C102` / `2222` | `Wrong card or PIN` |

## Done when

- [ ] Task 1: `displayList` and `updateUI`
- [ ] Task 2: login with `find` and `?.`, state in `currentMember`
- [ ] Task 3: borrow with 2 checks, stock → member
- [ ] Task 4: premium with `some`
- [ ] Task 5: close with `findIndex` + `splice`
- [ ] Task 6: a sort toggle on a copy
- [ ] Rules: `preventDefault` everywhere, `updateUI` after every change

## Bonus (optional)

Add a **Return** feature: a click on one of the member's books moves it back to the stock (`findIndex` + `splice` on the member, `push` on the stock). Use event delegation on `.books` (S13 §8).

## Hints

<details><summary>Task 2</summary>

`currentMember?.pin === Number(inputLoginPin.value)`: if no member was found, `currentMember` is `undefined`, `?.pin` is `undefined`, and the comparison is simply `false`. The first name: `name.split(' ')[0]`.

</details>

<details><summary>Task 3</summary>

Check the problems first (not available, limit reached), and change the data only in the last `else`. That's the order of the transfer checks in [§18](../../../md/JS_S11.md#18-bankist-login-transfer-loan-close).

</details>

<details><summary>Task 4</summary>

`currentMember.history.some(days => days <= -2)`.

</details>

<details><summary>Task 5</summary>

Compare with `currentMember`'s card and PIN (convert the PIN with `Number`). `members.findIndex(m => m.card === currentMember.card)` gives the position for `splice`.

</details>
