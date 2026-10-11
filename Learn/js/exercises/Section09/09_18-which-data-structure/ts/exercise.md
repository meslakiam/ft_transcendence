# 09.18 TS — The Right Structure, and Its Type: Chat app data, typed

> **TS part of:** [09.18 — Which Data Structure to Use?](../exercise.md) (the same chat data; do the JS part first)
> **Main topic:** in TypeScript, choosing a structure means choosing its **type** too: `string[]`, `Set<string>`, an object type with a method, `Map<Conversation, number>`; a counter read from a Map may be `undefined`; and data from `JSON.parse` is `any`, so you treat it as `unknown` and check it with a type predicate — [TS_S02.md §13](../../../../../ts/md/TS_S02.md#13-the-unknown-type), [TS_S07.md §6](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates)
> **Also uses:** `Set<T>` & `Map<K, V>` (TS_S08 §9), function types for methods (TS_S02 §10), literal types (TS_S02 §8), tuples (TS_S02 §6), `JSON.parse` gives `any` (TS_S17 §9)
> **Time:** ~55 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You choose a structure for each kind of chat data again, and this time you also write the type it gets. Building them, the types catch a wrong theme in the settings method, an `undefined` counter, and a global name that is already taken. The last one is the most realistic: the server's JSON. `JSON.parse` returns `any`, which turns every check off, so you declare the result as `unknown` and write a type predicate that checks the data before the code uses it. You train choosing the structure and the type together, and never trusting data from outside.

## Revise first (10 min)

- [TS_S02 §13 The `unknown` Type](../../../../../ts/md/TS_S02.md#13-the-unknown-type): `unknown` makes you check.
- [TS_S07 §6 Type predicates](../../../../../ts/md/TS_S07.md#6-outsourcing-type-guards-type-predicates).
- [TS_S17 §9 Reading the file properly](../../../../../ts/md/TS_S17.md#reading-the-file-properly): `JSON.parse` gives `any`.
- [JS S09 §18 Which Data Structure to Use?](../../../../md/JS_S09.md#18-which-data-structure-to-use).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `text` and `json` of the JS part, the 8 needs of Task 1 with blanks, and one `// TODO Task N` marker per task.
- `index.html`: the chat page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section09/09_18-which-data-structure/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Choose: the structure, and its type

For each of the 8 needs, write the structure (**array**, **Set**, **object** or **Map**), its **TypeScript type** (e.g. `Set<string>`, `Map<string, number>`, or an object type you'd create), and the reason in a few words.

### Task 2 — Online users

The Set starts empty: set its type at `new`. Then like the JS part:

```
Online (2): nadia, lina
```

### Task 3 — Settings with a method

Create `type Theme = 'light' | 'dark';` and `type Settings` with `theme`, `fontSize` and the method `toggleTheme(): Theme`. Build `settings` with that type, like the JS part. Misspell `'dark'` as `'drak'` inside `toggleTheme` once: write the error.

```
Theme: dark
```

### Task 4 — Unread counts by conversation

Create `type Conversation = { title: string };`, the 2 conversations, and `unread` as a `Map<Conversation, number>`. Write the JS part's line `unread.set(convFamily, unread.get(convFamily) + 1);` first: write the error. Fix it with `??`:

```
Family: 4 unread
Work: 12 unread
```

### Task 5 — Word frequency

1. Count the words of `text` into a `Map<string, number>` (set at `new`), like the JS part.
2. Find the most used word: keep the best entry in a variable that is a tuple or `undefined`. Call that variable `top` first: write the error. Why is `top` already taken in this file? Rename it.

```
Words: 6 different · most used: tea (3)
```

### Task 6 — Banned words

`banned` is a Set made from `['noob', 'cheater']`: hover over it. Write `clean(message: string): string` like the JS part:

```
you are a *** and a ***
```

### Task 7 — JSON from the server

1. Hover over `JSON.parse(json)`. Store it in `raw` and write `raw.nmae.toUpperCase()` once: does it compile? What happens when it runs? Remove it.
2. Store it as `const data: unknown = JSON.parse(json);` and write `data.name` once: write the error.
3. Create `type ServerUser = { id: number; name: string; tags: string[] };` and write `isServerUser(value: unknown): value is ServerUser`: it checks that `value` is an object, not `null`, and has an `id` number, a `name` string and a `tags` array (`Array.isArray`). In `if (isServerUser(data))`, hover over `data`, then log:

```
Nadia: 2 unique tags (js, css)
```

## Rules

- No `any` in your code (`raw` is only for the Task 7 test), no `as`.
- Every Set and Map has known types. Each task uses the structure you chose in Task 1.
- `clean` and `toggleTheme` have return types.

## Expected result

`tsc` prints nothing. **Console:**

```
Online (2): nadia, lina
Theme: dark
Family: 4 unread
Work: 12 unread
Words: 6 different · most used: tea (3)
you are a *** and a ***
Nadia: 2 unique tags (js, css)
```

## Done when

- [ ] Task 1: 8 choices, each with a type and a reason
- [ ] Task 2: a typed empty Set
- [ ] Task 3: `Settings` with a typed method, the `'drak'` error
- [ ] Task 4: `Map<Conversation, number>`, the `undefined` error and `??`
- [ ] Task 5: the frequency Map, the `top` error, the most used word
- [ ] Task 6: `clean` with a Set
- [ ] Task 7: `any` from `JSON.parse`, `unknown`, and the type predicate
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, need 8: a `Map<string, Set<string>>` from each emoji to the users who reacted. Write `react(emoji: string, user: string): void`: when the emoji has no Set yet, create one first. `react('👍', 'nadia')`, `react('👍', 'omar')`, `react('👍', 'nadia')`, `react('❤️', 'lina')` → `👍 2 · ❤️ 1`.

## Hints

<details><summary>Task 4</summary>

`get` returns `number | undefined`: TypeScript can't know that the conversation is in the Map, and `undefined + 1` is `NaN`. `(unread.get(convFamily) ?? 0) + 1` handles a first message too.

</details>

<details><summary>Task 5</summary>

This file is a script (no `import`/`export`), so its top-level names share the global scope with the browser's globals, like `name` in [TS_S05 §7](../../../../../ts/md/TS_S05.md#name-clashes). `top` is one of them (`window.top`).

</details>

<details><summary>Task 7</summary>

`any` turns the checks off: a typo compiles, and crashes later. `unknown` keeps them on: you can't read anything until you've checked. The checks are the ones of [TS_S02 §13](../../../../../ts/md/TS_S02.md#13-the-unknown-type): `typeof value === 'object' && !!value && 'name' in value && typeof value.name === 'string' && …`. Return the whole check from the predicate.

</details>
