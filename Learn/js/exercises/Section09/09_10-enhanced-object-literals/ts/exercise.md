# 09.10 TS — Shortcuts and the Types They Get: FitZone timetable, typed

> **TS part of:** [09.10 — Enhanced Object Literals](../exercise.md) (the same days, course and gym; do the JS part first)
> **Main topic:** a computed key whose value is just a `string` gives the object an **index type** (`[x: string]`), so TypeScript accepts any key afterwards; with `as const`, `days[0]` is the literal `'mon'` and becomes a real key; and an object built from computed keys is best given an explicit type, here with a template literal type for the special keys — [TS_S07.md §8](../../../../../ts/md/TS_S07.md#8-index-types), [TS_S07.md §10](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const)
> **Also uses:** indexed access on an array type (TS_S10 §8), `Partial` & `Record` (TS_S10 §15), template literal types (TS_S10 §11), function types for methods (TS_S02 §10)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You build the gym's objects with the 3 shortcuts again, and hover over each one. The shorthand objects are typed as you'd expect, but the computed keys are a surprise: from a `string[]`, TypeScript can't know the keys, so it accepts `hours.tue` and the code crashes when it runs. You fix it in 2 steps: `as const` for the days, then an explicit type for the timetable. The method shorthand gets `this` typed for free. You train checking what TypeScript inferred for an object, before trusting it.

## Revise first (10 min)

- [TS_S07 §8 Index Types](../../../../../ts/md/TS_S07.md#8-index-types) and [§10 `as const`](../../../../../ts/md/TS_S07.md#10-constant-types-with-as-const).
- [TS_S10 §8 Array elements with indexed access types](../../../../../ts/md/TS_S10.md#8-accessing-array-elements-with-indexed-access-types) and [§11 Template literal types](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types).
- [TS_S02 §10 Function types for methods](../../../../../ts/md/TS_S02.md#function-types-for-methods).
- [JS S09 §10 Enhanced Object Literals](../../../../md/JS_S09.md#10-enhanced-object-literals).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `days` (a plain array for now) and the 3 variables of the JS part, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the timetable page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_10-enhanced-object-literals/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Property shorthand

Create `type Course` (`title`, `coach`, `spots`) and build `const yoga: Course` with the shorthand:

```
Yoga with Salma · 12 spots
```

Rename the variable `coach` to `trainer` for a moment, and use `{ title, trainer, spots }`: write the error. The shorthand uses the **variable's name** as the key. Undo.

### Task 2 — Computed keys, and the keys TypeScript knows

1. Build `hours` with the computed keys of the JS part (`days[0]`, `days[5]`, and `` `${days[6]}-special` ``). Hover over `hours`.
2. Write `console.log(hours.tue.open);` once. Does it compile? What happens when it runs? Remove it.
3. Add `as const` to `days`, and derive `type Day = (typeof days)[number];`. Build `hours` with the 2 day keys only, and hover again. Try `hours.tue` once: write the error.
4. Add the `-special` key back and hover: the `[x: string]` part is back. Why? (Hover over the template literal.)
5. Give `hours` an explicit type: `type Hours = { open: number; close: number };`, `` type HoursKey = Day | `${Day}-special`; `` and `Partial<Record<HoursKey, Hours>>`. Write `hours.tue.open` once more: write the error. TypeScript now makes you handle a missing day.

```
Keys: mon, sat, sun-special
```

### Task 3 — An object inside an object

Like the JS part, `gym` gets `name: 'FitZone'` and `hours` with the shorthand (the next task adds its type):

```
Same hours object: true
```

### Task 4 — Method shorthand, and `this`

1. Create `type Gym`: `name`, `hours` (the type of Task 2), and the method `openOn(day: Day): string`. Give `gym` the type `Gym`, and add `openOn` with the method shorthand, like the JS part.
2. Hover over `this` inside `openOn`. Hover over `this.hours[day]`: why may it be `undefined`? Narrow it to choose the message:

```
FitZone is open on mon: 7h–22h
FitZone is closed on tue
```

3. Call `gym.openOn('tues')` once: write the error.

### Task 5 — A factory that uses all 3

Write `createCourse(title: string, day: Day, hour: number)` like the JS part (no return type). Hover over it: what does it return? Why does TypeScript give the result an index type, even though `day` is a `Day`?

```
Boxing on wed at 18h
Keys: title, wed, summary
```

## Rules

- No `any`, no `as` (except `as const`).
- Task 1 and 3: property shorthand only. Task 2: every key comes from `days`. Methods use the method shorthand.

## Expected result

`tsc` prints nothing. **Console** (in this order):

```
Yoga with Salma · 12 spots
Keys: mon, sat, sun-special
FitZone is open on mon: 7h–22h
FitZone is closed on tue
Same hours object: true
Boxing on wed at 18h
Keys: title, wed, summary
```

## Done when

- [ ] Task 1: `Course`, and the shorthand error with a renamed variable
- [ ] Task 2: the index type, `hours.tue` from compiles-and-crashes to an error, `Day`, `HoursKey`
- [ ] Task 3: shorthand with an object, same reference
- [ ] Task 4: `Gym`, the typed `this`, the narrowed hours, the `'tues'` error
- [ ] Task 5: the factory, and why its type has an index type
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, build the full week in a `for-of` loop over `days`: `const week: Partial<Record<Day, Hours>> = {};` then `week[day] = …` with a ternary for the weekend. Why does `week` need its type before the loop? Call `gym.openOn(day)` for the 7 days with a gym that uses `week`.

## Hints

<details><summary>Task 2</summary>

From `days: string[]`, `days[0]` is a `string`: the key could be any string, so TypeScript gives the object an index type ([TS_S07 §8](../../../../../ts/md/TS_S07.md#8-index-types)) and lets you read any key. With `as const`, `days[0]` is `'mon'`. A template literal **value** is a plain `string`, though: the key is any string again.

</details>

<details><summary>Task 4</summary>

In a method of an object literal with a type, `this` is that type. `Partial` makes every key optional, so `this.hours[day]` is `Hours | undefined`: a ternary on it narrows it.

</details>

<details><summary>Task 5</summary>

`day` is one of 7 days, but **which** one is only known when the function is called. So TypeScript can't write a fixed key name in the result type.

</details>
