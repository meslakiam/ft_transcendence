# 02.11 TS — Narrowing & Definite Assignment: Library book returns, typed

> **TS part of:** [02.11 — if / else](../exercise.md) (the same return desk and rules)
> **Main topic:** what TypeScript checks in `if / else`: a variable assigned on **every** path, a `return` on every path, and narrowing a `number | null` — [TS_S05.md §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing)
> **Also uses:** object & literal types (TS_S02 §8–9), return types (TS_S02 §10, TS_S04 cheat sheet), typed `querySelector` (TS_S15 §5), `.value` / `.checked` and click events (JS S07 §2–3), `classList` (JS S07 §8)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

The return desk again, with the same 4 rules. TypeScript now checks the patterns of the JS part for you: a variable declared before the `if` must get a value on **every** path, and a function with a return type must return on every path. The function also returns an object with a **status**, a book that isn't back yet is `null` (TypeScript makes you handle it), and the form uses typed inputs. You train how `if / else` and types work together.

## Revise first (10 min)

- [TS_S05 §2 Block scope](../../../../../ts/md/TS_S05.md#the-difference-block-scope): `TS2454 Variable … is used before being assigned`.
- [TS_S04 §9 Cheat Sheet](../../../../../ts/md/TS_S04.md#9-cheat-sheet): a path without a `return` (`TS2366`).
- [TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if): narrowing with `if`.
- [TS_S02 §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as): `value` exists on `HTMLInputElement`, not on every element.
- [JS S02 §11](../../../../md/JS_S02.md#11-if--else): "declare outside, assign inside".

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `FEE_PER_DAY` and `MAX_FEE`, and one `// TODO Task N` marker per task.
- `index.html`: the return form of the JS part (`../style.css`): `#title`, `#days`, `#member` (checkbox), `.btn-return`, and the empty `.result`. It loads `dist/app.js`.
- `../style.css` has `.result.late` (red) and `.result.on-time` (green). There's no style for `borrowed`: such a result stays neutral.

**The rules** (the same as the JS part): late when `daysLate > 0` · fee = days × `FEE_PER_DAY` · members pay half · never more than `MAX_FEE`, with ` (max)` at the end when it's cut (after the member rule) · `day` for 1, `days` otherwise.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_11-if-else/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Declare outside, assign inside: checked

1. Create `const daysLate = 4;` and declare `fee` as a `number` with no value.
2. With an `if` only (no `else` yet), give `fee` the value days × `FEE_PER_DAY` when the book is late. After the `if`, log `` `Fee: ${fee} DH` ``. Run `tsc` and write the error.
3. Add the `else`, which gives `fee` the value `0`. It prints `Fee: 8 DH`. Write in a comment what TypeScript checked for you.

### Task 2 — `returnBook` returns a result object

1. Create `ReturnStatus`: only `'on-time'`, `'late'` or `'borrowed'`. Create `ReturnResult`: an object with `message` (a string) and `status` (a `ReturnStatus`).
2. Write `returnBook(title: string, daysLate: number, isMember: boolean): ReturnResult`, with the 4 rules. It returns `{ message, status }`. It never logs.
   - on time: `"<title>": on time. Thank you!`, status `'on-time'`
   - late: `"<title>": <n> days late → fee <fee> DH`, with `day` for 1 and ` (max)` when rule 4 cuts the fee, status `'late'`
3. On purpose, write it first with the `return` for "on time" missing (only the late branch returns). Run `tsc` and write the error. Then add it.
4. Log the `message` of these 7 calls:

| Call | `message` |
|---|---|
| `returnBook('Dune', 0, false)` | `"Dune": on time. Thank you!` |
| `returnBook('Dune', 4, false)` | `"Dune": 4 days late → fee 8 DH` |
| `returnBook('Dune', 4, true)` | `"Dune": 4 days late → fee 4 DH` |
| `returnBook('Emma', 1, false)` | `"Emma": 1 day late → fee 2 DH` |
| `returnBook('The Hobbit', 15, false)` | `"The Hobbit": 15 days late → fee 20 DH (max)` |
| `returnBook('The Hobbit', 15, true)` | `"The Hobbit": 15 days late → fee 15 DH` |
| `returnBook('The Hobbit', 25, true)` | `"The Hobbit": 25 days late → fee 20 DH (max)` |

### Task 3 — A book that isn't back yet

At the desk, an empty "Days late" field means the book is **still borrowed**: there is no number of days at all. Model it with `null`.

1. Change the type of the `daysLate` parameter to `number | null`. Run `tsc` and write the error.
2. Handle it **first** in the function: `null` → `"<title>": still borrowed`, status `'borrowed'`. After that check, TypeScript knows `daysLate` is a `number`.
3. Log the `message` of `returnBook('Dune', null, false)`: `"Dune": still borrowed`.

### Task 4 — The desk form

1. Select `#title`, `#days` and `#member` as `HTMLInputElement`s, and `.result` as a paragraph. First try `document.querySelector('#member')!.checked` (no type argument) and write the error.
2. On a click on `.btn-return`:
   - read the title, the days (an empty field → `null`, else a number) and the checkbox
   - show the result's `message` in `.result`
   - remove the 3 status classes from `.result`, then add the result's `status` as a class

| Title | Days | Member | Page shows |
|---|---|---|---|
| `Dune` | `0` | ☐ | `"Dune": on time. Thank you!` in green |
| `Dune` | `4` | ☑ | `"Dune": 4 days late → fee 4 DH` in red |
| `Emma` | `1` | ☐ | `"Emma": 1 day late → fee 2 DH` in red |
| `The Hobbit` | `15` | ☐ | `"The Hobbit": 15 days late → fee 20 DH (max)` in red |
| `Dune` | *(empty)* | ☐ | `"Dune": still borrowed`, neutral |

## Rules

- No `any`.
- `returnBook` returns a `ReturnResult`. It never logs and never touches the page.
- The numbers `2` and `20` are never typed: use `FEE_PER_DAY` and `MAX_FEE`.
- The click handler reuses `returnBook` and its `status`: it never checks the days itself.
- Change the color only with `classList`.

## Expected result

`tsc` prints nothing. **Console:**

```
Fee: 8 DH
"Dune": on time. Thank you!
"Dune": 4 days late → fee 8 DH
"Dune": 4 days late → fee 4 DH
"Emma": 1 day late → fee 2 DH
"The Hobbit": 15 days late → fee 20 DH (max)
"The Hobbit": 15 days late → fee 15 DH
"The Hobbit": 25 days late → fee 20 DH (max)
"Dune": still borrowed
```

**Page:** the 5 rows of the Task 4 table. Try `4` then `0` on the same book: the color changes from red to green.

## Done when

- [ ] Task 1: the "used before" error, `Fee: 8 DH`, and the comment
- [ ] Task 2: `ReturnStatus`, `ReturnResult`, the missing-`return` error, and the 7 messages
- [ ] Task 3: the `null` error, the `null` check first, and `still borrowed`
- [ ] Task 4: the `.checked` error, typed inputs, and the 5 rows
- [ ] Rules: no `any`, no typed `2` / `20`, the handler reuses `status`

## Bonus (optional)

Rule 5: a reader who returns a book **more than 60 days** late is blocked. Add a 4th status `'blocked'` to `ReturnStatus` and use it in `returnBook`: `returnBook('Dune', 61, false)` gives `"Dune": 61 days late → fee 20 DH (max) · account blocked 🔒`. Which other lines must change? Is a `blocked` result red on the page? Add the class to the `remove` list.

## Hints

<details><summary>Task 1</summary>

`let fee: number;`. TypeScript follows every path through the `if`: if one path can reach the log without giving `fee` a value, it's `TS2454` ([TS_S05 §2](../../../../../ts/md/TS_S05.md#the-difference-block-scope)).

</details>

<details><summary>Task 2</summary>

With a return type, every path through the function must end with a `return` of that type. Inside a late branch, `let fee = …`, then `if (isMember) …`, then `if (fee > MAX_FEE) { … }`: the ` (max)` text can start as `''`.

</details>

<details><summary>Task 3</summary>

`if (daysLate === null) { return …; }`: after this `if`, `daysLate` is narrowed to `number` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)). Without it, `daysLate > 0` compares a value that might be `null`.

</details>

<details><summary>Task 4</summary>

`document.querySelector<HTMLInputElement>('#member')!` ([TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project)). An empty field: `daysInput.value === ''`. `classList.remove` takes several class names at once.

</details>
