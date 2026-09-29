# 14.16 — Inheritance between "classes": ES6 classes (the gym)

> **Main topic:** `class Child extends Parent` links the prototypes; `super(...)` in the child constructor calls the parent constructor and must come **before** any `this`; a child without extra parameters needs no constructor; overriding a method (polymorphism) and calling the parent's version with `super.method()`; `extends` also links the classes themselves, so statics are inherited — [JS_S14.md §16](../../../md/JS_S14.md#16-inheritance-between-classes-es6-classes)
> **Also uses:** classes and static methods (S14 §9, §11), `instanceof` (S14 §4)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The gym of 14.14 again, with classes: `MemberCl`, `TrainerCl extends MemberCl`, and a `GuestCl` with a day pass. Same chain as before, much less code.

## Revise first (10 min)

- [S14 §16 Inheritance Between "Classes": ES6 Classes](../../../md/JS_S14.md#16-inheritance-between-classes-es6-classes): `extends`, `super()`, `super.method()`, the 2 chains.

## Starting point

- `script.js`: `CURRENT_YEAR = 2026` and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The parent class

`MemberCl` with `firstName`, `joinYear`; methods `yearsIn()` and `greet()` (`Welcome back, Salma 💪`); a static `rules()` returning `'Bring a towel 🧺'`.

### Task 2 — `extends` and `super`

`TrainerCl extends MemberCl`: its constructor takes a 3rd parameter `speciality`; add `introduce()`. Create `salma` (2019, yoga):

```
Hi, I'm Salma and I coach yoga
Welcome back, Salma 💪
```

(`greet` comes from the parent.)

### Task 3 — Override with `super.method()`

Give `TrainerCl` its own `yearsIn()` that returns a sentence built from the **parent's** number (call it through `super`, don't recompute it):

```
7 years here, 364 weeks of yoga
A member's yearsIn: 3
```

(The 2nd line: a plain `MemberCl` Nadia, 2023: still the parent's version.)

### Task 4 — A child with no constructor

`GuestCl extends MemberCl` has **no constructor**, only a method `dayPass()`. Create `omar` (2026):

```
Omar has a day pass · 0 years in · is a MemberCl: true
```

Where did `omar` get his `firstName` from, without a constructor in `GuestCl`?

### Task 5 — Statics and the 2 chains

```
TrainerCl.rules(): Bring a towel 🧺 · TrainerCl.__proto__ is MemberCl: true
salma → true → true
```

(The 2nd line checks `salma` → `TrainerCl.prototype` → `MemberCl.prototype`.) In a comment, write both chains from the lesson: the instances one and the classes one.

### Task 6 — `super()` first (console)

In the console, write a child class whose constructor sets `this.x = ...` **before** calling `super(...)`, and create an instance. Read the error: why must `super()` come first?

## Rules

- `TrainerCl` doesn't repeat `MemberCl`'s property lines.
- Task 3: the number of years comes from `super.yearsIn()`.

## Expected result

```
Hi, I'm Salma and I coach yoga
Welcome back, Salma 💪
7 years here, 364 weeks of yoga
A member's yearsIn: 3
Omar has a day pass · 0 years in · is a MemberCl: true
TrainerCl.rules(): Bring a towel 🧺 · TrainerCl.__proto__ is MemberCl: true
salma → true → true
```

(console, Task 6: `ReferenceError: Must call super constructor in derived class before accessing 'this' ...`)

## Done when

- [ ] Tasks 1–2: parent and child with `extends` / `super`
- [ ] Task 3: an override that reuses the parent through `super`
- [ ] Task 4: a child without a constructor
- [ ] Task 5: statics inherited, 2 chains written
- [ ] Task 6: why `super()` comes first

## Bonus (optional)

Compare with 14.14: list everything you had to do by hand there (`call`, `Object.create`, `constructor` repair, `setPrototypeOf`), and which keyword does each job here.

## Hints

<details><summary>Task 3</summary>

Inside `TrainerCl`'s `yearsIn`, `super.yearsIn()` runs `MemberCl`'s version with the same `this`. Weeks = years × 52.

</details>

<details><summary>Task 4</summary>

Without a constructor, JS writes one for you that passes all the arguments to `super(...)`.

</details>
