# 01.01 — Create & Run a Project: Pizza Shop

> **Main topic:** creating and running a project with the Angular CLI — [NG_S01.md §4](../../../md/NG_S01.md#4-creating-a-new-angular-project) · [§6](../../../md/NG_S01.md#6-running-the-project-the-development-server)
> **Also uses:** Node.js versions (S01 §4), zone.js vs zoneless (S01 §4), `ng version` (S01 §4)
> **Time:** ~45 min · **Run:** a terminal in this folder → your browser

## Goal

You create two projects with `ng new` (one with zone.js, one zoneless), run them with the development server, change the page while the server runs, and use the server's shortcuts. At the end you can start, run and stop any Angular project from a terminal without looking anything up.

## Revise first (10 min)

- [§4 Creating a New Angular Project](../../../md/NG_S01.md#4-creating-a-new-angular-project): the Node.js versions, `ng new` and its questions, the name rules, `--defaults`, `--skip-install`.
- [Zoneless vs zone.js](../../../md/NG_S01.md#zoneless-vs-zonejs---no-zoneless): the three files that change with `--no-zoneless`.
- [§6 Running the Project](../../../md/NG_S01.md#6-running-the-project-the-development-server): `npm start` = `ng serve`, watch mode, the shortcuts, another port.

## Starting point

- `answers.md`: one table per task, with `…` blanks. Write every answer there.
- There's no project yet: you create the projects **in this folder**.
- This folder is inside `Learn/angular/exercises/`, which has one shared `node_modules` folder for all the exercises (see the [README](../../README.md#setup-once)). Node.js also looks for packages in the **parent folders**, so a project created here runs **without** its own `node_modules`. That's why every `ng new` in this exercise uses `--skip-install`: it skips the `npm install` step, which would download ~300 MB per project.

Open a terminal in this folder (in VS Code: right-click the folder → **Open in Integrated Terminal**).

## Tasks

### Task 1 — Check your tools

Run these two commands:

```bash
node --version
ng version
```

Fill the **Task 1** table: your Node.js version, your Angular CLI version, and whether the CLI accepts your Node.js version (§4 lists the versions Angular CLI 22.2 needs).

### Task 2 — A project with the questions

First, try a name with a space in it:

```bash
ng new "pizza shop" --defaults --skip-install
```

It fails. Copy the line that starts with `Data path` into the table.

Now the right way:

```bash
ng new pizza-shop --no-zoneless --skip-install
```

This time `ng new` asks its questions. Press **Enter** for each one, to take the default. Write the three questions and the answers you gave.

When it finishes, read the last line it prints. It says that Git was skipped. Write that line, and why Git was skipped (look at §4, *What else `ng new` does*).

Last, list the files that `ng new` created in `pizza-shop/src/app/`.

### Task 3 — A zoneless project, without questions

```bash
ng new pizza-shop-zoneless --defaults --skip-install
```

No questions this time. `--defaults` took the default answers for you, and without `--no-zoneless` the project is zoneless.

Compare the two projects in the three places from §4, and fill the table with **yes** or **no**:

| Where | What to look for |
|---|---|
| `package.json` | `"zone.js"` in `dependencies` |
| `angular.json` | `"polyfills": ["zone.js"]` |
| `src/app/app.config.ts` | `provideZoneChangeDetection(...)` |

### Task 4 — Run it and change it

```bash
cd pizza-shop
npm start
```

Open `http://localhost:4200/`. Write the big heading and the line under it.

Keep the server running. Then:

1. In `src/app/app.html`, find the text `Congratulations! Your app is running. 🎉` and change it to `Pizza Shop is open! 🍕`. Save. The page reloads **by itself** and shows the new text.
2. In `src/index.html`, change `<title>PizzaShop</title>` to `<title>Pizza Shop</title>`. Save. The browser tab now shows `Pizza Shop`.

Don't change anything else in `app.html`: the rest of it is Angular code from the starter page, which you'll learn in Section 2.

### Task 5 — Shortcuts and a second server

1. In the terminal where the server runs, type each letter, then **Enter**: `h`, `u`, `c`, `r`, `o`. Write what each one did.
2. Open a **second** terminal (the `+` in VS Code's terminal panel). Go into the other project and start it:

   ```bash
   cd pizza-shop-zoneless
   npm start
   ```

   The CLI asks `Would you like to use a different port? (Y/n)`. Answer `n`. Write the line that starts with `An unhandled exception occurred`.
3. Run `npm start` again and answer `Y` this time. Write the address of the `Local:` line. Then stop this server with `q` + Enter.
4. Start it again on a port you choose:

   ```bash
   ng serve --port 4300
   ```

   Open `http://localhost:4300/`: it shows `Hello, pizza-shop-zoneless`. `http://localhost:4200/` still shows your Pizza Shop page.
5. Stop both servers: `q` + Enter in one terminal, **Ctrl+C** in the other.

### Task 6 — `ng version` inside a project

In the `pizza-shop` folder, run `ng version` again. Compare the output with Task 1: there's a new line about Angular, and a table of packages. Fill the table: the `Angular` line, and the **Installed Version** and **Requested Version** of `@angular/core`. Then answer: where does the Requested Version come from?

## Rules

- Every `ng new` in this exercise uses `--skip-install`.
- Never run `npm install` inside `pizza-shop` or `pizza-shop-zoneless`.
- In Task 4, change only the one text in `app.html` and the `<title>` in `index.html`.

## Expected result

- This folder has two new projects, `pizza-shop/` and `pizza-shop-zoneless/`, and neither one has a `node_modules` folder.
- With `npm start` in `pizza-shop`, `http://localhost:4200/` shows the heading `Hello, pizza-shop`, the line `Pizza Shop is open! 🍕`, and the tab title `Pizza Shop`.
- `answers.md` has an answer in every blank.

## Done when

- [x] Task 1: versions written, and you know if the CLI accepts your Node.js
- [x] Task 2: the `Data path` line, the three questions, the Git line and the `src/app` files are written
- [x] Task 3: the yes/no table is filled for both projects
- [x] Task 4: the page shows `Pizza Shop is open! 🍕`, and the tab shows `Pizza Shop`
- [x] Task 5: the five shortcuts, the `n` error, the random port and the port 4300 are written
- [x] Task 6: the `ng version` table is filled
- [x] Rules: no `node_modules` inside the two projects

## Bonus (optional)

Create a third project with Tailwind CSS: `ng new pizza-shop-tw --defaults --skip-install --style=tailwind`. **Don't run it** (the shared `node_modules` has no Tailwind packages). Just find the three things the Tailwind tip of §4 lists: the new `devDependencies` in `package.json`, the `.postcssrc.json` file, and the line in `src/styles.css`. Then delete the folder.

## Hints

<details><summary>Task 1</summary>

`^24.15.0` means "24.15.0 or a newer 24.x version". So `24.21.0` is fine, but `24.10.0` isn't.

</details>

<details><summary>Task 2</summary>

The name rules are in §4: no whitespace, all lowercase, words separated with dashes. For the Git line: where is this folder? Is it already inside a Git repository?

</details>

<details><summary>Task 3</summary>

Open the same file in both projects, side by side (in VS Code: right-click a tab → **Split Right**). In `angular.json`, the `polyfills` line is in the `build` → `options` part.

</details>

<details><summary>Task 4</summary>

The `Hello, …` heading uses the project's name: you'll learn how in Section 2. If the page doesn't change when you save, check that the server is still running in the terminal, and that you saved the file in the `pizza-shop` folder, not in `pizza-shop-zoneless`.

</details>

<details><summary>Task 5</summary>

The table of shortcuts is in §6, *Dev server shortcuts*. `npm start -- --port 4300` does the same as `ng serve --port 4300`.

</details>

<details><summary>Task 6</summary>

Open `pizza-shop/package.json` and look at the `dependencies`.

</details>
