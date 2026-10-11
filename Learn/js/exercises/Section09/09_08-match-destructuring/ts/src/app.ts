// Exercise 09.08 TS — Challenge #1, Typed: Esports match, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the Roster, Score, Odds and Match types go here

const match = {
  team1: 'Atlas Gaming',
  team2: 'Sahara Esports',
  players: [
    ['Zed', 'Nova', 'Kaz', 'Rimo', 'Lynx'], // the first one is the captain
    ['Falcon', 'Mira', 'Dune', 'Taz', 'Echo'],
  ],
  score: '2:1',
  mvpVotes: ['Nova', 'Falcon', 'Nova', 'Kaz'],
  date: 'Dec 12th, 2026',
  odds: { team1: 1.6, x: 4.2, team2: 2.3 }, // x = draw
};

// TODO Task 1 — a type for the match, then 2 rosters
// Hover over match.players (before your types) →
// score: '2-1' →
// A roster of 4 players →

// TODO Task 2 — captain + the others
// Hover over others →

// TODO Task 3 — all players
// Hover over the array of all players →

// TODO Task 4 — subs

// TODO Task 5 — the odds
// x: draw written as X: draw →

// TODO Task 6 — MVP votes

// TODO Task 7 — the favorite, and the final score
// Hover over the 2 parts of the score →
// goals1 + goals2 → does it compile? What does it give?
