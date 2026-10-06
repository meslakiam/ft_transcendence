# 08.02 TS (deep dive) — A Typed AST: a tiny interpreter and compiler, typed

> **TS part of:** [08.02 (deep dive) — AST → code](../exercise.md) (the same trees and tree walks; do the JS part first)
> **Main topic:** an AST as a **recursive discriminated union** (`AstNode = NumNode | VarNode | BinNode`), narrowed by `node.type` in a `switch`; and the one place the types can't follow: code inside a string (`new Function` gives a `Function`, its calls give `any`) — [TS_S07.md §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions), [TS_S02.md §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as)
> **Also uses:** literal types & type aliases (TS_S02 §8–9), indexed access types (TS_S10 §7), `Record` (TS_S02 §7), DOM names in a script (TS_S09 §3), recursion (JS 08.03)
> **Time:** ~75 min · **Run:** `tsc` in this folder, then `node dist/app.js` (or open `index.html` and the console)

## Goal

The JS part built an interpreter and a compiler on plain objects. Every function trusted that a node with `type: 'Mul'` has a `left` and a `right`. Here you **write that rule down** as types: one type per kind of node, joined in a union, so TypeScript knows inside each `case` which properties exist. A node built wrong, an operator that doesn't exist, or a property read on the wrong kind of node becomes a compile error. Then `new Function` shows you the limit: TypeScript can't read code that's inside a string. You train modeling a tree-shaped data structure with types.

## Revise first (10 min)

- [TS_S07 §4 Discriminated Unions](../../../../../ts/md/TS_S07.md#4-discriminated-unions): a shared `type` property, and the `switch` note.
- [TS_S10 §7 Indexed Access Types](../../../../../ts/md/TS_S10.md#7-understanding-indexed-access-types): `AppUser['permissions']`.
- [TS_S09 §3](../../../../../ts/md/TS_S09.md#3-creating-the-list--node-classes): the note "why `ListNode` and not simply `Node`?".
- [TS_S02 §12 Type Casting with `as`](../../../../../ts/md/TS_S02.md#12-type-casting-with-as): the warning.
- [Deep dive §2](../../../../md/JS_S08_AST_to_Machine_Code.md#2-interpreter-vs-compiler--the-same-tree-walk): interpreter vs compiler.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the 3 helpers of the JS part with typed **parameters** but no node types yet, the 2 trees (`tree` = `2 + 3 * 4`, `poly` = `x * x + 3 * x + 2`), `SYMBOLS`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: a simple page (`../style.css`), if you prefer the browser console. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_02-ast-interpreter/ts
tsc                 # src/app.ts → dist/app.js
node dist/app.js    # run it in Node.js
```

## Tasks

### Task 1 — Types for the tree

1. Hover over `num(2)` and write its type. Look at `type`: why can't TypeScript tell a `Num` node from a `Var` node with these helpers?
2. Create one type per kind of node:
   - `NumNode`: `type` is exactly `'Num'`, plus a `value` (number)
   - `VarNode`: `type` is exactly `'Var'`, plus a `name` (string)
   - `BinNode`: `type` is `'Add' | 'Sub' | 'Mul' | 'Div'`, plus `left` and `right`, which are **any node**
   - `AstNode`: the union of the 3
3. Name the union `Node` first: write the error. Why is the name taken? Rename it `AstNode`.
4. Give the helpers return types (`num` returns a `NumNode`, …), and type `op`'s parameters with your types: its `type` parameter is `BinNode['type']`. Call `op('Pow', num(2), num(3))` once: write the error.
5. Build `myTree` for `(5 + 3) * 2`, and draw `tree` and `myTree` in comments, like the JS part.

### Task 2 — The interpreter

1. Write `evaluate(node: AstNode, env: Record<string, number> = {}): number` with a `switch` on `node.type`, like the JS part.
2. Before the `switch`, add `console.log(node.value);` once: write the error. Inside `case 'Var':`, hover over `node`, then add `node.left` once: write the error.

```
2 + 3 * 4 = 14
(5 + 3) * 2 = 16
poly at x = 10: 132
```

### Task 3 — Walk the tree for other jobs

Write `toSource(node: AstNode): string` (with `SYMBOLS`) and `countNodes(node: AstNode): number`, recursive, like the JS part:

```
Source: (2 + (3 * 4)) · nodes: 5
Source: (((x * x) + (3 * x)) + 2) · nodes: 9
```

### Task 4 — The compiler, and the limit of types

1. Create `const double = new Function('x', 'return x * 2;');`. Hover over `double`, and over `double(10)`. Write both types. What does `any` mean here?
2. Write `compile(node: AstNode): (x: number) => number`: it returns `new Function('x', 'return ' + toSource(node) + ';')`. Run `tsc`: write the error.
3. Fix it with `as (x: number) => number`. Answer in a comment: what does `as` promise here, and why can't TypeScript check it?
4. Log `compiled poly(10): 132` and `String(polyFn)`, like the JS part.

### Task 5 — When does compiling pay off?

Like the JS part: one million evaluations with `evaluate`, one `compile` call, one million calls of the compiled function, timed with `performance.now()`, and the 2 sums compared:

```
Interpreter: … ms
Compile once: … ms
Compiled: … ms
Same result: true
```

### Task 6 — An optimizer: constant folding

Write `fold(node: AstNode): AstNode`, like the JS part: it returns a **new** tree where every operation on 2 numbers becomes one `NumNode`. Build `scaled` for `(2 + 3) * x`:

```
Before folding: ((2 + 3) * x) (5 nodes)
After folding: (5 * x) (3 nodes)
Fully constant: 14
```

Inside `fold`, after you folded the 2 children, you check that both are numbers: which property tells TypeScript that `left.value` exists?

## Rules

- Every function has typed parameters and a return type. No `any`: the only `any` is the one `new Function` gives you, and `compile` hides it behind `as`.
- `evaluate`, `toSource`, `countNodes` and `fold` are recursive: no loops inside.
- `compile` reuses `toSource`. `fold` never changes its input.

## Expected result

`tsc` prints nothing. **Terminal** (`node dist/app.js`):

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

## Done when

- [ ] Task 1: the widened `type: string`, the 4 node types, the `Node` clash, typed helpers, and the `'Pow'` error
- [ ] Task 2: `evaluate` with narrowing, and the 2 errors
- [ ] Task 3: `toSource` and `countNodes`, typed
- [ ] Task 4: `Function` and `any` explained, the `compile` error, and `as` explained
- [ ] Task 5: the 3 timings and the equal sums
- [ ] Task 6: `fold`, typed, and the property that proves `value` exists
- [ ] Rules: no `any` of your own, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, add a `NegNode` (`{ type: 'Neg'; arg: AstNode }`) to the union. Run `tsc` **before** you change any function: which functions does TypeScript point at, and with which errors (look for `TS2366` in a function whose `switch` has no `return` after it)? Fix them one by one until `tsc` is happy. In the JS bonus you counted the places to change by hand: what did TypeScript give you here?

## Hints

<details><summary>Task 1</summary>

In an object literal, a string property gets the general type `string`, not the literal ([TS_S10 §3](../../../../../ts/md/TS_S10.md#3-typeof--a-more-useful-example), the note). A return type like `(value: number): NumNode => ({ type: 'Num', value })` checks the literal. A union can name itself inside its own members: `type BinNode = { …; left: AstNode; right: AstNode };`.

</details>

<details><summary>Task 2</summary>

`node` is an `AstNode`: only `type` is on all 3 kinds. In `case 'Num':`, TypeScript narrows it to a `NumNode` ([TS_S07 §4](../../../../../ts/md/TS_S07.md#4-discriminated-unions), the `switch` note).

</details>

<details><summary>Task 4</summary>

TypeScript reads your `.ts` file, not the text inside a string: it only knows that `new Function` makes **some** function, and a call of an unknown function gives `any`. `as` is your promise, and nobody checks it ([TS_S02 §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as), the warning): a wrong `toSource` would still compile.

</details>

<details><summary>Task 6</summary>

`if (left.type === 'Num' && right.type === 'Num') { … }`: the `type` of each child narrows it to a `NumNode`.

</details>
