# 09.04 — Rest Pattern & Parameters: Race results & safe user data

> **Main topic:** the rest pattern: the same `...` as spread but on the **left** side of `=` and in **parameters**, where it **packs** the remaining elements into one array (or object) — [JS_S09.md §4](../../../md/JS_S09.md#4-rest-pattern--parameters)
> **Also uses:** destructuring (S09 §1–2), spread (S09 §3), `Object.keys` (S09 §12), `for-of` (S09 §9)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

You use rest in the 3 places it exists: collect the rest of a race result, remove a password from a user object before sending it anywhere (a very real use), and write functions that accept any number of arguments. At the end you can look at any `...` and say whether it's spread or rest.

## Revise first (10 min)

- [S09 §4 Rest Pattern & Parameters](../../../md/JS_S09.md#4-rest-pattern--parameters): the examples and the spread vs rest table.

## Starting point

- `script.js`: `podium` (finish order of a race), a `user` object with a password, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Rest in array destructuring

In one line, take the `winner` and pack everybody else into `others`:

```
Winner: Hind · others: Karim, Sara, Omar, Lina
```

### Task 2 — Skipped elements

In one line, take `gold` and `bronze` (skip silver), and pack the rest into `rest`:

```
Gold: Hind · bronze: Sara · rest: Omar, Lina
```

Write in a comment where `Karim` went.

### Task 3 — Rest must be last

Try `const [...all, last] = podium;`. Write the error in a comment, and why the rule makes sense. Comment it out.

### Task 4 — Remove the password

The app must send `user` to an analytics service, **without** the password. In one line, pull `password` out and pack everything else into `publicUser`. Log the keys of `publicUser`, and check that the original `user` still has its password (`user.password !== undefined`):

```
Safe to send: id, username, email, role
user still has a password: true
```

### Task 5 — Rest parameters

Write `sumExpenses(...amounts)`: it accepts **any** number of amounts and returns their sum (loop with `for-of`).

```
Trip: 195.5 DH
Nothing: 0 DH
Week: 60 DH
```

The calls are `sumExpenses(120, 45.5, 30)`, `sumExpenses()`, and `sumExpenses(...week)` with `const week = [10, 20, 30];`. In the last call, write in a comment which `...` is spread and which is rest.

### Task 6 — A fixed parameter + rest

Write the arrow `logEvent(type, ...details)`: it returns `'[<type>] <details joined with " · ">'`, or `'[<type>] (no details)'` when there are none.

```
[LOGIN] nadia_b · Chrome · Rabat
[LOGOUT] (no details)
```

Try moving the rest parameter first: `(...details, type)`. Write the error, and put it back.

### Task 7 — Spread or rest?

In a comment, mark each `...` below as **spread** or **rest**, and say why (left or right of `=`, call or parameter):

```js
const [first, ...tail] = [1, 2, 3];
const merged = [...tail, 4];
const f = (...nums) => nums.length;
f(...merged);
const { a, ...others } = { a: 1, b: 2, c: 3 };
const copy = { ...others };
```

## Rules

- Task 4 never changes `user`.
- `sumExpenses` and `logEvent` take their values through rest parameters, not through one array parameter.
- `logEvent` returns the string; it doesn't log.

## Expected result

```
Winner: Hind · others: Karim, Sara, Omar, Lina
Gold: Hind · bronze: Sara · rest: Omar, Lina
Safe to send: id, username, email, role
user still has a password: true
Trip: 195.5 DH
Nothing: 0 DH
Week: 60 DH
[LOGIN] nadia_b · Chrome · Rabat
[LOGOUT] (no details)
```

The Task 3 error: `SyntaxError: Rest element must be last element`. The Task 6 error: `SyntaxError: Rest parameter must be last formal parameter`.

## Done when

- [ ] Task 1: rest after the first element
- [ ] Task 2: skipped elements are not in the rest
- [ ] Task 3: the "must be last" error explained
- [ ] Task 4: the password removed, the original unchanged
- [ ] Task 5: any number of amounts, and spread vs rest in the last call
- [ ] Task 6: a fixed parameter + rest
- [ ] Task 7: 6 `...` marked with the reason

## Bonus (optional)

Write `mergeTags(...lists)`: it takes any number of tag **arrays** and returns one array with all the tags, using rest to receive and spread to join them. `mergeTags(['js', 'dom'], ['css'], ['js', 'api'])` → `js, dom, css, js, api`.

## Hints

<details><summary>Task 2</summary>

Skipped elements are simply dropped. Rest only collects what comes **after** the last named variable.

</details>

<details><summary>Task 4</summary>

`const { password, ...publicUser } = user;`: `password` becomes a variable, and `publicUser` is a **new** object with all the other properties.

</details>

<details><summary>Task 5</summary>

`...` in the parameter list is rest: it **packs** the arguments into the real array `amounts`. `...week` in the call is spread: it **unpacks** the array into separate arguments.

</details>

