# 08.05 — Scoping in Practice: Report card scopes

> **Main topic:** scoping rules in real code: lookup up the chain, shadowing with the same name, `var` leaking out of a block, block-scoped functions in strict mode, reassigning an outer variable, and "the variable must exist when the function is **called**" — [JS_S08.md §5](../../../md/JS_S08.md#5-scoping-in-practice)
> **Also uses:** scope chain (S08 §4), TDZ (S08 §6), template literals (S02 §10)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

You write a report-card function whose inner function uses every scoping rule of the lesson on purpose. Before each run, you predict the output. Then you break each rule once, read the error, and put it back. The shape is the lesson's `calcAge` / `printAge`, the data is new, and you write the code yourself.

## Revise first (10 min)

- [S08 §5 Scoping in Practice](../../../md/JS_S08.md#5-scoping-in-practice): the code and the 4 lessons under it.

## Starting point

- `script.js`: `'use strict';` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The function

Write `gradeReport(name, scores)` (a declaration). `scores` is an array of 3 grades out of 20.

1. `const average` = the average of the 3 grades.
2. Inside it, write `printResult()` (a declaration), which:
   - creates `let output` = `'<name>: average <average> (<school>)'` and logs it (`school` is a **global** constant you declare in Task 2)
   - **if** the average is at least 16:
     - `var honors = true;`
     - `const name = 'Top student';` (same name as the parameter!)
     - `output = 'Excellent work!';` (no keyword)
     - `const str` = `'🏅 <name>!'`, and log it
     - a function **declaration** `badge(stars)` that returns `'⭐ x<stars>'`, and log `badge(3)`
   - after the `if`: log `honors`, then log `output`
3. `gradeReport` calls `printResult()`, then returns `average`.

### Task 2 — Predict, then run

**Below** the function, declare `const school = 'Lycée Ibn Sina';`, then call `gradeReport('Sara', [17, 16, 18])` and `gradeReport('Omar', [12, 14, 10])`.

Before running, write in a comment the lines you expect for each call. Then run and compare:

```
Sara: average 17 (Lycée Ibn Sina)
🏅 Top student!
⭐ x3
true
Excellent work!
Omar: average 12 (Lycée Ibn Sina)
undefined
Omar: average 12 (Lycée Ibn Sina)
```

Answer in comments:
1. Sara's first line says `Sara`, the medal line says `Top student`. Two variables called `name`: where does each one live?
2. Why does Omar's run log `undefined`, and not an error, for `honors`?
3. `output = 'Excellent work!'` has no keyword. Which variable did it change?

### Task 3 — Block scope tests

Inside `printResult`, **after** the `if`, add each line **alone**, run, write the error, and remove it:
1. `console.log(str);`
2. `console.log(badge(1));`

Why is `badge` not visible there, when `honors` is? (Hint: strict mode.)

### Task 4 — "Exists when called", not "when written"

1. `printResult` reads `school`, which is declared **after** the function in the file. It works. Explain why in a comment.
2. Now move `const school = …` **below** the 2 calls. Run: write the error, and why it's different from a "not defined" error. Move it back.
3. After the calls, log `average` at the global level. Write the error, then remove the line.

### Task 5 — `var` in a loop

Write `countPasses(scores)`: a `for` loop over the scores with `var i` in the header (the body can stay empty), then **after** the loop, log `` `i after the loop: ${i}` ``. Call it with Sara's scores:

```
i after the loop: 3
```

Change `var` to `let` and run: write the error. Put `var` back and answer: why is `var` in a loop header a trap?

## Rules

- Write the code yourself from the description: don't copy the lesson's code.
- The final file runs with no error and prints the 8 lines of Task 2 + the line of Task 5.
- Every prediction is written **before** you run.

## Expected result

```
Sara: average 17 (Lycée Ibn Sina)
🏅 Top student!
⭐ x3
true
Excellent work!
Omar: average 12 (Lycée Ibn Sina)
undefined
Omar: average 12 (Lycée Ibn Sina)
i after the loop: 3
```

The errors you wrote down: `str is not defined`, `badge is not defined`, `Cannot access 'school' before initialization`, `average is not defined`, `i is not defined`.

## Done when

- [ ] Task 1: `gradeReport` and `printResult` as described
- [ ] Task 2: predictions first, then the 8 lines, and the 3 answers
- [ ] Task 3: 2 block-scope errors, and why `badge` is hidden
- [ ] Task 4: "exists when called", the TDZ error, and `average` not visible outside
- [ ] Task 5: `var` leaks out of the loop, `let` doesn't

## Bonus (optional)

Remove `'use strict';` for a moment and add `console.log(badge(1));` after the `if` again. Run with Sara, then with Omar. Explain both results (sloppy mode lets block functions leak to the function scope, but only after the block ran). Put `'use strict';` back.

## Hints

<details><summary>Task 2</summary>

`const name` inside the `if` is a **new** variable in the block: it shadows the parameter only inside that block. `var honors` is hoisted to the top of `printResult` with the value `undefined`, even when the `if` doesn't run.

</details>

<details><summary>Task 3</summary>

`const` and `let` are block scoped. In strict mode, a function **declared inside a block** is block scoped too ([S08 §4](../../../md/JS_S08.md#4-scope--the-scope-chain), the table).

</details>

<details><summary>Task 4</summary>

The engine looks `school` up when the line **runs**, not when it's written. If the call happens before the `const` line has run, `school` is in its TDZ ([S08 §6](../../../md/JS_S08.md#6-hoisting--the-tdz)).

</details>
