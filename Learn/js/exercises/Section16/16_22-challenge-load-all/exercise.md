# 16.22 — Challenge #3: `loadNPause` and `loadAll`

> **Main topic:** the idea of Challenge #3: rewrite a `.then` chain with `async` / `await` (a normal `let` replaces the global variable); then load many images in parallel: `map` with an **async** callback gives an **array of promises**, and `Promise.all` turns it into an array of results — [JS_S16.md §22](../../../md/JS_S16.md#22-challenge-3--loadnpause-and-loadall)
> **Also uses:** `createImage` (S16 §16), `wait` (S16 §15), `Promise.all` (S16 §20), `try...catch` (S16 §18)
> **Time:** ~30 min · **Run:** open `index.html` with **Live Server** → page + console (DevTools Network → **3G** to see it slower)

## Goal

The café slideshow of 16.16, twice more: first rewritten with `async` / `await` (so much shorter), then all 3 pictures loaded at the same time and shown side by side.

## Revise first (10 min)

- [S16 §22 Challenge #3](../../../md/JS_S16.md#22-challenge-3--loadnpause-and-loadall): both parts and the 3 bullet points.

## Starting point

- `index.html` / `style.css`: finished. The CSS has `.images img.parallel` (smaller pictures side by side).
- `img/`: `img-1.svg`, `img-2.svg`, `img-3.svg`.
- `script.js`: `wait` and `createImage` (finished), and 2 `// TODO` markers.

## Tasks

### Part 1 — `loadNPause`

1. An async function `loadNPause`: load image 1, log `Image 1 loaded`, wait 2 s, hide it; load image 2, log, wait 2 s, hide it. One `let img` variable, no global.
2. Wrap it in `try...catch` (log the error). Test with a wrong path too.
3. In a comment: compare with your 16.16 chain. What's shorter, and why don't you need `currentImg` anymore?

### Part 2 — `loadAll(imgArr)`

1. Turn Part 1 off (comment out the call).
2. `loadAll(imgArr)` (async): `map` over the paths with an **async** callback that awaits `createImage`. Log the result of `map`: is it what you expected?
3. Use a combinator to get the real images, log them.
4. Add the class `parallel` to every image.
5. Call it with `['img/img-1.svg', 'img/img-2.svg', 'img/img-3.svg']`. Then try with one wrong path: what happens to the 2 good pictures?

## Rules

- Part 1: `await` only (no `.then`).
- Part 2: the 3 images load **at the same time**.

## Expected result

Part 1:

```
Image 1 loaded
Image 2 loaded       (2 seconds later)
```

Part 2:

```
(3) [Promise, Promise, Promise]
(3) [img.parallel, img.parallel, img.parallel]
```

(Chrome may show the 2nd array before the class is added: open it to check.) Page: the 3 pictures side by side, smaller.

## Done when

- [ ] Part 1: `loadNPause` with `await`, errors caught, compared with 16.16
- [ ] Part 2: `map` with an async callback gives promises
- [ ] Part 2: `Promise.all` gives the images, all get `parallel`
- [ ] Part 2: the wrong-path case explained

## Bonus (optional)

`async img => await createImage(img)` and `img => createImage(img)`: the lesson says they do the same. Why? And can you pass `createImage` to `map` directly?

## Hints

<details><summary>Part 2</summary>

An async function **always** returns a promise, even when it `await`s inside: so `map` collects 3 pending promises, not 3 images.

</details>
