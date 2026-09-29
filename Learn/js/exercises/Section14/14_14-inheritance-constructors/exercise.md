# 14.14 — Inheritance between "classes": constructor functions (the gym)

> **Main topic:** a child constructor that reuses the parent with `Parent.call(this, ...)`; linking the prototypes with `Child.prototype = Object.create(Parent.prototype)` **before** adding the child's methods; repairing `Child.prototype.constructor`; `instanceof` walks the whole chain; why not `Child.prototype = Parent.prototype`; `Object.setPrototypeOf(Child, Parent)` to inherit the statics — [JS_S14.md §14](../../../md/JS_S14.md#14-inheritance-between-classes-constructor-functions)
> **Also uses:** `call` (S10 §6), `Object.create` (S14 §12), `chainOf` (S14 §6)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A gym has **members**. A **trainer** is a member too (name, year they joined, years at the gym), plus a speciality and a way to introduce themselves. Build `Trainer` as a child of `Member`, by hand, with constructor functions.

## Revise first (10 min)

- [S14 §14 Inheritance Between "Classes": Constructor Functions](../../../md/JS_S14.md#14-inheritance-between-classes-constructor-functions): the 2 things we need, the diagram, the 2 wrong ways, and the statics note.

## Starting point

- `script.js`: `CURRENT_YEAR = 2026`, `chainOf(obj)` (finished), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The parent: `Member`

`Member(firstName, joinYear)`, and `yearsIn()` on its prototype. Also a static `Member.rules()` that returns `'Bring a towel 🧺'`.

### Task 2 — The child: `Trainer`

`Trainer(firstName, joinYear, speciality)`: reuse `Member` for the first 2 properties (don't copy its lines), then set `speciality`.

In the console, try the version that calls `Member(firstName, joinYear)` **without** `call`: what error, and why?

### Task 3 — Link the prototypes, then add a method

Link `Trainer.prototype` to `Member.prototype`, then add `introduce()`. Create `karim` (2020, boxing), log him, and call:

```
Hi, I'm Karim, I've been here 6 years and I coach boxing
```

`introduce` uses `yearsIn()`: where is that found? Why must the link come **before** adding `introduce`?

### Task 4 — Repair the constructor

Log, before and after repairing `Trainer.prototype.constructor`:

```
Before repair: karim.constructor is Member · chain: Member → Member → Object → null
After repair: karim.constructor is Trainer · chain: Trainer → Member → Object → null
```

Why was it `Member` before? (Look at what `Object.create` returned: does it have its own `constructor`?) Also: how did Chrome name `karim` when you logged him in Task 3?

### Task 5 — `instanceof`

```
karim is a Trainer: true · a Member: true · an Object: true
nadia is a Trainer: false · nadia.introduce: undefined
```

(`nadia` is a plain `Member`, joined in 2023.)

### Task 6 — The wrong link (console)

In the console (so your real code stays clean): make `BadTrainer` with `BadTrainer.prototype = Member.prototype`, add `BadTrainer.prototype.shout = ...`, then call `nadia.shout()`. It works on a **member**! Explain in a comment.

### Task 7 — Inherit the statics too

```
TypeError: Trainer.rules is not a function
Trainer.rules(): Bring a towel 🧺
```

(The error in the console first; then link the constructors themselves with `Object.setPrototypeOf(Trainer, Member)` in the script.) In a comment, name the 2 different links and what each one gives.

## Rules

- `Trainer` doesn't repeat `Member`'s property lines.
- The link comes before any method on `Trainer.prototype`.

## Expected result

```
Member {firstName: 'Karim', joinYear: 2020, speciality: 'boxing'}
Hi, I'm Karim, I've been here 6 years and I coach boxing
Before repair: karim.constructor is Member · chain: Member → Member → Object → null
After repair: karim.constructor is Trainer · chain: Trainer → Member → Object → null
karim is a Trainer: true · a Member: true · an Object: true
nadia is a Trainer: false · nadia.introduce: undefined
Trainer.rules(): Bring a towel 🧺
```

## Done when

- [ ] Tasks 1–2: parent and child, the parent reused with `call`
- [ ] Task 3: prototypes linked, then `introduce` added
- [ ] Task 4: `constructor` repaired and explained
- [ ] Task 5: `instanceof` in both directions
- [ ] Task 6: the wrong link explained
- [ ] Task 7: statics inherited, 2 links named

## Bonus (optional)

Why is `Trainer.prototype = new Member()` also wrong? Try it and log `Trainer.prototype`: what junk is on it?

## Hints

<details><summary>Task 2</summary>

A normal call `Member(...)` has `this = undefined` in strict mode. `call` runs `Member` with the `this` you give it: the new trainer.

</details>

<details><summary>Task 4</summary>

The new object from `Object.create(Member.prototype)` is empty: looking up `constructor` goes up to `Member.prototype`, which says `Member`.

</details>
