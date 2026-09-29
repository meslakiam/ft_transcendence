# 10.03 — First-Class & Higher-Order Functions: Text effects toolbox

> **Main topic:** first-class functions (functions are values: objects with properties, stored anywhere, passed, returned) and higher-order functions (functions that receive and/or return functions) — [JS_S10.md §3](../../../md/JS_S10.md#3-first-class--higher-order-functions)
> **Also uses:** arrow functions (S03 §4), default parameters (S10 §1), `repeat` (S09 §22), `for-of` (S09 §9)
> **Time:** ~40 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A chat app has 3 text effects: `shout`, `whisper` and `sparkle`. You treat them as **values**: read their properties, put them in an array and an object, and pass them around. Then you write the 3 kinds of higher-order function yourself: one that receives a function, one that returns a function, and one that does both and builds new effects out of old ones.

## Revise first (10 min)

- [S10 §3 First-Class & Higher-Order Functions](../../../md/JS_S10.md#3-first-class--higher-order-functions): the 2 definitions.

## Starting point

- `script.js`: 3 effects (`shout`, `whisper`, `sparkle` with a default `symbol`) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Functions are objects

Log the type of `shout`, its `name`, and the `length` of `sparkle` (the number of parameters a function expects):

```
function · name: shout · params: 1
```

`sparkle` has 2 parameters, but `length` says 1. Guess why in a comment (look at the second one).

Then add your own **property** to the function: `shout.uses = 0;`, add 1, and log it:

```
shout.uses: 1
```

### Task 2 — Functions in arrays and objects

1. Put the 3 effects in an array `effects`. Loop over it, and call each effect on `'Salam'`, with its name:

```
shout: SALAM!
whisper: salam...
sparkle: ✨ Salam ✨
```

2. Put `shout` and `whisper` in an object `toolbox` (property shorthand), and call `toolbox.whisper('BONJOUR')`:

```
bonjour...
```

### Task 3 — Which ones are higher-order?

In a comment, mark each of these as **HOF** or **not**, and say why (receives a function? returns one?):
1. `addEventListener`
2. `Math.max`
3. `setTimeout`
4. `[].forEach`
5. `shout`
6. `fn.bind`

### Task 4 — A function that receives a function

Write the arrow `applyTwice(fn, value)`: it calls `fn` on `value`, then again on the result, and returns it.

```
HEY!!
✨ ✨ wow ✨ ✨
```

(`applyTwice(shout, 'hey')` and `applyTwice(sparkle, 'wow')`.)

### Task 5 — A function that returns a function

Write the arrow `makeRepeater(times)`: it **returns a new function** that takes a text and returns it repeated `times` times. Create `triple = makeRepeater(3)`:

```
hahaha
```

### Task 6 — Both at once

Write `compose(f, g)`: it receives 2 functions and returns a **new** function that applies `f`, then `g`, to a text. Create `loudSparkle` from `shout` and `sparkle`:

```
✨ GOAL! ✨
```

Write in a comment: in `compose`, which parts make it "receive" and which make it "return"?

## Rules

- Pass functions without `()`: `applyTwice(shout, …)`, never `applyTwice(shout(), …)`.
- `makeRepeater` and `compose` return functions; they never log.

## Expected result

```
function · name: shout · params: 1
shout.uses: 1
shout: SALAM!
whisper: salam...
sparkle: ✨ Salam ✨
bonjour...
HEY!!
✨ ✨ wow ✨ ✨
hahaha
✨ GOAL! ✨
```

## Done when

- [ ] Task 1: type, `name`, `length`, and a custom property
- [ ] Task 2: functions in an array and an object
- [ ] Task 3: 6 functions classified
- [ ] Task 4: a HOF that receives
- [ ] Task 5: a HOF that returns
- [ ] Task 6: `compose`, and its 2 sides

## Bonus (optional)

Write `pipe(...fns)`: it receives **any number** of effects (rest) and returns a function that applies all of them, in order, with a `for-of`. `pipe(whisper, sparkle, shout)('Hello')` → `✨ HELLO... ✨!`.

## Hints

<details><summary>Task 1</summary>

A parameter with a default value is not counted in `length`.

</details>

<details><summary>Task 2</summary>

`for (const fx of effects) console.log(`${fx.name}: ${fx('Salam')}`);`: `fx` is a function, so you can read `fx.name` **and** call `fx(…)`.

</details>

<details><summary>Task 5</summary>

`times => text => …`: the outer arrow returns the inner arrow.

</details>

<details><summary>Task 6</summary>

`compose` "receives" through its parameters `f` and `g`, and "returns" `text => g(f(text))`.

</details>
