# 09.10 — Enhanced Object Literals: FitZone timetable

> **Main topic:** the 3 ES6 shortcuts for object literals: property shorthand (`{ title }`), method shorthand (`openOn() {}`), and computed property names (`{ [day]: … }`) — [JS_S09.md §10](../../../md/JS_S09.md#10-enhanced-object-literals)
> **Also uses:** `Object.keys` (S09 §12), `this` (S08 §8), bracket notation (S03 §12)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A gym builds its timetable objects from variables and from a list of day names. With the 3 shortcuts, the objects get shorter and the keys can come from data instead of being typed. At the end, a small factory function builds a whole course object, key and method included, from 3 arguments.

## Revise first (10 min)

- [S09 §10 Enhanced Object Literals](../../../md/JS_S09.md#10-enhanced-object-literals): the 3 improvements.

## Starting point

- `script.js`: the `days` array, 3 variables (`title`, `coach`, `spots`), and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Property shorthand

Build `yoga` from the 3 variables, with the shorthand (no `title: title`):

```
Yoga with Salma · 12 spots
```

### Task 2 — Computed property names

Build `hours` with **computed** keys only, read from `days` (never type `'mon'`…):
- Monday (`days[0]`): open 7, close 22
- Saturday (`days[5]`): open 9, close 18
- a key built with a template literal from Sunday: `'sun-special'`: open 10, close 14

```
Keys: mon, sat, sun-special
```

### Task 3 — An object inside an object, with shorthand

Build `gym` with `name: 'FitZone'` and `hours` using the property shorthand. Then check it's the **same** object, not a copy:

```
Same hours object: true
```

### Task 4 — Method shorthand

Add a method `openOn(day)` to `gym` with the method shorthand (no `function` keyword). It reads `this.hours[day]` and returns:
- `'<name> is open on <day>: <open>h–<close>h'`
- or `'<name> is closed on <day>'` when there are no hours for that day

```
FitZone is open on mon: 7h–22h
FitZone is closed on tue
```

### Task 5 — A factory that uses all 3

Write `createCourse(title, day, hour)`: it **returns** a new object with:
- `title` (shorthand)
- a key named after the **day**, whose value is the hour (computed key)
- a `summary()` method (shorthand) that returns `'<title> on <day> at <hour>h'`, reading the hour with `this`

```
Boxing on wed at 18h
Keys: title, wed, summary
```

(From `createCourse('Boxing', 'wed', 18)`.)

## Rules

- Task 1 and 3: property shorthand only.
- Task 2: no typed day names: every key comes from `days`.
- Methods use the method shorthand.

## Expected result

```
Yoga with Salma · 12 spots
Keys: mon, sat, sun-special
FitZone is open on mon: 7h–22h
FitZone is closed on tue
Same hours object: true
Boxing on wed at 18h
Keys: title, wed, summary
```

(Log the lines in this order.)

## Done when

- [ ] Task 1: property shorthand
- [ ] Task 2: 3 computed keys, one from a template literal
- [ ] Task 3: shorthand with an object, same reference
- [ ] Task 4: a shorthand method with `this` and a missing day
- [ ] Task 5: a factory with all 3 shortcuts

## Bonus (optional)

Build the **full** week of `hours` in a `for-of` loop over `days`, with computed keys: every day open 7–22, except `sat` and `sun` (9–18). Then call `gym.openOn(day)` for all 7 days.

## Hints

<details><summary>Task 2</summary>

`{ [days[0]]: { open: 7, close: 22 } }`: anything inside `[ ]` is computed first and becomes the key. `` [`${days[6]}-special`] `` works too.

</details>

<details><summary>Task 4</summary>

`this.hours[day]` is `undefined` for a day that isn't there, so a ternary (or `if`) can choose the message.

</details>

<details><summary>Task 5</summary>

`return { title, [day]: hour, summary() { … } };`. Inside `summary`, `this[day]` reads the computed key.

</details>
