# 10.05 — Functions Returning Functions: Function factories

> **Main topic:** a function that **returns a new function**: store the returned function and call it later, or call both at once `f(a)(b)`; the same with arrows returning arrows — [JS_S10.md §5](../../../md/JS_S10.md#5-functions-returning-functions)
> **Also uses:** arrow functions (S03 §4), `for-of` (S09 §9), `&&` (S02 §17)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

Instead of writing `greetInArabic`, `greetInFrench`, `ramadanDiscount`, `blackFridayDiscount`… one by one, you write **factories**: functions that build these functions for you from a setting. Each factory takes the setting once, and returns a specialized function you can use many times.

## Revise first (10 min)

- [S10 §5 Functions Returning Functions](../../../md/JS_S10.md#5-functions-returning-functions): `greet`, `greeterHey`, `greet('Hello')('Jonas')`, `greetArr`.

## Starting point

- `script.js`: one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — `makeGreeting`

Write `makeGreeting(greeting)` with function **expressions**: it returns a function that takes a `name` and **returns** `'<greeting>, <name>!'`. Create `greetAr` (`'Salam'`) and `greetFr` (`'Bonjour'`), then call a third one directly without storing it:

```
Salam, Nadia!
Bonjour, Nadia!
Hi, Lina!
typeof greetAr: function
```

### Task 2 — The same with arrows

Rewrite it as `makeGreetingArrow`: one line, an arrow returning an arrow:

```
Hola, Omar!
```

### Task 3 — `makeDiscount`

Write the arrow `makeDiscount(percent)`: it returns a function that takes a price and returns the price after the discount. Create `ramadanDeal` (20%) and `blackFriday` (50%), and apply both to 200 and 90 DH in a loop:

```
200 DH → Ramadan 160 DH · Black Friday 100 DH
90 DH → Ramadan 72 DH · Black Friday 45 DH
```

### Task 4 — `makeValidator`

Write the arrow `makeValidator(min, max)`: it returns a function that takes a number `n` and returns `true` if `n` is between `min` and `max` (included). Create `isValidAge` (18 to 99) and `isValidRating` (1 to 5):

```
age 17: false · age 30: true · rating 5: true · rating 6: false
```

### Task 5 — How does it remember?

Answer in a comment: when you call `ramadanDeal(200)`, `makeDiscount` finished running long ago, and its execution context is gone. So how does the inner function still know `percent` is 20? What's the name of this feature? (It's the topic of §10.)

## Rules

- Factories **return** functions; they never log.
- The returned functions **return** their results; the calls log.
- No `if` in the validators: one boolean expression.

## Expected result

```
Salam, Nadia!
Bonjour, Nadia!
Hi, Lina!
typeof greetAr: function
Hola, Omar!
200 DH → Ramadan 160 DH · Black Friday 100 DH
90 DH → Ramadan 72 DH · Black Friday 45 DH
age 17: false · age 30: true · rating 5: true · rating 6: false
```

## Done when

- [ ] Task 1: a factory with function expressions, stored and direct calls
- [ ] Task 2: arrow returning arrow in one line
- [ ] Task 3: 2 discounts from one factory
- [ ] Task 4: 2 validators from one factory
- [ ] Task 5: how the returned function remembers

## Bonus (optional)

A 3-level factory: `makePriceTag(currency)(rate)(amount)` returns `'<amount × rate> <currency>'`. Create `toEuro = makePriceTag('EUR')(0.092)` and log `toEuro(500)` → `46 EUR`.

## Hints

<details><summary>Task 1</summary>

`return function (name) { return … };`. `makeGreeting('Hi')` is a function, so you can call it right away: `makeGreeting('Hi')('Lina')`.

</details>

<details><summary>Task 3</summary>

`percent => price => price - (price * percent) / 100`.

</details>

<details><summary>Task 5</summary>

The inner function was **created** inside `makeDiscount`, and keeps the variables of the place where it was born ([S10 §10](../../../md/JS_S10.md#10-closures)).

</details>
