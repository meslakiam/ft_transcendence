# 16.16 — Challenge #2: loading images with promises

> **Main topic:** the idea of Challenge #2: promisify image loading with `createImage(path)` (resolve with the `<img>` on `load`, reject on `error`), then chain loading, waiting and hiding in one flat `.then` chain, with a global variable for the current image because each `.then` only gets its own argument — [JS_S16.md §16](../../../md/JS_S16.md#16-challenge-2--loading-images)
> **Also uses:** `wait` (S16 §15), `createElement` / `append` (S13 §2), the `load` / `error` events (S13 §15)
> **Time:** ~35 min · **Run:** open `index.html` with **Live Server** → page + console (DevTools Network → **3G** to see it slower)

## Goal

A café slideshow: the tea picture appears, stays 2 seconds and hides, then the terrace does the same. All written as one flat chain of promises.

## Revise first (5 min)

- [S16 §16 Challenge #2](../../../md/JS_S16.md#16-challenge-2--loading-images): the 6 steps and the note about `currentImg`.

## Starting point

- `index.html` / `style.css`: finished. An empty `.images` box (the CSS styles `.images img`).
- `img/`: `img-1.svg` (tea), `img-2.svg` (terrace), `img-3.svg` (msemen).
- `script.js`: `imgContainer`, the `wait` function from 16.15, and `// TODO` markers.

## Tasks

### Task 1 — `createImage(imgPath)`

It returns a promise. Inside: create an `<img>`, set its `src`. On `load`: append it to `.images` and **resolve with the image**. On `error`: **reject** with `new Error('Image not found')`.

### Task 2 — Consume it

`createImage('img/img-1.svg')` with a `.then` that logs `Image 1 loaded`, and a `.catch` that logs the error.

### Task 3 — Wait 2 seconds

After image 1 loaded, return `wait(2)`.

### Task 4 — Hide it, load the next one

Hide the current image (`display = 'none'`) and return `createImage('img/img-2.svg')`. Keep the current image in a **global** variable `currentImg`.

### Task 5 — Wait again

When image 2 is loaded: log `Image 2 loaded`, wait 2 seconds.

### Task 6 — Hide it

Hide image 2. Then test the error: change the 2nd path to `img/img-9.svg` and check that the `.catch` logs `Error: Image not found` (and image 1 still showed and hid).

## Rules

- One flat chain (every step returns the next promise).
- `createImage` knows nothing about waiting or hiding: only loading.

## Expected result

```
Image 1 loaded
Image 2 loaded       (2 seconds later)
```

Page: the tea picture for 2 seconds, then the terrace for 2 seconds, then nothing. With `img-9.svg`: the tea picture for 2 seconds, then `Error: Image not found` in the console.

## Done when

- [ ] Task 1: `createImage` resolves with the image or rejects
- [ ] Tasks 2–5: one flat chain: load, wait, hide, load, wait
- [ ] Task 6: hidden at the end, and the error path tested

## Bonus (optional)

Add a 3rd step with `img-3.svg`. Then think: is there a way to write the "load, wait, hide" part **once** for any number of images? (The next challenge, 16.22, does it with `async` / `await`.)

## Hints

<details><summary>Task 1</summary>

Add both listeners inside the executor; `load` gets the image appended and passed to `resolve`.

</details>

<details><summary>Task 4</summary>

`wait(2)` fulfills with `undefined`, so the `.then` after it doesn't receive the image: that's why `currentImg` must be stored outside the chain.

</details>
