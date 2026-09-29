# 13.17 — Lifecycle DOM events: the contact form

> **Main topic:** `DOMContentLoaded` on `document` (the HTML is parsed and the DOM is built, but images may still be loading); `load` on `window` (everything is loaded: CSS, images...); `beforeunload` on `window` to ask for confirmation before leaving (`e.preventDefault()` + `e.returnValue = ''`), **only** when there is unsaved data; with `defer`, the script already runs after the DOM is built — [JS_S13.md §17](../../../md/JS_S13.md#17-lifecycle-dom-events)
> **Also uses:** `input` and `submit` events (S07, S11 §18), `removeEventListener` with a named function (S13 §5), default parameters (S10 §1)
> **Time:** ~30 min · **Run:** open `index.html` with Live Server (or in Chrome) → page + console

## Goal

A café contact form. First watch the 3 moments of a page's life (script, DOM ready, everything loaded). Then protect the visitor's message: if they typed something and try to leave, the browser asks "Leave site?"; if the box is empty or the message was sent, it doesn't.

## Revise first (5 min)

- [S13 §17 Lifecycle DOM Events](../../../md/JS_S13.md#17-lifecycle-dom-events): the 3 events, and the warning about `beforeunload`.

## Starting point

- `index.html` / `style.css`: finished. A picture (`img/terrace.svg`), a `.form` with a `.form__message` textarea and a Send button, and a `.status` line. The CSS has `status--unsaved` and `status--sent`.
- `script.js`: a `start` timestamp, the elements selected, a `setStatus(text, type)` helper, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — 3 moments of the page's life

1. At the top level of the script, log `1. script runs`.
2. On `DOMContentLoaded` (on `document`), log `2. DOM ready after X ms` (`Date.now() - start`).
3. On `load` (on `window`), log `3. everything loaded after Y ms`.

```
1. script runs
2. DOM ready after 1 ms
3. everything loaded after 9 ms
```

(Your numbers will differ.) Why does the script run **before** `DOMContentLoaded`, even though it's in the `<head>`? (Look at the script tag.)

### Task 2 — See the gap

DevTools → Network → throttling **3G**, and **Disable cache**. Reload. Which number grows the most, and why? Turn throttling off again.

### Task 3 — Warn only when there is something to lose

Write a **named** handler `warnBeforeLeaving(e)` that does the 2 lines from the lesson.

On every `input` in the textarea:

- if it has text (ignore spaces only): add the `beforeunload` listener and show `Unsaved message` (type `unsaved`);
- if it's empty: remove the listener and show `Nothing to lose` (normal).

Test: type something → reload → Chrome asks "Reload site?". Empty the box → reload → no question.

### Task 4 — Sending removes the warning

On submit (no page reload): if there's a message, remove the `beforeunload` listener, empty the textarea, and show `Message sent ✅` (type `sent`). Now reload: no question.

## Rules

- `beforeunload` is **never** active while the textarea is empty.
- One named function for the warning, added and removed.

## Expected result

- Console: `1. script runs`, then `2. DOM ready after …`, then `3. everything loaded after …` (the 3rd number much bigger on 3G).
- Typing → red `Unsaved message`; reloading or closing the tab asks for confirmation.
- Emptying the box → `Nothing to lose`; no confirmation.
- Send → green `Message sent ✅`, empty box, no confirmation.

## Done when

- [ ] Task 1: the 3 moments logged in order, `defer` explained
- [ ] Task 2: the gap seen on a slow network
- [ ] Task 3: `beforeunload` only when there's text
- [ ] Task 4: sending removes it

## Bonus (optional)

Change `e.returnValue = ''` to `e.returnValue = 'Your tea order will be lost!'`. Does Chrome show your text? Why do browsers ignore it? (Think about what a scam page could write there.)

## Hints

<details><summary>Task 1</summary>

With `defer`, the script is downloaded during parsing and runs right **after** the HTML is parsed, just before `DOMContentLoaded` fires.

</details>

<details><summary>Task 3</summary>

`message.value.trim()` is an empty string when there are only spaces. Adding the same named listener twice has no effect, so adding it on every key press is fine.

</details>
