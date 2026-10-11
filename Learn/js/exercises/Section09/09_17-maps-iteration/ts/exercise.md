# 09.17 TS — Looping Over a Mixed Map: Morocco quiz, typed

> **TS part of:** [09.17 — Maps: Iteration](../exercise.md) (the same quiz and café menu; do the JS part first)
> **Main topic:** `new Map([...pairs])` infers `K` and `V` from the pairs, so the quiz's mixed pairs don't compile until you set both types at `new`; then every key and value you read is a **union**, and `typeof` checks narrow it: in the loop, before returning a message, before writing to the page; a Map made from `Object.entries` is a clean `Map<string, number>` — [TS_S08.md §6](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters), [TS_S04.md §6](../../../../../ts/md/TS_S04.md#the-type-guard)
> **Also uses:** literal & union types (TS_S02 §5, §8), return types (TS_S02 §10), typed DOM selection (TS_S15 §5), tuples (TS_S02 §6)
> **Time:** ~50 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You build the Morocco quiz again: one Map with the question, the answers, the correct answer and the 2 messages. The one-statement Map of the JS part doesn't compile: TypeScript reads the types from the pairs, and these pairs don't agree. With explicit key and value types it compiles, and a misspelled key like `'corect'` is caught. Then each value you take out is a union, and you narrow it with `typeof` before you use it, also in the click handlers that build the page. You train working with union types coming out of a collection.

## Revise first (10 min)

- [TS_S08 §6 Multiple generic parameters](../../../../../ts/md/TS_S08.md#6-working-with-multiple-generic-parameters).
- [TS_S04 §6 The type guard](../../../../../ts/md/TS_S04.md#the-type-guard): `typeof` + narrowing.
- [TS_S02 §8 Literal types](../../../../../ts/md/TS_S02.md#literal-types).
- [JS S09 §17 Maps: Iteration](../../../../md/JS_S09.md#17-maps-iteration).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `prices` object of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the quiz page (`../style.css`): an empty `.question`, an empty `.answers` container and `.result`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_17-maps-iteration/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Build the quiz Map

1. Like the JS part, create `quiz` in one statement from the 7 pairs, **without** types. Run `tsc`: write the error (and how many times it shows). Hover over `quiz`: which types did TypeScript pick, and from where?
2. Create the 2 types: `QuizKey` (the 2 string keys as literal types, plus `number` and `boolean`) and `QuizValue` (`string` or `number`). Set them at `new`. Run `tsc`.
3. Write `quiz.get('corect')` once: write the error. Without `QuizKey` (with `string` keys), would it have compiled?

### Task 2 — Loop over the Map

Log the question, then loop with `for (const [key, value] of quiz)` and keep the number keys, like the JS part. Hover over `key` in the loop head, then inside `if (typeof key === 'number')`:

```
Which city is called the Red City?
Answer 1: Fès
Answer 2: Marrakech
Answer 3: Chefchaouen
```

### Task 3 — The boolean trick, in a typed function

Write `checkAnswer(answer: number): string` with the boolean trick. First `return quiz.get(quiz.get('correct') === answer);`: write the error. Store the message in a constant and narrow it with `typeof` (any other case returns `'No message'`):

```
2 → Correct 🎉
3 → Try again!
```

### Task 4 — Object → Map → arrays

1. Turn `prices` into `menu` with `Object.entries`, and hover over `menu`. Write `menu.get('cofee')` once: does it compile? What does it give?

```
Menu: 3 drinks · coffee: 15 DH
```

2. The aligned menu, the quiz as arrays (hover over `[...quiz]`), and the sum of `menu.values()`, like the JS part:

```
tea..... 12 DH
coffee.. 15 DH
juice... 18 DH
Entries: 7 · keys: question, 1, 2, 3, correct, true, false
One of each: 45 DH
```

### Task 5 — Build the page from the Map

1. Select `.question`, `.answers` and `.result` with their element types, and check them for `null`.
2. Write the question into `.question`: `quiz.get('question')` is a union: narrow it first.
3. Like the JS part, create one `<button class="answer">` per number key, with a click listener that writes `checkAnswer(key)` into `.result`. Hover over `document.createElement('button')`, and over `key` inside the listener: is it still narrowed?

Click **2. Marrakech** → `Correct 🎉`. Click **1. Fès** → `Try again!`.

## Rules

- No `any`, no `as`, no `!`.
- Everything about the quiz comes from the Map. Task 3 and 5: the boolean trick, no `if` / ternary to choose the message (a `typeof` check on the value is fine).
- The buttons are created from the Map, not written in the HTML.

## Expected result

`tsc` prints nothing. **Console:**

```
Which city is called the Red City?
Answer 1: Fès
Answer 2: Marrakech
Answer 3: Chefchaouen
2 → Correct 🎉
3 → Try again!
Menu: 3 drinks · coffee: 15 DH
tea..... 12 DH
coffee.. 15 DH
juice... 18 DH
Entries: 7 · keys: question, 1, 2, 3, correct, true, false
One of each: 45 DH
```

**Page:** the question, 3 answer buttons (`1. Fès`, `2. Marrakech`, `3. Chefchaouen`), and the right message under them after each click.

## Done when

- [ ] Task 1: the "no overload" error, `QuizKey` & `QuizValue`, the `'corect'` error
- [ ] Task 2: the loop, and `key` narrowed by `typeof`
- [ ] Task 3: `checkAnswer` returns a narrowed `string`
- [ ] Task 4: `Map<string, number>`, the `'cofee'` test, map → arrays, the sum
- [ ] Task 5: typed elements, the narrowed question, the buttons
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, store 3 questions in an array of quiz Maps: create `type Quiz = Map<QuizKey, QuizValue>;` and `const quizzes: Quiz[] = [...]`. Show one at a time with a **Next** button, then the score: `2 / 3`.

## Hints

<details><summary>Task 1</summary>

TypeScript reads `K` and `V` from the pairs, and the first pair says `string` and `string`. A number key or a boolean key then doesn't fit, so no way of calling `new Map` matches. Set both yourself: `new Map<QuizKey, QuizValue>([...])`.

</details>

<details><summary>Task 3</summary>

`get` returns `QuizValue | undefined`: a `string`, a `number` or `undefined`. A function that promises a `string` must check first: `typeof message === 'string'`.

</details>

<details><summary>Task 5</summary>

`key` is a `const` of one round of the loop, narrowed by the `typeof` check, and the listener is created after the check: TypeScript keeps the narrowed type inside it.

</details>
