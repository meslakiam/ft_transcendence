# 13.07 — Event propagation in practice: colour bubbles

> **Main topic:** the lesson's experiment: 3 nested elements (a link, its container, the nav) all listen for `click` and change colour; one click on the inner element fires all 3; `e.target` stays the same while `e.currentTarget` / `this` change; `e.stopPropagation()`; the capturing parameter makes the outer handler run **first** — [JS_S13.md §7](../../../md/JS_S13.md#7-event-propagation-in-practice)
> **Also uses:** `randomInt` (S12 §2), inline styles (S13 §3), `preventDefault` (S11 §18)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → page + console

## Goal

Rebuild the "random colours" experiment on the café menu bar, and see with your own eyes which elements get a click that started somewhere else.

## Revise first (5 min)

- [S13 §7 Event Propagation in Practice](../../../md/JS_S13.md#7-event-propagation-in-practice): the 3 handlers and the last paragraph (what happens when you click the container).

## Starting point

- `index.html` / `style.css`: finished. `.bar` (the nav) > `.bar__links` (the `<ul>`) > 3 `.bar__link` (`Teas`, `Pastries`, `Juices`).
- `script.js`: `bar`, `links` and `firstLink` (**Teas**) selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Random colours

Write `randomInt(min, max)` and `randomColor()` that returns a string like `'rgb(12,200,97)'`. Test `randomColor()` in the console a few times.

### Task 2 — 3 handlers, 3 levels

Add a `click` listener to `firstLink`, to `links` and to `bar`. Each one:

- sets **its own** background to a random colour (`this.style.backgroundColor`);
- logs its level and the 2 elements: `console.log('LINK', e.target, e.currentTarget)` (and `CONTAINER`, `BAR`).

The link's handler also prevents the default jump to `#`.

Click, and fill in this table in a comment:

| You click... | Colours that change | Logs |
|---|---|---|
| Teas | ? | ? |
| Pastries | ? | ? |
| the space between the links | ? | ? |
| the logo | ? | ? |

### Task 3 — `this` vs `e.currentTarget`

In the link's handler, log `e.currentTarget === this`. Then click **Teas** and compare `e.target` in the 3 logs: same or different? And `e.currentTarget`?

### Task 4 — Stop it at the link

Add `e.stopPropagation()` in the link's handler. Click **Teas**: only one colour changes. Remove the line again.

### Task 5 — Capturing on the bar

Add `true` as the 3rd argument of the bar's listener. Click **Teas**: which log comes first now? Why is the bar's colour still changed, even though it's listening in a different phase?

## Rules

- Regular functions (not arrows) for the 3 handlers, because they use `this`.
- One listener per level; no listeners on **Pastries** or **Juices**.

## Expected result

| You click... | Colours that change | Logs (without Task 4–5) |
|---|---|---|
| Teas | link, container, bar | LINK, CONTAINER, BAR |
| Pastries | container, bar | CONTAINER, BAR |
| between the links | container, bar | CONTAINER, BAR |
| the logo | bar | BAR |

With Task 5: `BAR` is logged **first**, then `LINK`, then `CONTAINER`.

## Done when

- [ ] Task 1: `randomColor()` works
- [ ] Task 2: 3 handlers, the 4-row table filled in
- [ ] Task 3: `e.target` vs `e.currentTarget` compared
- [ ] Task 4: `stopPropagation` tried and removed
- [ ] Task 5: capturing makes the bar go first

## Bonus (optional)

A click on **Pastries** changes the container colour, but the Pastries link itself keeps its colour. Change **one** handler so that the clicked link always changes colour too, whichever link it is (hint: `e.target`).

## Hints

<details><summary>Task 1</summary>

`randomColor` calls `randomInt(0, 255)` 3 times inside a template literal.

</details>

<details><summary>Task 2</summary>

A click on **Pastries** has `e.target` = the Pastries link. It bubbles to the `<ul>` and the nav, but never visits **Teas**: Teas is a sibling, not an ancestor.

</details>
