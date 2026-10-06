# 03.09 TS — What Array Methods Return: Restaurant waiting list, typed

> **TS part of:** [03.09 — Basic Array Methods](../exercise.md) (the same waiting list and door screen; do the JS part first)
> **Main topic:** the **types** of the array methods: `push` and `unshift` give a `number`, `shift` and `pop` give `string | undefined` because the list can be empty, and `includes` / `indexOf` only accept the type of the elements — [TS_S02.md §6](../../../../../ts/md/TS_S02.md#arrays-inferred), [TS_S02.md §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)
> **Also uses:** rest parameters in `push` (TS_S05 §6), `?.` (TS_S02 §11), typed DOM elements (TS_S02 §12, TS_S15 §5), `Number()` (JS S02 §13), events (JS S07 §3)
> **Time:** ~60 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console + page

## Goal

You run the restaurant's waiting list again, and this time you read the type of every method before you use it. TypeScript knows that removing someone from an empty list gives `undefined`, so the empty-list case of the JS part's door screen becomes something the compiler makes you handle. The `'23'` ticket bug is found before the page runs. You train hovering over a method to learn what it takes and what it gives back.

## Revise first (10 min)

- [TS_S02 §6 Arrays](../../../../../ts/md/TS_S02.md#arrays-inferred): an array of strings only takes strings.
- [TS_S05 §6 Rest parameters](../../../../../ts/md/TS_S05.md#three-dots-in-the-parameter-list): what the hover over `push` means.
- [TS_S02 §11 Narrowing with `if`](../../../../../ts/md/TS_S02.md#type-narrowing-with-if) and [`?.`](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining).
- [JS S03 §9 Basic Array Methods](../../../../md/JS_S03.md#9-basic-array-methods): the table of what each method returns.

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `waitingList`, `tickets`, and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the door screen of the JS part (`../style.css`): an `<input id="name">`, 4 buttons (`.btn-add`, `.btn-vip`, `.btn-seat`, `.btn-leave`), an empty `<ul class="queue">` and a `<p class="message">`. It loads `dist/app.js`.
- `../style.css` styles `li.queue__item` and `li.queue__item--first`.

## Compile and run

```bash
cd Learn/js/exercises/Section03/03_09-array-methods/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — Add people

1. Hover over `push` in `waitingList.push(…)` and write what VS Code shows. What does `...items: string[]` mean, and what is the `number` at the end?
2. Add `waitingList.push(42);` on purpose: write the error, delete it.
3. Like the JS part, add `Sara` at the end and `Mr. Alami` at the start. Store what each method returns, and use it in the messages:

```
Sara added. People waiting: 4
Mr. Alami (VIP) added first. People waiting: 5
```

### Task 2 — Remove people

1. Remove the first person twice and the last person once, storing who it was each time. Log the messages of the JS part, and the list:

```
Table ready for: Mr. Alami
Table ready for: Omar
Sara left the list.
Waiting: Lina, Karim
```

2. Hover over the names that `shift()` and `pop()` gave you, and write their type. Why can there be **no** name?
3. The host wants the next name in capitals on the big screen. Add `console.log(…toUpperCase());` on the first seated name: run `tsc` and write the error. Then write it with `?.` instead: `tsc` is happy. What would it log if the list were empty? Delete the line.

### Task 3 — Where am I?

Write `positionOf(name: string): string` with `indexOf`, like the JS part:

```
Lina is number 1 on the list
Karim is number 2 on the list
Sara is not on the list
```

Then add `waitingList.indexOf(5);` on purpose: write the error, delete it.

### Task 4 — Check a ticket

A ticket number typed in an input arrives as a string: `const ticketInput = '23';`.

1. Log whether `tickets` includes `ticketInput`, like the JS part. Run `tsc` and write the error. In the JS part, when did you find this bug? And here?
2. Fix it **without** changing the `tickets` array:

```
Ticket 23 is valid: true
```

(The `false` line of the JS part can't compile anymore: that's the point.)

### Task 5 — The door screen

1. Select the elements with `querySelector<…>` and `!`: the input (`HTMLInputElement`), the list (`HTMLUListElement`), the message (`HTMLParagraphElement`) and the 4 buttons.
2. Write `renderQueue(): void` like the JS part: it clears `ul.queue`, adds one `<li class="queue__item">` per person (the first one also gets `queue__item--first`), and shows `Nobody is waiting 🎉` in `.message` when the list is empty. Call it once at the end of the file.
3. The 4 buttons, with the messages and the edge cases of the JS part:

| Button | Method | Message |
|---|---|---|
| `.btn-add` | add the typed name at the end | `<name> added. People waiting: <n>` |
| `.btn-vip` | add the typed name at the start | `<name> (VIP) added first. People waiting: <n>` |
| `.btn-seat` | remove the first | `Table ready for: <name>` |
| `.btn-leave` | remove the last | `<name> left the list.` |

   - Add / VIP with an empty input: only show `Type a name first`.
   - Seat / Leave on an empty list: show `Nobody is waiting 🎉`.

4. For the Seat button, first write `messageEl.textContent = waitingList.shift();` (the name alone), on purpose. Run `tsc` and write the error: TypeScript points at the empty-list case. Then store the name in a `const`, and use an `if` that checks for `undefined` before you build the message.

## Rules

- Every number and name in the messages comes from a method's **return value**, or from `indexOf`.
- No `!` on the result of `shift` or `pop`: check for `undefined` with an `if`.
- No `any`. No `==`: convert the ticket.
- `positionOf` returns a string, it never logs.
- The page list is built only from `waitingList`: after each button, call `renderQueue()`.

## Expected result

`tsc` prints nothing. **Console:**

```
Sara added. People waiting: 4
Mr. Alami (VIP) added first. People waiting: 5
Table ready for: Mr. Alami
Table ready for: Omar
Sara left the list.
Waiting: Lina, Karim
Lina is number 1 on the list
Karim is number 2 on the list
Sara is not on the list
Ticket 23 is valid: true
```

**Page** (it starts with `Lina`, `Karim`): type `Nadia` → **Add** → `Nadia added. People waiting: 3`. **Seat** → `Table ready for: Lina`, and Karim becomes the highlighted first person. Click **Seat** until the list is empty, then once more → `Nobody is waiting 🎉`. **Add** with an empty input → `Type a name first`.

## Done when

- [ ] Task 1: the `push` hover explained, the `42` error, and the 2 messages from return values
- [ ] Task 2: the 4 lines, the `string | undefined` type explained, and the `toUpperCase` error
- [ ] Task 3: `positionOf` with `indexOf` and `-1`, and the `indexOf(5)` error
- [ ] Task 4: the `includes` error found before running, and the fix
- [ ] Task 5: the typed screen, the 4 buttons, the `textContent` error, and the empty cases handled with `if`
- [ ] Rules: messages from return values, no `!` on `shift` / `pop`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, refuse a name that's already on the list (`<name> is already waiting`). Which method tells you that in one call? Then write the check as a function `isWaiting(name: string): boolean`, and hover over it **without** the return type: what did TypeScript infer?

## Hints

<details><summary>Task 1</summary>

`push` has a rest parameter: it takes any number of strings, one by one ([TS_S05 §6](../../../../../ts/md/TS_S05.md#three-dots-in-the-parameter-list), the hover over `push`). It returns the new length.

</details>

<details><summary>Task 2</summary>

`shift` and `pop` return `undefined` when the array is empty, and an array type doesn't say how many elements there are. So their return type is `string | undefined`. `?.` stops at `undefined` and gives `undefined` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#the--operator-optional-chaining)). A template literal accepts `undefined`, that's why the messages compile.

</details>

<details><summary>Task 4</summary>

`includes` on a `number[]` only accepts a `number`: it's the calculator bug of [TS_S01 §2](../../../../../ts/md/TS_S01.md#2-why-would-you-use-typescript-the-calculator-demo). Convert the input once, with `Number()`.

</details>

<details><summary>Task 5</summary>

`textContent` accepts a `string` or `null`, not `undefined`. After `if (seated === undefined) { … return; }`, TypeScript knows `seated` is a `string` ([TS_S02 §11](../../../../../ts/md/TS_S02.md#type-narrowing-with-if)). For the input, `querySelector<HTMLInputElement>('#name')!` gives you `.value` ([TS_S02 §12](../../../../../ts/md/TS_S02.md#12-type-casting-with-as): why a plain element has no `value`).

</details>
