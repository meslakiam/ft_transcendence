# 14.01 — What is OOP? A food delivery app, as objects

> **Main topic:** OOP is a way to organise code around **objects** that pack **data** (properties) and **behaviour** (methods) together, model real things, and talk to each other through a **public interface** (the methods other code may call); classes are blueprints, instances are real objects built from them (instantiation) — [JS_S14.md §1](../../../md/JS_S14.md#1-what-is-oop)
> **Also uses:** object literals and methods with `this` (S03 §13), `reduce` (S11 §11)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Think about a food delivery app the OOP way: which objects it needs, what each one knows and does, and which of its methods the rest of the app may use. Then build one real order object and use it only through its methods.

## Revise first (5 min)

- [S14 §1 What is OOP?](../../../md/JS_S14.md#1-what-is-oop): the 5 points, and classes vs instances.

## Starting point

- `script.js`: `STATUSES` (the 4 steps of an order) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Find the objects

Read this description:

> *"Customers browse restaurants and add dishes to an order. When the order is paid, the restaurant prepares it and a courier picks it up and delivers it. Customers can rate the courier."*

In a comment, list 4 objects (for example `Customer`). For each one: 2–3 pieces of **data** and 2–3 **behaviours** (verbs).

### Task 2 — One order, as an object

Create `order` (an object literal) with:

- data: `id` (`501`), `customer` (`'Salma'`), `items` (empty array), `statusIndex` (`0`);
- `addItem(name, price, qty)` → adds `{ name, price, qty }` to `items`;
- `total()` → the sum of `price × qty`;
- `advance()` → moves to the next status (never past `delivered`);
- `summary()` → returns `Order #501 for Salma: 2 items · 67 DH · status: received`.

### Task 3 — Use it only through its methods

Add a tajine (45 DH × 1) and mint tea (11 DH × 2), log the summary, advance once and log, then advance 3 more times and log:

```
Order #501 for Salma: 2 items · 67 DH · status: received
Order #501 for Salma: 2 items · 67 DH · status: preparing
Order #501 for Salma: 2 items · 67 DH · status: delivered
```

Never write `order.items.push(...)` or `order.statusIndex = ...` outside the object.

### Task 4 — The public interface

In a comment: which methods of `order` would the **customer** part of the app call? The **restaurant**? The **courier**? Why is it risky if the courier's code writes `order.statusIndex = 3` directly?

### Task 5 — 1000 orders?

A second order needs **the same methods**. In a comment: what would you do today (copy the whole object?), what goes wrong with 1000 copies, and how would a **class** (a blueprint) help? Which of your 4 objects from Task 1 would be classes, and what would be the instances?

## Rules

- Methods use `this`, never the variable name `order` inside the object.
- Task 3: only method calls on `order`.

## Expected result

```
Order #501 for Salma: 2 items · 67 DH · status: received
Order #501 for Salma: 2 items · 67 DH · status: preparing
Order #501 for Salma: 2 items · 67 DH · status: delivered
```

## Done when

- [ ] Task 1: 4 objects with data and behaviour
- [ ] Task 2: one object with 4 data properties and 4 methods
- [ ] Task 3: used only through its methods, 3 lines match
- [ ] Task 4: the public interface split by user, and the risk explained
- [ ] Task 5: why copies don't scale, and classes vs instances

## Bonus (optional)

Add `removeItem(name)` to the order. Can the customer remove an item once the status is `on the way`? Decide, and make the method follow your rule.

## Hints

<details><summary>Task 2</summary>

`advance` only adds 1 when `statusIndex` is smaller than the last index of `STATUSES`. `summary` reads the status name with `STATUSES[this.statusIndex]`.

</details>
