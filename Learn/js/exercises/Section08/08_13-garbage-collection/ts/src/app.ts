// Exercise 08.13 TS — Types for Things That Come and Go: GC lab, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// ---------- Part 1: a pretend heap ----------
// TODO Task 1 — the ObjectId and Heap types go here

// Each key is an object in the heap; its array lists the objects it references.
const heap = {
  A: ['B', 'C'],
  B: ['D'],
  C: [],
  D: ['B'],
  E: ['F'],
  F: ['E'],
  G: [],
};
const roots = ['A']; // what the running program can reach directly

// TODO Task 1 — mark
// Hover over heap (before your type) →          the type of C →
// delete heap.G with Record<ObjectId, ObjectId[]> →
// Why does a heap need Partial?
// new Set() returned as Set<ObjectId> →

// TODO Task 2 — sweep
// delete heap[id] with Object.keys(heap) →
// Hover over Object.keys: what does it return?
// Why are E and F collected?

// TODO Task 3 — cut a reference
// heap.A = ['B', 'X'] →
// Can TypeScript tell which objects are reachable? Why?
// 3 kinds of roots:

// ---------- Part 2: the stopwatch widget (it leaks) ----------
const widget = document.querySelector<HTMLDivElement>('.widget');
const secondsEl = document.querySelector<HTMLParagraphElement>('.seconds');
const timersEl = document.querySelector<HTMLParagraphElement>('.timers');
if (!widget || !secondsEl || !timersEl) {
  throw new Error('Widget elements not found!');
}
let runningTimers = 0;

// TODO Task 4 — the leaking version
// secondsEl.textContent = seconds →
// Hover over setInterval: what does it return?
// Does tsc warn you about the leak? Why not?

// TODO Task 5 — the fix
// let timerId = null; →
// timerId: number | null, then clearInterval(timerId) →
// Hover over clearInterval: what does its parameter accept?
