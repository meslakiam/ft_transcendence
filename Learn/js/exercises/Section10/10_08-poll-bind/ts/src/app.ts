// Exercise 10.08 TS — Challenge #1, Typed: Team trip poll, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the ResultType, PollResults and Poll types go here

const poll = {
  question: 'Where should the team go this weekend?',
  options: ['0: Chefchaouen', '1: Essaouira', '2: Merzouga', '3: Ifrane'],
  // TODO Task 1: answers, and the methods
};

// TODO Task 1 — answers and displayResults
// Hover over new Array(4).fill(0) →          with <number> →
// displayResults('table') →

// TODO Task 2 — registerNewAnswer
// Hover over prompt(…) →
// Number(input) with input: string | null: does it compile?

// TODO Task 3 — attach it with bind
// Without bind: what did tsc say? What happened on click?
// Why did 10.07's listener bug fail to compile, and this one doesn't?

// TODO Task 4 — 2 holes in the validation
// poll.answers[-1] after voting -1 →          can a type stop a -1 index?
// Which option got the empty vote? Why?

// TODO Task 5 — test with a fake this
// call({ votes: [5, 2, 3] }, 'string') →
// Why does { answers: [5, 2, 3] } work without options and question?
