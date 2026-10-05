# 02.16 TS — Function Types for Rules: Cinema entry rules, typed

> **TS part of:** [02.16 — Boolean Logic](../exercise.md) (the same cinema and visitors)
> **Main topic:** a rule as a value of a **function type**, combined with typed `and` / `or` / `not` helpers — [TS_S02.md §10](../../../../../ts/md/TS_S02.md#function-types), [TS_S05.md §3](../../../../../ts/md/TS_S05.md#3-arrow-functions), [§6](../../../../../ts/md/TS_S05.md#6-rest-parameters)
> **Also uses:** object type aliases (TS_S02 §9), tuples (TS_S02 §6), array destructuring (TS_S05 §7), functions returning functions (JS S10 §5), `every` / `some` (JS S11 §19), nested loops (JS S03 §17)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

In the JS part, each cinema rule was one boolean expression in one function. Real apps (access control, form validation, filters) often build rules from **small pieces** instead: "has a ticket", "at least 16", "with a parent", glued together with AND, OR and NOT. Here every piece has the same function type, `Rule`, and 3 small helpers combine them. TypeScript checks that every piece really returns a boolean, and infers the parameter types for you. At the end you prove De Morgan's law with rules instead of values. You train function types and functions that return functions.

## Revise first (10 min)

- [TS_S02 §10 Function types](../../../../../ts/md/TS_S02.md#function-types).
- [TS_S05 §3 Arrow functions](../../../../../ts/md/TS_S05.md#variation-2-one-parameter--no-parentheses): a function type on the constant gives the parameter its type.
- [TS_S05 §6 Rest Parameters](../../../../../ts/md/TS_S05.md#6-rest-parameters) and [TS_S02 §6 Tuples](../../../../../ts/md/TS_S02.md#tuples).
- [JS S02 §16 Boolean Logic](../../../../md/JS_S02.md#16-boolean-logic-theory) and [JS S11 §19 `some` and `every`](../../../../md/JS_S11.md#19-some-and-every).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `values = [true, false]`, the 6 visitors of the JS part (no types yet), and one `// TODO Task N` marker per task.
- `index.html`: the cinema poster of the JS part (`../style.css`). It loads `dist/app.js`.

**The rules** (the same as the JS part): **Entry** = has a ticket **and** (at least 16, **or** at least 12 **and** with a parent). **Discount** = a student, **or** under 12, **or** 65 or older.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_16-boolean-logic/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `Visitor` and `Rule`

1. Create the type alias `Visitor` for one visitor, and give `visitors` the type "array of `Visitor`".
2. Create the function type `type Rule = (v: Visitor) => boolean;`.
3. Write 3 small rules as constants of type `Rule`, as arrow functions with **no** type on `v`: `hasTicket`, `withParent`, `isStudent`.
4. Write `ageAtLeast(min: number): Rule`. It **returns a rule**: `ageAtLeast(16)` is a rule that is `true` for a visitor of 16 or more.
5. Break it twice on purpose, one at a time. Write each error, then delete the line:
   - `const isAdult: Rule = (v) => v.age >= '18';`
   - `const bad: Rule = (v) => v.hasTicket && v.age;`
6. Answer in the comment: why does `v` need no type annotation?

### Task 2 — The truth table, with tuples

1. Create `const pairs: [boolean, boolean][] = [];` and fill it with **two nested loops** over `values`: 4 tuples.
2. Loop over `pairs` with `for…of`, destructuring each tuple into `a` and `b`, and log:

```
true && true = true · true || true = true
true && false = false · true || false = true
false && true = false · false || true = true
false && false = false · false || false = false
```

### Task 3 — `and`, `or`, `not`

1. Write 3 helpers that take rules and **return a rule**:
   - `and(...rules: Rule[]): Rule`: `true` when **every** rule is `true` for the visitor
   - `or(...rules: Rule[]): Rule`: `true` when **at least one** rule is `true`
   - `not(rule: Rule): Rule`: the opposite of the rule
2. Build `canEnter` and `hasDiscount` from the small rules and the 3 helpers, word by word like the English rules. No `&&`, `||`, `!` or `>=` in these 2 lines.
3. Log one line per visitor:

```
Lina (17): can enter: true · discount: true
Adam (13): can enter: true · discount: false
Sami (13): can enter: false · discount: true
Omar (14): can enter: false · discount: true
Hind (70): can enter: false · discount: true
Yousra (9): can enter: false · discount: true
```

### Task 4 — De Morgan, with rules

"No discount" can be written 2 ways:

- `noDiscount1`: `not` of `hasDiscount`
- `noDiscount2`: not a student **and** at least 12 **and** not 65 or older: one `and` with 3 rules, and `not` only on single rules

Build both, then check them for every visitor:

```
Check Lina: true
Check Adam: true
Check Sami: true
Check Omar: true
Check Hind: true
Check Yousra: true
```

## Rules

- No `any`.
- The small rules and the 3 helpers return a `Rule`. No `if` in them.
- `canEnter`, `hasDiscount`, `noDiscount1` and `noDiscount2` are built only from rules and helpers.
- Every boolean you print is computed, never typed.

## Expected result

`tsc` prints nothing. **Console:** the 4 truth table lines, the 6 visitor lines, then the 6 check lines.

## Done when

- [ ] Task 1: `Visitor`, `Rule`, 3 small rules, `ageAtLeast`, the 2 errors, and the answer
- [ ] Task 2: `pairs` filled by nested loops, and the 4 lines with destructuring
- [ ] Task 3: `and`, `or`, `not`, `canEnter`, `hasDiscount`, and the 6 lines
- [ ] Task 4: `noDiscount1`, `noDiscount2`, and the 6 checks
- [ ] Rules: no `any`, no `if` in the rules, nothing typed by hand

## Bonus (optional)

The cinema adds a VIP rule: a visitor with `vip: true` always enters, even with no ticket. Add an **optional** `vip` property to `Visitor` and give it to Hind. Write the rule `isVip` (careful: `v.vip` can be `undefined`, and a `Rule` must return a boolean), and change `canEnter` with **one** more helper call. Hind can now enter, and nobody else changes.

## Hints

<details><summary>Task 1</summary>

The type is on the **constant**, so TypeScript knows what `v` is ([TS_S05 §3](../../../../../ts/md/TS_S05.md#variation-2-one-parameter--no-parentheses)). `ageAtLeast` has the return type `Rule`, so what it returns is an arrow function that takes a visitor ([JS S10 §5](../../../../md/JS_S10.md#5-functions-returning-functions)). `&&` returns one of its 2 values, not always a boolean ([JS S09 §5](../../../../md/JS_S09.md#5-short-circuiting--and-)).

</details>

<details><summary>Task 2</summary>

`pairs.push([a, b]);` inside the inner loop. `for (const [a, b] of pairs) { … }` ([TS_S05 §7](../../../../../ts/md/TS_S05.md#array-destructuring)). Inside `${}`, `a && b` is computed.

</details>

<details><summary>Task 3</summary>

`and` returns a new rule. When that rule gets a visitor, it asks `every` rule in `rules` about that visitor. `or` is the same with `some`. In `canEnter`, each `( )` of the English sentence becomes a nested helper call.

</details>

<details><summary>Task 4</summary>

"Not under 12" is "at least 12": `ageAtLeast(12)`. "Not 65 or older" is `not(ageAtLeast(65))`. Compare the 2 results with `===`.

</details>
