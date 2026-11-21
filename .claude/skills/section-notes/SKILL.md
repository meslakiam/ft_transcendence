---
name: section-notes
description: Write the md study notes for a finished course section (Angular, JavaScript or TypeScript course in Learn/) from the lecture transcript, the user's code and the instructor's start/final code, by running the section-notes-writer agent. Use when the user says a section is done and wants its notes/md file, e.g. "/section-notes angular 03", "notes for section 3", "make the md for this section".
argument-hint: <angular|js|ts> <section number> [extra wish]
---

# Section notes

Arguments: `$ARGUMENTS`

## 1. Work out the course and section

- **Course** = `angular`, `js` or `ts` (also accept `ng`, `javascript`, `typescript`).
- **Section** = the course section number (`03`, `S03`, `3`).
- Anything after that is an extra wish ("split it in 2 parts", "more diagrams"). Pass it on.
- If the course is missing, infer it from the file open in the IDE or the latest section folder the user is working in (e.g. `Learn/angular/Section-03-…/`). If the section is missing, take the highest-numbered section folder of that course that has no notes yet in `Learn/<course>/md/`.
- If you still can't tell, ask the user. Don't guess.
- If notes for that section already exist, ask whether to rewrite them before continuing.

## 2. Run the agent

Call the Agent tool with `subagent_type: "section-notes-writer"` and a prompt like:

```
Course: angular
Section: 03
Section folder: Learn/angular/Section-03-essentials-modules/
Transcript: Learn/angular/Section-03-essentials-modules/s03.txt
Extra wish: <the wish, or "none">
Write the notes for this section following your instructions.
```

Put in the section folder and transcript paths when you found them (`ls Learn/<course>`), so the agent doesn't have to search.

## 3. Report back

When the agent finishes, tell the user briefly:

- the notes file(s) written (as clickable links) and that the README was updated,
- lectures skipped,
- external links added for things the course doesn't cover,
- any differences the agent found between their code and the instructor's (bugs or missing steps). These matter most: they may need to fix their code.
- anything the agent couldn't verify.
