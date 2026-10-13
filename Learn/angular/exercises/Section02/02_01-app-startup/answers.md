# 02.01 — Answers

Fill every `…`. The tasks are in [exercise.md](exercise.md).

## Task 1 — Follow the chain

| Question | Answer |
|---|---|
| 1. Inside the `<body>` of `src/index.html` | in body we only have `<app-root></app-root>` |
| 1. `<script>` tags in `src/index.html`? | we have no script in src/index.html |
| 2. The function in `main.ts` that starts the app | bootstrapApplication |
| 2. The class it gets | App |
| 2. The file that class is imported from | src/app/app.ts  |
| 3. `selector` of `App` | app-root |
| 3. Template file / style file of `App` | src/app/app.html / src/app/app.css |
| 4. The attribute Angular added to `<app-root>` | ng-version="22.2.1" _nghost-ng-c1657747093=""  |
| 4. What's inside `<app-root>` in the browser | header, main, footer |
| 5. The two `<script>` files at the end of the `<body>` | polyfills.js, main.js |
| 5. The `<link rel="stylesheet">` file in the `<head>` | styles.css |
| 5. Who added them? | scripts injected by the CLI |

## Task 2 — A loading message

| Question | Answer |
|---|---|
| Why does `Loading Sunny Bakery…` disappear? | until main.js has downloaded and run, Angular by default does not keep the wrapped markup: it replaces it with the component's own template. |

## Task 3 — Rename the root component's tag

| Question | Answer |
|---|---|
| The error code | NG05104 |
| The error message | The selector "bakery-root" did not match any elements. Find more at https://v22.angular.dev/errors/NG05104 |
| Why did it happen? | bootstrapApplication(App) looks in index.html for App's selector, bakery-root, but index.html only had <app-root>, so nothing matched |
| What you changed in `index.html` | I need to change app-root to bakery-root in the index.html |

## Task 4 — Closed today

| Question | Answer |
|---|---|
| Class name of the closed sign | ClosedSign |
| Its selector | app-closed-sign |
| Where is its template? | in @Component({ ...; template: ....; }) |
| The error message when only `main.ts` was changed | The selector "app-closed-sign" did not match any elements. Find more at https://v22.angular.dev/errors/NG05104 |
| What you changed in `index.html` to show the sign | I change bakery-root to app-closed-sign |
