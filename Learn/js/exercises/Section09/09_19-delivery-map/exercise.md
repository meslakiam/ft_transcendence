# 09.19 — Challenge #3 (Map): Delivery timeline

> **Main topic:** the idea behind Challenge #3: a Map of events keyed by time: unique values with a Set, deleting an entry, reading the last key, and looping over the Map with destructuring to label each entry — [JS_S09.md §19](../../../md/JS_S09.md#19-challenge-3--football-map)
> **Also uses:** Sets (S09 §14), spread (S09 §3), `toFixed` (S02 §12), ternary (S02 §21)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A delivery app logs what happened during a trip as a Map: minute → event. You answer the same 4 questions as the football challenge, on new data: which kinds of events happened, fix a wrong event, how often something happened, and which half of the trip each event belongs to. Then you count each kind of event.

## Revise first (10 min)

- [S09 §19 Challenge #3](../../../md/JS_S09.md#19-challenge-3--football-map): the 4 steps.

## Starting point

- `script.js`: the `trip` Map (10 events, from minute 0 to minute 88) and one `// TODO Task N` marker per task.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Kinds of events

An **array** of the different events (no duplicates), in one line:

```
Event types: 📦 Picked up, 🚚 On the way, ⛽ Fuel stop, 🚦 Traffic jam, ✅ Delivered
```

### Task 2 — Fix a wrong event

The fuel stop at minute `58` was a GPS error. Remove it, and log the size:

```
After the fix: 9 events
```

### Task 3 — How often?

The trip lasted until the **last** key of the Map (don't type `88`: get it from the keys). Log the trip length and the average time between events:

```
Trip: 88 min · an event every 9.8 min
```

### Task 4 — First or second half

Loop over the Map. Minutes up to 45 (included) are the first half:

```
[FIRST HALF] 0: 📦 Picked up
[FIRST HALF] 12: 🚚 On the way
[FIRST HALF] 25: ⛽ Fuel stop
[FIRST HALF] 31: 🚚 On the way
[FIRST HALF] 44: 🚦 Traffic jam
[SECOND HALF] 52: 🚚 On the way
[SECOND HALF] 67: 🚦 Traffic jam
[SECOND HALF] 75: 🚚 On the way
[SECOND HALF] 88: ✅ Delivered
```

### Task 5 — Count each event

Build a **new** Map `counts`: event → how many times it happened, in one loop over `trip.values()`:

```
📦 Picked up × 1
🚚 On the way × 4
⛽ Fuel stop × 1
🚦 Traffic jam × 2
✅ Delivered × 1
```

## Rules

- Task 1: one expression (Set + spread).
- Task 3: the last minute comes from the keys, never typed.
- Task 4: `for-of` over the Map with `[minute, event]` destructured.

## Expected result

```
Event types: 📦 Picked up, 🚚 On the way, ⛽ Fuel stop, 🚦 Traffic jam, ✅ Delivered
After the fix: 9 events
Trip: 88 min · an event every 9.8 min
[FIRST HALF] 0: 📦 Picked up
[FIRST HALF] 12: 🚚 On the way
[FIRST HALF] 25: ⛽ Fuel stop
[FIRST HALF] 31: 🚚 On the way
[FIRST HALF] 44: 🚦 Traffic jam
[SECOND HALF] 52: 🚚 On the way
[SECOND HALF] 67: 🚦 Traffic jam
[SECOND HALF] 75: 🚚 On the way
[SECOND HALF] 88: ✅ Delivered
📦 Picked up × 1
🚚 On the way × 4
⛽ Fuel stop × 1
🚦 Traffic jam × 2
✅ Delivered × 1
```

## Done when

- [ ] Task 1: unique events in one line
- [ ] Task 2: `delete` and `size`
- [ ] Task 3: the last key, and the average
- [ ] Task 4: the halves
- [ ] Task 5: a count Map

## Bonus (optional)

Log how long each traffic jam lasted: the time from a `🚦 Traffic jam` to the **next** event (`44 → 52: 8 min`, `67 → 75: 8 min`). You need the keys in an array (`[...trip.keys()]`) and a loop with an index.

## Hints

<details><summary>Task 1</summary>

`[...new Set(trip.values())]`: the values iterator → a Set (duplicates gone) → an array.

</details>

<details><summary>Task 3</summary>

`[...trip.keys()].pop()` gives the last key. The average is the trip length divided by the number of events.

</details>

<details><summary>Task 5</summary>

`counts.set(event, (counts.get(event) ?? 0) + 1);`

</details>
