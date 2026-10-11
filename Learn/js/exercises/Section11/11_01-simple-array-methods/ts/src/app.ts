// Exercise 11.01 TS — Let the Compiler Sort the Methods: Clinic waiting room, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const queue = ['Amina', 'Omar', 'Lina', 'Karim', 'Sara', 'Yassine']; // morning patients, in order
const evening = ['Nora', 'Adam', 'Hind'];

// TODO Task 1 — slice (read parts, change nothing)
// Hover over queue.slice(0, 3) →

// TODO Task 2 — splice (change the queue)
// Hover over the value splice returns →

// TODO Task 3 — concat
// evening.push('Ilyas') with Readonly<string[]> →
// The spread version:

// TODO Task 4 — reverse, without touching the queue
// evening.reverse() →
// Hover over slice and reverse in queue.slice().reverse(): can a type tell you reverse returns the same array?

// TODO Task 5 — join

// TODO Task 6 — which ones mutate? Ask TypeScript
// On a Readonly<string[]> copy: slice →   splice →   reverse →   concat →   join →
// Mutates:
// Returns something new:
