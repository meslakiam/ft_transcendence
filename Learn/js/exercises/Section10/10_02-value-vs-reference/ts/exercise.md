# 10.02 TS — What a Signature Promises: Gym check-in, typed

> **TS part of:** [10.02 — Value vs Reference](../exercise.md) (the same check-in and member; do the JS part first)
> **Main topic:** a parameter type says what a function may do with your object: `Member` lets it change the caller's object without any sign in the signature, `Readonly<Member>` turns every write into an error so the safe version must return a copy; but `readonly` is only a promise of the **type**: a `Readonly<Member>` still fits a function that takes a plain `Member` — [TS_S10.md §15](../../../../../ts/md/TS_S10.md#the-most-common-ones), [TS_S06.md §5](../../../../../ts/md/TS_S06.md#5-readonly)
> **Also uses:** object type aliases (TS_S02 §9), return types & `void` (TS_S02 §10), object spread (TS_S05 §5), a `const` number's literal type (TS_S10 §2)
> **Time:** ~40 min · **Run:** `tsc` in this folder, then open `index.html` in Chrome → console

## Goal

You write the gym's check-in functions again, with a `Member` type. Nothing in `checkIn(cls: string, person: Member)` warns the caller that the member object will change: the types describe shapes, not side effects. You write the safe version with a `Readonly<Member>` parameter, so the compiler refuses every write and pushes you to return a copy. Then you find the limit: the same `Readonly` member is accepted by `renewCard`, which changes it. You train reading what a signature promises, and what it doesn't.

## Revise first (10 min)

- [TS_S10 §15 `Readonly<T>`](../../../../../ts/md/TS_S10.md#the-most-common-ones) and [TS_S06 §5 `readonly`](../../../../../ts/md/TS_S06.md#5-readonly).
- [TS_S05 §5 Spreading an object](../../../../../ts/md/TS_S05.md#spreading-an-object).
- [JS S10 §2 Passing Arguments](../../../../md/JS_S10.md#2-passing-arguments-value-vs-reference).

## Starting point

- `tsconfig.json`: finished (`src/` → `dist/`, `strict`, `noEmitOnError`).
- `src/app.ts`: `VALID_CARD`, `className` and `member` of the JS part (`member` **without** a type), and one `// TODO Task N` marker per task, with blanks for your answers.
- `index.html`: the check-in page (`../style.css`). It loads `dist/app.js`.

## Compile and run

```bash
cd Learn/js/exercises/Section10/10_02-value-vs-reference/ts
tsc            # src/app.ts → dist/app.js
```

Open `index.html` and the console. After each change: `tsc` again, then reload.

## Tasks

### Task 1 — `checkIn`

Create `type Member` and give `member` that type. Write `checkIn(cls: string, person: Member): string` like the JS part (it changes `cls`, `person.visits` and `person.name`). Hover over `VALID_CARD`.

```
SARA IDRISSI → Spinning: Access granted ✅
```

### Task 2 — What changed outside?

Like the JS part:

```
className: Yoga · visits: 13 · name: SARA IDRISSI
```

Write the 2 `const` lines of the JS part, then answer: in the signature of `checkIn`, what tells the caller that `member` may change?

### Task 3 — 2 functions, 1 object

Write `renewCard(person: Member): void` like the JS part, call it, and check in again:

```
SARA IDRISSI → Spinning: Wrong card ❌
```

### Task 4 — Proof: JavaScript has no pass-by-reference

Write `replaceMember(person: Member): string` like the JS part. Did `tsc` say anything about `person = { … }`? Then:

```
inside: Omar · outside: SARA IDRISSI
```

### Task 5 — A safe version, enforced

Write `checkInSafe(person: Readonly<Member>): Member`. First write `person.visits++;` inside it: write the error. Return a copy with spread instead. Test it on `const lina: Readonly<Member> = { name: 'Lina', cardNumber: 4821, visits: 3 };`:

```
lina: 3 · linaAfter: 4 · same object: false
```

Hover over `linaAfter`: is it readonly?

### Task 6 — What `Readonly` doesn't stop

1. Write `lina.cardNumber = 1;` once: write the error. Remove it.
2. Call `renewCard(lina);`. Does it compile? Log the card:

```
lina's card after renewCard: 5821
```

3. Answer in a comment: why did TypeScript accept it? Which signature really protects an object: the one of the variable, or the one of the function you give it to?

## Rules

- No `any`, no `as`.
- Don't change `className` or `member` outside the functions: every change comes from a function call.
- `checkInSafe` has a `Readonly<Member>` parameter and returns a new `Member`.

## Expected result

`tsc` prints nothing. **Console:**

```
SARA IDRISSI → Spinning: Access granted ✅
className: Yoga · visits: 13 · name: SARA IDRISSI
SARA IDRISSI → Spinning: Wrong card ❌
inside: Omar · outside: SARA IDRISSI
lina: 3 · linaAfter: 4 · same object: false
lina's card after renewCard: 5821
```

## Done when

- [ ] Task 1: `Member`, `checkIn`, the literal type of `VALID_CARD`
- [ ] Task 2: the 2 `const` lines, and what the signature doesn't say
- [ ] Task 3: the shared-object bug
- [ ] Task 4: the reassignment, and why it's still pass-by-value
- [ ] Task 5: the `visits++` error, a copy, the type of `linaAfter`
- [ ] Task 6: the `cardNumber` error, the `renewCard(lina)` hole, and which signature protects
- [ ] Rules: no `any`, `tsc` gives 0 errors

## Bonus (optional)

Like the JS bonus, give `Member` a `history: string[]` and make `checkInSafe` add today's date to a copy of the history. Then try `person.history.push(…)` on the `Readonly<Member>` parameter: does it compile ([TS_S06 §5](../../../../../ts/md/TS_S06.md#5-readonly), "Why does `push` work?")? What does that tell you about `Readonly` and nested arrays?

## Hints

<details><summary>Task 2</summary>

`Member` means "an object of this shape": reading and writing its properties are both allowed. Nothing in a type says "this function changes its argument".

</details>

<details><summary>Task 5</summary>

`Readonly<Member>` makes the properties of `person` readonly **for this parameter**: `return { ...person, visits: person.visits + 1 };` only reads them. The spread gives a new, normal `Member`.

</details>

<details><summary>Task 6</summary>

TypeScript lets a `Readonly<Member>` fit a `Member` parameter: `readonly` is checked when **you** write through that variable, not when the object is passed on. So the protection is only as good as every function's signature: write `Readonly<…>` on the parameters of functions that shouldn't change their argument.

</details>
