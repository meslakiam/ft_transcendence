# 10.02 — Passing Arguments: Value vs Reference: Gym check-in

> **Main topic:** a primitive argument is copied (the function can't change the original), an object argument gives the function a copy of the **reference** (the function can change the original object), and JavaScript never passes by reference — [JS_S10.md §2](../../../md/JS_S10.md#2-passing-arguments-value-vs-reference)
> **Also uses:** primitives vs objects (S08 §11), spread on objects (S09 §3)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A gym's check-in function receives the class name and the member object. It changes both of them inside, but only one change escapes. Then a second function renews the member's card, and the check-in suddenly refuses her: 2 functions quietly shared the same object. You also prove why JavaScript is **not** pass-by-reference, and write a check-in that doesn't touch the original.

## Revise first (10 min)

- [S10 §2 Passing Arguments](../../../md/JS_S10.md#2-passing-arguments-value-vs-reference): `checkIn`, `newPassport`, and the key rule.
- [S08 §11](../../../md/JS_S08.md#11-memory-primitives-vs-objects): stack and heap.

## Starting point

- `script.js`: `VALID_CARD`, `className` (a string), `member` (an object), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `checkIn`

Write `checkIn(cls, person)`. Inside, on purpose:
- set `cls` to `'Spinning'`
- add 1 to `person.visits`
- change `person.name` to upper case
- return `'<name> → <cls>: Access granted ✅'` if `person.cardNumber` is `VALID_CARD`, else `'… Wrong card ❌'`

```
SARA IDRISSI → Spinning: Access granted ✅
```

### Task 2 — What changed outside?

```
className: Yoga · visits: 13 · name: SARA IDRISSI
```

Write in a comment, for `cls` and for `person`: what exactly was copied into the parameter when you called `checkIn(className, member)`? (Write it as 2 `const` lines, like the notes.)

### Task 3 — 2 functions, 1 object

Write `renewCard(person)`: it adds 1000 to the card number. Call it, then check in again:

```
SARA IDRISSI → Spinning: Wrong card ❌
```

Nothing in `checkIn` changed, but it fails. Write in a comment why this kind of bug is hard to find in a big app.

### Task 4 — Proof: JavaScript has no pass-by-reference

Write `replaceMember(person)`: it **reassigns** the parameter to a new object `{ name: 'Omar', cardNumber: 1, visits: 0 }`, and returns `person.name`. Log it and the original:

```
inside: Omar · outside: SARA IDRISSI
```

Explain in a comment: if JavaScript passed objects **by reference**, what would `outside` show? Why does it still show Sara?

### Task 5 — A safe version

Write `checkInSafe(person)`: it returns a **new** object, a copy of `person` with `visits` + 1, and never changes `person`. Test it on a new member `lina` (`{ name: 'Lina', cardNumber: 4821, visits: 3 }`):

```
lina: 3 · linaAfter: 4 · same object: false
```

## Rules

- Don't change `className` or `member` outside the functions: every change must come from a function call.
- `checkInSafe` never writes into its parameter.

## Expected result

```
SARA IDRISSI → Spinning: Access granted ✅
className: Yoga · visits: 13 · name: SARA IDRISSI
SARA IDRISSI → Spinning: Wrong card ❌
inside: Omar · outside: SARA IDRISSI
lina: 3 · linaAfter: 4 · same object: false
```

## Done when

- [ ] Task 1: `checkIn` changes both parameters
- [ ] Task 2: what escaped, with the 2 `const` lines
- [ ] Task 3: the shared-object bug
- [ ] Task 4: the reassignment proof, and why it's still pass-by-value
- [ ] Task 5: a function without side effects

## Bonus (optional)

The safe copy is **shallow**. Give members a nested `history: ['2026-09-01']` array, and make `checkInSafe` add today's date to it without changing the original's history. What do you need (S08 §12)?

## Hints

<details><summary>Task 2</summary>

`const cls = className;` copies the **string**. `const person = member;` copies the **reference**: `person` and `member` point to the same object in the heap.

</details>

<details><summary>Task 4</summary>

`person = { … }` changes only the local variable `person` (it now points to a new object). `member` still holds the old reference. With real pass-by-reference, the function would have changed the **caller's** variable itself.

</details>

<details><summary>Task 5</summary>

`return { ...person, visits: person.visits + 1 };`: a new object, the later `visits` overwrites the copied one.

</details>
