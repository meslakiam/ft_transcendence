# 02.02 TS — Types Disappear: Green Corner plant helper, typed

> **TS part of:** [02.02 — What is JavaScript?](../exercise.md) (the same plants and page)
> **Main topic:** TypeScript is JavaScript + types, the types are removed when compiling, and `lib` says where the code runs — [TS_S01.md §1](../../../../../ts/md/TS_S01.md#1-what-is-typescript), [TS_S03.md §3](../../../../../ts/md/TS_S03.md#3-language--environment-target--lib)
> **Also uses:** object type aliases & arrays of them (TS_S02 §9, TS_S04), literal types (TS_S02 §8), return types (TS_S02 §10), classes: constructor shortcut, `private`, `readonly` (TS_S06 §3–5), typed `querySelector` (TS_S15 §5), `filter` / `map` (JS S11)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then `node dist/plants.js` in the terminal **and** open `index.html` in Chrome → console + page

## Goal

You rebuild the plant helper in TypeScript: typed data, typed functions, and a class with `private` and `readonly`. Then you look at what's left of all these types in the compiled JavaScript (nothing), and you find out how TypeScript knows that `document` and `console` exist. You train the idea of §2 from the TypeScript side: the types live only at compile time, and the browser or Node.js runs plain JavaScript.

## Revise first (10 min)

- [TS_S01 §1 What Is TypeScript?](../../../../../ts/md/TS_S01.md#1-what-is-typescript): a JavaScript superset, static typing.
- [TS_S02 §9 Type Aliases](../../../../../ts/md/TS_S02.md#9-type-aliases-custom-types) and [§10 Return types](../../../../../ts/md/TS_S02.md#10-functions-return-types-void-never--function-types).
- [TS_S06 §3–5](../../../../../ts/md/TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript): the constructor shortcut, `private`, `readonly`, and what they compile to.
- [TS_S03 §3 `lib`](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows): the built-in type libraries.
- [JS S08 §2 Engine & Runtime](../../../../md/JS_S08.md#2-the-javascript-engine--runtime): the Web APIs are not part of JavaScript.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/plants.ts`: the `plants` data (no types yet) and the `// TODO Task 1` to `// TODO Task 4` markers. **No DOM** in this file, so it can run in Node.js.
- `src/main.ts`: the `// TODO Task 5` marker. Browser only.
- `index.html`: the page of the JS part (`../style.css`). It loads `dist/plants.js`, then `dist/main.js`, both with `defer`.

Neither `.ts` file has `import` or `export`, so both are **scripts**: they share one global scope, in the browser and for TypeScript ([TS_S02 §1](../../../../../ts/md/TS_S02.md#1-setup-running-the-code-with-nodejs), the warning). That's why `main.ts` can use what `plants.ts` declares.

A plant **needs water** when `daysSinceWatered >= everyDays`. With the given data: **Basil, Fern, Mint**.

## Compile and run

```bash
cd Learn/js/exercises/Section02/02_02-what-is-js/ts
tsc                    # src/plants.ts → dist/plants.js, src/main.ts → dist/main.js
node dist/plants.js    # the pure part, in Node.js
```

Then open `index.html` in Chrome for the page. After each change: `tsc` again.

## Tasks

### Task 1 — Type the data (in `plants.ts`)

1. Create the type alias `PlantData` for one plant: `name`, `everyDays`, `daysSinceWatered`.
2. Give `plants` the type "array of `PlantData`".
3. Add a 6th plant on purpose, with a typo: `{ name: 'Aloe', everyDays: 10, daysSinceWaterd: 0 }`. Run `tsc` and write the error (code + message) in a comment. Then delete the plant.

### Task 2 — Typed functions (in `plants.ts`)

Write 3 functions. Each one has a typed parameter (if any) **and** a return type:

| Function | Returns |
|---|---|
| `whereAmI()` | `'browser'` or `'Node.js'`, nothing else (use a union of 2 literal types as the return type). Test `typeof document`, like in the JS part. |
| `needsWater(plant)` | `true` or `false`: the rule, written **only here** |
| `getThirstyNames(list)` | a new array with the **names** of the plants that need water. Use `filter` with `needsWater`, then `map`. |

`whereAmI()` → `'Node.js'` with `node dist/plants.js` · `getThirstyNames(plants)` → `['Basil', 'Fern', 'Mint']`

Log 2 lines (names joined with `', '`):

```
🌱 Running in: Node.js
Thirsty: Basil, Fern, Mint
```

Then, in `whereAmI`, return `'node'` instead of `'Node.js'` on purpose. Write the error, then undo.

### Task 3 — A class with `private` and `readonly` (in `plants.ts`)

1. Write the class `Plant`, using the **constructor shortcut** only (no property lines in the class body):
   - `name`: public and `readonly` (a plant never changes its name)
   - `everyDays` and `daysSinceWatered`: `private`
   - `needsWater(): boolean`
   - `water(): void`: sets `daysSinceWatered` to `0`
2. Create `plantObjects`: one `Plant` per item of `plants`, with `map` and `new`.
3. Log the thirsty names found with the `needsWater()` **method**:

```
OOP: Basil, Fern, Mint
```

4. Add these 2 lines at the end of the file, one at a time. Run `tsc`, write each error, then delete the line:

```ts
plantObjects[0].daysSinceWatered = 0;
plantObjects[0].name = 'Mint';
```

### Task 4 — What's left, and where the code runs

1. Run `tsc` and open `dist/plants.js` next to `src/plants.ts`. In the Task 4 comment, list the TypeScript parts that are **gone** (at least 5), and write what the constructor shortcut became.
2. Run `node dist/plants.js`: you get the 3 lines of Tasks 2–3, with `Node.js`.
3. In `tsconfig.json`, change `lib` to `["es2022"]` (no `"dom"`) and run `tsc`. Write which names are now errors. Why is `console` one of them, even though Node.js has a `console` too?
4. Put `"dom"` back and run `tsc` again (0 errors).

### Task 5 — The page (in `main.ts`, browser only)

1. Select the elements with typed `querySelector` / `querySelectorAll`: all `.plant` (`<li>`), `.summary` (`<p>`), `.btn--water` (`<button>`).
2. Write `updateUI(): void`. It reads `plantObjects` and:
   - gives `thirsty` to the `.plant` element at index `i` when `plantObjects[i]` needs water, and removes it when not
   - sets `.summary` to `3 plants need water 💧` (the number is counted), or to `All plants are happy 🌿` when the number is `0`
3. Call `updateUI()` when the page loads.
4. On a click on `.btn--water`: water every plant (the `water()` method), call `updateUI()`, and hide the button with `hidden`.

## Rules

- `plants.ts` never uses the DOM (except `typeof document` in `whereAmI`). `node dist/plants.js` runs with no error.
- No `any`. Every function has a return type.
- The rule "needs water" is written twice only: in `needsWater()` and in the `Plant` method. `main.ts` never compares the numbers.
- The click changes the **data** (`water()`), then `updateUI()` shows it. No class is added or removed outside `updateUI()`, except `hidden`.
- Change the looks only with `classList`.

## Expected result

**Terminal** (`node dist/plants.js`):

```
🌱 Running in: Node.js
Thirsty: Basil, Fern, Mint
OOP: Basil, Fern, Mint
```

**Chrome console:** the same 3 lines, with `browser`.

**Page:** on load, Basil, Fern and Mint look thirsty and the summary says `3 plants need water 💧`. After a click on **💧 Water all**: no card is thirsty, the summary says `All plants are happy 🌿`, and the button is gone.

## Done when

- [ ] Task 1: `PlantData`, `plants` typed, and the typo error written down
- [ ] Task 2: 3 typed functions, the 2 lines, and the `'node'` error written down
- [ ] Task 3: the `Plant` class with the shortcut, `OOP: …`, and the 2 errors written down
- [ ] Task 4: the "gone" list, the constructor answer, and the `lib` answers
- [ ] Task 5: the page on load and after the click
- [ ] Rules: no DOM in `plants.ts`, no `any`, the rule not repeated in `main.ts`

## Bonus (optional)

Write an interface `Waterable` with the 2 methods `needsWater(): boolean` and `water(): void`, and make `Plant` implement it ([TS_S06 §14](../../../../../ts/md/TS_S06.md#14-implementing-interfaces)). Then remove `water()` from the class: what does `tsc` say? Is anything about `Waterable` left in `dist/plants.js`?

## Hints

<details><summary>Task 1</summary>

An array of a custom type is the type + `[]` ([TS_S04 §4](../../../../../ts/md/TS_S04.md#4-the-output-types-investmentresult--calculationresult)). With the type on the variable, TypeScript checks every object in the array, even the ones you add later ([TS_S04 §7](../../../../../ts/md/TS_S04.md#7-compiling--running-the-calculator), the errors).

</details>

<details><summary>Task 2</summary>

A return type goes after the `)` of the parameter list: `function whereAmI(): 'browser' | 'Node.js' { … }`. `filter(needsWater)` works because `needsWater` takes one `PlantData` and returns a boolean.

</details>

<details><summary>Task 3</summary>

`constructor(public readonly name: string, private everyDays: number, …) {}`: a modifier in front of a parameter creates the property and assigns it ([TS_S06 §3](../../../../../ts/md/TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript)). The constructor body stays empty.

</details>

<details><summary>Task 4</summary>

Look for the type alias, the `: type` parts, the return types, `private`, `public`, `readonly`. For `lib`: without `"dom"`, TypeScript only knows the JavaScript language itself ([TS_S03 §3](../../../../../ts/md/TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)). Is `console` part of the language, or something the environment gives you ([JS S08 §2](../../../../md/JS_S08.md#2-the-javascript-engine--runtime))?

</details>

<details><summary>Task 5</summary>

`document.querySelector<HTMLParagraphElement>('.summary')!`: the type argument says which element it is, and `!` says it's never `null` ([TS_S15 §5](../../../../../ts/md/TS_S15.md#5-creating-a-vite-project), the `main.ts` part). `classList.toggle('thirsty', condition)` adds or removes the class in one line.

</details>
