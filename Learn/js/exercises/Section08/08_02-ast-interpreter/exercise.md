# 08.02 (deep dive) — AST → code: a tiny interpreter and compiler

> **Main topic:** the deep dive of §2: a program as a tree (AST), an **interpreter** that walks the tree and computes, a **compiler** that walks the same tree and produces code, constant folding, and the compile-cost vs run-cost trade-off — [JS_S08_AST_to_Machine_Code.md](../../../md/JS_S08_AST_to_Machine_Code.md#2-interpreter-vs-compiler--the-same-tree-walk)
> **Also uses:** recursion and objects (S03), `switch` (S02 §19), ternary (S02 §21), `performance.now()` (08.02)
> **Time:** ~75 min · **Run:** `node script.js` in a terminal (or the browser console)

## Goal

The deep dive builds an interpreter and a JIT compiler in C++. You build the **same idea in JavaScript**, in about 50 lines: an AST made of plain objects, `evaluate()` that walks it and computes, and `compile()` that walks it and **writes a JavaScript function**. Then you fold constants like an optimizer, and measure when compiling pays off. At the end, "parse → AST → compile → execute → optimize" is not a list of words anymore.

## Revise first (10 min)

- [Deep dive §1](../../../md/JS_S08_AST_to_Machine_Code.md#1-the-three-representations-of-a-program): the 3 forms of a program, and precedence in the shape of the tree.
- [Deep dive §2](../../../md/JS_S08_AST_to_Machine_Code.md#2-interpreter-vs-compiler--the-same-tree-walk): interpreter vs compiler = the same tree walk.
- [Deep dive §8](../../../md/JS_S08_AST_to_Machine_Code.md#8-reading-the-numbers) and [§10](../../../md/JS_S08_AST_to_Machine_Code.md#10-what-real-compilers-add-on-top): break-even, constant folding.

## Starting point

- `script.js`: 3 small helpers that build nodes (`num(2)`, `v('x')`, `op('Add', left, right)`), 2 ready trees (`tree` = `2 + 3 * 4`, `poly` = `x * x + 3 * x + 2`), and `SYMBOLS` (node type → operator).
- `index.html` / `style.css`: a simple page if you prefer the browser console.

A node is one of:
- `{ type: 'Num', value: 2 }`
- `{ type: 'Var', name: 'x' }`
- `{ type: 'Add' | 'Sub' | 'Mul' | 'Div', left: <node>, right: <node> }`

## Tasks

### Task 1 — Build a tree by hand

1. Draw `tree` as an ASCII tree in a comment (like deep dive §1). Where is the precedence of `*` over `+`?
2. Build `myTree` for `(5 + 3) * 2` with the helpers. Draw it too. Why does it have a different **shape** than `tree`, with the same numbers and operators?

### Task 2 — The interpreter

Write `evaluate(node, env)`: a **recursive** function with a `switch` on `node.type`:
- `Num` → its value
- `Var` → its value in `env` (an object like `{ x: 10 }`); `env` defaults to `{}`
- `Add`, `Sub`, `Mul`, `Div` → evaluate the left child, evaluate the right child, combine

```
2 + 3 * 4 = 14
(5 + 3) * 2 = 16
poly at x = 10: 132
```

### Task 3 — Walk the tree for other jobs

The same recursive walk can do other things than computing:
- `toSource(node)` → the expression as text, with `( )` around every operation: `tree` → `(2 + (3 * 4))`
- `countNodes(node)` → how many nodes: `tree` → `5`

```
Source: (2 + (3 * 4)) · nodes: 5
Source: (((x * x) + (3 * x)) + 2) · nodes: 9
```

### Task 4 — The compiler

`new Function('x', 'return x * 2;')` creates a **real** JavaScript function from a string of code: the engine parses and compiles it like any other code.

Write `compile(node)`: it builds the source of the whole expression with `toSource`, and returns `new Function('x', 'return ' + … + ';')`.

```
compiled poly(10): 132
```

Also log the compiled function itself (`String(polyFn)`) and read it. Answer in a comment: once `polyFn` exists, does it still need the tree? What is the difference with `evaluate`, which walks the tree at **every** call?

### Task 5 — When does compiling pay off?

For `i` from `0` to `999 999`, compute `poly` at `x = i` in 2 ways, and add the results:
1. with `evaluate(poly, { x: i })`
2. with a function compiled **once** before the loop

Measure 3 times with `performance.now()`: the interpreter loop, the `compile()` call alone, and the compiled loop. Check that both sums are equal, and log:

```
Interpreter: 42.6 ms
Compile once: 0.064 ms
Compiled: 2.5 ms
Same result: true
```

(Your times will differ.) Answer in a comment: for **one** single run, which way is faster? For a million? Link it to the "break-even" of deep dive §8, and to why V8 doesn't compile everything at once.

### Task 6 — An optimizer: constant folding

Write `fold(node)`: it returns a **new** tree where every operation whose 2 children are numbers (after folding them) is replaced by one `Num` with the result. It never changes the original tree.

Build `scaled` for `(2 + 3) * x` with the helpers:

```
Before folding: ((2 + 3) * x) (5 nodes)
After folding: (5 * x) (3 nodes)
Fully constant: 14
```

The last line is `toSource(fold(tree))`.

## Rules

- `evaluate`, `toSource`, `countNodes` and `fold` are recursive: no loops inside.
- `compile` reuses `toSource`: no second copy of the walk.
- `fold` returns new nodes (with the helpers) and never changes its input.

## Expected result

```
2 + 3 * 4 = 14
(5 + 3) * 2 = 16
poly at x = 10: 132
Source: (2 + (3 * 4)) · nodes: 5
Source: (((x * x) + (3 * x)) + 2) · nodes: 9
compiled poly(10): 132
function anonymous(x
) {
return (((x * x) + (3 * x)) + 2);
}
Interpreter: … ms
Compile once: … ms
Compiled: … ms
Same result: true
Before folding: ((2 + 3) * x) (5 nodes)
After folding: (5 * x) (3 nodes)
Fully constant: 14
```

(The browser shows the compiled function a bit differently; the `return` line is the same.)

## Done when

- [ ] Task 1: 2 trees drawn, and why the shapes differ
- [ ] Task 2: `evaluate` with `env`
- [ ] Task 3: `toSource` and `countNodes`
- [ ] Task 4: `compile` with `new Function`, and "does it still need the tree?"
- [ ] Task 5: the 3 timings, the equal sums, and the break-even answer
- [ ] Task 6: `fold` without changing the input

## Bonus (optional)

Add a `Neg` node (`{ type: 'Neg', arg: <node> }`, for `-x`) to **every** function. Count how many places you changed: that's why real compilers put an IR in the middle (deep dive §10). Then try the bytecode of `evaluate`: `node --print-bytecode --print-bytecode-filter=evaluate script.js`.

## Hints

<details><summary>Task 2</summary>

`case 'Add': return evaluate(node.left, env) + evaluate(node.right, env);`. The recursion stops at `Num` and `Var`: they have no children.

</details>

<details><summary>Task 3</summary>

`toSource`: for an operation, `` `(${toSource(node.left)} ${SYMBOLS[node.type]} ${toSource(node.right)})` ``. `countNodes`: a leaf is `1`; an operation is `1` + the count of each child.

</details>

<details><summary>Task 4</summary>

`toSource(poly)` is valid JavaScript because every operation has its own `( )`. The engine parses that string into **its own** AST and compiles it to machine code; your function never looks at your tree again.

</details>

<details><summary>Task 6</summary>

Fold both children first. If both results have `type === 'Num'`, compute them with `evaluate` and return `num(result)`; else return `op(node.type, foldedLeft, foldedRight)`.

</details>
