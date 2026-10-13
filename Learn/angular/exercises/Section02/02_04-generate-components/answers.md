# 02.04 — Answers

Fill every `…`. The tasks are in [exercise.md](exercise.md).

## Task 1 — The header

| Question | Answer |
|---|---|
| The files `ng g c header --skip-tests` created | src/app/header/header.css, src/app/header/header.ts, src/app/header/header.html   |
| The class name | Header |
| The selector | app-header |

## Task 4 — Check the result

The component tree:

```
src/app/
├── app.config.ts · app.css · app.html · app.ts
├── header/       header.css · header.html · header.ts
├── lineup/       lineup.css · lineup.html · lineup.ts
├── footer/       footer.css · footer.html · footer.ts
└── tickets/      tickets.css · tickets.html · tickets.ts
    └── price-list/   price-list.css · price-list.html · price-list.ts
on `ng g c banner --type=component --skip-tests` be create the 3 files have  
.component
```

| Question | Answer |
|---|---|
| Which component's `imports` lists `PriceList`? | only tickets |
| Why that one, and not `App`? | because we use the component insde tickets and we are not use it inside App |
