---
name: exercise
description: Create a small, clear JavaScript practice exercise (html, css, js and md files) for one exact chapter and section of the user's JS course notes in Learn/js/md/, add the separate TypeScript part (ts/ folder) to existing exercises, or review a finished exercise. Use when the user asks for an exercise or practice on a chapter/section (e.g. "exercise 11 11", "exercise S16 §17", "give me an exercise about reduce"), asks for the TS part of exercises ("add the ts part to Section03"), or says "review" / "done" about an exercise.
argument-hint: <chapter> <section> [extra wish]  |  ts <SectionNN or folder>  |  review [folder]
---

# Practice exercise

Arguments: `$ARGUMENTS`

The user is following *The Complete JavaScript Course* (Jonas Schmedtmann). They understand the lessons but need hands-on practice to build real apps from an empty file. Every morning they revise one section from their notes, then do an exercise made with this skill.

If the arguments start with `review` or `done`, skip to **Review mode** at the bottom. If they start with `ts`, skip to **TS part**.

## 1. Read the arguments

- **Chapter** = the course section number, the `NN` in `Learn/js/md/JS_SNN.md` (e.g. `11`, `S11`).
- **Section** = the numbered `## N.` heading inside that file (e.g. `11`, `§11`). It can be a range or a list (`17-18`, `20,21`).
- Anything after that is an extra wish ("with DOM", "harder", "use my country API"). Follow it.
- If the chapter or section is missing or doesn't exist, ask the user. Don't guess.

## 2. Learn exactly what the section teaches

1. Read the section in `Learn/js/md/JS_SNN.md` from start to end, plus the lines for it in the cheat sheet at the bottom of the file.
2. If the section is a **Challenge** or a **project step** (e.g. "Bankist: calcDisplaySummary"), practice the concept behind it, not the same project.
3. If the chapter has no md file yet (the one in progress), read the user's code in `Learn/js/Section-NN-…/` (or `section-NN-…`) and the instructor's matching folder in `Learn/js/complete-javascript-course-master/` (match by topic name, the numbers are not the same) to see what the lesson covered.

## 3. What the user already knows

- **Known chapters** = every chapter listed in `Learn/js/md/README.md`, plus the chapter in progress (the highest-numbered section folder in `Learn/js/`).
- The **main topic** is the section they asked for. It must be the core of the exercise: most tasks need it.
- You may add **2 or 3 supporting topics** from any known chapter (e.g. DOM to show the result, array methods to prepare the data, async to load the data) when they make the exercise more real. They support the main topic. They never take over.
- Never need anything from a chapter they haven't reached.

## 4. Design the exercise

- **Small:** 45–75 minutes of work, about 40–100 lines of JS for the full solution, **3 to 6 tasks**, each building on the last.
- **Real-world scenario:** a small shop cart, a to-do list, a gym tracker, a movie list, a weather card… Not `foo`/`bar`. Don't reuse the course's own projects (Bankist, Pig Game, Mapty, forkify), because a new scenario forces real understanding.
- **Nothing unclear.** For every task give:
  - exactly what to build, in simple words
  - the function name, its parameters and what it returns, when there is a function
  - an example: this input → this **exact** output (console text or what shows on the page)
- **Rules** that force the main topic (e.g. "use `reduce`, no `for` loops", "use `async`/`await`, no `.then`").
- **No solution anywhere.** No finished function bodies, no hidden answers.
- **Simple English.** Short sentences, like the user's notes.

## 5. Create the files

Folder: `Learn/js/exercises/<CC>_<SS>-<slug>/`
- `<CC>` = chapter as two digits, `<SS>` = section as two digits (a range: `17-18`), `<slug>` = 1–3 words for the topic in kebab-case.
- Examples: `11_11-reduce`, `16_17-18-async-await`, `09_03-destructuring`.
- If the folder already exists, add `-2`, `-3`… Never overwrite an exercise.

Files (all ready to open, with no setup needed):

| File | Content |
|---|---|
| `exercise.md` | The subject, using the template below. |
| `index.html` | A complete page: links `style.css`, loads `script.js` with `defer` (or `type="module"` when modules are used). Has all the markup the tasks need, with the ids/classes named in the md. If the task is to *create* elements with JS, give only the empty container. For console-only exercises: a simple page with the title and "Open the console". |
| `style.css` | Clean, finished styling, including every class the JS will add or toggle (`.hidden`, `.active`, `.error`…), so the user only writes JS. |
| `script.js` | The starter: a comment linking to `exercise.md`, the given data, and one `// TODO Task N` marker per task. You can give empty function signatures only if the md names them. No logic. |
| extra files | Only if the topic needs them: empty module files for S17 (with a TODO comment), a `data.json` for `fetch`… |

Running notes (put the right one in the md):
- ES modules and `fetch` need **Live Server**, not `file://`.
- For AJAX, use the user's own country API (`cd country && dotnet run` → `http://localhost:5000`, described in `JS_S16.md` §23) or a local `data.json`. Never use an external API that needs a key.

### `exercise.md` template

```markdown
# CC.SS — <Main topic>: <Scenario title>

> **Main topic:** <topic> — [JS_SNN.md §SS](../../md/JS_SNN.md#<heading-anchor>)
> **Also uses:** <supporting topic> (SNN §N), …
> **Time:** ~60 min · **Run:** <Live Server / open index.html> → <console / page>

## Goal

2–3 sentences: what works at the end, and which skill it trains.

## Revise first (10 min)

- The exact points to re-read, with links to the note sections.

## Starting point

What is already done for you: the data in `script.js`, the markup in `index.html`, the classes in `style.css`.

## Tasks

### Task 1 — <short name>

What to do. Function name, parameters, what it returns.

Example: `fn(input)` → `exact output`

### Task 2 — …

## Rules

- Use … / Don't use …

## Expected result

The full, exact final console output, or a clear description of the finished page.

## Done when

- [ ] one checkbox per task, plus the rules

## Bonus (optional)

One small extension for when there's time left.

## Hints

<details><summary>Task N</summary>

Point to the idea or the note section. Never give the code.

</details>
```

## 6. Reply

Keep it short: the folder path, the goal in one line, how to run it, and "say `/exercise review` when you're done". Don't repeat the whole md in the chat.

## TS part

Every JS exercise gets a separate TypeScript part, one section folder at a time (`Learn/js/exercises/Section02/` is the finished model: copy its structure and tone).

1. **Only what the TS notes teach.** Read `Learn/ts/md/README.md`, then the sections you use. Never require a TypeScript feature that isn't in `Learn/ts/md/` (e.g. no JSDoc types, no exhaustive `never` checks). Link the exact `TS_SNN.md` headings.
2. **Find the TypeScript side of the JS topic.** Same scenario and data as the JS part, but real-world TypeScript work: model the data with types, type the functions, type the DOM, and let the compiler catch the bugs the JS part found at runtime ("break it on purpose, write the error code + message, then undo"). Say honestly where types can't help (math between numbers, `+` joining strings) and use a typed check instead. If a JS exercise has no meaningful TypeScript side, skip it and say why.
3. **Files** in `<exercise>/ts/`, never touching the JS part, never shipping `dist/`:
   - `exercise.md`: the JS template, plus `> **TS part of:** [..](../exercise.md)` and a **Compile and run** section (`cd …/ts`, `tsc`, then the page). Links: TS notes `../../../../../ts/md/`, JS notes `../../../../md/`.
   - `tsconfig.json`: the one of `Section02/02_01-hello-console/ts/` (commented lines). Add an option only when a task is about it.
   - `index.html`: the JS page with `href="../style.css"` and `dist/app.js` (`type="module"` + Live Server only when the task uses modules).
   - `src/app.ts`: header comment, given data, one `// TODO Task N` marker per task with blanks for written answers. It must compile with 0 errors.
4. **Verify before writing any claim**, in the scratchpad, with Docker node: TypeScript 5.9 and 7.0.2 (`npm install ts5@npm:typescript@5.9.3 ts7@npm:typescript@7.0.2 jsdom@26`). Compile the starter (0 errors), compile a scratch-only reference solution and run it (Node, or jsdom with `alert` / `prompt` stubbed and clicks simulated) against the exact **Expected result**, and get every quoted error code and message from a real `tsc` run. Check every md link and `#anchor`.
5. **Gotchas:** a script (no `import`/`export`) shares the DOM's globals, so `name`, `status`, `screen` clash; a `const` number is a literal type (`exam !== 0` → `TS2367`); with `checkJs` + `strict`, `tsc` reports implicit-`any` parameters inside `.js` files; tsc 7's oldest `target` is `es2015`.

## Review mode

1. Find the exercise: the folder in the arguments, or else the most recently changed folder in `Learn/js/exercises/`. For a TS part, run `tsc` in its `ts/` folder first: the compiler's errors are part of the review.
2. Read `exercise.md` and all of the user's code.
3. Check it: if the JS has no DOM, run it with `node` and compare to **Expected result**. Otherwise read it carefully against each task and rule.
4. Give feedback, task by task:
   - ✅ what's correct
   - ❌ bugs, with the line and why it's wrong
   - 💡 a cleaner way that uses the main topic better
   Don't rewrite the whole solution unless the user asks.
5. Add a `## Review notes` section at the end of `exercise.md` with the date and 2–5 short points to remember (mistakes made, better patterns), so the next revision includes them.
