# 09.17 — Maps: Iteration: Morocco quiz

> **Main topic:** creating a Map from an array of `[key, value]` pairs, turning an object into a Map with `Object.entries`, looping over a Map with `for-of` and destructuring, and turning a Map back into arrays (`[...map]`, `.keys()`, `.values()`) — [JS_S09.md §17](../../../md/JS_S09.md#17-maps-iteration)
> **Also uses:** Map basics (S09 §16), `padEnd` (S09 §22), `createElement` / `append` (S13 §2), click events (S07 §3)
> **Time:** ~50 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A quiz question with its answers, the correct answer and the 2 result messages all live in **one** Map. You print it by looping over the Map, check answers with the boolean-key trick, convert a café menu object into a Map, and then build the quiz on the page straight from the Map.

## Revise first (10 min)

- [S09 §17 Maps: Iteration](../../../md/JS_S09.md#17-maps-iteration): `new Map([...])`, `new Map(Object.entries(...))`, the loop, the answer check, map → array.

## Starting point

- `index.html`: an empty `.question`, an empty `.answers` container and a `.result` paragraph. It loads `script.js` with `defer`.
- `script.js`: a `prices` object and one `// TODO Task N` marker per task.
- `style.css`: finished. It styles `button.answer` (you create them in Task 5).

## Tasks

### Task 1 — Build the quiz Map

Create `quiz` in **one** statement, with the array-of-pairs syntax:

| Key | Value |
|---|---|
| `'question'` | `'Which city is called the Red City?'` |
| `1` | `'Fès'` |
| `2` | `'Marrakech'` |
| `3` | `'Chefchaouen'` |
| `'correct'` | `2` |
| `true` | `'Correct 🎉'` |
| `false` | `'Try again!'` |

### Task 2 — Loop over the Map

Log the question, then loop over `quiz` with `for (const [key, value] of quiz)` and log only the entries whose key is a **number**:

```
Which city is called the Red City?
Answer 1: Fès
Answer 2: Marrakech
Answer 3: Chefchaouen
```

### Task 3 — The boolean trick

For the answers `2` and `3`, compare them with the correct answer and use the **result** as the key:

```
2 → Correct 🎉
3 → Try again!
```

### Task 4 — Object → Map → arrays

1. Turn `prices` into a Map `menu` with `Object.entries`. Log its size and one price:

```
Menu: 3 drinks · coffee: 15 DH
```

2. Loop over `menu` and print an aligned menu with `padEnd(8, '.')`:

```
tea..... 12 DH
coffee.. 15 DH
juice... 18 DH
```

3. Turn `quiz` into arrays: log how many entries `[...quiz]` has, and its keys joined:

```
Entries: 7 · keys: question, 1, 2, 3, correct, true, false
```

4. Add up `menu.values()` in a `for-of`:

```
One of each: 45 DH
```

### Task 5 — Build the page from the Map

1. Write the question into `.question`.
2. Loop over `quiz`: for each **number** key, create a `<button class="answer">` with the text `<key>. <answer>` (`document.createElement`, `textContent`, `classList.add`, `append` to `.answers`).
3. In the same loop, give each button a click listener: it writes `quiz.get(quiz.get('correct') === key)` into `.result`.

Click **2. Marrakech** → `Correct 🎉`. Click **1. Fès** → `Try again!`.

## Rules

- Everything about the quiz comes from the Map: no typed answers or messages outside the Map.
- Task 3 and 5: the boolean trick, no `if` / ternary for the message.
- Task 5: the buttons are created from the Map, not written in the HTML.

## Expected result

**Console:**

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

- [ ] Task 1: a Map from pairs, in one statement
- [ ] Task 2: `for-of` with destructuring, number keys only
- [ ] Task 3: the boolean key
- [ ] Task 4: object → Map, an aligned loop, map → arrays, a sum of values
- [ ] Task 5: the page built from the Map

## Bonus (optional)

Store **3** questions: an array of 3 quiz Maps. Show one at a time, and a **Next** button that moves to the next question. At the end, show the score: `2 / 3`.

## Hints

<details><summary>Task 2</summary>

`typeof key === 'number'` keeps `1`, `2`, `3`.

</details>

<details><summary>Task 4</summary>

`new Map(Object.entries(prices))`: `Object.entries` already gives `[key, value]` pairs, exactly what `new Map` needs. `[...quiz.keys()]` spreads the keys iterator into an array.

</details>

<details><summary>Task 5</summary>

`const btn = document.createElement('button'); btn.textContent = …; btn.classList.add('answer'); answersEl.append(btn);` ([S13 §2](../../../md/JS_S13.md#2-selecting-creating--deleting-elements)). Inside the loop, `key` is a `const` of this iteration, so each listener remembers its own key.

</details>
