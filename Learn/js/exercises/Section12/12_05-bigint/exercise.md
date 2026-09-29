# 12.05 — BigInt: Wheat on a chessboard

> **Main topic:** Numbers are only exact up to `2 ** 53 - 1` (`Number.MAX_SAFE_INTEGER`); BigInt (`123n` or `BigInt(123)`) holds any whole number; no mixing BigInt with Number (convert with `BigInt()`), no `Math` methods; comparisons and string joining still work; BigInt division cuts the decimals — [JS_S12.md §5](../../../md/JS_S12.md#5-bigint)
> **Also uses:** `**` (S02 §7), `%` (S12 §3), template literals (S02 §10)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Compute the grains of wheat on a chessboard (they double on every square). With normal numbers, the result is wrong after a point. With BigInt, every digit is right.

## Revise first (10 min)

- [S12 §5 BigInt](../../../md/JS_S12.md#5-bigint): the 53-bit limit, the `n` suffix, what fails and what still works.

## Starting point

- `script.js`: the legend in a comment, `squares = 64`, `kings = 7`, and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The safe limit

```
Max safe: 9007199254740991 · same: true
2 ** 53 + 1 = 9007199254740992 · equal to 2 ** 53: true
```

(`same` compares `2 ** 53 - 1` with `Number.MAX_SAFE_INTEGER`.) What does the 2nd line say about numbers above the limit?

### Task 2 — The board with Numbers

The grains on the last square (`2 ** 63`) and the total (`2 ** 64 - 1`):

```
Square 64 (Number): 9223372036854776000 · total: 18446744073709552000
```

Why do both end with zeros? (A power of 2 never ends with 0.)

### Task 3 — The board with BigInt

Same 2 values with BigInt literals:

```
Square 64 (BigInt): 9223372036854775808 · total: 18446744073709551615
```

### Task 4 — Mixing types

Now use the constant `squares` instead of typing `64n`. In the **console**, try `2n ** squares`: read the error. Then fix it in `script.js` with `BigInt()`:

```
Fixed: 18446744073709551615
```

Also try `Math.sqrt(16n)` in the console. What does it say?

### Task 5 — What still works

```
20n > 15: true · 20n === 20: false · 20n == 20: true · typeof: bigint
```

Why is `===` false but `==` true? Then log the total followed by the text `' grains!'` with `+`: does it work?

### Task 6 — Division

The `kings` share the wheat. Each king gets the total divided by 7, and some grains are left over:

```
Each of 7 kings gets 2635249153387078802 grains · left over: 1
```

Where did the decimals go? Then do the same division with Numbers and compare the digits.

### Task 7 — `BigInt()` on a big Number

```
BigInt(9007199254740993): 9007199254740992 · 9007199254740993n: 9007199254740993
```

The first one is wrong by 1. Why does `BigInt()` not save it? (Think: what is the value **before** `BigInt()` gets it?)

## Rules

- Lines that throw an error are tried in the console only: `script.js` must run to the end.
- In Tasks 4 and 6, use the constants `squares` and `kings`, not typed literals.

## Expected result

```
Max safe: 9007199254740991 · same: true
2 ** 53 + 1 = 9007199254740992 · equal to 2 ** 53: true
Square 64 (Number): 9223372036854776000 · total: 18446744073709552000
Square 64 (BigInt): 9223372036854775808 · total: 18446744073709551615
Fixed: 18446744073709551615
20n > 15: true · 20n === 20: false · 20n == 20: true · typeof: bigint
18446744073709551615 grains!
Each of 7 kings gets 2635249153387078802 grains · left over: 1
BigInt(9007199254740993): 9007199254740992 · 9007199254740993n: 9007199254740993
```

(plus the Number division of Task 6)

## Done when

- [ ] Task 1: the limit, and a wrong sum above it
- [ ] Task 2: the rounded Numbers explained
- [ ] Task 3: the exact values with `n`
- [ ] Task 4: the mixing error read, then fixed with `BigInt()`
- [ ] Task 5: comparisons, `typeof`, joining with a string
- [ ] Task 6: BigInt division and `%`
- [ ] Task 7: why `BigInt()` needs a safe Number

## Bonus (optional)

Write `factorial(n)` with BigInt (1n × 2n × ... × n). Check `factorial(25n)` gives `15511210043330985984000000`, then compare with the same product using Numbers.

## Hints

<details><summary>Task 2</summary>

Above the limit, a Number only keeps about 16 correct digits; the rest is filled in, and it prints like the closest value it can store.

</details>

<details><summary>Task 6</summary>

`kings` is a Number: convert it before dividing. `%` works on BigInts too.

</details>

<details><summary>Task 7</summary>

`9007199254740993` is first read as a Number, and it cannot be stored exactly. `BigInt()` only sees the already rounded value.

</details>
