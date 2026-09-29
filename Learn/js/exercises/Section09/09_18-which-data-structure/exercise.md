# 09.18 — Which Data Structure to Use?: Chat app data

> **Main topic:** choosing between arrays, Sets, objects and Maps: simple list vs key/value, duplicates or not, methods, key types, JSON — [JS_S09.md §18](../../../md/JS_S09.md#18-which-data-structure-to-use)
> **Also uses:** Sets (S09 §14), Maps (S09 §16–17), `split` (S09 §22), `JSON.parse` (S16), `??` (S09 §6)
> **Time:** ~55 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A chat app handles 8 kinds of data. For each one, you choose the best structure with the lesson's decision tree and tables, and write why. Then you build 6 of them for real, and see how the right choice makes the code short.

## Revise first (10 min)

- [S09 §18 Which Data Structure to Use?](../../../md/JS_S09.md#18-which-data-structure-to-use): the 3 sources of data, the decision, and the 2 tables.

## Starting point

- `script.js`: a `text` of today's words, a `json` string from the server, a list of 8 needs to choose for (Task 1), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Choose

For each of the 8 needs in `script.js`, write **array**, **Set**, **object** or **Map**, and the reason in a few words (use the words of the tables: order, duplicates, unique, methods, key type, JSON, performance).

### Task 2 — Online users

Build `online`: `add` `'nadia'`, `'omar'`, `'nadia'` again (a second tab), then Omar logs out, then `'lina'` logs in.

```
Online (2): nadia, lina
```

### Task 3 — Settings with a method

Build `settings` with `theme: 'light'`, `fontSize: 16`, and a method `toggleTheme()` that switches the theme and returns the new one:

```
Theme: dark
```

### Task 4 — Unread counts by conversation

2 conversation objects: `{ title: 'Family' }` and `{ title: 'Work' }`. Build `unread`: the Family conversation has 3 unread messages, Work has 12. A new Family message arrives: add 1 (read the current value, then `set`). Log both:

```
Family: 4 unread
Work: 12 unread
```

Why couldn't a plain object do this job? (Think of 09.16 Task 5.)

### Task 5 — Word frequency

Count each word of `text` into a Map (split on spaces, `??` for the first time a word is seen). Then find the most used word:

```
Words: 6 different · most used: tea (3)
```

### Task 6 — Banned words

`banned` is a Set: `'noob'` and `'cheater'`. Write `clean(message)`: it returns the message with every banned word replaced by `***` (split into words, check each one with `has`, join again).

```
you are a *** and a ***
```

(From `clean('you are a noob and a cheater')`.) Why is a Set a better choice than an array here, for a chat with millions of messages?

### Task 7 — JSON from the server

`JSON.parse(json)` turns the JSON **text** into a real object. Parse it, then turn its `tags` into a Set to remove the duplicate:

```
Nadia: 2 unique tags (js, css)
```

## Rules

- Each task uses the structure you chose in Task 1 (fix Task 1 if you change your mind).
- No loops to remove duplicates: Sets.
- `clean` returns a string; it doesn't log.

## Expected result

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

- [ ] Task 1: 8 choices with a reason
- [ ] Task 2: a Set of online users
- [ ] Task 3: an object with a method
- [ ] Task 4: a Map with object keys, and why not an object
- [ ] Task 5: a word-frequency Map and the top word
- [ ] Task 6: `clean` with a Set, and why a Set
- [ ] Task 7: JSON → object → Set

## Bonus (optional)

Need 8 (emoji reactions, one per user): build a `Map` from each emoji to a `Set` of users. `react('👍', 'nadia')`, `react('👍', 'omar')`, `react('👍', 'nadia')`, `react('❤️', 'lina')` → log `👍 2 · ❤️ 1`.

## Hints

<details><summary>Task 1</summary>

List of values → array (order, duplicates) or Set (unique, fast `has`). Key/value → object (methods, JSON, string keys) or Map (any key type, easy to loop, `size`).

</details>

<details><summary>Task 4</summary>

`unread.set(convFamily, unread.get(convFamily) + 1);`. An object would turn both conversation objects into the same string key `'[object Object]'`.

</details>

<details><summary>Task 5</summary>

`for (const word of text.split(' ')) freq.set(word, (freq.get(word) ?? 0) + 1);`

</details>

<details><summary>Task 6</summary>

`banned.has(word)` checks directly, however big the Set is. An array's `includes` has to walk the list word by word.

</details>
