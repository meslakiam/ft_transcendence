# 08.13 TS — Types for Things That Come and Go: GC lab, typed

> **TS part of:** [08.13 — Memory: Garbage Collection](../exercise.md) (the same pretend heap and stopwatch widget; do the JS part first)
> **Main topic:** a type must describe **every** state of the data: a heap whose objects get deleted needs optional keys (`Partial<Record<…>>`), and a timer that may not exist needs `number | undefined`; what types **can't** see is reachability, so a leak still compiles — [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing)
> **Also uses:** literal types & `Record` (TS_S02 §8, TS_S07 §9), a generic class with its type set at `new` (TS_S09 §4), `?? []` (TS_S12 §14), `as` (TS_S02 §12), `noImplicitAny` (TS_S03 §6)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You write the mark-and-sweep of the JS part again, with types. The ids become a literal union, so a reference to an object that doesn't exist is an error. Then the heap type has to change: `sweep` deletes objects, and a type that says "all 7 objects are always there" refuses that. In Part 2, the compiler accepts the leaking widget without a word, but it makes you write down what "no timer yet" means. You train making a type honest about data that disappears.

## Revise first (10 min)

- [JS S08 §13 Garbage Collection](../../../../md/JS_S08.md#13-memory-garbage-collection): the roots, mark, sweep, leaks.
- [TS_S07 §9 `Record`](../../../../../ts/md/TS_S07.md#9-revisiting-the-record-type) and [TS_S10 §15 `Partial<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones).
- [TS_S09 §4 Creating a list](../../../../../ts/md/TS_S09.md#creating-a-list): `new LinkedList()` without `<…>` is a `LinkedList<unknown>`. `Set` is a generic class too.
- [TS_S02 §11 `null`, `undefined` & narrowing](../../../../../ts/md/TS_S02.md#11-null-undefined--type-narrowing) and [§12 `as`](../../../../../ts/md/TS_S02.md#12-type-casting-with-as).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`:
  - Part 1: the `heap` and `roots` of the JS part, **without** types yet
  - Part 2: the 3 widget elements, selected with their element types and checked for `null`, and `runningTimers`
  - one `// TODO Task N` marker per task, with blanks for your answers
- `index.html`: the lab page of the JS part (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section08/08_13-garbage-collection/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Typed ids, and a `mark` that returns a `Set<ObjectId>`

1. Hover over `heap`: write its inferred type. What did TypeScript infer for `C` and `G`, and why?
2. Create `type ObjectId` (a literal union of the 7 ids) and `type Heap = Record<ObjectId, ObjectId[]>;`. Give `heap` the type `Heap` and `roots` the type `ObjectId[]`.
3. Add `delete heap.G;` once. Run `tsc` and write the error. A `Record` with literal keys says "these 7 objects are **always** there", but `sweep` will delete some. Change the type to `Partial<Record<ObjectId, ObjectId[]>>`, run `tsc` (the `delete` compiles now), then remove the line.
4. Write `mark(roots: ObjectId[], heap: Heap): Set<ObjectId>`, like the JS part: recursive, and it skips what's already marked. Start with `const marked = new Set();` and write the error, then set its type at `new`.
5. Since `Partial`, `heap[id]` may be `undefined`: an object that was freed has no references. Handle it with `?? []`. Log:

```
GC 1 marked: A, B, C, D
```

### Task 2 — Sweep, and the keys of an object

1. Write `sweep(heap: Heap, marked: Set<ObjectId>): ObjectId[]` like the JS part. Loop with `for (const id of Object.keys(heap))` and `delete heap[id]`: write the error.
2. Hover over `Object.keys`: what does it return? It's typed like that for **every** object, whatever its keys. Here you know better: the keys of a `Heap` are `ObjectId`s. Tell TypeScript with `as` on the array.
3. Log:

```
GC 1 freed: E, F, G · heap: A, B, C, D
```

Answer in a comment, like the JS part: why are `E` and `F` collected?

### Task 3 — Cut a reference

1. `heap.A = ['B'];`, then mark and sweep again:

```
GC 2 marked: A, B, D
GC 2 freed: C · heap: A, B, D
```

2. Try `heap.A = ['B', 'X'];` once: write the error. In the JS part, what would this typo have done?
3. Answer in comments: can TypeScript tell you **which** objects are reachable, or which ones a sweep will free? Why not? Then write 3 kinds of roots, like the JS part.

### Task 4 — The leak compiles

1. Select the 2 buttons with their element type, and add them to the `null` check.
2. Write the leaking version like the JS part: **Open** shows the widget, starts a `setInterval` every 1000 ms, adds 1 to `runningTimers` and shows it; **Close** only hides the widget. Keep the seconds in `let seconds = 0;` (a number).
3. Write `secondsEl.textContent = seconds;` once: write the error, and fix it.
4. Hover over `setInterval`: what does it return? Your code ignores that value.
5. Open and close 5 times: `Running timers: 5`, and the widget counts too fast. Run `tsc`: no error. Write why TypeScript can't warn you about this leak.

### Task 5 — The fix, with a type for "no timer"

1. Write `let timerId = null;` like the JS hint, and use it like the JS part: **Open** returns early if a timer is running, else stores the id; **Close** calls `clearInterval(timerId)`, sets `timerId` back to "no timer", and removes 1 from `runningTimers`. Run `tsc`: write the errors.
2. Give it the type `number | null`. Run `tsc`: write the new error at `clearInterval`.
3. Hover over `clearInterval`: which values does its parameter accept? Use `undefined` for "no timer" instead: `let timerId: number | undefined;`.
4. Open / close 5 times: `.timers` never goes above `Running timers: 1`.

## Rules

- No `any`.
- The ids are `ObjectId`s everywhere: in the heap, in `roots`, in the `Set`, in the freed list.
- `mark` is recursive and handles cycles. `sweep` really deletes the keys (`delete`).
- Only one `as`: on `Object.keys` in `sweep`.
- Show and hide only with `classList`.

## Expected result

`tsc` prints nothing. **Console:**

```
GC 1 marked: A, B, C, D
GC 1 freed: E, F, G · heap: A, B, C, D
GC 2 marked: A, B, D
GC 2 freed: C · heap: A, B, D
```

**Page:** like the JS part with the fix: the widget counts 1 per second, `.timers` shows `Running timers: 1` while open and `Running timers: 0` when closed, whatever you click.

## Done when

- [ ] Task 1: the inferred type, `ObjectId`, the `delete` error and `Partial`, `mark` with a typed `Set`, `?? []`
- [ ] Task 2: the `Object.keys` error and its return type, `sweep` with one `as`, the `E ⇄ F` answer
- [ ] Task 3: GC 2, the `'X'` error, and why types can't see reachability
- [ ] Task 4: the typed buttons, the `textContent` error, the leak that compiles
- [ ] Task 5: the `let timerId = null` errors, the `clearInterval` error, `number | undefined`
- [ ] Rules: no `any`, one `as`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus: inside the Open handler, add a `keydown` listener as a named, typed function: `const onKey = (e: KeyboardEvent): void => { … };` (log `e.key`). Open / close 10 times and press a key: how many lines does one key press log? TypeScript checks the event type, not how many listeners you add. Fix the leak with `removeEventListener('keydown', onKey)` in Close. Where must `onKey` be declared so that Close can reach it?

## Hints

<details><summary>Task 1</summary>

An empty array gives TypeScript nothing to infer from ([TS_S06 §4](../../../../../ts/md/TS_S06.md#4-public--private), the "Good practice" note). `Record<ObjectId, …>` makes all 7 keys required, and `delete` needs an optional property. `Partial` makes every key optional ([TS_S10 §15](../../../../../ts/md/TS_S10.md#the-most-common-ones)). For the `Set`: `new Set<ObjectId>()`, like `new LinkedList<number>()`. `?? []` is the same trick as the validator registry in [TS_S12 §14](../../../../../ts/md/TS_S12.md#14-fixing-a-validator-bug-several-validators-per-property).

</details>

<details><summary>Task 2</summary>

A `string` is not an `ObjectId`, so `heap[id]` can't be checked: that's the error. `Object.keys(heap) as ObjectId[]` ([TS_S02 §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as)): `as` doesn't change the array at runtime, it only changes what TypeScript believes.

</details>

<details><summary>Task 3</summary>

A type describes what a value **looks like** (an array of ids), not where it is referenced from. Which objects are reachable depends on the values while the code runs.

</details>

<details><summary>Task 5</summary>

`let timerId = null;` has no useful type: TypeScript can't tell what you'll store in it later, and with `strict` that's an implicit `any` ([TS_S03 §6](../../../../../ts/md/TS_S03.md#example-noimplicitany)). `null` and `undefined` are two different types ([TS_S02 §11](../../../../../ts/md/TS_S02.md#the-null-and-undefined-types)). In Open: `if (timerId !== undefined) return;`.

</details>
