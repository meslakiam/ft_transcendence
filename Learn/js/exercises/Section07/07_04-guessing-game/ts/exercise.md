# 07.04 TS — Typed Game State: Guess the price, typed

> **TS part of:** [07.04 — Project 1 patterns](../exercise.md) (the same price game; do the JS part first)
> **Main topic:** typing the **state** of a small app: a `Product` type for the data, state variables declared with a type and no value, guard clauses that narrow, and helpers whose parameters only accept valid values — [TS_S02.md §2](../../../../../ts/md/TS_S02.md#type-assignment-type-annotation), [TS_S02.md §9](../../../../../ts/md/TS_S02.md#object-type-aliases), [TS_S02.md §8](../../../../../ts/md/TS_S02.md#literal-types)
> **Also uses:** typed DOM elements (TS_S15 §5), extra properties (TS_S06 §11), `void` (TS_S02 §10), "state lives in JS" (JS S07 §4), `Math.abs` (JS S12 §2)
> **Time:** ~70 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page (+ console for the secret)

## Goal

You build the "guess the price" game of the JS part again, the course's Project 1 structure, with types. The products get a type, so a misspelled key is caught. The state variables are declared with their types before they get a value, and TypeScript tells you exactly where it can and can't follow them. The 2 small helpers, `displayMessage` and `setBackground`, only accept a message and one of 3 round results. You train giving an app's state a clear shape before you write its logic.

## Revise first (10 min)

- [TS_S02 §2 Type assignment](../../../../../ts/md/TS_S02.md#type-assignment-type-annotation): "no initial value → set the type".
- [TS_S02 §9 Object type aliases](../../../../../ts/md/TS_S02.md#object-type-aliases) and [§8 Literal types](../../../../../ts/md/TS_S02.md#literal-types).
- [TS_S06 §11 Interfaces as Object Types](../../../../../ts/md/TS_S06.md#11-interfaces-as-object-types): the note about extra properties.
- [JS S07 §4 Project 1](../../../../md/JS_S07.md#4-project-1--guess-my-number): state in JS, guard clauses.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the `products` array (no type yet), the 3 constants, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the game of the JS part (`../style.css`): `.btn-again`, `.product-emoji`, `.product-name`, `.price`, `.message` (all `<p>` except the button), `input#guess`, `.btn-check`, `.attempts` and `.best` (`<span>`). It loads `dist/app.js`.

**The rules of the game** are the same as the JS part: `MAX_ATTEMPTS` guesses; the right price wins `attemptsLeft × POINTS_PER_ATTEMPT` points; a wrong price costs 1 attempt and gives a hint; after a win or a game over, **Check** does nothing until a new round.

## Compile and run

```bash
cd Learn/js/exercises/Section07/07_04-guessing-game/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Typed data, typed state, a new round

1. Create `type Product` (`name`, `emoji`, `price`) and give `products` the type `Product[]`. Change one `price` key to `prise` once: write the error, then undo.
2. Declare the state with a type and **no** value: `product` (a `Product`), `attemptsLeft` (a number), `playing` (a boolean). `bestScore` starts at `0`, with no type annotation (why not?).
3. Right after the declarations, add `console.log(attemptsLeft);` once: write the error, then delete it.
4. Select the elements with their real types and `!`. Write `newRound(): void` like the JS part: a random product, the state reset, the secret in the console (`🤫 Smart watch: 899 DH`), and the page reset (emoji, name, `??? DH`, attempts, empty input, `Guess the price!`, background back to the CSS color). Call it on load and on `.btn-again`.
5. Answer in a comment: your click handler (Task 3) will also read `attemptsLeft` and `product`. Why doesn't TypeScript give the same error there? What makes it safe anyway?

### Task 2 — `displayMessage`

Write `displayMessage(message: string): void`. From now on, no other line writes `.message`. Call `displayMessage(product.price)` once: write the error, then delete it.

### Task 3 — Check: invalid input and the win

1. Write `setBackground(result)`, where `result` is one of `'win'`, `'lose'` or `'reset'` (a literal union type `RoundEnd`): green `#2e8b57`, red `#b33a3a`, or `''` back to the CSS. Use it in `newRound`. Call `setBackground('won')` once: write the error.
2. Add the click handler of `.btn-check` with **guard clauses**, in the order of the JS part:
   - the game is not playing → do nothing
   - no number typed → `⛔️ Enter a price!`, no attempt lost
   - the right price → `🎉 Exactly! Smart watch costs 899 DH`, the real price in `.price`, `setBackground('win')`, the score (update `bestScore` and `.best` if it's better), stop the game

### Task 4 — Wrong guess: hints and game over

Like the JS part: remove 1 attempt and show it; at 0, `💥 Game over! It was 899 DH`, the price, `setBackground('lose')`, stop the game; else a hint (`📈 Higher!`, `📉 Lower!`, `🔥 Close! A bit higher`, `🔥 Close! A bit lower`, with `CLOSE_RANGE` and `Math.abs`), merged with ternaries.

Every number you write into the page goes through `String()` or a template literal: `textContent` only takes strings.

### Task 5 — Test it like a player

Use the testing tip of the JS part (index `2` → always the Smart watch), play the 2 games of the **Expected result**, then put the random index back. Answer the JS part's question in the Task 5 comment.

## Rules

- The state lives in the 4 variables, with their types. The page only **shows** it.
- One click handler for `.btn-check`, with guard clauses.
- `newRound` is used on load and by the button (no copy).
- The numbers `6`, `50`, `10` are never typed: use the constants.
- Background colors only through `setBackground`. No `any`.

## Expected result

`tsc` prints nothing. **Game 1** (Smart watch, 899 DH):

| You type | `.message` | Attempts | Best |
|---|---|---|---|
| *(page load)* | `Guess the price!` | 6 | 0 |
| *(empty)* | `⛔️ Enter a price!` | 6 | 0 |
| `500` | `📈 Higher!` | 5 | 0 |
| `1000` | `📉 Lower!` | 4 | 0 |
| `870` | `🔥 Close! A bit higher` | 3 | 0 |
| `920` | `🔥 Close! A bit lower` | 2 | 0 |
| `899` | `🎉 Exactly! Smart watch costs 899 DH` · price shown · green page | 2 | 20 |
| `899` again | nothing changes | 2 | 20 |

**New product**, then **Game 2** (Smart watch again): `100`, `200`, `300`, `1000`, `400`, `310` → `💥 Game over! It was 899 DH`, the price, a red page, 0 attempts, best `20`.

**New product** again: the page is dark again, 6 attempts, `??? DH`, best `20`.

## Done when

- [ ] Task 1: `Product`, the `prise` error, the typed state, the "used before being assigned" error, `newRound`, and the answer about the handler
- [ ] Task 2: `displayMessage`, and the number error
- [ ] Task 3: `setBackground` with a literal union, the `'won'` error, guard clauses, and the win
- [ ] Task 4: hints and game over, numbers turned into strings
- [ ] Task 5: both games give the expected result, and the "why the variable" answer
- [ ] Rules: typed state, no typed numbers, no `any`, `tsc` gives 0 errors

## Bonus (optional)

Group the state into **one** object: `type GameState = { product: Product; attemptsLeft: number; bestScore: number; playing: boolean };` and one `let state: GameState;`. `newRound` builds a new state object (keep the old `bestScore`). Which version is easier to reset? Which one shows you all the state in one hover?

## Hints

<details><summary>Task 1</summary>

`let attemptsLeft: number;` is a type with no value ([TS_S02 §2](../../../../../ts/md/TS_S02.md#type-assignment-type-annotation)). At the top level, TypeScript follows the code line by line, so it sees the variable read before any value. Inside a function, it doesn't know **when** the function will run: it trusts you. That's why `newRound()` must run on load, before any click.

</details>

<details><summary>Task 3</summary>

`type RoundEnd = 'win' | 'lose' | 'reset';` and `const setBackground = (result: RoundEnd): void => { … };`. Inside, an `if / else if` or a ternary picks the color. `document.body.style.backgroundColor` takes a string: `''` gives control back to the CSS file.

</details>

<details><summary>Task 4</summary>

`Math.abs(guess - product.price) <= CLOSE_RANGE` is `true` when the guess is close, from either side. `attemptsEl.textContent = String(attemptsLeft);`.

</details>
