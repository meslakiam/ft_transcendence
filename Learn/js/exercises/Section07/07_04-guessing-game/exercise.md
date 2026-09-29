# 07.04 — Project 1 patterns: Guess the price

> **Main topic:** the patterns of *Guess My Number*: state in JS variables, a random secret, one click handler with guard clauses, win / lose / hints, a best score, and a reset — [JS_S07.md §4](../../../md/JS_S07.md#4-project-1--guess-my-number)
> **Also uses:** `style` for the win / lose color (S07 §5), `displayMessage` (S07 §6), objects in an array (S03 §8, §11), `Math.abs` (explained in Task 4)
> **Time:** ~70 min · **Run:** open `index.html` in Chrome → page (+ console for the secret)

## Goal

A shop game shows a random product, and you guess its price in dirhams. You get hints ("higher", "lower", "close!"), a limited number of attempts, and a score that depends on how fast you found it. You build it with the exact structure of the course project, but for a new game, so you have to think about every line: the state, the guard clauses, the order of the checks, and the reset.

## Revise first (10 min)

- [S07 §4 Project 1](../../../md/JS_S07.md#4-project-1--guess-my-number): the whole code, "state lives in JS, not in the DOM", and the guard clauses note.
- [S07 §5](../../../md/JS_S07.md#5-manipulating-css-styles) and [§6](../../../md/JS_S07.md#6-refactoring-dry): `style.backgroundColor` and `displayMessage`.

## Starting point

- `index.html`: the game: `.btn-again`, `.product-emoji`, `.product-name`, `.price`, `.message`, the input `#guess`, `.btn-check`, `.attempts` and `.best`. It loads `script.js` with `defer`.
- `script.js`: `'use strict';`, the `products` array (name, emoji, price), 3 constants, and one `// TODO Task N` marker per task.
- `style.css`: finished. The page background comes from the CSS (`#222`).

**The rules of the game:**
- a round picks one random product; you have `MAX_ATTEMPTS` guesses
- right price → you win, and your score is `attemptsLeft × POINTS_PER_ATTEMPT`
- wrong price → you lose 1 attempt and get a hint; at 0 attempts, the game is over
- after a win or a game over, **Check** does nothing until a new round

## Tasks

### Task 1 — State and a new round

1. Declare the state with `let`: `product` (the secret product object), `attemptsLeft`, `bestScore` (starts at `0`), `playing`.
2. Write `newRound()`. It:
   - picks a **random** product from `products` (any index from `0` to `length − 1`)
   - resets the state (`attemptsLeft`, `playing`)
   - logs the secret for testing: `🤫 Smart watch: 899 DH`
   - resets the page: the emoji and the name of the product, `??? DH` in `.price`, the attempts, an empty input, `Guess the price!` in `.message`, and the background back to the CSS color
3. Call it when the page loads, and when `.btn-again` is clicked.

`bestScore` is **not** reset by a new round.

### Task 2 — `displayMessage`

Write `displayMessage(message)`, which writes into `.message`. From now on, no other line writes `.message` directly.

### Task 3 — Check: invalid input and the win

Add the click handler of `.btn-check`. Use **guard clauses** (an `if` that `return`s early) in this order:

1. the game is not playing → do nothing
2. no number typed (empty or `0`) → `⛔️ Enter a price!`, and you don't lose an attempt
3. the right price → you win:
   - message `🎉 Exactly! Smart watch costs 899 DH`
   - `.price` shows the real price
   - the background becomes green `#2e8b57` (inline style)
   - compute the score; if it beats `bestScore`, update it and `.best`
   - stop the game (`playing`)

### Task 4 — Wrong guess: hints and game over

After the win check, the guess is wrong:
1. remove 1 attempt, and show it in `.attempts`
2. if there are no attempts left: `💥 Game over! It was 899 DH`, show the price, red background `#b33a3a`, and stop the game
3. else show a hint. A guess is **close** when it's at most `CLOSE_RANGE` DH away from the price (above or below). `Math.abs(x)` gives a number without its sign: `Math.abs(-29)` → `29`, `Math.abs(21)` → `21`, so it measures a distance in both directions.

| Guess is… | Far | Close |
|---|---|---|
| below the price | `📈 Higher!` | `🔥 Close! A bit higher` |
| above the price | `📉 Lower!` | `🔥 Close! A bit lower` |

Merge the 2 "below / above" branches with ternaries, like the lesson merged "too high / too low".

### Task 5 — Test it like a player

**Testing tip:** in `newRound`, temporarily replace the random index with `2`, so the product is always the Smart watch (899 DH). Play the 2 games of the **Expected result**. Then put the random index back.

Answer in a comment: why does the handler read `attemptsLeft` from the variable, and never from the text of `.attempts`?

## Rules

- The state lives in the 4 variables. The page only **shows** it: never read the score, the attempts or the price back from the page.
- One click handler for `.btn-check`, with guard clauses (early `return`s), not deep nested `if`s.
- `newRound` is used both on page load and by the button (no copy of its code).
- The numbers `6`, `50`, `10` are never typed: use the constants.
- Background colors are inline styles (`style.backgroundColor`), reset with `''`.

## Expected result

**Game 1** (Smart watch, 899 DH):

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

**New product**, then **Game 2** (Smart watch again): `100`, `200`, `300`, `1000`, `400`, `310` → the last one shows `💥 Game over! It was 899 DH`, the price, a red page, 0 attempts, and the best score stays `20`.

**New product** again: the page is dark again, 6 attempts, `??? DH`, best `20`.

## Done when

- [ ] Task 1: the state, `newRound` on load and on the button, the secret in the console
- [ ] Task 2: `displayMessage` is the only writer of `.message`
- [ ] Task 3: guard clauses in the right order, and the win
- [ ] Task 4: hints with close / far, and the game over
- [ ] Task 5: both games give the expected result, and the "why the variable" answer
- [ ] Rules: state in JS, no typed numbers, one handler

## Bonus (optional)

Press **Enter** in `#guess` to check, and **Escape** anywhere to start a new round (S07 §9). Don't copy the handler: give it a name and use it in 2 places.

## Hints

<details><summary>Task 1</summary>

`products[Math.trunc(Math.random() * products.length)]`. To go back to the CSS background: `document.querySelector('body').style.backgroundColor = '';`

</details>

<details><summary>Task 3</summary>

`if (!playing) return;` at the very top. `if (!guess) return displayMessage('⛔️ Enter a price!');` works too: `return` stops the function, and the value doesn't matter to the browser.

</details>

<details><summary>Task 4</summary>

`Math.abs(guess - product.price) <= CLOSE_RANGE` is `true` when the guess is close, from either side. Then: `guess < product.price ? (close ? … : …) : (close ? … : …)`, or 2 small ternaries inside an `if / else`.

</details>

<details><summary>Task 5</summary>

If the page and the variable ever disagree, which one is right? Reading from the page also gives you a string. See "state lives in JS" in [§4](../../../md/JS_S07.md#4-project-1--guess-my-number).

</details>
