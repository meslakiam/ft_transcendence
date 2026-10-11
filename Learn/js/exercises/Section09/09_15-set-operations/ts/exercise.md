# 09.15 TS — `lib`: the New Set Operations: Job skills matcher, typed

> **TS part of:** [09.15 — New Set Operations](../exercise.md) (the same job, candidate and junior skills; do the JS part first)
> **Main topic:** the ES2025 Set methods exist in Chrome and Node 22, but TypeScript only knows the built-in types listed in `lib`: with `es2022` they don't compile (`TS2550`) until you add a newer library; then every method is typed (`intersection` returns a `Set<T>`, the `is…` methods a `boolean`, and a plain array isn't accepted as a Set) — [TS_S03.md §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)
> **Also uses:** generic functions (TS_S08 §5), `Set<T>` as a generic class (TS_S08 §9), arrow functions (TS_S05 §3)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in a recent Chrome → console

## Goal

You match the candidate's skills against the job again. The first `intersection` doesn't compile: the methods are too new for the library this project tells TypeScript about. You read the error, change **one** line of `tsconfig.json`, and every method becomes known and typed. You also write the print helper once for any kind of Set, with a generic. You train reading a "change your target library" error, and knowing what `lib` does and doesn't do.

## Revise first (10 min)

- [TS_S03 §3 `lib`](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows): which built-in types TypeScript knows; setting `lib` replaces the default.
- [TS_S08 §5 Generic Functions](../../../../../ts/md/TS_S08.md#5-generic-functions--inference).
- [JS S09 §15 New Set Operations](../../../../md/JS_S09.md#15-new-set-operations).

## Starting point

- `tsconfig.json`: the usual one (`src/` → `dist/`, `strict`, `noEmitOnError`), with `"lib": ["es2022", "dom"]`. Task 2 changes it.
- `src/app.ts`: the 3 Sets of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the job board page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_15-set-operations/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` in a recent Chrome and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A generic helper

1. Write the arrow `list(set: Set<string>): string`, which spreads the Set into an array and joins it with `', '`. Call `list(new Set([2026, 2027]))` once: write the error.
2. Make it generic: `list<T>(set: Set<T>): string`. The same call works now. Hover over the call: what is `T`?

### Task 2 — Matching and missing, and the `lib` option

1. Write `jobSkills.intersection(candidate)`. Run `tsc`: write the error, and the value it suggests for `lib`.
2. In `tsconfig.json`, change `"es2022"` in `lib` to that value (`es2025`; TypeScript 5 doesn't have `es2025` yet and suggests `esnext`). Run `tsc` again.
3. Answer in comments: did the new `lib` add any code to `dist/app.js`? Will the page work in a browser from 2022? What does `lib` really change?
4. Like the JS part:

```
Matching: javascript, css, git
Missing: html, react
Extra: python, sql
```

Hover over `intersection`: what does it return? Write whether the order of the 2 Sets matters for `difference`.

### Task 3 — All, and only in one

Like the JS part, with `union`, `symmetricDifference`, then the old way:

```
All skills (7): javascript, html, css, git, react, python, sql
Only in one: html, react, python, sql
Old-way union size: 7
```

Hover over `jobSkills.union(new Set([2026]))`: what can the result hold?

### Task 4 — The match score

```
Match: 60%
```

### Task 5 — Yes / no questions

1. Like the JS part. Hover over `isSubsetOf`: what does it return?

```
Junior fits inside the job: true · job covers junior: true
Chef has nothing in common: true
```

2. Write `jobSkills.isSubsetOf(['html'])` (an array, not a Set) once: write the error. Which 2 properties is the array missing? In the JS part, what would this line have done when it ran?

## Rules

- No `any`, no `as`.
- One Set method per question: no loops, no `filter`.
- Change only `lib` in `tsconfig.json`.

## Expected result

`tsc` prints nothing. **Console:**

```
Matching: javascript, css, git
Missing: html, react
Extra: python, sql
All skills (7): javascript, html, css, git, react, python, sql
Only in one: html, react, python, sql
Old-way union size: 7
Match: 60%
Junior fits inside the job: true · job covers junior: true
Chef has nothing in common: true
```

## Done when

- [ ] Task 1: the `Set<string>` error, then a generic `list`
- [ ] Task 2: the `lib` error, the new `lib`, and what it does and doesn't do
- [ ] Task 3: union, symmetric difference, the old way, and the type of a mixed union
- [ ] Task 4: the score
- [ ] Task 5: 3 yes/no methods, and the array error
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, rank 3 candidates by match score. Store them in an array of `{ name: string; skills: Set<string> }` objects, and write `score(skills: Set<string>): number`. Sort them from best to worst and log them: `Omar 80% · Nadia 60% · …`.

## Hints

<details><summary>Task 1</summary>

With `Set<string>`, the parameter only accepts Sets of strings. A placeholder `T` lets TypeScript pick the type from each call: `list(new Set([2026]))` gives `T = number`.

</details>

<details><summary>Task 2</summary>

`lib` only tells TypeScript which built-in **types** exist ([TS_S03 §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)). It doesn't add code: if a browser doesn't have `intersection`, the page still crashes when it runs. The methods need a recent browser (or Node 22+).

</details>

<details><summary>Task 5</summary>

The `is…` methods accept anything **set-like**: something with `size`, `has` and `keys`. An array has `length` and `includes` instead. When the code runs, the method reads `.size` of the array, which is `undefined`.

</details>
