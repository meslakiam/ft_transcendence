# 10.10 TS — Closures vs `private`: Queue ticket dispenser, typed

> **TS part of:** [10.10 — Closures](../exercise.md) (the same ticket dispensers and desk; do the JS part first)
> **Main topic:** a closure's variables are not in any type (`bank` is just `() => Ticket`), so they're private for TypeScript **and** in the browser; TypeScript's `private` keyword is a different kind of privacy: checked by the compiler, but gone in the JavaScript, where the "private" counter is still a normal property; a template literal type checks the ticket format — [TS_S06.md §4](../../../../../ts/md/TS_S06.md#only-typescript-has-public--private), [TS_S10.md §11](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types)
> **Also uses:** function types (TS_S02 §10), object types with methods (TS_S02 §10), the constructor shortcut (TS_S06 §3), `JSON.stringify` (JS S16)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You build the ticket dispensers and the desk again, with types. The types show what a closure is: a function whose type says nothing about the variables it carries in its "backpack". Then you build the same desk as a class with a `private` counter, and compare the 2 kinds of privacy: TypeScript refuses `desk.served` in both cases, but only one of them still hides the counter when the code runs. You train choosing between a closure and `private`, knowing what each one really protects.

## Revise first (10 min)

- [JS S10 §10 Closures](../../../../md/JS_S10.md#10-closures).
- [TS_S06 §4 `public` & `private`](../../../../../ts/md/TS_S06.md#4-public--private) and [Only TypeScript has `public` & `private`](../../../../../ts/md/TS_S06.md#only-typescript-has-public--private).
- [TS_S06 §3 The constructor shortcut](../../../../../ts/md/TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript).
- [TS_S10 §11 Template literal types](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: the global `count` of `100`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the dispenser page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_10-closures/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A typed dispenser

Create `` type Ticket = `${string}-${string}`; `` and write `createTicketDispenser(prefix: string): () => Ticket` like the JS part. Forget the dash in the ticket once: write the error. Create `bank`.

### Task 2 — 2 independent dispensers

Create `post`, and log the 5 tickets in one line:

```
A-001 A-002 P-001 A-003 P-002
```

### Task 3 — Look inside

Hover over `bank`: does its type say anything about `count`? Then `console.dir(bank)` and find `[[Scopes]]` → `Closure`, like the JS part. Write both answers in comments: what the type shows, and what the browser shows.

### Task 4 — Closure vs global

```
global count: 100
```

Did `tsc` complain about 2 variables called `count`? Which one does the dispenser use, and why?

### Task 5 — A desk with 3 methods

Create `type Desk = { next(): string; peek(): number; reset(): void };` and write `createCounterDesk(prefix: string): Desk` like the JS part:

```
C-1 C-2 peek: 2
C-1
```

Write `desk.served` once: write the error. What did the JS part log for it?

### Task 6 — Closures vs `private`

1. Write the same desk as a class: `class CounterDeskClass` with `private served = 0;`, the constructor shortcut `constructor(private prefix: string) {}`, and `next(): string`. Create `const classDesk = new CounterDeskClass('D');` and call `classDesk.next()` once.
2. Write `classDesk.served` once: write the error. Both desks refuse `served` in TypeScript.
3. Now log both desks as JSON:

```
class desk as JSON: {"prefix":"D","served":1}
closure desk as JSON: {}
```

Open `dist/app.js` and find the class: is `private` still there? Answer in a comment: which privacy still exists when the code runs?

### Task 7 — Explain it

Like the JS part's Task 6: where does `count` live now, why isn't it garbage collected, and the "backpack" definition of a closure.

## Rules

- No `any`, no `as`.
- `count` and `served` (in the closures) are never reachable from outside, and not part of any type.
- Don't rename the global `count`. Every returned function returns its result; the calls log.

## Expected result

`tsc` prints nothing. **Console:**

```
A-001 A-002 P-001 A-003 P-002
global count: 100
C-1 C-2 peek: 2
C-1
class desk as JSON: {"prefix":"D","served":1}
closure desk as JSON: {}
```

(Plus the `console.dir` output of Task 3.)

## Done when

- [ ] Task 1: `Ticket`, a typed dispenser, the missing-dash error
- [ ] Task 2: 2 dispensers, 2 counters
- [ ] Task 3: the type vs `[[Scopes]]`
- [ ] Task 4: the closure wins over the global
- [ ] Task 5: `Desk`, the `served` error
- [ ] Task 6: the class with `private`, its error, the JSON lines, and which privacy survives
- [ ] Task 7: 3 answers in your own words
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

JavaScript has its own private fields: change `private served = 0;` to `#served = 0;` (and `this.served` to `this.#served`). Log the class desk as JSON again: what changed? Compare the 3 kinds of privacy: a closure, `private`, and `#` ([TS_S06 §4](../../../../../ts/md/TS_S06.md#only-typescript-has-public--private), the note).

## Hints

<details><summary>Task 1</summary>

`` `${prefix}-${String(count).padStart(3, '0')}` `` has a dash, so it fits `` `${string}-${string}` ``. Without it, TypeScript only sees "some string".

</details>

<details><summary>Task 3</summary>

A function type describes the parameters and the return value. The variables a function remembers are not part of how you call it, so they're not in its type.

</details>

<details><summary>Task 6</summary>

`private` is TypeScript-only ([TS_S06 §4](../../../../../ts/md/TS_S06.md#only-typescript-has-public--private)): it's removed when compiling, and `served` becomes a normal property that `JSON.stringify` (or anyone in the console) can read. The closure's `served` is not a property of any object: it only lives in the function's scope.

</details>
