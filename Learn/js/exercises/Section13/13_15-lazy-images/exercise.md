# 13.15 — Lazy loading images: the café's photos

> **Main topic:** a tiny placeholder in `src`, the real file in `data-src`, and a blur class; an observer on `img[data-src]` swaps `src` when the image comes near; setting `src` only **starts** the download, so the blur is removed on the image's `load` event; `unobserve` after the swap; `rootMargin: '200px'` to start loading before the user gets there — [JS_S13.md §15](../../../md/JS_S13.md#15-lazy-loading-images)
> **Also uses:** attribute selectors (S13 §2), `dataset` (S13 §3), `IntersectionObserver` (S13 §13)
> **Time:** ~30 min · **Run:** open `index.html` with Live Server (or in Chrome) → page + DevTools **Network** tab

## Goal

The café page shows 3 photos further down. Don't download them until the visitor scrolls near them: show a tiny blurred placeholder first, and switch to the real picture at the last moment, with no ugly flash.

## Revise first (10 min)

- [S13 §15 Lazy Loading Images](../../../md/JS_S13.md#15-lazy-loading-images): the HTML, the CSS blur, the `load` event and `rootMargin`.

## Starting point

- `index.html` / `style.css`: finished. A full-screen hero, then 3 `.feature` blocks. Each `<img>` has `src="img/xxx-lazy.svg"` (a 6×4 blocky placeholder), `data-src="img/xxx.svg"` (the real picture) and the class `lazy-img` (a strong blur).
- `img/`: the 3 placeholders and the 3 real pictures.
- `script.js`: only `// TODO Task N` markers.

## Tasks

### Task 1 — The images to load later

Select every `img` that has a `data-src` attribute (an attribute selector), and log how many:

```
Lazy images: 3
```

Open the **Network** tab (filter: Img) and reload: which files were downloaded? Only the 3 `-lazy` ones.

### Task 2 — Swap the source when they come near

One observer, `root: null`, `threshold: 0`, observing the 3 images. In the callback, for each entry that is intersecting:

1. set the image's `src` to its `data-src` and log `Loading img/tea.svg`;
2. stop observing it.

Scroll down: in the Network tab, each real picture appears **when** you reach it. (The blur is still on: that's Task 3.)

### Task 3 — Remove the blur only once loaded

First, the wrong way: remove `lazy-img` right after setting `src`. Now slow the network down (Network tab → throttling → **3G**), reload and scroll: what do you see for a moment? (Try more than once.)

Then the right way: remove `lazy-img` inside a `load` listener on the image, and log `Loaded img/tea.svg`. Try with 3G again.

### Task 4 — Load a bit early

Add `rootMargin: '200px'`. Scroll slowly and watch the Network tab and the console: each picture now starts loading **200px before** it appears. Turn throttling off at the end.

## Rules

- The real file name comes from `dataset`, not typed in JS.
- One observer for all images; each image is unobserved after its swap.
- The blur disappears only after the real picture has loaded.

## Expected result

- On load: 3 small `-lazy.svg` files in the Network tab; `Lazy images: 3` in the console.
- Scrolling: `Loading img/tea.svg` a little before the first picture appears, then `Loaded img/tea.svg`; the blur fades out; same for the other 2.
- Scroll up and down again: nothing new is loaded or logged.

## Done when

- [ ] Task 1: `img[data-src]` selected, only placeholders downloaded
- [ ] Task 2: `src` swapped from `dataset`, image unobserved
- [ ] Task 3: the wrong way seen on 3G, then the `load` event
- [ ] Task 4: `rootMargin` loads early

## Bonus (optional)

The lesson's callback takes only the first entry (`const [entry] = entries`). Scroll **very fast** from the top to the bottom: can 2 images cross at the same moment? Which version of the callback is safer: the first entry only, or a loop over all entries?

## Hints

<details><summary>Task 1</summary>

An attribute selector is written in square brackets after the tag: it matches every `img` that **has** that attribute, whatever its value.

</details>

<details><summary>Task 3</summary>

Add the `load` listener to the image at the same moment you swap its `src`. The browser fires `load` once the new file is fully downloaded and ready to show.

</details>
