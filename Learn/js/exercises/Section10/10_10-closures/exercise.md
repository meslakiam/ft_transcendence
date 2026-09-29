# 10.10 — Closures: Queue ticket dispenser

> **Main topic:** a closure: a function keeps access to the variable environment of the execution context where it was **created**, even after that context is gone; private state; closures have priority over the scope chain — [JS_S10.md §10](../../../md/JS_S10.md#10-closures)
> **Also uses:** functions returning functions (S10 §5), `padStart` (S09 §22), execution contexts (S08 §3), garbage collection (S08 §13)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console

## Goal

A bank and a post office use ticket dispensers: `A-001`, `A-002`… The counter must be private (nobody can change it by hand) and each dispenser must count on its own. You build it with a closure, look at the closure with `console.dir`, prove it wins over a global variable with the same name, and give a desk object 3 methods that share one private counter.

## Revise first (10 min)

- [S10 §10 Closures](../../../md/JS_S10.md#10-closures): `secureBooking`, the 4 steps of "how it works", and the 4 definitions.

## Starting point

- `script.js`: a **global** `count` of `100` (on purpose, for Task 4) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `createTicketDispenser`

Write `createTicketDispenser(prefix)`. Inside:
- `let count = 0;`
- return a function that adds 1 to `count` and **returns** `'<prefix>-<count on 3 digits>'`

Create `bank = createTicketDispenser('A')`.

### Task 2 — 2 independent dispensers

Create `post = createTicketDispenser('P')`. Log 5 tickets in one line, in this order: bank, bank, post, bank, post:

```
A-001 A-002 P-001 A-003 P-002
```

Write in a comment why `post` didn't start at `P-003`: how many `count` variables exist now?

### Task 3 — Look inside

Type `console.dir(bank)` in your code (or in the console), open it, and find `[[Scopes]]`. Write in a comment what's inside the `Closure` entry, with its values.

### Task 4 — Closure vs global

Log the **global** `count`:

```
global count: 100
```

The dispenser's function uses a variable called `count`, and a global `count` also exists. Which one does it use, and why?

### Task 5 — A desk with 3 methods

Write `createCounterDesk(prefix)`: a private `served` counter, and a returned **object** with 3 methods that all use it:
- `next()`: adds 1 and returns `'<prefix>-<served>'`
- `peek()`: returns `served`
- `reset()`: sets `served` back to `0`

```
C-1 C-2 peek: 2
C-1 served from outside: undefined
```

(`next()`, `next()`, `peek()`, then `reset()`, `next()`, and `desk.served`.)

### Task 6 — Explain it

In a comment, in your own words, answer:
1. When `bank()` runs, `createTicketDispenser` finished long ago and its execution context left the call stack. Where does `count` live now?
2. Why isn't it garbage collected?
3. Give the "backpack" definition of a closure.

## Rules

- `count` and `served` are never reachable from outside.
- Every returned function **returns** its result; the calls log.
- Don't rename the global `count`.

## Expected result

```
A-001 A-002 P-001 A-003 P-002
global count: 100
C-1 C-2 peek: 2
C-1 served from outside: undefined
```

(Plus the `console.dir` output of Task 3.)

## Done when

- [ ] Task 1: a dispenser with a private counter
- [ ] Task 2: 2 dispensers, 2 counters
- [ ] Task 3: `[[Scopes]]` read
- [ ] Task 4: the closure wins over the global
- [ ] Task 5: 3 methods sharing one private variable
- [ ] Task 6: 3 answers in your own words

## Bonus (optional)

Add a daily limit: `createTicketDispenser(prefix, limit = 999)`. After `limit` tickets, the function returns `'<prefix>: no more tickets today'`. Test with `limit` = 2.

## Hints

<details><summary>Task 1</summary>

`String(count).padStart(3, '0')` turns `7` into `'007'`.

</details>

<details><summary>Task 2</summary>

Each **call** to `createTicketDispenser` creates a new execution context with its **own** `count`. Each returned function remembers the one of its own birth.

</details>

<details><summary>Task 4</summary>

The closure is checked **before** the scope chain ([§10](../../../md/JS_S10.md#10-closures), step 4).

</details>

<details><summary>Task 6</summary>

The variable environment is kept in the heap because something still references it: the returned function ([S08 §13](../../../md/JS_S08.md#13-memory-garbage-collection)).

</details>
