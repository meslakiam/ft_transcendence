# 02.17 — Filtered Lists & Model Files: My Recipe Book

> **Main topic:** a list of child components fed with objects, a getter that `filter`s, and data models in `.model.ts` files — [NG_S02_4.md §5](../../../md/NG_S02_4.md#5-outputting-user-specific-tasks) · [§6](../../../md/NG_S02_4.md#6-passing-task-data-to-the-taskcomponent) · [§7](../../../md/NG_S02_4.md#7-storing-data-models-in-separate-files)
> **Also uses:** `@for` (S02.4 §1), `@if` / `@else` (S02.4 §2), `ng g c` in a sub-folder (S02.4 §4), type aliases & interfaces (S02.3 §11)
> **Time:** ~60 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The recipe book has six recipes in one array, and four categories. You show one **shelf** per category, and each shelf shows only **its** recipes, as cards. The data types live in one model file that every other file imports. You train the most common structure of an Angular page: a parent loops over groups, each group filters the data, and a small component shows one item.

## Revise first (10 min)

- [§5 Outputting User-specific Tasks](../../../md/NG_S02_4.md#5-outputting-user-specific-tasks): the `selectedUserTasks` getter and `filter`.
- [§6 Passing Task Data to the TaskComponent](../../../md/NG_S02_4.md#6-passing-task-data-to-the-taskcomponent): one input with the whole object.
- [§7 Storing Data Models in Separate Files](../../../md/NG_S02_4.md#7-storing-data-models-in-separate-files): `.model.ts`, `export`, `import { type … }`, the **v22** note and the **Tip** about `ng g interface`.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/recipes/recipes-data.ts`: `RECIPES`, six recipes (`id`, `title`, `minutes`, `category`). It has no type yet.
- `src/app/app.ts`: `App` has `recipes` and `categories` (`'breakfast'`, `'lunch'`, `'dessert'`, `'drinks'`).
- `src/app/app.html`: only the title and a `TODO`.
- `src/styles.css`: **global** classes for the shelves (`.shelf`, `.count`, `.cards`, `.empty`) and the cards (`.recipe-card`, `.quick`). Your new components use these classes, so their own `.css` files can stay empty.

Run the `ng` commands in a second terminal in this folder.

## Tasks

### Task 1 — The model file

1. Generate it: `ng g interface recipes/recipe model`. Check which file it created.
2. In that file, export a type alias `Category`: the union of `'breakfast'`, `'lunch'`, `'dessert'` and `'drinks'`.
3. Fill the interface `Recipe`: `id` and `title` (strings), `minutes` (a number), `category` (a `Category`).
4. In `recipes-data.ts`, import the type (with the `type` keyword) and give `RECIPES` the type `Recipe[]`. Remove the `TODO`.

Check it: change the chocolate mousse's category to `'desert'` (one `s`), save, and write the error **code** in `answers.md`. Fix it.

### Task 2 — A card for one recipe

1. `ng g c recipes/recipe-card --skip-tests`
2. Give `RecipeCard` a required input `recipe` of type `Recipe`.
3. Its template is one `<article class="recipe-card">` with an `<h3>` (the title) and a `<p>` with `⏱ 15 min`. Inside the `<p>`, after the minutes, show `<span class="quick">Quick</span>` **only** when the recipe takes 15 minutes or less.

### Task 3 — A shelf for one category

1. `ng g c recipes/recipe-shelf --skip-tests`
2. Give `RecipeShelf` two required inputs: `category` (a `Category`) and `recipes` (a `Recipe[]`: **all** the recipes).
3. Write a getter `shelfRecipes` that returns only the recipes of this shelf's category, with `filter`.
4. Write a getter `countText`: `1 recipe` when there's one, otherwise `2 recipes`, `0 recipes`, and so on.
5. The template: one `<section class="shelf">` with an `<h2>` (the category), a `<p class="count">` (the count text), then:
   - if the shelf has recipes: a `<div class="cards">` with one `<app-recipe-card>` per recipe of `shelfRecipes`;
   - otherwise: `<p class="empty">No recipes yet</p>`.

### Task 4 — One shelf per category

1. In `app.html`, loop over `categories` and show one `<app-recipe-shelf>` per category, with the category and **all** the recipes. A category is a unique text, so it can be its own `track` value: `track category`.
2. Save: the terminal shows an error about `categories`. Write its **code** and **message** in `answers.md`: TypeScript inferred `string[]` from the array, but the shelf wants `Category` values.
3. Fix it in `app.ts`: give `categories` the type `Category[]` (import the type from the model file).

## Rules

- `Recipe` and `Category` are defined **once**, in `recipe.model.ts`. Every other file imports them with `import { type … }`.
- Each shelf gets all the recipes and filters them itself: `App` doesn't filter.
- No recipe or category is written by hand in the templates.
- The new components keep their empty `.css` files: the global classes do the styling.

## Expected result

Four shelves, in this order (the CSS shows the category with a capital letter):

| Shelf | Count | Cards |
|---|---|---|
| Breakfast | `2 recipes` | Banana pancakes `⏱ 15 min` **Quick** · Shakshuka `⏱ 25 min` |
| Lunch | `3 recipes` | Lentil soup `⏱ 40 min` · Chicken wrap `⏱ 15 min` **Quick** · Greek salad `⏱ 10 min` **Quick** |
| Dessert | `1 recipe` | Chocolate mousse `⏱ 20 min` |
| Drinks | `0 recipes` | the dashed box `No recipes yet` |

The new files:

```
src/app/recipes/
├── recipe.model.ts          Category, Recipe
├── recipes-data.ts          RECIPES: Recipe[]
├── recipe-card/             recipe-card.css · recipe-card.html · recipe-card.ts
└── recipe-shelf/            recipe-shelf.css · recipe-shelf.html · recipe-shelf.ts
```

## Done when

- [ ] Task 1: `recipe.model.ts` holds `Category` and `Recipe`, `RECIPES` is typed, and the typo error is written down
- [ ] Task 2: `RecipeCard` shows one recipe, with the **Quick** badge only for ≤ 15 min
- [ ] Task 3: `RecipeShelf` filters its own recipes and shows the empty box when there are none
- [ ] Task 4: four shelves from one `@for`, and the `string` error is written down
- [ ] Rules: one model file, imports with `type`, no filtering in `App`

## Bonus (optional)

Try the **v22** name clash from §7: generate `ng g c recipes/recipe --skip-tests` (its class is called `Recipe`), and add `import { type Recipe } from '../recipe.model';` to its `.ts` file. Write the error code in `answers.md`. Then fix it with `import { type Recipe as RecipeData } …`, and finally delete the `recipes/recipe/` folder: you don't need that component.

## Hints

<details><summary>Task 1</summary>

The **Tip** at the end of [§7](../../../md/NG_S02_4.md#7-storing-data-models-in-separate-files) shows the command and what it creates. Both the type alias and the interface need `export`.

</details>

<details><summary>Task 2</summary>

`@if (recipe.minutes <= 15) { … }` works inside a `<p>`, between its text and its closing tag.

</details>

<details><summary>Task 3</summary>

The getter is [`selectedUserTasks`](../../../md/NG_S02_4.md#dummy-tasks) with `category` instead of `userId`. In the template, use `shelfRecipes.length` for the `@if`. Register `RecipeCard` in `RecipeShelf`, the component whose template uses it.

</details>

<details><summary>Task 4</summary>

`@for (category of categories; track category) { <app-recipe-shelf … /> }`. Register `RecipeShelf` in `App`.

</details>
