# 02.03 — Component Styles & Images: Postcards from the Road

> **Main topic:** global styles vs component styles, and images in `public/` — [NG_S02_1.md §7](../../../md/NG_S02_1.md#7-styling-a-component--adding-an-image)
> **Also uses:** `@Component` settings (S02.1 §5), the project structure (S02.1 §2), restarting the dev server (S01 §6)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The `Postcard` component shows its text, but it has no style and its two images are broken. You add global styles, give the postcard its own styles (in one file, then in two), and put the images where the app can load them. You'll see with your own eyes that a component's styles only apply to that component, even when another component uses the same tags.

## Revise first (10 min)

- [§7 Component styles: `styleUrl`, `styleUrls`, `styles`](../../../md/NG_S02_1.md#component-styles-styleurl-styleurls-styles).
- [Global styles vs component styles](../../../md/NG_S02_1.md#global-styles-vs-component-styles).
- [Images from `assets`: check `angular.json`](../../../md/NG_S02_1.md#images-from-assets-check-angularjson), and the **v22** note under it about `public/`.

## Starting point

Run it with `npm start` (no `npm install`: see the [README](../../README.md#setup-once)).

- `src/app/postcard/postcard.ts` + `postcard.html`: the `Postcard` component. It has no style file yet. Don't change `postcard.html`.
- `src/app/app.html`: the page title, the postcard, and an `<h2>` at the bottom. `src/app/app.css` styles them.
- `src/styles.css`: the global styles. It already has an `h2` rule (grey text).
- `images/`: the two images from the designer. They're **outside** `src/` and `public/`, so the app can't load them yet.
- `answers.md`: a few blanks for what you see.

Right now, the postcard is plain text, and its two images only show their `alt` text.

## Tasks

### Task 1 — Global styles

Replace the `TODO` comment in `src/styles.css` with this rule:

```css
body {
  margin: 0;
  font-family: 'Segoe UI', Roboto, Helvetica, Arial, sans-serif;
  background: #eef2f6;
  color: #374151;
}
```

Save. The font and the background change on the **whole** page: the title from the `App` component and the text from the `Postcard` component. Write in `answers.md` why one rule changes both components.

### Task 2 — The postcard's own styles

1. Create `src/app/postcard/postcard.css` with these rules:

   ```css
   article {
     position: relative;
     display: flex;
     gap: 1.5rem;
     padding: 1.25rem;
     border-radius: 4px;
     background: #fffdf7;
     box-shadow: 0 6px 18px rgba(30, 40, 60, 0.18);
   }

   img {
     width: 240px;
     border-radius: 4px;
   }

   h2 {
     margin: 0.5rem 0;
     color: #0f766e;
     font-family: Georgia, 'Times New Roman', serif;
   }

   .signature {
     font-style: italic;
     color: #6b7280;
   }
   ```

2. Link the file in `postcard.ts`, with the setting for **one** style file. Save: the postcard becomes a white card.
3. Look at the two `<h2>` elements on the page: `Greetings from Lisbon` (in the postcard) and `More postcards coming soon…` (in `App`). The postcard's `h2` rule says green. Which one is green, and which one stays grey? Write the answer and the reason in `answers.md`.

### Task 3 — A second style file for the stamp

The stamp has its own style file. Create `src/app/postcard/postcard-stamp.css`:

```css
.stamp {
  position: absolute;
  top: -18px;
  right: -12px;
  width: 64px;
  border-radius: 0;
  transform: rotate(8deg);
}
```

Change the setting in `postcard.ts` so that the postcard uses **both** files: `postcard.css` first, then `postcard-stamp.css`. You can't see the stamp yet (its image is still broken), but its `alt` text moves to the top right corner of the card.

### Task 4 — The images

`postcard.html` loads `assets/postcards/lisbon.svg` and `assets/stamp.svg`. Make both images load **without changing `postcard.html`**:

1. Put the two files from `images/` into `public/`, so that these paths work. Think about which folders you need inside `public/` first: the files in `public/` are copied **as they are** to the root of the website.
2. Stop the server (`q` + Enter) and start it again (`npm start`): the development server only serves the files that were in `public/` when it started.

The tram picture shows on the left, and the stamp sits on the top right corner of the card. Write in `answers.md` the full path of each file in your project.

## Rules

- Don't change `postcard.html`, `app.html` or `app.css`.
- The postcard's styles go in the postcard's own files, not in `src/styles.css`.
- Don't change `angular.json` in the tasks (only in the Bonus).

## Expected result

- The page has a light grey-blue background and a sans-serif font.
- The postcard is a white card with a shadow: the tram picture (240 px wide) on the left, then `Greetings from Lisbon` in **green**, the text, and `— Sara` in italics. The stamp (64 px wide, a little rotated) sits on the top right corner of the card.
- `More postcards coming soon…` at the bottom is still **grey**.
- `postcard.ts` lists two style files, and the browser's console has no 404 errors for the images.

## Done when

- [x] Task 1: the body rule is in `styles.css`, and you explained why it changes both components
- [x] Task 2: `postcard.css` is linked, and you explained which `h2` is green
- [x] Task 3: `postcard.ts` uses both style files
- [x] Task 4: both images load, with `postcard.html` unchanged
- [x] Rules: only the four allowed files changed (`styles.css`, `postcard.ts`, and the two new CSS files), plus the images in `public/`

## Bonus (optional)

The other way from the v22 note: move the two images from `public/assets/` to `src/assets/` (same sub-folders), and add `"src/assets"` to the `assets` array in `angular.json` (in `build` → `options`). Restart the server: the images still load. Which way do you prefer, and why?

## Hints

<details><summary>Task 1</summary>

Where does `src/styles.css` apply, compared to a component's `.css` file? See the table in [Global styles vs component styles](../../../md/NG_S02_1.md#global-styles-vs-component-styles).

</details>

<details><summary>Task 2</summary>

The setting goes in the `@Component` configuration object, next to `templateUrl`, with a relative path that starts with `./`. For the question: whose template is each `<h2>` in, and which component's styles can reach it?

</details>

<details><summary>Task 3</summary>

The setting for several files takes an **array** of paths. The order matters: rules in a later file win when two rules are equally specific.

</details>

<details><summary>Task 4</summary>

The browser asks the server for `/assets/stamp.svg`. Files in `public/` end up at the root of the site, so `public/stamp.svg` would be `/stamp.svg`. What does the path inside `public/` have to start with? If an image is still broken after the restart, open the **Console** and read the 404 line: it shows the exact path the browser asked for.

</details>
