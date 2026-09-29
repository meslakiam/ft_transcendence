# 13.09 — DOM traversing: the harira recipe

> **Main topic:** walking the tree from an element: **down** (`querySelectorAll` inside an element, `childNodes` vs `children`, `firstElementChild` / `lastElementChild`), **up** (`parentElement`, `closest(selector)`, which includes the element itself), **sideways** (`previousElementSibling` / `nextElementSibling`, `previousSibling`), and **all siblings** through `parentElement.children` — [JS_S13.md §9](../../../md/JS_S13.md#9-dom-traversing)
> **Also uses:** event delegation (S13 §8), `insertAdjacentHTML` (S13 §2), spread on a collection (S11 §24)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → page + console

## Goal

Move around a recipe card without new `document.querySelector` calls: from the title to its badges, from an ingredient up to the card, and from one ingredient to its neighbours. Then pick an ingredient with a click and dim all the others.

## Revise first (10 min)

- [S13 §9 DOM Traversing](../../../md/JS_S13.md#9-dom-traversing): the 3 directions, `children` vs `childNodes`, `closest` includes the element itself, the "all siblings" trick.

## Starting point

- `index.html` / `style.css`: finished. A `.recipe` card: a title with 2 `.badge` spans, an `.ingredients` list of 6 `.ingredient` items (each with a `.qty` and a `.name` span), a note. The CSS has `recipe--highlight`, `ingredient--picked`, `ingredient--dim`.
- `script.js`: `title`, `list` and `onion` (the 3rd item) selected, and one `// TODO Task N` marker per task.

## Tasks

### Task 1 — Downwards

From `title` only:

```
Badges: 2 · childNodes: 4 · children: 2
First badge: Ramadan · last badge: Soup
```

Which 4 nodes are in `childNodes`? Then make the first badge green and the last one orange (inline `style.backgroundColor`).

### Task 2 — Upwards

From `onion` only:

```
Parent: ingredients · closest recipe: recipe · closest ingredient is itself: true
```

(`className` of the parent and of the closest `.recipe`; then compare `onion.closest('.ingredient')` with `onion`.) Then add `recipe--highlight` to the card, reached with `closest`.

### Task 3 — Sideways

From `onion`, then from the first ingredient:

```
Around Onion: before = Tomatoes · after = Chickpeas
Before the first: null · previousSibling of Onion: #text
```

(The names come from each sibling's `.name` span. For the last one, log the `nodeName` of `onion.previousSibling`.) Why is `previousSibling` a text node and not the Tomatoes `<li>`?

### Task 4 — All the siblings

One click listener on `list` (delegation). The user can click the **name** or the **quantity**, so find the clicked `<li>` with `closest`; ignore clicks outside an ingredient. Then:

1. add `ingredient--picked` to the clicked item;
2. give every **other** item `ingredient--dim` (go up to the parent, take its `children`, spread, loop);
3. clicking another ingredient moves the highlight (clear the old classes first).

### Task 5 — `children` is live

Store `list.children` in a variable, log its length, add `<li class="ingredient"><span class="qty">1 tsp</span> <span class="name">Ginger</span></li>` at the end of the list, and log the **same** variable's length again:

```
Children before: 6 · after adding: 7
```

Can you click Ginger? (It should work without anything new: why?)

## Rules

- No `document.querySelector` inside the tasks: start from `title`, `list`, `onion` or `e.target`, and traverse.
- Task 4: one listener, on the list.

## Expected result

```
Badges: 2 · childNodes: 4 · children: 2
First badge: Ramadan · last badge: Soup
Parent: ingredients · closest recipe: recipe · closest ingredient is itself: true
Around Onion: before = Tomatoes · after = Chickpeas
Before the first: null · previousSibling of Onion: #text
Children before: 6 · after adding: 7
```

Page: a green and an orange badge, a pale yellow card; clicking an ingredient (even on its quantity) highlights it and dims the 6 others; Ginger is in the list and clickable.

## Done when

- [ ] Task 1: down with `querySelectorAll`, `childNodes`, `children`, first / last
- [ ] Task 2: up with `parentElement` and `closest` (and `closest` on itself)
- [ ] Task 3: sideways, and the text-node sibling explained
- [ ] Task 4: picked + all other siblings dimmed, with `closest` and `parentElement.children`
- [ ] Task 5: a live `children` collection

## Bonus (optional)

A second click on the **picked** ingredient clears everything (no item picked, none dimmed).

## Hints

<details><summary>Task 1</summary>

The text `Harira ` is a node, and so is the single space between the 2 badges.

</details>

<details><summary>Task 3</summary>

The HTML has a line break and spaces between 2 `<li>`s: that whitespace is a text node, and it sits right before Onion.

</details>

<details><summary>Task 4</summary>

`e.target.closest('.ingredient')` works whether the click landed on the `<li>`, the `.qty` or the `.name`. For "all others", compare each child with the picked one (`!==`).

</details>
