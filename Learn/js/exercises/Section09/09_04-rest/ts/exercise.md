# 09.04 TS — Typed Rest: Race results & safe user data, typed

> **TS part of:** [09.04 — Rest Pattern & Parameters](../exercise.md) (the same race and user; do the JS part first)
> **Main topic:** rest gets precise types: TypeScript computes the type of `publicUser` **without** the password, and a rest parameter needs an array type; `Omit<User, 'password'>` describes safe data, but it doesn't remove anything: a full `user` still fits it — [TS_S05.md §6](../../../../../ts/md/TS_S05.md#6-rest-parameters), [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)
> **Also uses:** destructuring (TS_S05 §7), literal types (TS_S02 §8), function types & return types (TS_S02 §10), the extra-property check for object literals (TS_S06 §11)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You collect leftovers with rest again, and read the types TypeScript gives them. The best one: after `const { password, ...publicUser } = user;`, the type of `publicUser` has no `password`, so even reading it is an error. Then you meet a trap of real projects: a function typed to receive "a user without a password" still accepts the full user. Last, the rest parameters get types, and the "rest must be last" mistakes become compile errors. You train trusting types for what they check, and knowing what they don't.

## Revise first (10 min)

- [TS_S05 §6 Rest Parameters](../../../../../ts/md/TS_S05.md#6-rest-parameters) and [Spread vs rest](../../../../../ts/md/TS_S05.md#spread-vs-rest).
- [TS_S10 §15 `Omit<T, K>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S06 §11 Interfaces as Object Types](../../../../../ts/md/TS_S06.md#11-interfaces-as-object-types): the note about **extra** properties in an object literal.
- [JS S09 §4 Rest Pattern & Parameters](../../../../md/JS_S09.md#4-rest-pattern--parameters).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `podium` and `user` of the JS part (`user` **without** a type), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the race page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_04-rest/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Rest in array destructuring

Like the JS part, in one line: `winner`, and everybody else in `others`. Hover over `others`:

```
Winner: Hind · others: Karim, Sara, Omar, Lina
```

### Task 2 — Skipped elements

Like the JS part: `gold`, skip silver, `bronze`, and `rest`:

```
Gold: Hind · bronze: Sara · rest: Omar, Lina
```

### Task 3 — Rest must be last

Write `const [...all, last] = podium;` once. Run `tsc`: write the error. In the JS part, when did you find this mistake? Here? Remove the line.

### Task 4 — Remove the password, typed

1. Create `type Role = 'admin' | 'editor' | 'guest';` and `type User` (`id`, `username`, `password`, `email`, `role`). Give `user` the type `User`.
2. Like the JS part, pull `password` out and pack the rest into `publicUser`. Hover over `publicUser`. Write `publicUser.password` once: write the error. Remove it.
3. Write `sendToAnalytics(data: Omit<User, 'password'>): void`: it logs `Safe to send:` and the keys of `data`. Call it with `publicUser`, then check the original:

```
Safe to send: id, username, email, role
user still has a password: true
```

4. Call `sendToAnalytics(user)` once. Does it compile? What does it log? Then call it with an object literal that has all 5 properties, the password too: write the error. Write in a comment why the first call compiles and the second doesn't. Which one really protects the password: the type, or the rest pattern? Remove both calls.

### Task 5 — Rest parameters

1. Write `function sumExpenses(...amounts)` without a type first: write the error. Give `amounts` its type, and the function the return type `number`:

```
Trip: 195.5 DH
Nothing: 0 DH
Week: 60 DH
```

2. Call `sumExpenses('120')` once: write the error. In the JS part, what would `sumExpenses('120', 30)` have returned?
3. In the `sumExpenses(...week)` call, write which `...` is spread and which is rest.

### Task 6 — A fixed parameter + rest

1. Create `type EventType = 'LOGIN' | 'LOGOUT';` and write the arrow `logEvent(type: EventType, ...details: string[]): string` like the JS part:

```
[LOGIN] nadia_b · Chrome · Rabat
[LOGOUT] (no details)
```

2. Move the rest parameter first once: write the error.
3. Call `logEvent('login', 'nadia_b')` once: write the error.

### Task 7 — Spread or rest?

Paste this snippet at the end of `app.ts` (it's the JS part's snippet, with `more` instead of `others`, which already exists). Run `tsc`: one line doesn't compile. Write which one and why, and fix it with a type. Then mark each `...` as **spread** or **rest** in a comment, with the reason.

```ts
const [first, ...tail] = [1, 2, 3];
const merged = [...tail, 4];
const f = (...nums) => nums.length;
f(...merged);
const { a, ...more } = { a: 1, b: 2, c: 3 };
const copy = { ...more };
```

## Rules

- No `any`, no `as`.
- Task 4 never changes `user`.
- `sumExpenses` and `logEvent` take their values through typed rest parameters, and have a return type.

## Expected result

`tsc` prints nothing. **Console:**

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

## Done when

- [ ] Task 1–2: rest in arrays, and the type of the rest
- [ ] Task 3: the "must be last" error at compile time
- [ ] Task 4: `User`, the type of `publicUser` and its error, `sendToAnalytics`, and the 2 calls explained
- [ ] Task 5: the untyped rest error, the typed function, the `'120'` error
- [ ] Task 6: `EventType`, the 2 errors
- [ ] Task 7: the line that didn't compile, fixed, and 6 `...` marked
- [ ] Rules: no `any`, no `as`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, write `mergeTags(...lists)`: it takes any number of tag arrays and returns one array. What is the type of `lists`? Give the function its return type, and build the result with rest and spread only:

```
js, dom, css, js, api
```

## Hints

<details><summary>Task 4</summary>

TypeScript builds the type of the rest object from `User`, minus the properties you pulled out. For `sendToAnalytics(user)`: a value with **more** properties than the type asks for still fits it, the type only lists what must be there. The extra-property check only applies to an object literal written straight into the call ([TS_S06 §11](../../../../../ts/md/TS_S06.md#11-interfaces-as-object-types), the note).

</details>

<details><summary>Task 5</summary>

A rest parameter collects the arguments into **one array**, so its type is an array type ([TS_S05 §6](../../../../../ts/md/TS_S05.md#three-dots-in-the-parameter-list)). In the JS part, `'120' + 30`… think of what `+` does with a string.

</details>

<details><summary>Task 7</summary>

`nums` is a rest parameter with no type and nothing to infer it from: it's the same error as the untyped `amounts` in Task 5.

</details>
