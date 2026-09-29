# 14.02 — The 4 fundamental OOP principles: the café's coffee machine

> **Main topic:** **abstraction** (hide the details, show a simple action), **encapsulation** (keep internal state private and expose a public interface, so outside code can't break it), **inheritance** (a child gets everything from its parent, and adds more), **polymorphism** (a child can replace a method it inherited; the same call does different things) — [JS_S14.md §2](../../../md/JS_S14.md#2-the-4-fundamental-oop-principles)
> **Also uses:** object literals with methods (S03 §13), `forEach` (S11 §3)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Build the café's coffee machine as an object, and meet each principle in it: one simple button that hides many steps, beans that outside code shouldn't touch, and drinks that all answer the same question in their own way.

## Revise first (10 min)

- [S14 §2 The 4 Fundamental OOP Principles](../../../md/JS_S14.md#2-the-4-fundamental-oop-principles): the table, and why encapsulation matters.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

The `_` at the start of a property name means "internal, don't touch from outside". JS doesn't enforce it (you'll see real privacy in S14 §20).

## Tasks

### Task 1 — Abstraction: `makeCoffee`

Create `coffeeMachine` with `_beans: 50` (grams) and `_water: 1000` (ml), and 3 **internal** steps: `_heatWater()` (uses 30 ml), `_grind(grams)` (uses beans), `_pour(type)` (returns `☕ Your espresso is ready`).

Then **one** public method `makeCoffee(type)`: an espresso needs 8 g, anything else 12 g. If there aren't enough beans, return `❌ Not enough beans`; else run the 3 steps and return the `_pour` message.

```
☕ Your espresso is ready
☕ Your latte is ready
```

The caller only says "latte". Which details does it not need to know?

### Task 2 — Encapsulation (by convention for now)

Add `getBeans()` and `refill(grams)` (only positive amounts are accepted). Then:

```
Beans left: 30 g
❌ Not enough beans · beans: 6 g
After refill: 46 g
```

(The 2nd line: make 3 more lattes with a loop, then try one more. The 3rd: `refill(-100)`, then `refill(40)`.)

In a comment: what could go wrong if another part of the app wrote `coffeeMachine._beans = -20`? What does `refill` protect?

### Task 3 — Polymorphism: same method, different behaviour

Create an array `drinks` with 3 objects (`Espresso`, `Mint tea`, `Orange juice`). Each has a `name` and its **own** `describe()` method. Loop and call `describe()` on each:

```
Espresso: short and strong
Mint tea: sweet, poured from high up
Orange juice: fresh, no sugar
```

The loop doesn't know which drink it has: why does that make adding a 4th drink easy?

### Task 4 — Inheritance (in comments)

The café buys an **espresso machine with a milk steamer**. It does everything the coffee machine does, plus `steamMilk()`. In a comment: what would the **parent** be, what would the **child** be, what would the child inherit, and what would it add? Which method might the child **override** (polymorphism), and why?

### Task 5 — Name the principle

For each line, write the principle in a comment:

1. A `Courier` class gets `name`, `phone` and `login()` from a `User` class.
2. `order.pay()` talks to the bank, checks the card and sends a receipt, but the caller just writes `pay()`.
3. `#balance` can't be read or changed from outside the `Wallet` class.
4. `Admin` and `Customer` both have `getHomePage()`, and each returns a different page.

## Rules

- Task 1–2: outside code only calls `makeCoffee`, `getBeans`, `refill`, never a `_` method or property.
- Task 3: one loop, no `if` on the drink's name.

## Expected result

```
☕ Your espresso is ready
☕ Your latte is ready
Beans left: 30 g
❌ Not enough beans · beans: 6 g
After refill: 46 g
Espresso: short and strong
Mint tea: sweet, poured from high up
Orange juice: fresh, no sugar
```

## Done when

- [ ] Task 1: one public action hides 3 internal steps
- [ ] Task 2: beans read and changed only through methods, and the risk explained
- [ ] Task 3: one loop, 3 behaviours
- [ ] Task 4: parent / child / inherited / added / overridden
- [ ] Task 5: 4 principles named

## Bonus (optional)

Make `makeCoffee` also check the water (30 ml per drink). Did you have to change any code **outside** the machine? That's the point of the public interface.

## Hints

<details><summary>Task 1</summary>

Inside `makeCoffee`, choose the grams with a ternary, return early when there aren't enough beans, then call the 3 steps with `this.`.

</details>

<details><summary>Task 2</summary>

50 − 8 (espresso) − 12 (latte) = 30. Three more lattes: 30 → 18 → 6, and the 3rd one fails. Then `refill(-100)` changes nothing.

</details>
