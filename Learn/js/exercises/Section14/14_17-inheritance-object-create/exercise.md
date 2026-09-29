# 14.17 — Inheritance between "classes": `Object.create` (the gym)

> **Main topic:** inheritance with objects only: the child prototype is `Object.create(ParentProto)`; its `init` reuses the parent's with `ParentProto.init.call(this, ...)`; instances are `Object.create(ChildProto)`; no constructor functions, no `prototype` property, no `new` — [JS_S14.md §17](../../../md/JS_S14.md#17-inheritance-between-classes-objectcreate)
> **Also uses:** `Object.create` (S14 §12), `call` (S10 §6), `Object.keys` (S09 §12)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The same gym a third time, with plain objects linked to plain objects. This is the clearest picture of what the other 2 ways do behind the scenes.

## Revise first (5 min)

- [S14 §17 Inheritance Between "Classes": Object.create](../../../md/JS_S14.md#17-inheritance-between-classes-objectcreate): `PersonProto`, `StudentProto`, `jay`, and the diagram.

## Starting point

- `script.js`: `CURRENT_YEAR = 2026` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The parent prototype

`MemberProto`: `init(firstName, joinYear)` and `yearsIn()`.

### Task 2 — The child prototype

`TrainerProto` is created from `MemberProto`. Give it its own `init(firstName, joinYear, speciality)` that reuses `MemberProto.init`, and `introduce()`.

### Task 3 — A trainer

Create `youssef` from `TrainerProto`, `init` him (2022, crossfit), log him and call `introduce`:

```
Hi, I'm Youssef, 4 years here, I coach crossfit
{firstName: 'Youssef', joinYear: 2022, speciality: 'crossfit'}
```

### Task 4 — Who owns what

```
youssef → TrainerProto: true · TrainerProto → MemberProto: true · MemberProto → Object.prototype: true
youssef owns: firstName, joinYear, speciality · TrainerProto owns: init, introduce · MemberProto owns: init, yearsIn
```

There are 2 `init`s: which one runs for `youssef.init(...)`, and how does the parent's run too?

### Task 5 — A plain member

Create `hiba` from `MemberProto` (2025):

```
hiba.introduce: undefined · hiba.yearsIn(): 1
```

Why can't Hiba introduce herself?

## Rules

- No `class`, no `new`, no constructor function.
- `TrainerProto.init` doesn't repeat `MemberProto.init`'s lines.

## Expected result

```
Hi, I'm Youssef, 4 years here, I coach crossfit
{firstName: 'Youssef', joinYear: 2022, speciality: 'crossfit'}
youssef → TrainerProto: true · TrainerProto → MemberProto: true · MemberProto → Object.prototype: true
youssef owns: firstName, joinYear, speciality · TrainerProto owns: init, introduce · MemberProto owns: init, yearsIn
hiba.introduce: undefined · hiba.yearsIn(): 1
```

## Done when

- [ ] Task 1: the parent prototype
- [ ] Task 2: the child prototype, `init` reusing the parent's
- [ ] Task 3: a trainer created and used
- [ ] Task 4: the chain and own properties checked, the 2 `init`s explained
- [ ] Task 5: the parent can't use the child's method

## Bonus (optional)

Draw the chains of `karim` (14.14), `salma` (14.16) and `youssef` side by side. Which boxes have a name like `Trainer.prototype`, and which are just `TrainerProto`? Same shape?

## Hints

<details><summary>Task 2</summary>

Inside `TrainerProto.init`, call `MemberProto.init` with `call`, giving it the same `this` and the first 2 arguments.

</details>
