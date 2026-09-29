# 08.04 — Scope & the Scope Chain: Scope chain explorer

> **Main topic:** global, function and block scope, the scope chain (lookup goes **up** only), siblings that can't see each other, and lexical scoping: the chain follows where code is **written**, not where it's **called** — [JS_S08.md §4](../../../md/JS_S08.md#4-scope--the-scope-chain)
> **Also uses:** functions and returns (S03 §2–6), `join` (S11 §1)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A small shop script opens and closes the shop. You map every scope of it on paper, predict who can read which variable, and then break the rules on purpose to see the 3 errors of the lesson: an outer scope reading an inner variable, a sibling reading a sibling, and a function called from inside another function that still can't see that function's variables.

## Revise first (10 min)

- [S08 §4 Scope & the Scope Chain](../../../md/JS_S08.md#4-scope--the-scope-chain): the concepts, the 3 types of scope, the scope chain, and "scope chain vs call stack".

## Starting point

- `script.js`: **given, working code**: `openShop(day)` (with an `if` block and an inner function `printSign`), a sibling `closeShop()`, and 3 calls. It prints 6 lines. Below it, one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Map the scopes

In a comment, draw the scopes as nested boxes (or indented lines), and write inside each box the names declared **there**:
- the global scope
- `openShop`'s function scope
- the `if` block scope
- `printSign`'s function scope
- `closeShop`'s function scope

### Task 2 — Who sees what?

Fill this table in a comment, for these 8 names: `shopName`, `openShop`, `day`, `staff` (outer), `opensAt`, `lateStart`, `staff` (inner), `sign`.

| Name | Declared in | Can be read in |
|---|---|---|
| `shopName` | global | everywhere |
| … | | |

Then explain: on Friday, the log says `Friday team: Amina`, but `Staff count:` is still `3`. Why? And why does the sign say `14:00` on Friday: `opensAt` was changed from a **different** scope?

### Task 3 — One-way street

1. After the 3 calls, add `console.log(opensAt);`. Write the error in a comment, then remove the line.
2. Inside `openShop`, **after** the `if` block, add `console.log(lateStart);` and call `openShop('Friday')`. Write the error, then remove the line.

### Task 4 — Siblings

`closeShop` wants to say who leaves last: `Souk Online closes now · last out: Yassine`.

1. Inside `closeShop`, try to read `staff`. Write the error in a comment: `closeShop` and `openShop` are siblings.
2. Fix it without moving `staff` out of `openShop`: make `openShop` **return** the staff array (not its length), give `closeShop` a parameter `team`, and change the global code: store Monday's team, log its length, and pass it to `closeShop`.

```
Souk Online opens at 9:00 (Monday)
Staff count: 3
Friday team: Amina
Souk Online opens at 14:00 (Friday)
Staff count: 3
Souk Online closes now · last out: Yassine
```

### Task 5 — Written, not called

1. At the **global** level, write `printOpening()`: it logs `` `${shopName} opens at ${opensAt}:00` ``.
2. Inside `openShop`, call `printOpening()` right after `printSign()`. Reload: write the error in a comment.
3. `printOpening` is **called** from inside `openShop`, where `opensAt` exists. Explain why it still can't see it (scope chain vs call stack).
4. Remove `printOpening` and its call.

## Rules

- Tasks 1, 2 and 5.3: answers in comments, written **before** you test when you can.
- Task 4: `staff` stays declared inside `openShop`.
- Each error test is removed after you wrote it down: the final file prints the 6 lines of Task 4 with no error.

## Expected result

The final console, with no red error:

```
Souk Online opens at 9:00 (Monday)
Staff count: 3
Friday team: Amina
Souk Online opens at 14:00 (Friday)
Staff count: 3
Souk Online closes now · last out: Yassine
```

The 4 errors you wrote down are all `ReferenceError: … is not defined` (`opensAt`, `lateStart`, `staff`, `opensAt`).

## Done when

- [ ] Task 1: 5 scopes mapped
- [ ] Task 2: the table, and the 2 Friday answers
- [ ] Task 3: outer can't read inner (2 errors)
- [ ] Task 4: the sibling error, and the fix with `return` + a parameter
- [ ] Task 5: the lexical scope error explained
- [ ] Rules: the final file runs with no error

## Bonus (optional)

Add `const shopName = 'Souk Express';` **inside** `printSign`, above `sign`. Which name does the sign show now? Which does `closeShop` show? Draw the lookup path for `shopName` from `printSign` and from `closeShop`.

## Hints

<details><summary>Task 2</summary>

`let staff` inside the `if` is a **new** variable that lives only in the block (shadowing). `opensAt = lateStart` has no `let`: it's not a new variable, so JavaScript looks **up** the chain and finds `opensAt` in `openShop`.

</details>

<details><summary>Task 4</summary>

`return staff;` then, at the global level: `const mondayTeam = openShop('Monday');`, `mondayTeam.length`, `closeShop(mondayTeam)`. The last person is `team[team.length - 1]`.

</details>

<details><summary>Task 5</summary>

The scope chain is fixed when the function is **written**: `printOpening` is written in the global scope, so its parent is the global scope, whoever calls it ([S08 §4](../../../md/JS_S08.md#4-scope--the-scope-chain), last paragraph).

</details>
