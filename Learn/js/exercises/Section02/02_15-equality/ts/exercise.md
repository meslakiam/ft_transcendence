# 02.15 TS — Comparisons That Can't Be True: Quiz night, typed

> **TS part of:** [02.15 — Equality `==` vs `===`](../exercise.md) (the same 3 questions)
> **Main topic:** TypeScript refuses a comparison between types that never overlap, `prompt()` returns `string | null`, and the questions become a **discriminated union** — [TS_S07.md §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing)
> **Also uses:** literal types (TS_S02 §8), arrays of a custom type (TS_S04), return types (TS_S02 §10), `reduce` (JS S11 §11), `trim` / `toLowerCase` (JS S09 §21), `classList.toggle` (JS S07 §8)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → click **Start quiz** → popups + console + page

## Goal

In the JS part, the first version of the quiz never accepted the right answer (`'7' === 7`), and Cancel needed a special check. In TypeScript, a comparison between a string and a number is a compile error, even with `==`. And `prompt()` is typed `string | null`, so the compiler makes you handle Cancel before you call a string method. Then you turn the 3 hard-coded questions into **data**: one array of typed questions, number questions and text questions, checked by one function. You train how types catch equality bugs, and how a discriminated union lets one function handle 2 kinds of data.

## Revise first (10 min)

- [JS S02 §15 Equality](../../../../md/JS_S02.md#15-equality--vs-): `prompt` always returns a string (or `null`).
- [TS_S07 §4 Discriminated Unions](../../../../../ts/md/TS_S07.md#4-discriminated-unions): a shared `kind` property, and the `TS2367` note.
- [TS_S02 §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing): narrowing `null` away.
- [TS_S02 §10 Return types](../../../../../ts/md/TS_S02.md#return-value-types).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: a list of 10 comparisons to predict (Task 1), and one `// TODO Task N` marker per task.
- `index.html`: the quiz page of the JS part (`../style.css`): `.btn-start` and `.score`. It loads `dist/app.js`.
- `../style.css` has `.perfect`: the score in gold.

**The 3 questions** (the same as the JS part):

| `kind` | `text` (for `prompt`) | `answer` | `points` |
|---|---|---|---|
| `'number'` | `How many continents are there?` | `7` | 1 |
| `'number'` | `In which year did ES6 come out?` | `2015` | 2 |
| `'text'` | `Which keyword should you use by default: let, const or var?` | `'const'` | 1 |

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_15-equality/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Which comparisons compile?

1. **Before** you run anything, write ✅ (compiles) or ❌ (error) after each of the 10 comparisons.
2. Log the 10, one `console.log` each, and run `tsc`. Write the error code next to each ❌.
3. Write the rule in a comment: when does TypeScript refuse `==` or `===`? Which 2 comparisons still compile, and why?
4. Delete the 10 lines.

### Task 2 — `prompt` and Cancel

1. Write `const answer = prompt('How many continents are there?');` and hover over `answer`. Write its type.
2. Log `answer.trim()` and run `tsc`. Write the error, then delete the line.
3. Log `Number(answer)` and reload. Click **Cancel**: what does it print? Does `tsc` warn you? Write why, then delete the 2 lines.

### Task 3 — The questions as data

1. Create `NumberQuestion` (`kind: 'number'`, `text`, `answer` a number, `points`), `TextQuestion` (`kind: 'text'`, `text`, `answer` a string, `points`), and `type Question = NumberQuestion | TextQuestion;`.
2. Create `const questions: Question[]` with the 3 questions of the table.
3. Write `isCorrect(q: Question, answer: string): boolean`:
   - a number question: convert the answer with `Number()`, then compare with `===`
   - a text question: `trim()` and `toLowerCase()` the answer, then compare with `===`
4. Break it twice on purpose, one at a time. Write each error, then undo:
   - in the number branch, compare `answer === q.answer` without converting
   - before any check on `kind`, call `q.answer.toLowerCase()`

### Task 4 — Run the quiz

1. Write `runQuiz(list: Question[]): number`. For each question it calls `prompt(q.text)`, then logs one line, and in the end it returns the score:
   - Cancel → `❌ Skipped.`
   - right → `✅ Correct! +1 point` (or `+2 points`) and adds the points
   - wrong → `❌ Wrong. The answer is <answer>.`
2. Compute `maxScore`, the sum of all the points, with `reduce`.
3. On a click on `.btn-start`: run the quiz, log `Score: <score> / <maxScore>`, show the same text in `.score`, and give it `.perfect` only when the score is the maximum.

## Rules

- No `any`, no `as`, no `!` on the answer.
- No `==` and no `!=` after Task 1.
- Check Cancel (`null`) **before** you use the answer.
- The questions live only in the `questions` array: no question text or answer in `runQuiz` or `isCorrect`.
- `maxScore` is computed, not typed.

## Expected result

`tsc` prints nothing.

| Answers typed | Console | Page |
|---|---|---|
| `7`, `2015`, ` Const ` | `✅ Correct! +1 point` · `✅ Correct! +2 points` · `✅ Correct! +1 point` · `Score: 4 / 4` | `Score: 4 / 4` in gold |
| `6`, `2009`, `var` | `❌ Wrong. The answer is 7.` · `❌ Wrong. The answer is 2015.` · `❌ Wrong. The answer is const.` · `Score: 0 / 4` | `Score: 0 / 4` |
| `7`, *Cancel*, ` CONST` | `✅ Correct! +1 point` · `❌ Skipped.` · `✅ Correct! +1 point` · `Score: 2 / 4` | `Score: 2 / 4` |

Each `·` is a new console line. Run 1 then run 2 on the same page: the gold color goes away.

## Done when

- [ ] Task 1: 10 predictions written first, the error codes, and the rule
- [ ] Task 2: the type of `answer`, the `.trim()` error, and the Cancel answer
- [ ] Task 3: the 3 types, the `questions` array, `isCorrect`, and the 2 errors
- [ ] Task 4: `runQuiz`, `maxScore`, and the 3 runs of the table
- [ ] Rules: no `==`, Cancel checked first, the questions only in the array

## Bonus (optional)

Add a **third** kind, `ChoiceQuestion`: `kind: 'choice'`, `text`, `options: string[]`, `answer` (the number of the right option, starting at 1) and `points`. Add it to the union, and add a 4th question: `Which one is not a primitive type?` with the options `string`, `object`, `boolean`, answer `2`. Run `tsc` **before** you change `isCorrect`: 0 errors. But type `2` in the quiz: it says wrong. Why didn't TypeScript catch it? (After the `'number'` check, what is the type of `q.answer`, and can a string be equal to it?) Then give `'choice'` its own check in `isCorrect`.

## Hints

<details><summary>Task 1</summary>

`TS2367` means: the 2 types never overlap, so the comparison can never be `true` (with `===`), and with `==` it would rely on coercion. `null` and `undefined` are special: `==` treats them as equal. `NaN` is never equal to anything, even itself (`TS2845`).

</details>

<details><summary>Task 2</summary>

`prompt` gives `null` when the user clicks Cancel. `Number()` accepts any value, so `tsc` is happy: `Number(null)` is `0`. That's why the `null` check comes first.

</details>

<details><summary>Task 3</summary>

`if (q.kind === 'number') { … }`: inside, `q.answer` is a `number`. After that `if` (with its `return`), `q` is a `TextQuestion` and `q.answer` is a `string` ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions)). Before the check, `q.answer` is `string | number`.

</details>

<details><summary>Task 4</summary>

`let score = 0;` **inside** `runQuiz`, so every click starts from 0. `if (raw === null) … else if (isCorrect(q, raw)) … else …`: in the `else if`, `raw` is already a `string`. The `s` of `points`: a ternary on `q.points === 1`.

</details>
