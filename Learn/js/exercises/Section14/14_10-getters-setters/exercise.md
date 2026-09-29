# 14.10 — Setters and getters: the café playlist & price tags

> **Main topic:** accessor properties: `get x() {}` runs when you **read** `obj.x` (no parentheses), `set x(value) {}` runs when you **assign** `obj.x = ...` (exactly one parameter); they work in object literals and in classes; a getter for a **computed** value; a setter for **validation**, storing under another name (`_name`) with a getter of the same name, to avoid infinite recursion; a constructor line `this.name = ...` triggers the setter — [JS_S14.md §10](../../../md/JS_S14.md#10-setters-and-getters)
> **Also uses:** `at(-1)` (S11 §2), `trim` (S09 §21), classes (S14 §9)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The café's music box and its price tags: a playlist where "current song" and "add a song" look like simple properties, and products whose price with VAT is always up to date and whose name is checked every time it's set.

## Revise first (10 min)

- [S14 §10 Setters and Getters](../../../md/JS_S14.md#10-setters-and-getters): the account example, the class example, and why `_fullName`.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Getter and setter on an object literal

`playlist` has `songs: ['Aicha', 'Ya Rayah', 'Didi']`, a getter `current` (the last song) and a setter `add` (pushes a song):

```
Now playing: Didi
Now playing: Mazal · 4 songs
```

(The 2nd line after `playlist.add = 'Mazal'`.) Notice: no parentheses anywhere.

### Task 2 — A computed getter in a class

A class `Product` with `name` and `price` (DH), and a getter `priceTTC` = price + 20 % VAT. It's never stored: it's computed on each read.

### Task 3 — A validating setter

Add a setter `name`: trim the value; if it has at least 3 characters, store it in `_name`; else `console.warn` a message and store nothing. Add the getter `name` that returns `_name`.

```
Amlou 250 g · 85 DH · with VAT: 102 DH
Product {_name: 'Amlou 250 g', price: 85}
"Ok" is too short for a product name
bad.name: undefined
```

(Create `amlou` with `'  Amlou 250 g '` and 85, log it and the object; then `bad` with `'Ok'` and 10.) Which line of **your constructor** called the setter?

### Task 4 — Change it later

Rename `amlou` to `'Amlou 500 g'` and change its price to `150`:

```
Amlou 500 g · with VAT: 180 DH
```

Did you have to update `priceTTC` yourself?

### Task 5 — The traps (console)

1. In the console, try `amlou.priceTTC = 999`. Read the error: what does "only a getter" mean?
2. Write a tiny class whose setter does `this.name = value` (not `_name`) and create an instance. Read the error: why does it loop forever?

## Rules

- `current`, `add`, `priceTTC` and `name` are used **without** parentheses.
- `priceTTC` is never stored on the object.

## Expected result

```
Now playing: Didi
Now playing: Mazal · 4 songs
Amlou 250 g · 85 DH · with VAT: 102 DH
Product {_name: 'Amlou 250 g', price: 85}
"Ok" is too short for a product name
bad.name: undefined
Amlou 500 g · with VAT: 180 DH
```

(in the console: `TypeError: Cannot set property priceTTC of #<Product> which has only a getter`, and `RangeError: Maximum call stack size exceeded`)

## Done when

- [ ] Task 1: a getter and a setter on an object literal
- [ ] Task 2: a computed getter
- [ ] Task 3: a validating setter + getter pair with `_name`
- [ ] Task 4: the computed value follows the data
- [ ] Task 5: 2 traps read and explained

## Bonus (optional)

Add a setter `priceTTC` too: `amlou.priceTTC = 120` sets `price` to `100`. Now the product has 2 views of one value (like `speedUS` in S14 §13).

## Hints

<details><summary>Task 3</summary>

`this.name = name` in the constructor is an assignment to `name`, so it runs the setter. The setter stores under a different name; the getter reads that name back.

</details>

<details><summary>Task 5</summary>

Inside `set name(v) { this.name = v; }`, the assignment `this.name = v` calls the setter again, which assigns again, which calls it again...

</details>
