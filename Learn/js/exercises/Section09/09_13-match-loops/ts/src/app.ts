// Exercise 09.13 TS — Challenge #2, Typed: Match report, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 3 — the Match and OddKey types go here

const match = {
  team1: 'Atlas Gaming',
  team2: 'Sahara Esports',
  mvpVotes: ['Nova', 'Falcon', 'Nova', 'Kaz', 'Nova', 'Falcon'],
  odds: { team1: 1.6, x: 4.2, team2: 2.3 }, // x = draw
};

// TODO Task 1 — numbered votes

// TODO Task 2 — the average odd
// Can a type catch the 2.7000000000000006? Why not?

// TODO Task 3 — odds with team names
// match[team] with Object.entries →
// match[team] with OddKey, before the 'x' check →
// Hover over team in the false branch of the ternary →

// TODO Task 4 — count the votes
// const votes = {}; →

// TODO Task 5 — the MVP
// best[0] after the loop, without a check →          why?
