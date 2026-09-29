# 11.09 — Bankist step (`createUsernames`): Student logins

> **Main topic:** the idea behind Bankist's `createUsernames`: a chain of string and array methods (`toLowerCase` → `split` → `map` → `join`) to compute a value, and `forEach` to add a new property to **every** object (a side effect, so not `map`) — [JS_S11.md §9](../../../md/JS_S11.md#9-bankist-createusernames)
> **Also uses:** `map` (S11 §8), `forEach` (S11 §3), `padEnd` (S09 §22), Sets (S09 §14), `filter` / `indexOf` (S11 §10, S03 §9)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A school creates logins for its students: the initials of the full name plus the study year (`Fatima Zahra El Amrani`, year 2 → `fzea2`), and an email. You compute the initials with one chain, add the logins to every student object, print the list, and catch the problem every real system has: 2 students with the same login.

## Revise first (10 min)

- [S11 §9 Bankist: createUsernames](../../../md/JS_S11.md#9-bankist-createusernames).

## Starting point

- `script.js`: `students` (full names with messy capitals, and years), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Initials from a full name

Write the arrow `makeInitials(fullName)`: lower case, split into words, keep the first letter of each word with `map`, join with no separator. One chain.

```
fzea ya
```

(`makeInitials('Fatima Zahra El Amrani')` and `makeInitials('yassine ALAOUI')`.)

### Task 2 — Add a username and an email to every student

Write `createUsernames(list)`: with `forEach`, add to **each** student object:
- `username`: initials + year (`fzea2`)
- `email`: `<username>@school.ma`

Call it, and log what it returns:

```
returns: undefined
```

### Task 3 — The list

Log one aligned line per student (name padded to 24, username padded to 8, then the email):

```
Fatima Zahra El Amrani  fzea2   fzea2@school.ma
Omar Benali             ob1     ob1@school.ma
Nour el Houda Tazi      neht3   neht3@school.ma
yassine ALAOUI          ya1     ya1@school.ma
Othmane Bennani         ob1     ob1@school.ma
```

### Task 4 — Duplicates

1. `map` the students to their usernames, and compare the array's length with the size of a Set of it:

```
Usernames: 5 · unique: 4
```

2. Find the duplicated usernames: `filter` the usernames whose **first** index (`indexOf`) is not their own index:

```
Duplicates: ob1
```

### Task 5 — `forEach` or `map`?

Answer in a comment: why does `createUsernames` use `forEach` and not `map`? And why does Task 4 use `map`? Use the words "side effect" and "new array".

## Rules

- `makeInitials` is one chain, no loop.
- `createUsernames` changes the objects it receives, and returns nothing.
- Never type a username by hand.

## Expected result

```
fzea ya
returns: undefined
Fatima Zahra El Amrani  fzea2   fzea2@school.ma
Omar Benali             ob1     ob1@school.ma
Nour el Houda Tazi      neht3   neht3@school.ma
yassine ALAOUI          ya1     ya1@school.ma
Othmane Bennani         ob1     ob1@school.ma
Usernames: 5 · unique: 4
Duplicates: ob1
```

## Done when

- [ ] Task 1: initials in one chain
- [ ] Task 2: every student gets a username and an email
- [ ] Task 3: the aligned list
- [ ] Task 4: duplicates found
- [ ] Task 5: `forEach` vs `map`

## Bonus (optional)

Fix the duplicates: in `createUsernames`, if a username is already taken, add `-2`, `-3`… (`ob1`, `ob1-2`). Keep the taken names in a Set as you go.

## Hints

<details><summary>Task 1</summary>

After `split(' ')` you have an array of words; `map(word => word[0])` keeps the first letter of each; `join('')` glues them.

</details>

<details><summary>Task 4</summary>

For the second `ob1` (index 4), `indexOf('ob1')` is `1`, not `4`: that's how you know it appeared before.

</details>

<details><summary>Task 5</summary>

`createUsernames` doesn't want a new array: it wants to **change** the existing objects (a side effect). Task 4 wants a new array of strings, the same length as the students.

</details>
