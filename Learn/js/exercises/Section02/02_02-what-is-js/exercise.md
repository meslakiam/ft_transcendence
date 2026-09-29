# 02.02 — What is JavaScript?: Green Corner plant helper

> **Main topic:** what JavaScript is: multi-paradigm and object-oriented, its role next to HTML and CSS, and where it runs — [JS_S02.md §2](../../../md/JS_S02.md#2-what-is-javascript)
> **Also uses:** array methods `filter`/`map`/`join` (S11), classes (S14), DOM and `classList` (S07)
> **Time:** ~60 min · **Run:** `node plants.js` in the terminal **and** open `index.html` in Chrome → console + page

## Goal

You build a small plant helper that finds which plants need water. You write the same logic in 3 styles (procedural, functional, OOP), and you run the same file in two places: the browser and Node.js. Then JS "does the verbs" on the page. You train the ideas from §2 by seeing them work, not only by reading them.

## Revise first (10 min)

- [S02 §2 What is JavaScript?](../../../md/JS_S02.md#2-what-is-javascript): the definition, HTML = nouns, CSS = adjectives, JS = verbs, and where JS runs.
- [S08 §1 High-Level Overview](../../../md/JS_S08.md#1-high-level-overview-of-javascript): the *Multi-paradigm* and *Prototype-based OOP* rows.
- [S08 §2 Engine & Runtime](../../../md/JS_S08.md#2-the-javascript-engine--runtime): the Web APIs (DOM…) come from the browser. They are **not part of JS**. Node.js has no Web APIs.

## Starting point

- `plants.js`: the `plants` data (5 plants), and the `// TODO Task 1` to `// TODO Task 4` markers. This file is **pure JavaScript**: no DOM, so it can run in Node.js too.
- `script.js`: the `// TODO Task 5` marker. This file is **browser only**: it uses the DOM.
- `index.html`: the page. It loads `plants.js` first, then `script.js`. Both use `defer`. Everything `plants.js` creates at the top level (`plants`, your functions, your class) can be used in `script.js`. The page has one `<li class="plant">` per plant, **in the same order as the `plants` array**, a `.summary` paragraph and a `.btn--water` button.
- `style.css`: finished. It has the classes `.thirsty` (a plant that needs water) and `.hidden` (hides an element).

A plant **needs water** when `daysSinceWatered >= everyDays`. With the given data, that's **Basil, Fern, Mint**. Fern and Mint are on the limit, which is why the rule uses `>=`.

To run Node, open a terminal in this folder:

```
cd Learn/js/exercises/Section02/02_02-what-is-js
node plants.js
```

## Tasks

### Task 1 — One file, two places (in `plants.js`)

Write a function `whereAmI()`. It takes no parameters and returns the string `'browser'` or `'Node.js'`.

To know where you are, test `typeof document`. In the browser `document` exists (`'object'`). In Node it doesn't (`'undefined'`).

Log the result with a template literal:

| Where | Output |
|---|---|
| `node plants.js` | `🌱 Running in: Node.js` |
| Chrome console | `🌱 Running in: browser` |

Then answer 2 questions in comments under the task:
1. Why does `document` exist in the browser but not in Node?
2. Which JS engine runs this file in Chrome? And in Node?

### Task 2 — Procedural style (in `plants.js`)

Write `getThirstyProcedural(list)`. It takes an array of plant objects and returns a **new array with the names** of the plants that need water.

Use a `for` loop and `push`, step by step.

Log the names joined with `', '`:

`getThirstyProcedural(plants)` → `['Basil', 'Fern', 'Mint']`

```
Procedural: Basil, Fern, Mint
```

### Task 3 — Functional style (in `plants.js`)

Write `getThirstyFunctional(list)`. It takes and returns the same things as Task 2, but it's written with `filter` and then `map`. No loop, no `push`, no `let`.

```
Functional: Basil, Fern, Mint
```

Then answer in a comment: which of your two functions is **imperative**, and which is **declarative**? Explain in one sentence why.

### Task 4 — OOP style (in `plants.js`)

1. Write a class `Plant` with:
   - `constructor(name, everyDays, daysSinceWatered)`, which stores the 3 values as properties
   - a method `needsWater()`, which returns `true` or `false`
2. Create `plantObjects`: an array of `Plant` objects made from `plants` with `map` and `new`.
3. Find the names of the thirsty plants from `plantObjects`, using the `needsWater()` method. Log them:

`plantObjects[0].needsWater()` → `true` (Basil) · `plantObjects[1].needsWater()` → `false` (Cactus)

```
OOP: Basil, Fern, Mint
```

Run `node plants.js` again. Your 4 lines must be the same as in the **Expected result**.

### Task 5 — JS is the verbs (in `script.js`, browser only)

The HTML gives the content (the plant names). The CSS gives the looks (`.thirsty`, `.hidden`). Now JS makes things happen:

1. When the page loads:
   - add the class `thirsty` to each `.plant` element whose plant needs water. The element at index `i` is the plant at index `i` in `plants`.
   - set the text of `.summary` to `3 plants need water 💧`. The number comes from your code, not typed by hand.
2. When the user clicks `.btn--water`:
   - remove `thirsty` from every `.plant`
   - set `.summary` to `All plants are happy 🌿`
   - hide the button with the class `hidden`

## Rules

- `plants.js` never uses the DOM. The one exception is `typeof document` in Task 1. `node plants.js` must run with no error.
- Task 2: a `for` loop and `push`. No `filter`, `map` or `forEach`.
- Task 3: `filter` + `map`. No loop, no `push`, no `let`.
- Task 4: the rule "needs water" lives **only** inside `needsWater()`. The OOP line calls the method. It doesn't compare the numbers itself.
- `script.js`: don't write the rule `daysSinceWatered >= everyDays` again. Reuse a function or the method from `plants.js`. Don't declare `plants` or your function names again: they already exist.
- Change the looks only with `classList`. Never use `.style`.
- Print name lists with `join(', ')`, so Node and the browser print exactly the same text.

## Expected result

**Terminal** (`node plants.js`):

```
🌱 Running in: Node.js
Procedural: Basil, Fern, Mint
Functional: Basil, Fern, Mint
OOP: Basil, Fern, Mint
```

**Chrome console** (open `index.html`):

```
🌱 Running in: browser
Procedural: Basil, Fern, Mint
Functional: Basil, Fern, Mint
OOP: Basil, Fern, Mint
```

**Page:**
- On load: the Basil, Fern and Mint cards look "thirsty" (orange with a *needs water* badge). Cactus and Monstera stay normal. The summary says `3 plants need water 💧`.
- After a click on **💧 Water all**: all cards are normal, the summary says `All plants are happy 🌿`, and the button is gone.

## Done when

- [ ] Task 1: `whereAmI()` gives `Node.js` in the terminal and `browser` in Chrome, and both questions are answered
- [ ] Task 2: `Procedural: Basil, Fern, Mint` with a `for` loop
- [ ] Task 3: `Functional: Basil, Fern, Mint` with `filter` + `map`, and the imperative/declarative comment is written
- [ ] Task 4: the `Plant` class, `plantObjects`, and `OOP: Basil, Fern, Mint`
- [ ] Task 5: the thirsty cards and summary on load, and the "Water all" click works
- [ ] Rules: no DOM in `plants.js`, no `.style`, the rule is not repeated in `script.js`

## Bonus (optional)

Make "Water all" change the **data**, not only the page. The click sets `daysSinceWatered` to `0` on every plant object. Then it calls one function, `updateUI()`, which you also use on page load. `updateUI()` reads the data and sets the cards and the summary. Now the page always shows what the data says, and the summary text for 0 plants is `All plants are happy 🌿`.

## Hints

<details><summary>Task 1</summary>

`typeof` on a name that doesn't exist gives `'undefined'` and no error. That's why it's safe in Node. Re-read the "JS Runtime" part of [S08 §2](../../../md/JS_S08.md#2-the-javascript-engine--runtime): who gives the DOM to your code? Which engine is written next to both Chrome and Node there?

</details>

<details><summary>Task 2</summary>

Start with an empty array. For each plant, check the rule, and if it's true, `push` the **name** (not the whole object). Return the array after the loop.

</details>

<details><summary>Task 3</summary>

`filter` keeps the plant objects that need water. `map` turns each one into its name. You can chain them ([S11](../../../md/JS_S11.md)).
**Imperative** = you tell the computer *how*, step by step (counter, loop, push). **Declarative** = you describe *what* you want (keep the thirsty ones, take their names), and the method does the steps.

</details>

<details><summary>Task 4</summary>

Inside `needsWater()`, use `this` to read the plant's own properties ([S14](../../../md/JS_S14.md)). A class must be written **before** you use it: classes are not hoisted.
The OOP line is the Task 3 chain again, but `filter` calls the method.

</details>

<details><summary>Task 5</summary>

`document.querySelectorAll('.plant')` gives all the cards. Its `forEach` gives you the element and its index. `plantObjects[i]` is the matching plant. `classList.add` / `classList.remove` ([S07](../../../md/JS_S07.md)).

</details>
