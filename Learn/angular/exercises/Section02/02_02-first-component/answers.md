# 02.02 — Answers

Fill every `…`. The tasks are in [exercise.md](exercise.md).

## Task 2 — Use it, and fix the error

| Question | Answer |
|---|---|
| The error code | NG8001 |
| The first line of the error | 'app-header' is not a known element: |
| The two things you added to `app.ts` | import {header} from "./header/header" and @Components({Imports: [Header].... |

## Task 4 — Try `index.html`

| Question | Answer |
|---|---|
| Does a second footer show up? | no |
| What's inside the `<app-footer>` at the end of the `<body>`? | it's empty |
| Why? | because is a costume tag, angular does not scan ower files automaticlly and render conponents, we need to add a new bootstrapApplication line to load it, and borowser don't know about it |
