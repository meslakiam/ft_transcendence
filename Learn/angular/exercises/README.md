# Angular — Practice Exercises

> Small, hands-on exercises for the sections in the [notes](../md/README.md) (*Angular - The Complete Guide*, on Angular 22). Each exercise has **one main topic**, plus a few topics from earlier parts, and only needs what the notes teach up to that point. Do them in order.

## Setup (once)

Every exercise is a small Angular 22 project, but none of them has its own `node_modules` folder: they all use **one** shared `node_modules` folder, here in `exercises/`. That works because Node.js also looks for packages in the **parent** folders of a project.

Create that shared folder once, in one of two ways:

- **Link** the packages of an Angular 22 project you already installed (no download, no extra disk space). For example, with the Section 2 `essentials` project of this repo:

  ```bash
  cd Learn/angular/exercises
  ln -s ../Section-02-Angular-Essentials-Components-Templates-Services-and-More/essentials/node_modules node_modules
  ```

- Or **install** the packages listed in `exercises/package.json` (about 300 MB):

  ```bash
  cd Learn/angular/exercises
  npm install
  ```

`node_modules` (folder or link) is ignored by Git.

## Running an exercise

```bash
cd Learn/angular/exercises/Section02/02_05-string-interpolation
npm start            # = ng serve → http://localhost:4200/
```

- **Don't run `npm install` inside an exercise folder**: the packages come from `exercises/node_modules`.
- `ng g c …` works inside an exercise folder, like in any project.
- Each project is made like `ng new --no-zoneless` (with zone.js, like the course), without the routing and test files. Its `angular.json` turns off the CLI cache, so running it doesn't write a `.angular/` folder.
- Start with `exercise.md`. Most exercises also have an `answers.md` with blanks for what you see: error codes, messages, short explanations.
- Every exercise starts without errors in the terminal, except 02.16, which starts with two warnings on purpose.

## Exercises

| # | Exercise | Main topic | Notes |
|---|---|---|---|
| 01.01 | [Create & Run a Project: Pizza Shop](Section01/01_01-create-and-run/exercise.md) | `ng new`, `npm start`, the dev server, `ng version` | [S01 §4–6](../md/NG_S01.md#4-creating-a-new-angular-project) |
| 02.01 | [How the App Starts: Sunny Bakery](Section02/02_01-app-startup/exercise.md) | `index.html` → `main.ts` → the root component | [2.1 §2–3](../md/NG_S02_1.md#3-how-the-content-ends-up-on-the-screen) |
| 02.02 | [A Component by Hand: Green Corner](Section02/02_02-first-component/exercise.md) | `@Component`, `imports`, `template` vs `templateUrl` | [2.1 §5–6](../md/NG_S02_1.md#5-creating-a-component-the-headercomponent) |
| 02.03 | [Component Styles & Images: Postcards](Section02/02_03-styles-and-images/exercise.md) | global vs component styles, `styleUrls`, images in `public/` | [2.1 §7](../md/NG_S02_1.md#7-styling-a-component--adding-an-image) |
| 02.04 | [Generating Components: City Music Festival](Section02/02_04-generate-components/exercise.md) | `ng g c`, sub-folders, the component tree | [2.1 §8–9](../md/NG_S02_1.md#8-generating-components-with-the-angular-cli) |
| 02.05 | [String Interpolation: Book of the Day](Section02/02_05-string-interpolation/exercise.md) | class properties and `{{ }}` | [2.2 §2–3](../md/NG_S02_2.md#3-string-interpolation) |
| 02.06 | [Property & Attribute Binding: Happy Paws](Section02/02_06-property-binding/exercise.md) | `[src]`, `[disabled]`, `[value]`, `[attr.…]` | [2.2 §4–5](../md/NG_S02_2.md#4-property-binding) |
| 02.07 | [Getters: Pizza Roma Order](Section02/02_07-getters/exercise.md) | computed values in getters | [2.2 §6](../md/NG_S02_2.md#6-getters-for-computed-values) |
| 02.08 | [Event Binding & State: Travel Gallery](Section02/02_08-event-binding/exercise.md) | `(click)`, `(dblclick)`, changing properties | [2.2 §7–8](../md/NG_S02_2.md#7-event-binding) |
| 02.09 | [Signals: Water Tracker](Section02/02_09-signals/exercise.md) | `signal`, `.set()`, `()`, `computed` | [2.2 §10](../md/NG_S02_2.md#10-signals) |
| 02.10 | [Component Inputs: Atlas Five Team](Section02/02_10-inputs/exercise.md) | `@Input()`, `!`, `required` | [2.3 §2–3](../md/NG_S02_3.md#2-defining-inputs-with-input) |
| 02.11 | [Signal Inputs: Weather Today](Section02/02_11-signal-inputs/exercise.md) | `input()`, `input.required()`, read-only inputs | [2.3 §4](../md/NG_S02_3.md#4-signal-inputs-input) |
| 02.12 | [Component Outputs: Rate the Lemon Pasta](Section02/02_12-outputs/exercise.md) | `@Output()`, `EventEmitter`, `$event`, `output()` | [2.3 §5–7](../md/NG_S02_3.md#5-outputs-custom-events-with-output) |
| 02.13 | [Object Inputs & Undefined Values: My Contacts](Section02/02_13-object-inputs/exercise.md) | interfaces, `type`, `?`, `?.`, ternary fallbacks | [2.3 §9–11](../md/NG_S02_3.md#9-typescript-possibly-undefined-values--union-types) |
| 02.14 | [Lists with `@for`: Road Trip Playlist](Section02/02_14-for-loops/exercise.md) | `@for` and `track` | [2.4 §1](../md/NG_S02_4.md#1-outputting-lists-with-for) |
| 02.15 | [Conditional Content: Pizza Order Tracker](Section02/02_15-if-else/exercise.md) | `@if`, `@else if`, `@else` | [2.4 §2](../md/NG_S02_4.md#2-conditional-content-with-if--else) |
| 02.16 | [Legacy `*ngFor` & `*ngIf`: Shopping List](Section02/02_16-legacy-ngfor-ngif/exercise.md) | old structural directives, then `@for` / `@if` | [2.4 §3](../md/NG_S02_4.md#3-legacy-angular-ngfor--ngif) |
| 02.17 | [Filtered Lists & Model Files: Recipe Book](Section02/02_17-filter-and-models/exercise.md) | `filter` getters, object inputs, `.model.ts` | [2.4 §5–7](../md/NG_S02_4.md#5-outputting-user-specific-tasks) |
| 02.18 | [Class Binding: Cinema Seat Picker](Section02/02_18-class-binding/exercise.md) | `[class.name]` | [2.4 §8](../md/NG_S02_4.md#8-dynamic-css-classes-with-class-bindings) |
| 02.19 | [Child Components Talk Back: Grocery Cart](Section02/02_19-child-events/exercise.md) | typed events from list items, the parent updates | [2.4 §9](../md/NG_S02_4.md#9-component-communication-completing-tasks) |
| 02.20 | [A Dialog with Custom Events: Trail Runners Club](Section02/02_20-dialog-events/exercise.md) | conditional dialog, `EventEmitter<void>`, `type="button"` | [2.5 §1–2](../md/NG_S02_5.md#1-showing-a-component-conditionally-the-newtaskcomponent) |
| 02.21 | [Two-Way Binding: Business Card Maker](Section02/02_21-two-way-binding/exercise.md) | `[(ngModel)]`, `FormsModule`, signals | [2.5 §3–4](../md/NG_S02_5.md#3-directives--two-way-binding-with-ngmodel) |
| 02.22 | [Handling a Form: Expense Tracker](Section02/02_22-form-submit/exercise.md) | `(ngSubmit)`, emitting form data, adding items | [2.5 §5–6](../md/NG_S02_5.md#5-handling-form-submission-with-ngsubmit) |
| 02.23 | [Content Projection: Gym Dashboard](Section02/02_23-content-projection/exercise.md) | `<ng-content />` wrapper components | [2.5 §7](../md/NG_S02_5.md#7-content-projection-with-ng-content) |
| 02.24 | [Pipes: Concert Tickets](Section02/02_24-date-pipe/exercise.md) | the `DatePipe` and its formats | [2.5 §8](../md/NG_S02_5.md#8-transforming-output-with-pipes) |
| 02.25 | [A First Service: Daily Habits](Section02/02_25-service-basics/exercise.md) | a service, `@Injectable`, constructor injection | [2.6 §1–3](../md/NG_S02_6.md#3-dependency-injection) |
| 02.26 | [One Shared Service: Corner Bookshop](Section02/02_26-inject-shared-service/exercise.md) | `new` vs dependency injection, `inject()` | [2.6 §3–5](../md/NG_S02_6.md#4-the-inject-function) |
| 02.27 | [Saving a Service's Data: Quick Notes](Section02/02_27-localstorage/exercise.md) | `localStorage`, `JSON.stringify` / `JSON.parse` | [2.6 §6](../md/NG_S02_6.md#6-saving-the-tasks-in-localstorage) |
