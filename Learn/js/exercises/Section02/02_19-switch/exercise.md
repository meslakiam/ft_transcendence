# 02.19 — switch Statement: Coffee vending machine

> **Main topic:** `switch` with `case`, `break`, `default`, fall-through (on purpose and by mistake), and strict comparison — [JS_S02.md §19](../../../md/JS_S02.md#19-switch-statement)
> **Also uses:** functions (S03 §2), `if / else if` with `||` (S02 §15, §17), `dataset` and event delegation (S13 §3, §8), `classList` (S07 §8)
> **Time:** ~60 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A coffee machine turns a button code like `A1` into a drink. You write the lookup with `switch`, see why `'2'` doesn't match `case 2`, fix a function that forgot its `break`s, rewrite the `switch` as `if / else if`, and finally make the machine's keypad work on the page.

## Revise first (10 min)

- [S02 §19 switch Statement](../../../md/JS_S02.md#19-switch-statement): `break`, fall-through for `wednesday` / `thursday`, `default`, and the same code with `if / else`.
- [S02 §15 Equality](../../../md/JS_S02.md#15-equality--vs-): `===` never converts types.
- [S13 §3](../../../md/JS_S13.md#3-styles-attributes--classes): `data-*` attributes and `dataset`.

## Starting point

- `script.js`: the function `getSugarText` **with bugs** (Task 3), and one `// TODO Task N` marker per task.
- `index.html`: the machine with a `.keypad` of 6 buttons `.key` (each has a `data-code`: `A1`, `A2`, `B1`, `B2`, `C1`, `C2`) and a `.screen`. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.screen--error` shows the screen in red.

**The menu:**

| Code | Drink |
|---|---|
| `A1` | `Espresso — 8 DH` |
| `A2` | `Americano — 10 DH` |
| `B1` and `B2` | `Mint tea — 7 DH` (two buttons, same drink) |
| `C1` | `Hot chocolate — 12 DH` |
| anything else | `Unknown code: <code>` |

## Tasks

### Task 1 — `getDrink` with `switch`

Write `getDrink(code)`. It returns the text from the menu. Inside:
- declare `let result;` before the `switch`
- each `case` sets `result` and ends with `break`
- `B1` and `B2` share **one** block of code (fall-through on purpose)
- one `return result;` at the end

Log it for 7 codes:

```
Espresso — 8 DH
Americano — 10 DH
Mint tea — 7 DH
Mint tea — 7 DH
Hot chocolate — 12 DH
Unknown code: a1
Unknown code: Z9
```

The codes are `'A1'`, `'A2'`, `'B1'`, `'B2'`, `'C1'`, `'a1'`, `'Z9'`. Write in a comment why `'a1'` is unknown.

### Task 2 — `'2'` is not `2`

Write `getSize(size)` with a `switch` on **numbers**: `case 1` → `Small cup`, `case 2` → `Medium cup`, `case 3` → `Large cup`, `default` → `Choose 1, 2 or 3`.

Log 3 calls: `getSize(2)`, `getSize('2')` (the way a value comes from an input or `data-code`), and `getSize(Number('2'))`:

```
Medium cup
Choose 1, 2 or 3
Medium cup
```

Write in a comment why the second call doesn't match `case 2`.

### Task 3 — The forgotten `break`s

`getSugarText(level)` in `script.js` should return **only** the text of its level. It doesn't.

1. **Before you run it**, predict what it returns for `0`, `1`, `2`, `3` and `5`. Write it in a comment.
2. Log the 5 calls and compare with your predictions.
3. Fix it by adding `break` where needed, and **nothing else**. After the fix:

```
[no sugar]
[a little sugar]
[sweet]
[very sweet]
[unknown level]
```

### Task 4 — The same with `if / else if`

Write `getDrinkIf(code)`: the same result as `getDrink`, but with `if / else if / else` and `===`. `B1` and `B2` share one condition with `||`.

Log it for the same 7 codes: you get the same 7 lines as in Task 1. Then write in a comment which version you find easier to read here, and why.

### Task 5 — The keypad

1. Write `isKnownCode(code)` with a `switch`: it returns `true` for the 5 menu codes and `false` for anything else. Group all 5 cases on **one** `return true;` (fall-through on purpose).
2. When the user clicks a `.key`, read its code from `data-code`, and show `getDrink(code)` on `.screen`.
3. When the code is unknown (`isKnownCode`), add `.screen--error` to the screen. When it's known, remove it.
4. Use **one** listener on `.keypad`, not one per key.

| Click | Screen |
|---|---|
| `A1` | `Espresso — 8 DH` |
| `B2` | `Mint tea — 7 DH` |
| `C2` | `Unknown code: C2` (red) |
| `C1` right after `C2` | `Hot chocolate — 12 DH` (not red anymore) |

## Rules

- `getDrink`, `getSize` and `getSugarText` use `switch` with `break`: no `return` inside a `case`.
- `isKnownCode` is the only function where `return` goes inside the `switch`.
- No `==` in `getDrinkIf`.
- The menu text is written only in `getDrink` and `getDrinkIf`. The click handler reuses `getDrink`.
- Change the screen color only with `classList`.

## Expected result

**Console:**

```
Espresso — 8 DH
Americano — 10 DH
Mint tea — 7 DH
Mint tea — 7 DH
Hot chocolate — 12 DH
Unknown code: a1
Unknown code: Z9
Medium cup
Choose 1, 2 or 3
Medium cup
[no sugar]
[a little sugar]
[sweet]
[very sweet]
[unknown level]
Espresso — 8 DH
Americano — 10 DH
Mint tea — 7 DH
Mint tea — 7 DH
Hot chocolate — 12 DH
Unknown code: a1
Unknown code: Z9
```

**Page:** the 4 rows of the Task 5 table.

## Done when

- [ ] Task 1: `getDrink` with `break`, `B1`/`B2` grouped, and the `'a1'` comment
- [ ] Task 2: the 3 sizes, and why `'2'` fails
- [ ] Task 3: predictions written first, then only `break`s added
- [ ] Task 4: `getDrinkIf` gives the same 7 lines, and your opinion
- [ ] Task 5: the keypad works with one listener, red only for `C2`
- [ ] Rules: no `return` inside `case` except in `isKnownCode`

## Bonus (optional)

Make `a1` work like `A1`. Where is the best place to fix it: in each `case`, or once before the `switch`? Do it with `toUpperCase()` (S09 §21), and keep `'Z9'` unknown.

## Hints

<details><summary>Task 1</summary>

Look at `case 'wednesday':` and `case 'thursday':` in [§19](../../../md/JS_S02.md#19-switch-statement): two `case` lines one after the other, then one block.
`switch` compares with `===`: for strings, upper and lower case are different characters.

</details>

<details><summary>Task 3</summary>

Without `break`, once a `case` matches, **every line below it runs**, the next `case` lines are ignored, up to the next `break` or the end of the `switch`. `default` too.

</details>

<details><summary>Task 5</summary>

`e.target.closest('.key')` finds the clicked key, even when you click its text. If it's `null`, the click was not on a key: stop there ([S13 §8](../../../md/JS_S13.md#8-event-delegation-page-navigation)). Then `key.dataset.code`.

</details>
