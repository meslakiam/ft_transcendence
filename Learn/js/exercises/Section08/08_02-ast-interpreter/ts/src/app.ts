// Exercise 08.02 TS (deep dive) — A Typed AST: a tiny interpreter and compiler, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then `node dist/app.js` (or open index.html and the console).

// TODO Task 1 — the node types go here

// Small helpers to build AST nodes (plain objects). Task 1 gives them real types.
const num = (value: number) => ({ type: 'Num', value });
const v = (name: string) => ({ type: 'Var', name });
const op = (type: string, left: object, right: object) => ({ type, left, right });

// 2 + 3 * 4
const tree = op('Add', num(2), op('Mul', num(3), num(4)));

// x * x + 3 * x + 2
const poly = op('Add', op('Add', op('Mul', v('x'), v('x')), op('Mul', num(3), v('x'))), num(2));

const SYMBOLS = { Add: '+', Sub: '-', Mul: '*', Div: '/' };

// TODO Task 1
// Hover over num(2) (before your types) →          why can't TypeScript tell the nodes apart?
// type Node = … →
// op('Pow', …) →

// TODO Task 2
// node.value before the switch →
// Hover over node inside case 'Var' →          node.left there →

// TODO Task 3

// TODO Task 4
// Hover over new Function(…) →          over the result of calling it →
// compile without `as` →
// What does `as` promise here, and why can't TypeScript check it?

// TODO Task 5

// TODO Task 6
