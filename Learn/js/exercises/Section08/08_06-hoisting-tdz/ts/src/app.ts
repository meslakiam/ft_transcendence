// Exercise 08.06 TS — A Static TDZ Check: Boarding gate, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// Runs fn and logs its result, or the error it throws.
// One error inside a probe doesn't stop the rest of the file.
const probe = function (label: string, fn: () => unknown): void {
  try {
    console.log(label, fn());
  } catch (e) {
    if (e instanceof Error) {
      console.log(label, `${e.name}: ${e.message}`);
    }
  }
};

// Example: probe('two plus two:', () => 2 + 2);  →  two plus two: 4

// TODO Task 1 — the table (comments): JS part's 4 columns + "TypeScript's error"
// Why does the catch above need `instanceof Error` before it reads e.name?

// TODO Task 2 — 4 probes
// var before →
// let before →
// never declared →
// TS2448 vs the runtime message: what do they have in common?

// TODO Task 3 — typeof
// typeof never declared →          typeof in TDZ →
// Is TypeScript stricter or looser than JavaScript here?

// TODO Task 4 — proof that let is hoisted
// shadow test →          which `terminal` is the error about? What does that prove?

// TODO Task 5 — the TDZ is about time
// gate read too early: what did tsc say? What did the console say? Why the difference?

// TODO Task 6 — why? (comments)
