# 09.23 TS — Challenge #4, Typed: CSS → JS property names, typed

> **TS part of:** [09.23 — Challenge #4 (strings)](../exercise.md) (the same converter page; do the JS part first)
> **Main topic:** `querySelector('.input')` gives an `Element`, which has no `value`: the element type (`querySelector<HTMLTextAreaElement>`, or a tag-name selector like `'textarea'`) unlocks it; the rest of a destructured `split` is a `string[]`; and, as a bonus, the same camelCase conversion done by TypeScript itself on **types** — [TS_S15.md §5](../../../../../ts/md/TS_S15.md#the-project-folder), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)
> **Also uses:** rest in destructuring (TS_S05 §7), return types (TS_S02 §10), a typed empty array (TS_S04 §5), template literal & conditional types, `infer`, `Capitalize` (TS_S10 §11–15, bonus)
> **Time:** ~45 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → page + console

## Goal

You build the CSS → JS name converter again, typed. The conversion itself is a typed function, and the page part shows the most common DOM error in TypeScript: an element found by its **class** is just an `Element`, so its `value` doesn't exist for TypeScript, even though the page has a textarea. You fix it with the element type, and compare with a tag-name selector, where TypeScript finds the type by itself. In the bonus, TypeScript converts `'border-top-left-radius'` to `'borderTopLeftRadius'` without running any code. You train typing the DOM elements you read from.

## Revise first (10 min)

- [TS_S15 §5 The project folder](../../../../../ts/md/TS_S15.md#the-project-folder): `querySelector<HTMLDivElement>`.
- [TS_S02 §11 Type narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if): `if (!el) throw …`.
- [TS_S05 §7 Array destructuring](../../../../../ts/md/TS_S05.md#array-destructuring): the rest element.
- [JS S09 §23 Challenge #4](../../../../md/JS_S09.md#23-challenge-4--camelcase).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the converter page of the JS part (`../style.css`): `textarea.input` (filled with 5 properties), `.btn-convert` and `pre.output`. It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_23-css-to-camelcase/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Convert one name

Write `toCamel(property: string): string` like the JS part (rest pattern, a loop over the other words, `join('')`). Hover over `first` and `rest`. Test it:

```
backgroundColor
borderTopLeftRadius
margin
```

(`toCamel('background-color')`, `toCamel('  border-top-left-radius ')`, `toCamel('margin')`.)

### Task 2 — Read the textarea on click

1. Select the textarea with `document.querySelector('.input')` and read `.value`: write the error.
2. Hover over `document.querySelector('textarea')` (a tag name instead of a class): what type does TypeScript give it? Why can't it do the same for `'.input'`?
3. Select the textarea, the button and the `pre` with their element types (`querySelector<…>`), and check all 3 for `null` with one `throw`. On click, log the textarea's `value` once to see the raw text, then remove that log.

### Task 3 — One line per property

In the click handler, split the text into lines. Hover over the result.

### Task 4 — Align and number with ✅

Loop with `.entries()`, like the JS part, and hover over `i` and `row`. **Console** after a click:

```
backgroundColor       ✅
fontSize              ✅✅
borderTopLeftRadius   ✅✅✅
zIndex                ✅✅✅✅
margin                ✅✅✅✅✅
```

### Task 5 — Show it on the page too

Collect the lines in a typed empty array, and write them into `.output` joined with `'\n'`. Add 2 lines of your own in the textarea and click again.

## Rules

- No `any`, no `as`, no `!`.
- `toCamel` works for any number of words, and returns a string; only the click handler logs and writes the page.
- Every element has its element type and is checked for `null`.

## Expected result

`tsc` prints nothing. **Console** on load, then after a click:

```
backgroundColor
borderTopLeftRadius
margin
backgroundColor       ✅
fontSize              ✅✅
borderTopLeftRadius   ✅✅✅
zIndex                ✅✅✅✅
margin                ✅✅✅✅✅
```

**Page:** `.output` shows the same 5 aligned lines.

## Done when

- [ ] Task 1: `toCamel`, and the types of `first` and `rest`
- [ ] Task 2: the `value` error on an `Element`, the tag-name selector, 3 typed elements
- [ ] Task 3: split into lines
- [ ] Task 4: aligned and numbered
- [ ] Task 5: the same output on the page
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

TypeScript can do the conversion on **types**. Read it slowly, it only uses features of [TS_S10](../../../../../ts/md/TS_S10.md#11-exploring-template-literal-types) (template literal types, a conditional type, `infer`, `Capitalize`), and it calls itself for the rest of the name:

```ts
type CamelCase<S extends string> = S extends `${infer Head}-${infer Tail}`
  ? `${Head}${Capitalize<CamelCase<Tail>>}`
  : S;
```

Hover over `CamelCase<'border-top-left-radius'>`. Write `const check: CamelCase<'z-index'> = 'zindex';` once: write the error. Which of the 2 conversions runs in the browser?

## Hints

<details><summary>Task 2</summary>

TypeScript can't read your HTML: from a class selector, it only knows "some element". From a tag name, it knows exactly which element (`'textarea'` → `HTMLTextAreaElement`). `querySelector<HTMLTextAreaElement>('.input')` tells it yourself.

</details>

<details><summary>Task 4</summary>

`.entries()` on a `string[]` gives `[number, string]` pairs. `` `${toCamel(row).padEnd(22)}${'✅'.repeat(i + 1)}` ``.

</details>
