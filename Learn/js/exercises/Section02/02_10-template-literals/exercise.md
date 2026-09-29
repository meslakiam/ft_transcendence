# 02.10 — Strings & Template Literals: Concert e-ticket

> **Main topic:** string concatenation vs template literals, `${expression}`, multi-line strings — [JS_S02.md §10](../../../md/JS_S02.md#10-strings--template-literals)
> **Also uses:** `toUpperCase` (S09 §21), `textContent` (S07 §2), precedence (S02 §8)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console + page

## Goal

You generate the e-ticket of a concert: a sentence about the buyer, a price line, and a multi-line ticket. You build each one the old way (with `+` and `\n`), then with template literals, and prove that both give **exactly** the same string. At the end, the ticket shows on the page.

## Revise first (10 min)

- [S02 §10 Strings & Template Literals](../../../md/JS_S02.md#10-strings--template-literals): the old way, the new way, multi-line strings.
- [S02 §8 Operator Precedence](../../../md/JS_S02.md#8-operator-precedence): `+` and `-` have the same precedence and run left to right.

## Starting point

- `script.js`: the concert data (11 `const`), and one `// TODO Task N` marker per task.
- `index.html`: the ticket page with an empty `<p class="buyer">` and an empty `<pre class="ticket">`. It loads `script.js` with `defer`.
- `style.css`: finished. `<pre>` keeps line breaks, so a multi-line string shows on several lines.

## Tasks

### Task 1 — The old way

Build `oldLine` with `+` only (single quotes, no backticks). The age is `concertYear - buyerBirthYear`. Log it:

```
Yassine, 26 years old, bought 3 tickets for The Atlas Echoes.
```

Then remove the `( )` around the age on purpose, log again, and write in a comment what you get and why. Put the `( )` back.

### Task 2 — The new way

Build `newLine` with **one** template literal: the same sentence, the same values. Log it, then log `oldLine === newLine`:

```
Yassine, 26 years old, bought 3 tickets for The Atlas Echoes.
true
```

Answer in a comment: why does the template literal not need the `( )` around the age?

### Task 3 — Any expression inside `${}`

Log these 3 lines with template literals. Every value comes from the data or an expression **inside** `${}`, with no helper variable:

```
Headliner: THE ATLAS ECHOES
Total: 750 DH + 37.5 DH fee = 787.5 DH
Don't forget your "e-ticket", Yassine!
```

- the total is `seats × ticketPrice`, the fee is the total × `serviceFeeRate`
- the last line has both `'` and `"` inside: with backticks, you don't need to escape anything

### Task 4 — A multi-line ticket

Build `ticket` with **one** template literal that goes over several lines in your code. Log it:

```
------------------------------
THE ATLAS ECHOES — LIVE
Anfa Park, Casablanca
14 June 2027
3 × 250 DH = 750 DH
Holder: Yassine
------------------------------
```

The dashed lines are 30 `-`. Careful: every space you type inside the backticks is part of the string. The lines must start with no space.

### Task 5 — The same ticket, the old way

Build `ticketOld` with single quotes, `+` and `\n` (no backticks). Then log `ticket === ticketOld`:

```
true
```

If you get `false`, find the difference: a space, a missing `\n`, a wrong dash… Log both strings and compare them line by line.

### Task 6 — Show it on the page

- `.buyer` gets `newLine`
- `.ticket` gets `ticket`

## Rules

- Task 1 and Task 5: `+` and single quotes only, no backticks.
- Tasks 2, 3, 4: template literals only, no `+` to join strings.
- Never type a result (`26`, `750`, `37.5`, `787.5`) or the upper-case name. Compute them.
- The data in `script.js` is not changed.

## Expected result

**Console** (without the wrong line from Task 1):

```
Yassine, 26 years old, bought 3 tickets for The Atlas Echoes.
Yassine, 26 years old, bought 3 tickets for The Atlas Echoes.
true
Headliner: THE ATLAS ECHOES
Total: 750 DH + 37.5 DH fee = 787.5 DH
Don't forget your "e-ticket", Yassine!
------------------------------
THE ATLAS ECHOES — LIVE
Anfa Park, Casablanca
14 June 2027
3 × 250 DH = 750 DH
Holder: Yassine
------------------------------
true
```

**Page:** the buyer sentence above the ticket, and the ticket on 7 lines, with no extra space at the start of any line.

## Done when

- [ ] Task 1: `oldLine` with `+`, and the comment about the missing `( )`
- [ ] Task 2: `newLine` with one template literal, `true`, and the "why no `( )`" answer
- [ ] Task 3: the 3 lines, with expressions inside `${}`
- [ ] Task 4: the multi-line ticket, no extra spaces
- [ ] Task 5: `ticket === ticketOld` is `true`
- [ ] Task 6: the page shows the sentence and the ticket
- [ ] Rules: no `+` in Tasks 2–4, no typed results

## Bonus (optional)

Change `seats` to `1`. The sentence says `bought 1 tickets`. Fix it so it says `1 ticket` and `3 tickets`, using a ternary inside `${}` (§21). Why can't you put an `if` there? (§20)

## Hints

<details><summary>Task 1</summary>

Without `( )`, the line is read left to right: first `'Yassine, ' + 2027` makes a string, then JavaScript tries `'Yassine, 2027' - 2001`. What is a string minus a number, when the string is not a number?

</details>

<details><summary>Task 2</summary>

Everything inside `${ }` is computed first, as one expression, then put in the string.

</details>

<details><summary>Task 3</summary>

`artist.toUpperCase()` is a method call, so it's an expression too ([S09 §21](../../../md/JS_S09.md#21-strings--part-2)).

</details>

<details><summary>Task 4</summary>

If your code is indented, the indentation goes **into** the string. Start the lines at the very left of the file, even inside the backticks.

</details>

<details><summary>Task 5</summary>

Each new line in `ticket` is one `\n` in `ticketOld`. There is no `\n` after the last dashed line.

</details>
