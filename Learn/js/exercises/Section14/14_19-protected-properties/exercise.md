# 14.19 — Encapsulation: protected properties (the `_` convention)

> **Main topic:** the 2 reasons to encapsulate (stop outside code from changing internal state by accident; keep a small API so the inside can change safely); the old convention: a `_` prefix means "protected, don't touch from outside"; a public method like `getMovements()` to **read** the data; it's only a convention: nothing is enforced — [JS_S14.md §19](../../../md/JS_S14.md#19-encapsulation-protected-properties)
> **Also uses:** classes (S14 §9), spread (S09 §3), object references (S08)
> **Time:** ~20 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Mark the wallet's internal data with `_`, and give outside code a public way to read the movements. Then find out that the convention doesn't lock anything, and that a "read" method can leak the internal array.

## Revise first (5 min)

- [S14 §19 Encapsulation: Protected Properties](../../../md/JS_S14.md#19-encapsulation-protected-properties): the 2 reasons, the `_` convention, `getMovements`.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Mark the internals with `_`

Write `Wallet(owner, currency, pin)` again (from 14.18, without the credit part): `_pin` and `_movements` instead of `pin` and `movements`; `deposit` and `withdraw`.

### Task 2 — A public way to read

Add `getMovements()`. Create Salma's wallet, deposit 500, withdraw 120, deposit 2000:

```
Movements (through the API): 500, -120, 2000
```

### Task 3 — Only a convention

```
_movements is still reachable: true · _pin: 4321
```

In a comment: what does the `_` really protect against, and what doesn't it?

### Task 4 — The leak

Call `salma.getMovements().push(99000)` and log the movements again:

```
After pushing into what getMovements returned: 500, -120, 2000, 99000
```

The method was meant for **reading**. Why could the caller change the wallet? (Think: what exactly does `getMovements` return: the array, or a copy?)

### Task 5 — Plug the leak

Change `getMovements` to return a **copy**. Run Task 4 again on a fresh wallet (deposit 500 only):

```
With a copy: 500
```

## Rules

- Outside code only uses `deposit`, `withdraw` and `getMovements` (except Tasks 3–4, which test the problems on purpose).

## Expected result

```
Movements (through the API): 500, -120, 2000
_movements is still reachable: true · _pin: 4321
After pushing into what getMovements returned: 500, -120, 2000, 99000
With a copy: 500
```

## Done when

- [ ] Task 1: `_` on the internal properties
- [ ] Task 2: a public read method
- [ ] Task 3: why `_` is only a convention
- [ ] Task 4: the reference leak explained
- [ ] Task 5: the method returns a copy

## Bonus (optional)

Is a copy made with spread enough if each movement were an **object** (like `{ amount: 500, date: ... }`)? Think about shallow vs deep copies (S08).

## Hints

<details><summary>Task 4</summary>

Arrays are objects: returning `this._movements` gives the caller a reference to the **same** array.

</details>
