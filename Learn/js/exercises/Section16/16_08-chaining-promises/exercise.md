# 16.08 — Chaining promises

> **Main topic:** `.then()` always returns a **new** promise; what the callback **returns** becomes that promise's value; if it returns a promise, the next `.then` **waits** for it → a **flat chain** of async steps instead of a pyramid; don't consume the new promise **inside** a `.then` (that's callback hell again): return it — [JS_S16.md §8](../../../md/JS_S16.md#8-chaining-promises)
> **Also uses:** `fetch` + `.then` (S16 §7), `borders` codes (S16 §23)
> **Time:** ~30 min · **Run:** start the API, open `index.html` with **Live Server** → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Each request answers after **about 10 seconds**, on purpose, so a chain of 3 takes about 30 seconds.

## Goal

Redo 16.05 (Morocco → Algeria → Tunisia) with promises: the same 3 requests in the same order, but written as one flat chain.

## Revise first (10 min)

- [S16 §8 Chaining Promises](../../../md/JS_S16.md#8-chaining-promises): the chain, and the **Warning!** box.

## Starting point

- `index.html` / `style.css`: finished (with the `.neighbour` style).
- `script.js`: `API`, `countriesContainer`, `renderCountry(data, className)`, and `// TODO` markers.

## Tasks

### Task 1 — `then` always returns a new promise

Without any request: start from `Promise.resolve(1)`, and chain 3 `.then`s: the 1st returns the value + 1, the 2nd logs it and returns `'done'`, the 3rd logs it. Also check that `.then` gives a **new** promise (`===`):

```
new promise: true
2
done
```

### Task 2 — Country, then neighbour, in one flat chain

`getCountryData(country)`:

1. fetch the country → `.then` json → `.then`: render it, take its first border; if there is none, return; else **return** a new `fetch` for that code;
2. `.then` json → `.then` render it as a neighbour.

`getCountryData('morocco')`: Morocco after ~10 s, Algeria after ~20 s.

### Task 3 — One more level

Add 2 more `.then`s (and one more `fetch` returned from the neighbour's step) to show the neighbour's neighbour: Tunisia after ~30 s. Compare the shape of your code with 16.05.

### Task 4 — Spot the nesting (in comments)

This code works, but the lesson says it's wrong. Explain why, and how to fix it:

```js
fetch(url1)
  .then(res => res.json())
  .then(data => {
    renderCountry(data.data.objects[0]);
    fetch(url2)
      .then(res => res.json())
      .then(data2 => renderCountry(data2.data.objects[0], 'neighbour'));
  });
```

## Rules

- No `.then` inside another `.then`'s callback.
- Every step that starts a new request **returns** the promise.

## Expected result

```
new promise: true
2
done
```

Page: Morocco (~10 s), Algeria as a neighbour (~20 s), Tunisia as a neighbour (~30 s), always in this order.

## Done when

- [ ] Task 1: values passed down a chain
- [ ] Task 2: 2 requests in order, one flat chain
- [ ] Task 3: 3 requests, still flat
- [ ] Task 4: the nested version explained and fixed

## Bonus (optional)

`getCountryData('japan')`: the chain crashes in the next `.then`. Why? (The next 2 exercises handle it properly.)

## Hints

<details><summary>Task 2</summary>

When the 3rd `.then` returns the neighbour's `fetch(...)` promise, the 4th `.then` gets that promise's **Response**, not the promise itself.

</details>

<details><summary>Task 4</summary>

The inner chain isn't returned, so the outer chain doesn't wait for it, and an error in it would never reach a `.catch` at the end of the outer chain.

</details>
