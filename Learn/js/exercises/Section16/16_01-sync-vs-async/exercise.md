# 16.01 — Synchronous vs asynchronous code

> **Main topic:** synchronous code runs line by line, each line waits for the previous one, and long operations **block** everything (like `alert`); asynchronous code runs **after** a task in the "background" finishes (a timer, an image loading, an AJAX call) and doesn't block; a callback alone (`map`) or `addEventListener` alone does **not** make code async — [JS_S16.md §1](../../../md/JS_S16.md#1-synchronous-vs-asynchronous-code)
> **Also uses:** `setTimeout` (S12 §11), the `load` event (S13 §15), `classList` (S13 §3)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → page + console

## Goal

Feel the difference between code that waits and code that doesn't: block the page with an `alert`, change it later with a timer, see that `map` is not async, and load an image in the background.

## Revise first (5 min)

- [S16 §1 Synchronous vs Asynchronous Code](../../../md/JS_S16.md#1-synchronous-vs-asynchronous-code): the 3 examples and the 2 ⚠️ notes.

## Starting point

- `index.html` / `style.css`: finished. A paragraph `.p` and an empty `<img class="photo">` (invisible until it gets the class `fade-in`).
- `img/tea.svg`: the picture to load.
- `script.js`: `p` and `img` selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Synchronous code blocks

Set the paragraph's text to `JavaScript is running!`, then `alert('Text set!')`, then make the text red. Reload: while the alert is open, is the text red yet? Can you scroll or click the page? Comment out the alert when you're done.

### Task 2 — A timer does not block

Replace it: change the text to `3 seconds later...` inside a 3-second `setTimeout`, and make it red **after** the timer line. Log `1. timer set` just after `setTimeout`, and `2. timer done` inside the callback.

Which happens first on the page: the red colour or the new text?

### Task 3 — A callback is not always async

```js
console.log('3. before map');
// map over [1, 2, 3], log 'map callback 1' ... inside the callback
console.log('4. after map');
```

Where do the 3 `map callback` lines appear: before or after `4. after map`? Why?

### Task 4 — The image loads in the background

1. Add a `load` listener on `img` that adds `fade-in` and logs `6. image loaded`.
2. **Then** set `img.src = 'img/tea.svg'` and log `5. src set`.

Why does `5. src set` come before `6. image loaded`? Which line started the async work: `src`, or `addEventListener`?

### Task 5 — Predict the order

Write in a comment the order of **all** the numbered lines, before you look at the console. Then check:

```
1. timer set
3. before map
map callback 1
map callback 2
map callback 3
4. after map
5. src set
6. image loaded
2. timer done
```

(`6` may come very fast, but always after `5`; `2` comes 3 seconds later.)

## Rules

- Task 1's `alert` is commented out at the end (so the page doesn't block every time).
- In Task 4 the listener is added **before** setting `src`.

## Expected result

The console lines of Task 5. On the page: the paragraph is red at once, the tea picture fades in, and after 3 seconds the text becomes `3 seconds later...`.

## Done when

- [ ] Task 1: the blocking `alert` seen and explained
- [ ] Task 2: a timer that doesn't block
- [ ] Task 3: a synchronous callback
- [ ] Task 4: the image loads in the background, `src` starts it
- [ ] Task 5: the full order predicted, then checked

## Bonus (optional)

DevTools → Network → throttling **3G**, then reload. Is the order the same? Which lines move, and which can't?

## Hints

<details><summary>Task 4</summary>

`addEventListener` only **registers** a function. Setting `src` makes the browser start downloading the file in the background; the `load` event fires when it's done.

</details>
