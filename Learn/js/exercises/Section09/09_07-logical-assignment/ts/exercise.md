# 09.07 TS — Logical Assignment and Narrowing: Clean up shop records, typed

> **TS part of:** [09.07 — Logical Assignment Operators](../exercise.md) (the same 3 shop records; do the JS part first)
> **Main topic:** after `s.rating ??= 3`, TypeScript **narrows** `s.rating` to `number`, and after `s.tags ??= []` it knows the array exists, so the `push` that crashed in JavaScript only compiles once the `??=` is there; but narrowing a property doesn't change the type of the whole object — [TS_S02.md §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if), [TS_S02.md §15](../../../../../ts/md/TS_S02.md#15-nullish-coalescing)
> **Also uses:** optional properties (TS_S02 §14), `null` in a union (TS_S02 §11), the `in` operator (TS_S07 §3), arrow functions with types (TS_S05 §3)
> **Time:** ~35 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You clean the shop records again, with a `Shop` type that says which fields may be missing. Each logical assignment now changes what TypeScript knows: hover before and after `??=` and the type gets narrower. The missing `tags` array, a runtime crash in the JS part, becomes a compile error until the `??=` line is there. Dar Salam's lost `0` still compiles: types can't tell a real rating from a missing one. You train reading narrowing line by line.

## Revise first (10 min)

- [TS_S02 §11 Type narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if): after a check, TypeScript knows more.
- [TS_S02 §14 Optional properties](../../../../../ts/md/TS_S02.md#optional-properties) and [§15 Nullish Coalescing](../../../../../ts/md/TS_S02.md#15-nullish-coalescing).
- [TS_S07 §3 The `in` operator](../../../../../ts/md/TS_S07.md#3-more-on-type-guards-the-in-operator).
- [JS S09 §7 Logical Assignment Operators](../../../../md/JS_S09.md#7-logical-assignment-operators).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `makeShops()` of the JS part (no return type yet), `describe` **commented out** (it has no types yet), `let shops = makeShops();`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the shop page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_07-logical-assignment/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — A `Shop` type, then `||=`

1. Hover over `makeShops` and write the type of what it returns. Create `type Shop`: a `name`, an optional `rating` that may also be `null`, an optional `owner`, and an optional `tags` array. Give `makeShops` the return type `Shop[]`.
2. Uncomment `describe`: write the error. Give it a typed parameter and the return type `string`.
3. Like the JS part, log `--- ||=`, set the default rating with `||=`, and log every shop:

```
--- ||=
Dar Salam · rating 3 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
```

4. Answer in a comment: why can't TypeScript see that Dar Salam's real `0` was replaced?

### Task 2 — `??=`, and the type after it

Start again with `shops = makeShops();`, log `--- ??=`, and set the rating with `??=`. Hover over `s.rating` **before** the `??=` line, then on the line **after** it: write both types.

```
--- ??=
Dar Salam · rating 0 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
```

### Task 3 — `&&=`

1. Like the JS part, hide every existing owner with `&&=`, log `--- &&=` and the shops. Hover over `s.owner` after the `&&=` line: why is `undefined` still in the type?

```
--- &&=
Dar Salam · rating 0 · owner <hidden> · tags none
Café Luna · rating 3 · owner <hidden> · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
```

2. Prove that Riad Tea didn't get an `owner` key, with the `in` operator (`const riad = shops[2];`):

```
Riad Tea has an owner key: false
```

### Task 4 — `??=` before using an array

1. Log `--- tags`. In the loop, write only `s.tags.push('new');` first: write the error. In the JS part, what happened on this line for Dar Salam?
2. Add `s.tags ??= [];` before the `push`. Run `tsc`, and hover over `s.tags` on the `push` line:

```
--- tags
Dar Salam · rating 0 · owner <hidden> · tags new
Café Luna · rating 3 · owner <hidden> · tags coffee, new
Riad Tea · rating 3 · owner undefined · tags new
```

3. Why wasn't Café Luna's array replaced?

### Task 5 — The long forms

In comments, write the long form of each operator, like the JS part. Then replace `s.tags ??= [];` with its long form for a moment: does the `push` still compile? Put the short form back, and write for each task why its operator was the right choice.

## Rules

- No `any`, no `as`, no `!`.
- Tasks 1–4: one logical assignment per shop, in a `for-of` loop. No `if`, no ternary.
- Never change `makeShops`' data or what `describe` prints.

## Expected result

`tsc` prints nothing. **Console:**

```
--- ||=
Dar Salam · rating 3 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
--- ??=
Dar Salam · rating 0 · owner Youssef Amrani · tags none
Café Luna · rating 3 · owner Salma Idrissi · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
--- &&=
Dar Salam · rating 0 · owner <hidden> · tags none
Café Luna · rating 3 · owner <hidden> · tags coffee
Riad Tea · rating 3 · owner undefined · tags none
Riad Tea has an owner key: false
--- tags
Dar Salam · rating 0 · owner <hidden> · tags new
Café Luna · rating 3 · owner <hidden> · tags coffee, new
Riad Tea · rating 3 · owner undefined · tags new
```

## Done when

- [ ] Task 1: `Shop`, the typed `describe`, `||=`, and why the lost `0` compiles
- [ ] Task 2: `??=`, and the type before and after it
- [ ] Task 3: `&&=`, the type after it, and the `in` check
- [ ] Task 4: the `push` error, then `??=` and the narrowed type
- [ ] Task 5: the 3 long forms, and the long form still narrows
- [ ] Rules: no `any`, no `!`, `tsc` gives 0 errors

## Bonus (optional)

Create `type CleanShop` (the same 4 fields, all **required**, `rating` a plain `number`) and write `normalize(shop: Shop): CleanShop`. First try it with 3 `??=` lines on `shop`, then `return shop;`: write the error. Each property was narrowed, so why is `shop` still a `Shop`? Then return a **new** object built with spread and `??` instead. `normalize(makeShops()[2])` → `{ name: 'Riad Tea', rating: 3, owner: 'unknown', tags: [] }`.

## Hints

<details><summary>Task 1</summary>

`rating: 0` and a missing rating are different **values**, but `0 ||= 3` and `undefined ||= 3` look the same to the types: both end as a `number`.

</details>

<details><summary>Task 2</summary>

`??=` only assigns when the value is `null` or `undefined`, and then assigns a `number`. After the line, TypeScript knows that the property can't be `null` or `undefined` anymore: it's narrowed, like after an `if` check.

</details>

<details><summary>Task 4</summary>

`tags` is optional, so `s.tags` is `string[] | undefined`, and you can't call `push` on `undefined`. After `s.tags ??= [];`, it's a `string[]` for sure.

</details>
