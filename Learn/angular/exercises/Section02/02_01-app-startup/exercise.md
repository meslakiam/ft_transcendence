# 02.01 — How the App Starts: Sunny Bakery

> **Main topic:** how the content ends up on the screen: `index.html` → `main.ts` → the root component — [NG_S02_1.md §3](../../../md/NG_S02_1.md#3-how-the-content-ends-up-on-the-screen)
> **Also uses:** the project structure (S02.1 §2), `selector` / `template` / `templateUrl` (S02.1 §5), the dev server (S01 §6)
> **Time:** ~45 min · **Run:** `npm start` in this folder → `http://localhost:4200/`

## Goal

The Sunny Bakery page already works. You follow the path from the page the browser loads to the component on the screen, then you change each link of that chain: you rename the root component's tag, and you start the app with another root component. At the end you know exactly why `<app-root>` is in `index.html`, and what `bootstrapApplication` does with it.

## Revise first (10 min)

- [§2 The Project Structure](../../../md/NG_S02_1.md#the-src-folder): what `index.html`, `main.ts`, `styles.css` and `app/` are for.
- [§3 How the Content Ends Up on the Screen](../../../md/NG_S02_1.md#3-how-the-content-ends-up-on-the-screen): the four steps and the diagram at the end.
- [`template` vs `templateUrl`](../../../md/NG_S02_1.md#template-vs-templateurl): you'll see an inline template in `closed-sign.ts`.

## Starting point

This folder is a small Angular 22 project (made like `ng new --no-zoneless`, without the routing and test files). There's **no `node_modules` here**: the packages come from `Learn/angular/exercises/node_modules` (see the [README](../../README.md#setup-once)). So **don't run `npm install`**, just:

```bash
npm start
```

What's already there:

- `src/index.html`: the page, with `<app-root></app-root>` in the `<body>`.
- `src/main.ts`: starts the app with the `App` component.
- `src/app/app.ts`, `app.html`, `app.css`: the `App` component: the bakery page.
- `src/app/closed-sign.ts` + `closed-sign.css`: a second component, `ClosedSign`. Nothing uses it yet.
- `src/styles.css`: the global styles.
- `answers.md`: the tables for your answers.

## Tasks

### Task 1 — Follow the chain

Start the server and open the page. Then read the files and the page, and fill the **Task 1** table in `answers.md`:

1. `src/index.html`: what's inside the `<body>`? Are there any `<script>` tags in this file?
2. `src/main.ts`: which **function** starts the app? Which **class** does it get? From which **file** is that class imported?
3. `src/app/app.ts`: the component's `selector`, its template file and its style file.
4. In the browser, right-click the page → **Inspect**. Find the `<app-root>` element. Which attribute did Angular add to it? What's **inside** it?
5. Right-click the page → **View page source** (or **Ctrl+U**). Write the names of the two files loaded by the `<script>` tags at the end of the `<body>`, and of the file loaded by the `<link rel="stylesheet">` in the `<head>`. None of them is in `src/index.html`: who added them? (Ignore the `<script>` with `/@vite/client` at the top: it's the development server's reload helper.)

### Task 2 — A loading message

In `src/index.html`, write `Loading Sunny Bakery…` **between** `<app-root>` and `</app-root>`:

```html
<app-root>Loading Sunny Bakery…</app-root>
```

Reload the page: you don't see the text, or only for a split second. To see it longer:

1. Open the DevTools → **Network** tab → change **No throttling** to **Slow 4G**.
2. Reload: `Loading Sunny Bakery…` shows for a few seconds, then the bakery replaces it.
3. Set it back to **No throttling**.

In `answers.md`, explain in one or two sentences why the text disappears. Keep the loading text in `index.html`: it's useful.

### Task 3 — Rename the root component's tag

The bakery wants its own tag name: `bakery-root`.

1. In `src/app/app.ts`, change the selector to `'bakery-root'`. Save.
2. The page now only shows `Loading Sunny Bakery…`. The terminal shows **no** error (the build is fine). Open the browser's **Console**: copy the error **code** and **message** into `answers.md` (the same error shows twice).
3. Fix it **without** changing `app.ts` again: change `index.html` so that the page works.

The bakery is back. When you inspect the page now, the element is `<bakery-root …>`.

### Task 4 — Closed today

On closing days, the app should start with the `ClosedSign` component instead of `App`.

1. Read `src/app/closed-sign.ts`: write its class name and its selector in `answers.md`. Its template isn't in an `.html` file: where is it?
2. Change `src/main.ts` so that `bootstrapApplication` starts `ClosedSign` (you need a new `import`, and you can remove the `App` import). Save.
3. The page shows `Loading Sunny Bakery…` again, and the console has the same error code as in Task 3, with another selector. Change `index.html` so that the closed sign shows.

The page shows only: `🔒 Sunny Bakery is closed today. See you tomorrow!`

4. The bakery is open again: change `main.ts` and `index.html` back, so that the bakery page shows with the `bakery-root` tag from Task 3.

## Rules

- In Task 3, don't change the selector back to `app-root`: fix the page from `index.html`.
- `main.ts` always starts **one** component. Don't call `bootstrapApplication` twice.
- Keep `appConfig` as the second argument of `bootstrapApplication`.

## Expected result

At the end:

- `src/index.html` has `<bakery-root>Loading Sunny Bakery…</bakery-root>` in its `<body>`.
- `src/app/app.ts` has `selector: 'bakery-root'`, and `src/main.ts` starts `App`.
- The page shows the bakery: `☀️ Sunny Bakery`, `Fresh bread every morning since 1998`, the three breads with their prices, and `Open every day, 7:00–19:00`.
- The console has no red errors, and **Inspect** shows `<bakery-root ng-version="…">` with the bakery's elements inside it.
- `answers.md` is filled.

## Done when

- [ ] Task 1: all five parts of the chain are written
- [ ] Task 2: the loading text is in `index.html`, and you've seen it with **Slow 4G**
- [ ] Task 3: the error code and message are written, and the page works with `<bakery-root>`
- [ ] Task 4: the closed sign showed, then the bakery came back
- [ ] Rules: one `bootstrapApplication` call, `appConfig` still passed

## Bonus (optional)

In `closed-sign.ts`, add a second line to the sign with the inline template: `<p class="closed">…</p><p>Open again tomorrow at 7:00</p>`. Start the app with `ClosedSign` to check it, then go back to `App`. Then answer: when would you move this template into a `closed-sign.html` file and use `templateUrl` instead?

## Hints

<details><summary>Task 1</summary>

For part 4: in the **Elements** panel, click the small triangle in front of `<app-root …>` to open it. For part 5: §3, step 2, says who injects the scripts, and the tip below it says what `polyfills.js` contains.

</details>

<details><summary>Task 2</summary>

`bootstrapApplication` renders the component's template **inside** its element (§3, step 3). What happens to what was inside the element before?

</details>

<details><summary>Task 3</summary>

`bootstrapApplication` looks for the component's **selector** in `index.html`. Which element does it look for now? Is it in `index.html`?

</details>

<details><summary>Task 4</summary>

Look at how `App` is imported in `main.ts`, and import `ClosedSign` the same way. The path has no `.ts` at the end.

</details>
