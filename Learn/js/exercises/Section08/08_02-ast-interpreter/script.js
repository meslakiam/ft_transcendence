'use strict';
// Exercise 08.02 (deep dive) — AST → code: a tiny interpreter and compiler
// Read exercise.md first. Run it with: node script.js (or open index.html and the console).

// Small helpers to build AST nodes (plain objects)
const num = value => ({ type: 'Num', value });
const v = name => ({ type: 'Var', name });
const op = (type, left, right) => ({ type, left, right }); // type: 'Add' | 'Sub' | 'Mul' | 'Div'

// 2 + 3 * 4
const tree = op('Add', num(2), op('Mul', num(3), num(4)));

// x * x + 3 * x + 2
const poly = op('Add', op('Add', op('Mul', v('x'), v('x')), op('Mul', num(3), v('x'))), num(2));

const SYMBOLS = { Add: '+', Sub: '-', Mul: '*', Div: '/' };

// TODO Task 1

// TODO Task 2

// TODO Task 3

// TODO Task 4

// TODO Task 5

// TODO Task 6
