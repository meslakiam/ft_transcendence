# 17.07 — A brief introduction to the command line

> **Main topic:** the terminal commands you need for npm and build tools: `ls` (list), `cd folder` / `cd ..` (move around), `clear`, `mkdir` (new folder), `touch` (new files), `mv` (move), `rm` (delete a file), `rmdir` (delete an **empty** folder), `rm -R` (delete a folder and **everything** in it); **Tab** to complete names, **↑** for the last commands — [JS_S17.md §7](../../../md/JS_S17.md#7-a-brief-introduction-to-the-command-line)
> **Time:** ~20 min · **Run:** a terminal (VS Code: *Terminal → New Terminal*), inside this exercise folder

## Goal

Without the mouse, build the folders and files of a small café website, move a file that landed in the wrong place, delete what you don't need, and clean everything up.

## Revise first (5 min)

- [S17 §7 A Brief Introduction to the Command Line](../../../md/JS_S17.md#7-a-brief-introduction-to-the-command-line): the table and the tips.

## Starting point

- `script.js`: nothing runs in it; paste the commands you used under each task (as comments).
- `index.html` / `style.css`: a simple page (not needed).

## Tasks

### Task 1 — Look around

Open a terminal, `cd` into **this** exercise folder (use **Tab** to complete the long folder names), and `ls`. You see `exercise.md`, `index.html`, `script.js`, `style.css`. Then `cd ..` and `ls` again: where are you? Come back.

### Task 2 — Build the folders and files

With `mkdir`, `cd` and `touch` only, create this (from this exercise folder):

```
cafe-site/
├── index.html
├── css/
│   └── style.css
├── js/
│   ├── script.js
│   └── menu.js
└── img/
```

Check with `ls -R cafe-site` (`-R` also lists the sub-folders).

### Task 3 — Move a file

Go into `cafe-site/js` and create `notes.txt` there by mistake. Move it up to `cafe-site/` with **one** `mv` command, without leaving the `js` folder (use `../`).

### Task 4 — Delete things

From `cafe-site/`:

1. delete `js/menu.js`;
2. delete the empty `img` folder with `rmdir`;
3. try `rmdir css`: read the error. Why?
4. delete `css` with the command that also deletes what's inside.

`ls -R` should now show:

```
.:
index.html  js  notes.txt

./js:
script.js
```

### Task 5 — Clean up

Go back to the exercise folder and delete the whole `cafe-site` folder with one command. `clear` the terminal. Press **↑** a few times: what do you see?

## Rules

- No mouse, no VS Code file explorer: commands only.
- Be careful with `rm -R`: there's no trash bin. Always check where you are first (`ls`).

## Expected result

- After Task 2: the tree above.
- After Task 4: only `index.html`, `notes.txt` and `js/script.js` are left.
- After Task 5: the exercise folder has its 4 files again, nothing else.

## Done when

- [ ] Task 1: moved around with `cd`, `cd ..`, Tab
- [ ] Task 2: the tree built with `mkdir` / `touch`
- [ ] Task 3: a file moved with `mv` and a relative path
- [ ] Task 4: `rm`, `rmdir`, and why `rmdir` fails on a full folder
- [ ] Task 5: everything removed with `rm -R`, `clear`, ↑

## Bonus (optional)

`touch` can create several files in one go, and `mkdir -p` can create nested folders in one go (`mkdir -p cafe-site/js`). Rebuild the Task 2 tree in as few commands as you can.

## Hints

<details><summary>Task 3</summary>

From inside `js`, the parent folder is `..`: moving a file "to `../`" puts it one level up.

</details>

<details><summary>Task 4</summary>

`rmdir` only removes **empty** folders, on purpose: it protects you from deleting files by accident.

</details>
