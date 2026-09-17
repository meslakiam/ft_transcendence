# JS Section 07 — JavaScript in the Browser: DOM & Events (Quick Revision)

> Sources: my `Section 07` code (GuessMyNumber, modelWindow), instructor's `05-Guess-My-Number`, `06-Modal`, `07-Pig-Game`, `theory-lectures-v2.3.pdf`.

---

## Table of Contents

1. [What is the DOM?](#1-what-is-the-dom)
2. [Selecting & Manipulating Elements](#2-selecting--manipulating-elements)
3. [Handling Click Events](#3-handling-click-events)
4. [Project 1 — Guess My Number](#4-project-1--guess-my-number)
5. [Manipulating CSS Styles](#5-manipulating-css-styles)
6. [Refactoring (DRY)](#6-refactoring-dry)
7. [Project 2 — Modal Window](#7-project-2--modal-window)
8. [Working with Classes](#8-working-with-classes)
9. [Keyboard Events](#9-keyboard-events)
10. [Project 3 — Pig Game](#10-project-3--pig-game)
11. [Cheat Sheet](#11-cheat-sheet)

---

## 1. What is the DOM?

**DOM = Document Object Model** → a structured representation of the HTML document. It lets JavaScript access HTML elements and styles to change them (text, attributes, CSS).

- The browser builds a **tree structure** of the HTML on page load.
- Every HTML element becomes a **node** (object) in the tree.
- `document` is a special object = the **entry point** to the DOM (e.g. `document.querySelector()`).

```
document
└── <html>
    ├── <head>
    │   └── <title>
    └── <body>
        ├── <header>
        │   └── <h1>, <p>, <button>, <div.number>
        └── <main>
            └── <section>...
```

⚠️ **The DOM is NOT part of JavaScript.** DOM methods (`querySelector`, `addEventListener`, ...) belong to the **Web APIs** — libraries the browser gives to JS. Other Web APIs: Timers, Fetch, ...

---

## 2. Selecting & Manipulating Elements

```js
// select ONE element by CSS selector (first match)
document.querySelector('.message');   // class
document.querySelector('#score--0');  // id
document.querySelector('body');       // tag

// select by id (no #)
document.getElementById('score--0');

// select ALL matches → NodeList (array-like, has .length and index)
document.querySelectorAll('.show-modal');
```

**Read / write content:**

```js
// textContent → for normal elements (p, div, span, h1 ...)
console.log(document.querySelector('.message').textContent); // "Start guessing..."
document.querySelector('.message').textContent = '🎉 Correct Number!';
document.querySelector('.number').textContent = 13;

// value → for input fields
document.querySelector('.guess').value = 23;
console.log(document.querySelector('.guess').value); // "23"  ← always a STRING
```

> Input `.value` is always a string → convert with `Number()` before comparing to numbers.

---

## 3. Handling Click Events

An **event** = something that happens on the page (click, keypress, mouse move ...). We **listen** for it and run a **handler** function.

```js
document.querySelector('.check').addEventListener('click', function () {
  const guess = Number(document.querySelector('.guess').value);
  console.log(guess, typeof guess);
});
```

- `addEventListener(eventName, handlerFunction)`
- The handler is a normal function **value** we pass in — we don't call it, the browser calls it when the event happens.
- Usually an anonymous function expression, but can be a named function: `btnNew.addEventListener('click', init);`

---

## 4. Project 1 — Guess My Number

**Game logic:** secret number 1–20, score starts at 20, each wrong guess −1, track highscore, "Again!" resets.

```js
'use strict';

let secretNumber = Math.trunc(Math.random() * 20) + 1; // int 1..20
let score = 20;
let highscore = 0;

const displayMessage = function (message) {
  document.querySelector('.message').textContent = message;
};

document.querySelector('.check').addEventListener('click', function () {
  const guess = Number(document.querySelector('.guess').value);

  // no input (0 or '' → falsy)
  if (!guess) {
    displayMessage('⛔️ No number!');

  // player wins
  } else if (guess === secretNumber) {
    displayMessage('🎉 Correct Number!');
    document.querySelector('.number').textContent = secretNumber;
    document.querySelector('body').style.backgroundColor = '#60b347';
    document.querySelector('.number').style.width = '30rem';

    if (score > highscore) {
      highscore = score;
      document.querySelector('.highscore').textContent = highscore;
    }

  // guess is wrong
  } else if (guess !== secretNumber) {
    if (score > 1) {
      displayMessage(guess > secretNumber ? '📈 Too high!' : '📉 Too low!');
      score--;
      document.querySelector('.score').textContent = score;
    } else {
      displayMessage('💥 You lost the game!');
      document.querySelector('.score').textContent = 0;
    }
  }
});

// Challenge #1: reset
document.querySelector('.again').addEventListener('click', function () {
  score = 20;
  secretNumber = Math.trunc(Math.random() * 20) + 1;

  displayMessage('Start guessing...');
  document.querySelector('.score').textContent = score;
  document.querySelector('.number').textContent = '?';
  document.querySelector('.guess').value = '';

  document.querySelector('body').style.backgroundColor = '#222';
  document.querySelector('.number').style.width = '15rem';
});
```

**Key idea — state lives in JS, not in the DOM:** keep `score` in a variable and update the DOM from it. Never read the score back from the page.

My version notes:
- I used early `return`s (guard clauses) instead of long `else if` chains — e.g. `if (score === 0) return;` at the top to stop after losing.
- ⚠️ `Math.trunc(Math.random() * 21)` gives `0..20` — the page says "between 1 and 20", so use `Math.trunc(Math.random() * 20) + 1`.

---

## 5. Manipulating CSS Styles

```js
document.querySelector('body').style.backgroundColor = '#60b347';
document.querySelector('.number').style.width = '30rem';
```

- CSS property names become **camelCase**: `background-color` → `backgroundColor`
- Values are always **strings with units**: `'30rem'`, not `30`
- These are **inline styles** (added to the element's `style` attribute) — they don't touch the CSS file

---

## 6. Refactoring (DRY)

When code repeats, move it into a function:

```js
// before (repeated 6 times)
document.querySelector('.message').textContent = '⛔️ No number!';

// after
const displayMessage = function (message) {
  document.querySelector('.message').textContent = message;
};
displayMessage('⛔️ No number!');
```

Also merge duplicated branches: "too high" and "too low" had the same code except the message → one branch with a ternary.

---

## 7. Project 2 — Modal Window

**HTML:**
```html
<button class="show-modal">Show modal 1</button>
<button class="show-modal">Show modal 2</button>
<button class="show-modal">Show modal 3</button>

<div class="modal hidden">
  <button class="close-modal">&times;</button>
  <h1>I'm a modal window 😍</h1>
  <p>...</p>
</div>
<div class="overlay hidden"></div>
```
**CSS:** `.hidden { display: none; }`

```js
'use strict';

// select once, store in variables (good practice)
const modal = document.querySelector('.modal');
const overlay = document.querySelector('.overlay');
const btnCloseModal = document.querySelector('.close-modal');
const btnsOpenModal = document.querySelectorAll('.show-modal'); // NodeList of 3

const openModal = function () {
  modal.classList.remove('hidden');
  overlay.classList.remove('hidden');
};

const closeModal = function () {
  modal.classList.add('hidden');
  overlay.classList.add('hidden');
};

// attach the same handler to every button
for (let i = 0; i < btnsOpenModal.length; i++)
  btnsOpenModal[i].addEventListener('click', openModal);

btnCloseModal.addEventListener('click', closeModal);
overlay.addEventListener('click', closeModal);

// keyboard: Escape closes (only if it's open)
document.addEventListener('keydown', function (e) {
  if (e.key === 'Escape' && !modal.classList.contains('hidden')) {
    closeModal();
  }
});
```

My version: a helper `addEvent(elements, func)` that loops over any list and attaches the handler — used for both the open buttons and `[closeModal, overlay]`.

---

## 8. Working with Classes

Changing classes is the **main way** to change styles from JS — the CSS stays in the CSS file.

```js
el.classList.add('hidden');
el.classList.remove('hidden');
el.classList.toggle('player--active'); // add if missing, remove if present
el.classList.contains('hidden');       // true / false
```

> Don't write `el.className = 'hidden'` — it **overwrites** all classes. `classList` keeps the others.

---

## 9. Keyboard Events

Keyboard events are **global** → listen on `document`.

| Event | Fires when |
|---|---|
| `keydown` | key is pressed (most used) |
| `keyup` | key is released |
| `keypress` | held down (repeats) — deprecated |

The handler receives an **event object** with the info about the event:

```js
document.addEventListener('keydown', function (e) {
  console.log(e);       // KeyboardEvent object
  console.log(e.key);   // 'Escape', 'Enter', 'a', ...
  if (e.key === 'Escape') closeModal();
});
```

---

## 10. Project 3 — Pig Game

**Rules:** roll dice → add to current score; roll a 1 → lose current, switch player; "Hold" → add current to total, switch player; first to 100 wins.

**HTML ids used:** `score--0`, `score--1`, `current--0`, `current--1`; classes `player--0`, `player--1`, `player--active`, `player--winner`, `dice`, `btn--new`, `btn--roll`, `btn--hold`.

```js
'use strict';

// 1. select elements
const player0El = document.querySelector('.player--0');
const player1El = document.querySelector('.player--1');
const score0El = document.querySelector('#score--0');
const score1El = document.getElementById('score--1');
const current0El = document.getElementById('current--0');
const current1El = document.getElementById('current--1');

const diceEl = document.querySelector('.dice');
const btnNew = document.querySelector('.btn--new');
const btnRoll = document.querySelector('.btn--roll');
const btnHold = document.querySelector('.btn--hold');

// 2. game state (declared here so init() can reset them)
let scores, currentScore, activePlayer, playing;

const init = function () {
  scores = [0, 0];      // total score of player 0 and 1
  currentScore = 0;
  activePlayer = 0;     // index into scores
  playing = true;       // state flag: game over → buttons do nothing

  score0El.textContent = 0;
  score1El.textContent = 0;
  current0El.textContent = 0;
  current1El.textContent = 0;

  diceEl.classList.add('hidden');
  player0El.classList.remove('player--winner');
  player1El.classList.remove('player--winner');
  player0El.classList.add('player--active');
  player1El.classList.remove('player--active');
};
init();

const switchPlayer = function () {
  document.getElementById(`current--${activePlayer}`).textContent = 0;
  currentScore = 0;
  activePlayer = activePlayer === 0 ? 1 : 0;
  player0El.classList.toggle('player--active');
  player1El.classList.toggle('player--active');
};

// 3. roll
btnRoll.addEventListener('click', function () {
  if (playing) {
    const dice = Math.trunc(Math.random() * 6) + 1;

    diceEl.classList.remove('hidden');
    diceEl.src = `dice-${dice}.png`; // change the image attribute

    if (dice !== 1) {
      currentScore += dice;
      document.getElementById(`current--${activePlayer}`).textContent = currentScore;
    } else {
      switchPlayer();
    }
  }
});

// 4. hold
btnHold.addEventListener('click', function () {
  if (playing) {
    scores[activePlayer] += currentScore;
    document.getElementById(`score--${activePlayer}`).textContent = scores[activePlayer];

    if (scores[activePlayer] >= 100) {
      playing = false;
      diceEl.classList.add('hidden');
      document.querySelector(`.player--${activePlayer}`).classList.add('player--winner');
      document.querySelector(`.player--${activePlayer}`).classList.remove('player--active');
    } else {
      switchPlayer();
    }
  }
});

// 5. new game → reuse init
btnNew.addEventListener('click', init);
```

**Patterns to remember:**
- Build a **flowchart** first, then code it step by step
- Keep state in variables (`scores`, `activePlayer`, `playing`), the DOM just displays it
- Use an array + index (`scores[activePlayer]`) instead of two variables → no `if (activePlayer === 0)` everywhere
- Template literals build dynamic selectors: `` `#current--${activePlayer}` ``
- A `playing` **state variable** blocks actions after the game ends
- `init()` used both at start and for "New game" (DRY)
- Change an image with `imgEl.src = '...'`

---

## 11. Cheat Sheet

```js
// select
document.querySelector('.cls' | '#id' | 'tag') // first match
document.querySelectorAll('.cls')              // NodeList (loop with for / forEach)
document.getElementById('id')                  // no #

// content
el.textContent = 'text';   // normal elements
input.value = '';          // inputs (always string → Number())
img.src = 'file.png';      // attributes

// style (inline, camelCase, string with unit)
el.style.backgroundColor = '#222';
el.style.width = '15rem';

// classes (preferred way to change styles)
el.classList.add('x'); .remove('x'); .toggle('x'); .contains('x');

// events
el.addEventListener('click', function () { ... });
document.addEventListener('keydown', function (e) { if (e.key === 'Escape') ... });

// random int 1..N
Math.trunc(Math.random() * N) + 1;

// project pattern
// 1. select elements → 2. state variables → 3. init() → 4. handlers update state THEN DOM
```
