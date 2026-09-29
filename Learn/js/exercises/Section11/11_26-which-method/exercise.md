# 11.26 — Which array method to use? To-do list wishes

> **Main topic:** choosing the right method by asking "I want...": to mutate the original, a new array, an index, an element, to know if it includes, a string, a single value, or just to loop; plus the extra tools (`Object.groupBy`, `Array.from`, `[...new Set()]`) — [JS_S11.md §26](../../../md/JS_S11.md#26-which-array-method-to-use)
> **Also uses:** every method of S11, spread on objects (S09 §3)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A to-do app has 15 wishes. For each one, **first** decide which method fits and write its name in the comment, **then** write the code. The goal is to pick without thinking twice, using the "I want..." table.

## Revise first (10 min)

- [S11 §26 Which Array Method to Use?](../../../md/JS_S11.md#26-which-array-method-to-use): read the table line by line, and the "More tools" list.

## Starting point

- `script.js`: `tasks` (5 objects: `id`, `title`, `done`, `priority` from 1 to 3), and one `// Wish N — method:` comment per wish.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The 15 wishes

For each wish: fill in the method name in its comment (from the table), then write the code that logs the line.

| # | I want... | Log |
|---|---|---|
| 1 | a new array: only the titles | `1. Titles: Buy bread, Call mom, Pay rent, Read a book, Gym` |
| 2 | a new array: only the tasks not done (show their titles) | `2. Open: Call mom, Pay rent, Read a book` |
| 3 | an element: the first task with priority 3 | `3. First urgent: Pay rent` |
| 4 | an index: where is the task with id `105`? | `4. Position of task 105: 4` |
| 5 | an element: the **last** task not done | `5. Last open: Read a book` |
| 6 | an element by position: the last task | `6. Last task: Gym` |
| 7 | to know: is at least one done? are all done? | `7. Any done: true · all done: false` |
| 8 | a single value: how many are done (no `filter`) | `8. Done count: 2` |
| 9 | a string: all titles with ` \| ` between | `9. Buy bread \| Call mom \| Pay rent \| Read a book \| Gym` |
| 10 | a new array: sorted by priority (1 first), **without** changing `tasks` | `10. By priority: Call mom, Gym, Buy bread, Read a book, Pay rent` |
| 11 | groups: `todo` and `done` | `11. todo: 3 · done: 2` |
| 12 | unique values: the priorities used | `12. Priorities used: 2, 1, 3` |
| 13 | a new array with one item replaced: a copy where `Call mom` is done | `13. Call mom done in copy: true · in original: false` |
| 14 | a new array from scratch: 7 day labels | `14. Days: D1, D2, D3, D4, D5, D6, D7` |
| 15 | to mutate the original: add `{ id: 106, title: 'Water plants', done: false, priority: 2 }` at the end | `15. Tasks now: 6` |

### Task 2 — Explain 3 choices

In comments, answer:

1. Wish 3 and wish 2 both use a condition. Why does one return **one** element and the other an **array**?
2. Wish 10: which method in the table would **also** sort, and why is it the wrong choice here?
3. Wish 13: why must the new item be a **new object** (`{ ...tasks[1], done: true }`) and not `tasks[1]` with `done` changed?

## Rules

- One method (or one short chain) per wish, and its name in the comment **before** you write the code.
- Wishes 1–14 never change `tasks`. Only wish 15 does, and it runs last.
- No `for` loops at all.

## Expected result

```
1. Titles: Buy bread, Call mom, Pay rent, Read a book, Gym
2. Open: Call mom, Pay rent, Read a book
3. First urgent: Pay rent
4. Position of task 105: 4
5. Last open: Read a book
6. Last task: Gym
7. Any done: true · all done: false
8. Done count: 2
9. Buy bread | Call mom | Pay rent | Read a book | Gym
10. By priority: Call mom, Gym, Buy bread, Read a book, Pay rent
11. todo: 3 · done: 2
12. Priorities used: 2, 1, 3
13. Call mom done in copy: true · in original: false
14. Days: D1, D2, D3, D4, D5, D6, D7
15. Tasks now: 6
```

## Done when

- [ ] Task 1: 15 method names written before the code, 15 lines match
- [ ] Task 2: 3 choices explained in comments
- [ ] `tasks` changes only in wish 15

## Bonus (optional)

Cover the "Method" column of your comments, read only the "I want..." column of the table in §26, and say the method out loud for each line. Then write 3 new wishes of your own for `tasks` that use methods you did not use yet (`findLastIndex`, `toReversed`, `flatMap`...).

## Hints

<details><summary>Wish 8</summary>

A counter with `reduce`: start at `0`, add 1 when the task is done, else keep the count.

</details>

<details><summary>Wish 13</summary>

"One item replaced, new array" is one line in the table. The new item is a copy of `tasks[1]` with one property changed (spread in an object literal).

</details>
