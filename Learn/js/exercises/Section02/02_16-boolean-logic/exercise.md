# 02.16 — Boolean Logic: Cinema entry rules

> **Main topic:** AND, OR, NOT, truth tables, and turning English rules into boolean expressions — [JS_S02.md §16](../../../md/JS_S02.md#16-boolean-logic-theory)
> **Also uses:** nested loops (S03 §17), functions and objects (S03 §2, §11), precedence of `&&` and `||` (S02 §8)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → console

## Goal

A cinema has rules like "you need a ticket, and you must be 16, or 12 with a parent". You first let JavaScript print the truth tables, redo the worked example of the lesson, then turn the cinema rules into boolean expressions and test them on 6 visitors. At the end you prove two famous rules for `!` (De Morgan's laws) and use one of them.

## Revise first (10 min)

- [S02 §16 Boolean Logic](../../../md/JS_S02.md#16-boolean-logic-theory): the truth tables and the worked example (`age = 16`).
- [S02 §8 Operator Precedence](../../../md/JS_S02.md#8-operator-precedence): `&&` runs before `||`.
- [S03 §17 Nested Loops](../../../md/JS_S03.md#17-looping-backwards--nested-loops).

## Starting point

- `script.js`: the array `values = [true, false]`, 6 visitor objects in the array `visitors`, and one `// TODO Task N` marker per task.
- `index.html`: the cinema poster (just for the look) and "Open the console". It loads `script.js` with `defer`.
- `style.css`: finished.

**The cinema rules** (for the movie *Night Train*, rated 16+):
- **Entry:** the visitor has a ticket **and** (is at least 16, **or** is at least 12 **and** is with a parent).
- **Discount:** the visitor is a student, **or** is under 12, **or** is 65 or older.

## Tasks

### Task 1 — Truth tables

With **two nested loops** over `values`, print the 4 rows of AND and OR. Then one line for NOT. Every `true`/`false` after `=` is computed, never typed:

```
true && true = true · true || true = true
true && false = false · true || false = true
false && true = false · false || true = true
false && false = false · false || false = false
!true = false · !false = true
```

### Task 2 — The worked example

Write `logWorkedExample(name, age, hasTicket)`. Inside:
- `A` = the person is an adult (at least 18)
- `B` = the person has a ticket

It logs 2 lines: the values of A and B, then the 5 expressions of the lesson.

**Before you run it**, write your prediction for both calls in a comment. Then call it:

```
logWorkedExample('Rim', 16, true);
logWorkedExample('Hamza', 25, false);
```

```
Rim: A = false, B = true
!A = true · A && B = false · A || B = true · !A && B = true · A || !B = false
Hamza: A = true, B = false
!A = false · A && B = false · A || B = true · !A && B = false · A || !B = true
```

### Task 3 — The cinema rules in code

Write 2 functions that take a visitor object and return a boolean:
- `canEnter(visitor)`: the entry rule
- `hasDiscount(visitor)`: the discount rule

Then log one line per visitor, in the order of the array:

```
Lina (17): can enter: true · discount: true
Adam (13): can enter: true · discount: false
Sami (13): can enter: false · discount: true
Omar (14): can enter: false · discount: true
Hind (70): can enter: false · discount: true
Yousra (9): can enter: false · discount: true
```

Then remove the `( )` in `canEnter` on purpose and run again. Write in a comment which visitor gets a wrong answer and why. Put the `( )` back.

### Task 4 — De Morgan's laws

These two rules are always true:
- `!(A && B)` is the same as `!A || !B`
- `!(A || B)` is the same as `!A && !B`

1. Prove it: with nested loops over `values`, for each pair `A`, `B`, log whether each law gives the same result on both sides (`===`):

```
A=true, B=true: true true
A=true, B=false: true true
A=false, B=true: true true
A=false, B=false: true true
```

2. Use it: write `hasNoDiscount(visitor)` with **no** `!( … )` around a group. Only `!` on a single value, and flipped comparisons (`<` becomes `>=`…). For each visitor, check it against `!hasDiscount(visitor)`:

```
Check Lina: true
Check Adam: true
Check Sami: true
Check Omar: true
Check Hind: true
Check Yousra: true
```

## Rules

- Every boolean you print is computed. Never type `true` or `false` in a log.
- Task 1 and Task 4.1: nested loops, no copy-paste of 4 rows.
- `canEnter` and `hasDiscount` return the boolean expression directly, with no `if`.
- Task 4.2: no `!(` anywhere in `hasNoDiscount`.

## Expected result

```
true && true = true · true || true = true
true && false = false · true || false = true
false && true = false · false || true = true
false && false = false · false || false = false
!true = false · !false = true
Rim: A = false, B = true
!A = true · A && B = false · A || B = true · !A && B = true · A || !B = false
Hamza: A = true, B = false
!A = false · A && B = false · A || B = true · !A && B = false · A || !B = true
Lina (17): can enter: true · discount: true
Adam (13): can enter: true · discount: false
Sami (13): can enter: false · discount: true
Omar (14): can enter: false · discount: true
Hind (70): can enter: false · discount: true
Yousra (9): can enter: false · discount: true
A=true, B=true: true true
A=true, B=false: true true
A=false, B=true: true true
A=false, B=false: true true
Check Lina: true
Check Adam: true
Check Sami: true
Check Omar: true
Check Hind: true
Check Yousra: true
```

## Done when

- [ ] Task 1: the 5 lines with nested loops
- [ ] Task 2: predictions written first, then the 4 lines
- [ ] Task 3: `canEnter` and `hasDiscount` give the 6 lines, and the "without `( )`" comment
- [ ] Task 4: both laws proven, and `hasNoDiscount` passes the 6 checks
- [ ] Rules: no typed booleans, no `if` in the rule functions

## Bonus (optional)

Add a third law to your proof and check it for the 8 rows of 3 values `A`, `B`, `C` (3 nested loops): `A && (B || C)` is the same as `(A && B) || (A && C)`. Is `A || (B && C)` the same as `(A || B) && (A || C)`? Prove it the same way.

## Hints

<details><summary>Task 1</summary>

The outer loop picks `a`, the inner loop picks `b`: 2 × 2 = 4 rows. Inside a template literal, `${a && b}` computes the result.

</details>

<details><summary>Task 3</summary>

Write the English rule word by word: "has a ticket" → `visitor.hasTicket`, "and" → `&&`, "at least 16" → `visitor.age >= 16`. Keep the `( )` of the English sentence.
Without the `( )`, `&&` runs before `||`: the expression becomes "(ticket and 16+) or (12+ and with parent)". Which visitor has no ticket?

</details>

<details><summary>Task 4</summary>

"No discount" = not (student or under 12 or 65+) = not student **and** not under 12 **and** not 65+. And "not under 12" is "12 or more".

</details>
