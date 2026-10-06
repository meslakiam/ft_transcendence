// Exercise 07.10 TS — A Typed Game Model: Tic-tac-toe match, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html.
// The images are in the parent folder: use '../x.svg' and '../o.svg'.

const MARKS = ['x', 'o']; // player 0 plays x, player 1 plays o
const WIN_SCORE = 3;

// The 8 ways to win: 3 cell indexes in a row
const LINES = [
  [0, 1, 2],
  [3, 4, 5],
  [6, 7, 8],
  [0, 3, 6],
  [1, 4, 7],
  [2, 5, 8],
  [0, 4, 8],
  [2, 4, 6],
];

// TODO Task 1 — the types go here
// Hover over MARKS: before `as const` →          after →          Mark →
// LINES with a line of 2 cells →
// activePlayer = 2 →
// board[0] = 'X' →

// TODO Task 2
// The .mark image from querySelector, .src →

// TODO Task 3

// TODO Task 4
// Hover over checkWin →
// line[0] right after checkWin(), with no check →

// TODO Task 5
