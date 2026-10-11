# 10.09 TS — Private Scopes the Compiler Can See: Private scopes, typed

> **TS part of:** [10.09 — IIFE](../exercise.md) (the same tracking snippet and app; do the JS part first)
> **Main topic:** TypeScript compiles all the **script** files of a project together, so the `visits` clash between 2 files is a compile error in **both** files, before any page loads; an IIFE hides the snippet's names (using one from the other file is an error), and the type of an IIFE's result shows its public API only (`cart.items` doesn't compile) — [TS_S05.md §7](../../../../../ts/md/TS_S05.md#name-clashes), [TS_S14.md §3](../../../../../ts/md/TS_S14.md#3-working-with-namespaces)
> **Also uses:** block scope (TS_S05 §2), arrow functions (TS_S05 §3), return types inferred from an object (TS_S02 §10), what a namespace compiles to (TS_S14 §4, bonus)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

The tracking snippet and the app are 2 TypeScript files now, `src/analytics.ts` and `src/app.ts`, compiled to 2 scripts. In the JS part, the clash crashed the page; here `tsc` reports it in both files, because it knows the 2 scripts share one global scope. You wrap the snippet in an IIFE again and see its names disappear for the other file. Then the IIFE that returns an object shows its privacy in its type. In the bonus, you meet TypeScript's own version of this pattern: a `namespace`, which compiles to an IIFE. You train seeing scopes the way the compiler does.

## Revise first (10 min)

- [TS_S05 §7 Name clashes](../../../../../ts/md/TS_S05.md#name-clashes): scripts share one global scope, modules don't.
- [TS_S05 §2 The difference: block scope](../../../../../ts/md/TS_S05.md#the-difference-block-scope).
- [TS_S14 §3 Working with Namespaces](../../../../../ts/md/TS_S14.md#3-working-with-namespaces) and [§4 What a namespace compiles to](../../../../../ts/md/TS_S14.md#what-a-namespace-compiles-to) (for the bonus).
- [JS S10 §9 IIFE](../../../../md/JS_S10.md#9-iife).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`). It compiles **both** files of `src/`.
- `src/analytics.ts`: the tracking snippet of the JS part (`trackPage` has a typed parameter).
- `src/app.ts`: the 2 commented-out lines of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the page of the JS part (`../style.css`). It loads `dist/analytics.js`, then `dist/app.js`, both with `defer`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_09-iife/ts
tsc            # src/analytics.ts → dist/analytics.js, src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — The clash, at compile time

Uncomment the 2 lines in `src/app.ts` and run `tsc`: write the errors, and in which files they are. Why does `tsc` care about a variable in **another** file? In the JS part, when did you find this bug?

### Task 2 — Wrap the snippet

Wrap the whole content of `src/analytics.ts` in an IIFE, without changing the lines inside. Run `tsc` and reload:

```
[analytics] S-4821 viewed home (1)
Your visits this week: 3
```

Then write `console.log(sessionId);` in `app.ts` once: write the error. What happened to `sessionId`?

### Task 3 — Run once at startup

In `app.ts`, write an arrow IIFE that logs `🚀 App started` (before the visits line). Then write `function () {}();` once: write the 2 errors. Why are the `( )` around the function needed?

```
[analytics] S-4821 viewed home (1)
🚀 App started
Your visits this week: 3
```

### Task 4 — An IIFE that returns an object

Create `cart` with an arrow IIFE, like the JS part: a private `items` (typed: an array of strings), and a returned object with `add(name: string): void` and `count(): number`. Hover over `cart`: is `items` in its type? Write `cart.items` once: write the error. What did the JS part log for it?

```
🛒 Mint tea added (1)
🛒 Honey added (2)
Items: 2
```

### Task 5 — A block instead of an IIFE

Like the JS part: a block `{ }` with `const secretCode = 'A-12';` and `var leak = 'oops';`. After the block, write `typeof secretCode` once: write the error. What did the JS part log for it? Then log `leak`:

```
leak outside: oops
```

## Rules

- No `any`, no `as`.
- Don't rename the app's `visits`: fix the clash with a private scope. The lines inside the IIFE stay the same.
- `items` is never reachable from outside, and not part of `cart`'s type.

## Expected result

`tsc` prints nothing. **Console:**

```
[analytics] S-4821 viewed home (1)
🚀 App started
Your visits this week: 3
🛒 Mint tea added (1)
🛒 Honey added (2)
Items: 2
leak outside: oops
```

## Done when

- [ ] Task 1: the clash reported in both files, and why
- [ ] Task 2: the IIFE, and the hidden `sessionId`
- [ ] Task 3: an arrow IIFE, and the errors without `( )`
- [ ] Task 4: the type of `cart` without `items`, the `cart.items` error
- [ ] Task 5: the block, the `typeof` error, the `var` leak
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

TypeScript has its own tool for this pattern: replace the IIFE in `analytics.ts` with `namespace Analytics { … }`, and put `export` before `function trackPage`. Run `tsc` and open `dist/analytics.js`: what did the namespace compile to? Then call `Analytics.trackPage('menu');` from `app.ts`, and write `Analytics.visits` once: what does `tsc` say? (Like the JS bonus, ES modules would also fix the clash: [TS_S14 §7](../../../../../ts/md/TS_S14.md#7-using-es-modules).)

## Hints

<details><summary>Task 1</summary>

Files without `import` or `export` are **scripts**: TypeScript puts their top-level names in one global scope, like the browser does with classic scripts ([TS_S05 §7](../../../../../ts/md/TS_S05.md#name-clashes), the note). So it sees 2 `let visits` in the same scope.

</details>

<details><summary>Task 4</summary>

The type of `cart` is the type of what the IIFE **returns**: an object with 2 methods. `items` is a local constant of the IIFE: the methods use it (a closure), but it's not a property of the returned object.

</details>

<details><summary>Task 5</summary>

In JavaScript, `typeof` of a name that doesn't exist gives `'undefined'` without an error. TypeScript checks the name itself: outside the block, `secretCode` doesn't exist.

</details>
