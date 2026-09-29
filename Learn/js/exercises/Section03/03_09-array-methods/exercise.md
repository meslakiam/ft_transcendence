# 03.09 — Basic Array Methods: Restaurant waiting list

> **Main topic:** `push`, `unshift`, `pop`, `shift`, `indexOf`, `includes`, and what each one **returns** — [JS_S03.md §9](../../../md/JS_S03.md#9-basic-array-methods)
> **Also uses:** functions (S03 §2), `join` and `forEach` (S11 §1, §3), DOM events and `insertAdjacentHTML` (S07 §3, S13 §2)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A restaurant keeps a waiting list at the door. People arrive at the end, VIPs go first, the first person gets a table, someone at the end gives up and leaves. Each of these moves is one array method. You use the **return value** of each one in the messages, find a person's position, check tickets with `includes`, and then build the real screen with 4 buttons.

## Revise first (10 min)

- [S03 §9 Basic Array Methods](../../../md/JS_S03.md#9-basic-array-methods): the table (what each method does and **returns**) and the examples.
- [S02 §15](../../../md/JS_S02.md#15-equality--vs-): `includes` compares with `===`.

## Starting point

- `script.js`: `const waitingList = ['Omar', 'Lina', 'Karim'];`, the `tickets` array, and one `// TODO Task N` marker per task.
- `index.html`: the door screen: an input `#name`, 4 buttons (`.btn-add`, `.btn-vip`, `.btn-seat`, `.btn-leave`), an empty list `ul.queue` and a `.message` paragraph. It loads `script.js` with `defer`.
- `style.css`: finished. It styles `li.queue__item` and `li.queue__item--first` (the next person).

## Tasks

### Task 1 — Add people

1. `Sara` arrives: add her at the **end**. Store what the method returns, and use it in the message.
2. `Mr. Alami` is a VIP: add him at the **start**, same thing.

```
Sara added. People waiting: 4
Mr. Alami (VIP) added first. People waiting: 5
```

### Task 2 — Remove people

1. A table is free: remove the **first** person and store who it was. Do it twice.
2. The **last** person gives up: remove them and store who it was.
3. Log the list, joined with `', '`.

```
Table ready for: Mr. Alami
Table ready for: Omar
Sara left the list.
Waiting: Lina, Karim
```

Never type the names in these messages: they come from the return values.

### Task 3 — Where am I?

Write `positionOf(name)`. It uses `indexOf` and **returns**:
- `'<name> is number <n> on the list'`, where `n` starts at 1 for the first person
- `'<name> is not on the list'` when `indexOf` gives `-1`

```
Lina is number 1 on the list
Karim is number 2 on the list
Sara is not on the list
```

### Task 4 — Check a ticket

The `tickets` array holds the ticket numbers of people who booked: `[12, 15, 23]`. A ticket number is typed in an input, so it arrives as a **string**: `const ticketInput = '23';`

1. Log whether `tickets` includes `ticketInput`. It says `false`!
2. Write in a comment why, then fix it **without** changing the `tickets` array.

```
Ticket 23 is valid: false
Ticket 23 is valid: true
```

### Task 5 — The door screen

Write `renderQueue()`: it clears `ul.queue`, then adds one `<li class="queue__item">` per person, in order. The first person also gets `queue__item--first`. If nobody is waiting, `.message` says `Nobody is waiting 🎉`. Call it once at the end of the file.

Then the 4 buttons. Each one uses **one** array method, writes a message in `.message`, and calls `renderQueue()`:

| Button | Method | Message |
|---|---|---|
| `.btn-add` | add the typed name at the end | `<name> added. People waiting: <n>` |
| `.btn-vip` | add the typed name at the start | `<name> (VIP) added first. People waiting: <n>` |
| `.btn-seat` | remove the first | `Table ready for: <name>` |
| `.btn-leave` | remove the last | `<name> left the list.` |

Edge cases:
- Add / VIP with an empty input: do nothing except show `Type a name first`.
- Seat / Leave when the list is empty: the method returns `undefined`. Show `Nobody is waiting 🎉` instead of `Table ready for: undefined`.

## Rules

- Every number and name in the messages comes from the **return value** of a method, or from `indexOf`.
- `positionOf` returns a string. It never logs.
- No `==`. Convert the ticket, don't loosen the comparison.
- The page list is built only from `waitingList`: after each button, call `renderQueue()`.

## Expected result

**Console:**

```
Sara added. People waiting: 4
Mr. Alami (VIP) added first. People waiting: 5
Table ready for: Mr. Alami
Table ready for: Omar
Sara left the list.
Waiting: Lina, Karim
Lina is number 1 on the list
Karim is number 2 on the list
Sara is not on the list
Ticket 23 is valid: false
Ticket 23 is valid: true
```

**Page** (it starts with `Lina`, `Karim`): type `Nadia` → **Add** → `Nadia added. People waiting: 3`. **Seat** → `Table ready for: Lina`, and Karim becomes the highlighted first person. Click **Seat** until the list is empty, then once more → `Nobody is waiting 🎉`.

## Done when

- [ ] Task 1: `push` and `unshift` with their return values
- [ ] Task 2: `shift` and `pop` with their return values, and the list
- [ ] Task 3: `positionOf` with `indexOf` and `-1`
- [ ] Task 4: the `'23'` vs `23` problem explained and fixed
- [ ] Task 5: the screen and the 4 buttons, with the empty cases
- [ ] Rules: messages built from return values

## Bonus (optional)

Stop duplicates: **Add** and **VIP** refuse a name that's already on the list, with the message `<name> is already waiting`. Which method from §9 tells you that in one call?

## Hints

<details><summary>Task 1</summary>

`push` and `unshift` return the **new length** of the array ([§9](../../../md/JS_S03.md#9-basic-array-methods)).

</details>

<details><summary>Task 2</summary>

`shift` and `pop` return the **removed element**: `const seated = waitingList.shift();`.

</details>

<details><summary>Task 3</summary>

`indexOf` gives `0` for the first person, so the position is `index + 1`. Check `-1` **before** you add 1.

</details>

<details><summary>Task 4</summary>

`includes` uses strict equality: the string `'23'` is not the number `23`.

</details>

<details><summary>Task 5</summary>

`queue.innerHTML = '';` clears the list. `waitingList.forEach(function (name, i) { … })` gives each name and its index ([S11 §3](../../../md/JS_S11.md#3-foreach)), and `insertAdjacentHTML('beforeend', …)` adds the `<li>` ([S13 §2](../../../md/JS_S13.md#2-selecting-creating--deleting-elements)).
For the empty input: `document.querySelector('#name').value.trim()` is `''`, which is falsy.

</details>
