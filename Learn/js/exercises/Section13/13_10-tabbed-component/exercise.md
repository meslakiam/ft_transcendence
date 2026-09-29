# 13.10 — Building a tabbed component: Café tabs

> **Main topic:** a tabbed component with **one** listener on the tab container; `e.target.closest('.tab')` because the click can land on the `<span>` inside a button; a guard clause for clicks on the container itself; "clear all, then set one" with 2 classes; the content found through `data-tab` (`.tabs__content--${clicked.dataset.tab}`); the variant that returns early and uses `?.` — [JS_S13.md §10](../../../md/JS_S13.md#10-building-a-tabbed-component)
> **Also uses:** event delegation (S13 §8), `closest` (S13 §9), `dataset` (S13 §3), optional chaining (S09 §11)
> **Time:** ~30 min · **Run:** open `index.html` in Chrome → page + console

## Goal

The café page shows its hours, menu and address in 3 tabs. Clicking a tab raises it and shows its content. Then make it smarter: do nothing when the open tab is clicked again.

## Revise first (10 min)

- [S13 §10 Building a Tabbed Component](../../../md/JS_S13.md#10-building-a-tabbed-component): both versions (clear all, and "my version").

## Starting point

- `index.html` / `style.css`: finished. 3 `.tab` buttons with `data-tab="1"` to `"3"` and a `<span>` inside each; 3 `.tabs__content--1/2/3` boxes. The first tab and first content already have the active classes: `tab--active`, `tabs__content--active`.
- `script.js`: all tabs, the container and all contents selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — One listener, and the right button

One click listener on `tabsContainer`. Find the clicked tab with `closest`; if there is none, return. Log `Tab 2: 02 Menu` (its `data-tab` and its text).

Click on the **number** (`02`) and on the **word** (`Menu`): same log? What would `e.target` alone give on the number?

### Task 2 — Clear, then set

1. Remove `tab--active` from **all** tabs, and `tabs__content--active` from **all** contents.
2. Add `tab--active` to the clicked tab.
3. Add `tabs__content--active` to the matching content: build its class from `dataset.tab`.

Now the tabs work: the clicked one moves up, and its text shows below.

### Task 3 — Do nothing if already open

If the clicked tab already has `tab--active`, log `already open` and return **before** clearing anything.

### Task 4 — Only remove what is active

Replace the "clear all" loops with the lesson's variant: find the **one** active tab and the **one** active content inside the container / the page, and remove their class. Use `?.` so it can't crash if nothing is active.

Test it: in the console, remove `tab--active` from every tab by hand, then click a tab. No error?

## Rules

- One listener on the container; none on the tabs.
- The content is found through `data-tab`, not through the tab's position in a list.

## Expected result

| Click | Page | Console |
|---|---|---|
| `02 Menu` (on the number) | Menu raised, "🍵 What we serve" shown | `Tab 2: 02 Menu` |
| `03 Find us` | Find us raised, the address shown | `Tab 3: 03 Find us` |
| `03 Find us` again | nothing changes | `Tab 3: 03 Find us`, `already open` |
| the empty space between tabs | nothing | nothing |

## Done when

- [ ] Task 1: `closest` + guard clause, same result on the number and the word
- [ ] Task 2: clear all, then set tab + content via `dataset`
- [ ] Task 3: early return for the open tab
- [ ] Task 4: only the active ones removed, with `?.`

## Bonus (optional)

Arrow keys: when a tab has focus, `ArrowRight` opens the next tab and `ArrowLeft` the previous one (wrap around with `%`, S12 §3).

## Hints

<details><summary>Task 1</summary>

On the number, `e.target` is the `<span>`, not the button. `closest('.tab')` climbs from the span up to its button (and returns the button itself if you clicked it directly).

</details>

<details><summary>Task 2</summary>

`data-tab="2"` → `dataset.tab` is `'2'` → the selector is `.tabs__content--2`.

</details>

<details><summary>Task 4</summary>

`tabsContainer.querySelector('.tab--active')` is `null` when no tab is active; `?.classList` then stops quietly instead of throwing.

</details>
