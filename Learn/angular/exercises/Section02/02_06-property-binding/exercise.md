# 02.06 — Property & Attribute Binding: Happy Paws Shelter

> **Main topic:** property binding `[property]="…"` and attribute binding `[attr.name]="…"` — [NG_S02_2.md §4](../../../md/NG_S02_2.md#4-property-binding) · [§5](../../../md/NG_S02_2.md#5-attribute-binding)
> **Also uses:** string interpolation (S02.2 §3), images in `public/` (S02.1 §7)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The shelter's "pet of the week" card shows the pet's name, but no photo, an empty energy bar, and an **Adopt** button that's always active. You set the image, the bar and the button with property binding, and give the card a `data-` attribute that the CSS uses for its colors. Then you switch to another pet, and every binding follows. You train the difference between setting a DOM **property** and setting an HTML **attribute**.

## Revise first (10 min)

- [§4 Property Binding](../../../md/NG_S02_2.md#4-property-binding): square brackets, no curly braces, building a value like `'assets/users/' + selectedUser.avatar`.
- [§5 Attribute Binding](../../../md/NG_S02_2.md#5-attribute-binding): attributes vs DOM properties, and `attr.`.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/pets-data.ts`: two pets, `PET_OF_THE_WEEK` (Luna) and `NEXT_PET` (Milo). Don't change this file.
- `src/app/pet-card/pet-card.ts`: the `PetCard` class, with `pet = PET_OF_THE_WEEK;`.
- `src/app/pet-card/pet-card.html`: the card. You add bindings here.
- `src/app/pet-card/pet-card.css`: finished. Read the rules with `data-species`: they color the border and add an icon in the corner, but only when the `<article>` has a `data-species="cat"` or `data-species="dog"` attribute.
- `public/assets/pets/`: `luna.svg` and `milo.svg`.

## Tasks

### Task 1 — The photo

Bind two properties of the `<img>`:

| Property | Value | For Luna |
|---|---|---|
| `src` | `assets/pets/` followed by the pet's `image` | `assets/pets/luna.svg` |
| `alt` | `Photo of ` followed by the pet's `name` | `Photo of Luna` |

Build both values **inside the binding**: a fixed string in single quotes, `+`, and the value from `pet`.

### Task 2 — The energy bar

The `<progress>` element has a DOM property `value` (a number from 0 to `max`). Bind it to the pet's `energy`: the bar fills to 70%.

Also bind its `title` property (the tooltip you see when the mouse stays over the bar) to the energy followed by `% energy`: `70% energy`.

### Task 3 — The Adopt button

A pet that's already adopted can't be adopted again. Bind the button's `disabled` property to the pet's `adopted` value. Luna isn't adopted, so the button stays purple and clickable.

### Task 4 — A `data-` attribute

The CSS waits for a `data-species` attribute on the `<article>`.

1. Try property binding first: `[data-species]="pet.species"`. Save, and copy the error **code** and **message** from the terminal into `answers.md`.
2. Read [§5](../../../md/NG_S02_2.md#5-attribute-binding) again and fix the binding. Save: the card gets an orange border and a 🐱 in its corner.
3. Inspect the `<article>`: write in `answers.md` the attribute you now see on it.

> **Angular 22:** the notes' example for this error is an `aria-…` attribute. Since then, Angular binds ARIA attributes for you, so `[aria-valuenow]="…"` works without `attr.`. A `data-…` attribute has no DOM property and no special treatment: it still needs `attr.`.

### Task 5 — Next week's pet

Change `pet-card.ts` so that `pet` is `NEXT_PET`. Without touching the template, check that **every** binding changed:

- Milo's photo, with `alt` `Photo of Milo`
- the bar at 95%, with the tooltip `95% energy`
- a grey **Adopt Milo** button you can't click (Milo is already adopted)
- a blue border and a 🐶 in the corner

Write in `answers.md` which bindings changed. Then set `pet` back to `PET_OF_THE_WEEK`.

## Rules

- Use property binding (`[…]`) for every value in Tasks 1–3: no `{{ }}` inside an attribute's quotes.
- Use attribute binding only where property binding can't work (Task 4).
- Don't change `pets-data.ts` or `pet-card.css`. No new properties or getters in the class.

## Expected result

With Luna (the end state):

| Element | What you see / inspect |
|---|---|
| `<img>` | Luna's photo · `src="assets/pets/luna.svg"` · `alt="Photo of Luna"` |
| `<progress>` | filled to 70% · tooltip `70% energy` |
| `<button>` | `Adopt Luna`, purple and clickable |
| `<article>` | `data-species="cat"` · orange border · 🐱 in the corner |

With Milo (Task 5): `assets/pets/milo.svg`, `Photo of Milo`, 95%, `95% energy`, a disabled grey `Adopt Milo` button, `data-species="dog"`, a blue border and a 🐶.

## Done when

- [x] Task 1: the photo shows, with the right `alt`
- [x] Task 2: the bar shows 70% and has its tooltip
- [x] Task 3: the button is bound to `adopted`
- [x] Task 4: the error is written down, and the card has its orange border and 🐱
- [x] Task 5: everything switched to Milo and back
- [x] Rules: no `{{ }}` inside attributes, the data and CSS files unchanged

## Bonus (optional)

The notes show that string interpolation also works inside an attribute's quotes: `src="{{ … }}"`. Rewrite the `src` binding that way, check that it still works, then answer in `answers.md`: why is `[src]` the usual way? Put `[src]` back.

## Hints

<details><summary>Task 1</summary>

Look at the `[src]` example in [§4](../../../md/NG_S02_2.md#4-property-binding): the whole value is in double quotes, so the fixed part goes in single quotes.

</details>

<details><summary>Task 2</summary>

`pet.energy` is a number. A number `+` a string gives a string: `70 + '% energy'` is `'70% energy'`.

</details>

<details><summary>Task 3</summary>

`disabled` is a `true` / `false` property of buttons. `pet.adopted` already is `true` or `false`: no comparison needed.

</details>

<details><summary>Task 4</summary>

An `<article>` DOM object has no property called `data-species`. Which prefix tells Angular to set the **attribute** instead?

</details>
