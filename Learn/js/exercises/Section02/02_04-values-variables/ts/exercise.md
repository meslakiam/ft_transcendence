# 02.04 TS — Inference & Annotations: FitZone member card, typed

> **TS part of:** [02.04 — Values & Variables](../exercise.md) (the same member card)
> **Main topic:** inferred types vs type annotations, and what TypeScript checks about variables — [TS_S02.md §2–3](../../../../../ts/md/TS_S02.md#2-type-assignment--built-in-types)
> **Also uses:** object type aliases (TS_S02 §9), name clashes in scripts (TS_S05 §7), `const` literal types (TS_S10 §2), classes: constructor shortcut, `readonly`, getters (TS_S06 §3, §5, §6), typed `querySelector` (TS_S15 §5)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You build the member card again, and let TypeScript watch your variables: a value of the wrong type, a variable used before it has a value, a name that already exists, a misspelled property. Then you fix the bug of Task 4 of the JS part (a yearly price that stays `348` after the price changes) the way real TypeScript code does it: a class with a **getter**, so a computed value is always up to date. You train when to let TypeScript infer a type, and when to write it.

## Revise first (10 min)

- [TS_S02 §2 Type Assignment](../../../../../ts/md/TS_S02.md#2-type-assignment--built-in-types) and [§3 Type Inference](../../../../../ts/md/TS_S02.md#3-type-inference): the good practice box (no initial value → write the type).
- [TS_S05 §7 Name clashes](../../../../../ts/md/TS_S05.md#name-clashes): why `name` already exists in a script.
- [TS_S06 §5 `readonly`](../../../../../ts/md/TS_S06.md#5-readonly) and [§6 Getters](../../../../../ts/md/TS_S06.md#getters-computed-properties).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the gym page of the JS part (`../style.css`), with the empty card `#card-name` (`<h2>`), `#card-since` and `#card-price` (`<p>`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_04-values-variables/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Let TypeScript infer

1. Create these variables, with **no** type annotations:

| Name | Keyword | Value |
|---|---|---|
| `firstName` | `let` | `'Salma'` |
| `lastName` | `let` | `'Bennani'` |
| `memberSince` | `let` | `2023` |
| `currentYear` | `let` | `2026` |
| `monthlyPrice` | `let` | `29` |
| `MAX_FREEZE_DAYS` | `const` | `30` |

2. Hover over `firstName`, `memberSince` and `MAX_FREEZE_DAYS`. Write what TypeScript shows.
3. Add `monthlyPrice = '35 DH';` on purpose. Run `tsc`, write the error, then delete the line.
4. Answer: why is the type of `MAX_FREEZE_DAYS` not just `number`?

### Task 2 — No value yet, and a name that's taken

1. The coach is chosen later: declare `coachName` with **no** value. It needs a type annotation now: why? Log `` `Coach: ${coachName}` `` right after the declaration and run `tsc`. Write the error.
2. Give it the value `'Karim'`, and move the log **after** that line. It prints `Coach: Karim`.
3. Create the variable `name` with `let`: the full name, built with a template literal from `firstName` and `lastName`. Run `tsc` and write the error. Why does `name` already exist? Rename it `fullName`.

### Task 3 — The `Member` type

1. Create the type alias `Member`: `firstName`, `lastName`, `memberSince`, `monthlyPrice`.
2. Create `const salma: Member`, built from your Task 1 variables.
3. Create a second member on purpose with a typo in a key: `const karim: Member = { firstname: 'Karim', lastName: 'Alaoui', memberSince: 2025, monthlyPrice: 29 };`. Run `tsc`, write the error, then fix the key.

### Task 4 — A card that is never out of date

1. Write the class `MemberCard`, with the **constructor shortcut**:
   - `fullName`: `readonly`
   - `memberSince`: `readonly`
   - `monthlyPrice`: can change
   - a method `yearsAsMember(year: number): number`
   - a **getter** `yearlyPrice`: the monthly price × 12
2. Create `card` from `salma` (the full name is `firstName`, a space, `lastName`). Print the card for `currentYear`, one `console.log` per line:

```
=== FitZone member card ===
Name: Salma Bennani
Member for: 3 years
Monthly price: 29 DH
Yearly price: 348 DH
Max freeze: 30 days
```

3. It's 2027 and the price goes up: give `currentYear` the value `2027` and `card.monthlyPrice` the value `35`. Then log these 3 lines **without computing anything yourself**:

```
--- 2027 ---
Member for: 4 years
Yearly price: 420 DH
```

4. Add these lines one at a time, run `tsc`, write each error, then delete the line: `card.memberSince = 2020;` and `card.yearlyPrice = 500;`.
5. Answer: why is the yearly price right in 2027 here, but not in Task 4 of the JS part?

### Task 5 — The card on the page

Fill the card from `card`, with typed `querySelector` calls:

| Element | Text |
|---|---|
| `#card-name` | `Salma Bennani` |
| `#card-since` | `Member since 2023 · 4 years` |
| `#card-price` | `35 DH / month` |

## Rules

- No `any`.
- Type annotations only where TypeScript can't infer (`coachName`), on parameters and return types, and on `salma` / `karim` (`Member`).
- `let` for the Task 1 values, except `MAX_FREEZE_DAYS`.
- Never type a result (`3`, `348`, `4`, `420`). Compute it.
- `yearlyPrice` is a getter: no `yearlyPrice` variable, no method call `()`.

## Expected result

`tsc` prints nothing. **Console:**

```
Coach: Karim
=== FitZone member card ===
Name: Salma Bennani
Member for: 3 years
Monthly price: 29 DH
Yearly price: 348 DH
Max freeze: 30 days
--- 2027 ---
Member for: 4 years
Yearly price: 420 DH
```

**Page:** the card shows `Salma Bennani`, `Member since 2023 · 4 years` and `35 DH / month`.

## Done when

- [ ] Task 1: 3 hover types, the `'35 DH'` error, and the `MAX_FREEZE_DAYS` answer
- [ ] Task 2: the "used before" error, `Coach: Karim`, and the `name` error with the reason
- [ ] Task 3: `Member`, `salma`, and the `firstname` error written down, then fixed
- [ ] Task 4: `MemberCard` with a getter, the 9 card lines, the 2 errors, and the answer
- [ ] Task 5: the page card is filled from `card`
- [ ] Rules: no `any`, no typed results

## Bonus (optional)

Write `printCard(card: MemberCard, year: number): void`, which logs the 6 card lines. Make a `MemberCard` for `karim` and print both cards for 2027. In the bonus of the JS part, printing Karim's card overwrote Salma's variables. What happens to Salma's card here, and why?

## Hints

<details><summary>Task 1</summary>

Hover shows `let firstName: string`. For the `const`, read "`const` vs `let`" in [TS_S10 §2](../../../../../ts/md/TS_S10.md#const-vs-let): a constant can never change, so its value **is** its type.

</details>

<details><summary>Task 2</summary>

`let coachName: string;`. From one line with no value, TypeScript can't guess the type ([TS_S02 §3](../../../../../ts/md/TS_S02.md#3-type-inference)). The DOM types declare a global `name` (the browser's `window.name`), and a file with no `import`/`export` shares the global scope ([TS_S05 §7](../../../../../ts/md/TS_S05.md#name-clashes), the note).

</details>

<details><summary>Task 3</summary>

`{ firstName, lastName, memberSince, monthlyPrice }`: when the key and the variable have the same name, you can write it once ([JS S09 §10](../../../../md/JS_S09.md#10-enhanced-object-literals)). With a type on the variable, TypeScript checks every key ([TS_S04 §7](../../../../../ts/md/TS_S04.md#7-compiling--running-the-calculator), the errors).

</details>

<details><summary>Task 4</summary>

`get yearlyPrice() { … }` is read like a property: `card.yearlyPrice`, no `()`. It runs **every time** you read it ([TS_S06 §6](../../../../../ts/md/TS_S06.md#getters-computed-properties)). A getter with no setter is read-only.

</details>

<details><summary>Task 5</summary>

`document.querySelector<HTMLHeadingElement>('#card-name')!` ([TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project)). `textContent` takes a string.

</details>
