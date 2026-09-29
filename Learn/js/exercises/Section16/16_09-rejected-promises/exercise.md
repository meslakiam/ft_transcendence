# 16.09 — Handling rejected promises

> **Main topic:** the `fetch` promise rejects **only** on a network error (no connection, no server); handle it with a 2nd callback in `.then` (one per step 👎) or with **one** `.catch` at the end of the chain (errors travel down the chain until caught); `err` is an `Error` (`err.message`); `.finally` runs in **both** cases (hide a loading message); without any handler: "Uncaught (in promise)"; show errors to the **user**, not just the console — [JS_S16.md §9](../../../md/JS_S16.md#9-handling-rejected-promises)
> **Also uses:** chaining (S16 §8), `classList` (S13 §3), click events (S07)
> **Time:** ~30 min · **Run:** start the API, open `index.html` with **Live Server** → page + console

## Before you start

The team's country API must be running (`cd country && dotnet run` from the repo root). Requests answer after **about 10 seconds**, on purpose. To make `fetch` **reject**, you'll either stop the API (Ctrl+C in its terminal) or use DevTools → Network → **Offline**.

## Goal

A "Show Morocco" button that shows a loading message while it waits, a card when it works, and a clear message on the page when the network fails.

## Revise first (10 min)

- [S16 §9 Handling Rejected Promises](../../../md/JS_S16.md#9-handling-rejected-promises): the 2 ways, `.catch`, `.finally`, `renderError`.

## Starting point

- `index.html` / `style.css`: finished. A `.btn-country` button (**Show Morocco**), a `.message` line, and `.countries`. The CSS has `message--loading` (adds ⏳) and `message--error` (red). A disabled button looks faded.
- `script.js`: `API`, the elements selected, `renderCountry`, and `// TODO` markers.

## Tasks

### Task 1 — Start on a click

`getCountryData(country)` (fetch → json → render the first country), called when the button is clicked, not on page load. Before the fetch: disable the button, clear the old cards, and show `Loading morocco…` with the `message--loading` class.

Why does the lesson move the call into a click handler? (Think about the Offline test.)

### Task 2 — Way 1: a 2nd callback in `then`

Give the first `.then` a 2nd callback that logs the error. Stop the API and click. Then restart it. Why is this way 👎 for a chain of 4 steps?

### Task 3 — Way 2: one `catch` at the end

Remove the 2nd callback. Write `renderError(msg)`: it shows `msg` in `.message` with the `message--error` class. Add a `.catch` at the end of the chain: `console.error` the error, and show `💥 Something went wrong: Failed to fetch. Try again!` (the text comes from `err.message`).

### Task 4 — `finally`

Add `.finally`: re-enable the button, remove `message--loading`, and set the container's opacity to 1. If the request worked, also empty the message (so `Loading…` disappears).

### Task 5 — No catch at all (console)

Comment out your `.catch`, stop the API, and click. Read the red line in the console. Put the `.catch` back.

### Task 6 — A 404 is not a rejection

Change the button's country to `'atlantis'` (the API is running). The server answers 404. Does `.catch` run? What message do you get, and why is it confusing for a user? (The next exercise fixes it.) Put `'morocco'` back.

## Rules

- One `.catch` and one `.finally` at the end of the chain.
- Errors are shown on the page, not only in the console.

## Expected result

| Situation | Page |
|---|---|
| Click, API running | button disabled, `Loading morocco… ⏳`, then the Morocco card; button enabled again, message empty |
| Click, API stopped (or Offline) | red `💥 Something went wrong: Failed to fetch. Try again!`, button enabled again |
| `'atlantis'` | red `💥 Something went wrong: Cannot read properties of undefined (reading 'objects'). Try again!` |

## Done when

- [ ] Task 1: the call starts on a click, with a loading state
- [ ] Task 2: the 2nd-callback way tried, and why it doesn't scale
- [ ] Task 3: one `.catch` showing the error on the page
- [ ] Task 4: `.finally` cleans up in both cases
- [ ] Task 5: "Uncaught (in promise)" seen
- [ ] Task 6: a 404 doesn't reject, and why that's a problem

## Bonus (optional)

Like the lesson's "my version": make the error message disappear by itself after 5 seconds.

## Hints

<details><summary>Task 3</summary>

An error thrown or rejected in **any** step skips the following `.then`s and lands in the first `.catch` below it.

</details>

<details><summary>Task 4</summary>

`.catch` returns a promise too, so `.finally` can come right after it. Inside `.finally` you don't know if it worked: check whether the message still has the loading class, or keep a flag.

</details>
