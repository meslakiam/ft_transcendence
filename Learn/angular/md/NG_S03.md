# Angular Section 03 — Angular Essentials: Working with Modules (Quick Revision)

> Lectures 65–74 · instructor's code: `attachments/03-essentials-modules/01-starting-project` (= the finished app of Section 2) → `code-snapshots/03-essentials-modules/02-app-module-first-cmp-migrated` → `03-migrated-all-cmp` → `04-multiple-modules` · slides: `other-resources/angular-course-slides.pdf`, pages 35–37


**This section:** Section 2 used **standalone components**: every component lists the components it uses in its own `imports` array. That's today's recommended way, but there's an **alternative**: **Angular modules** (`NgModule`). They exist mostly for **historic reasons** (when Angular 2 came out in 2016, modules were the only way), so many projects still use them. You migrate the EasyTask app to modules: a root **`AppModule`** (`@NgModule` with **`declarations`**, **`imports`**, **`bootstrap`**), a new **`main.ts`** (`bootstrapModule(AppModule)`), the **`BrowserModule`**, **`standalone: false`** components, and then more modules: a **`SharedModule`** (with **`exports`**) and a **`TasksModule`** (with the **`CommonModule`**). You also see that both worlds can be **mixed**: standalone components in a module's `imports`, and modules (like `FormsModule`) in a standalone component's `imports`.

---

## Table of Contents

- [Angular Section 03 — Angular Essentials: Working with Modules (Quick Revision)](#angular-section-03--angular-essentials-working-with-modules-quick-revision)
  - [Table of Contents](#table-of-contents)
  - [1. What Are Angular Modules?](#1-what-are-angular-modules)
  - [2. Angular 19+: `standalone: false`](#2-angular-19-standalone-false)
  - [3. Creating the AppModule](#3-creating-the-appmodule)
  - [4. Bootstrapping the App with a Module](#4-bootstrapping-the-app-with-a-module)
    - [Declare the AppComponent](#declare-the-appcomponent)
    - [Start the app with the module: `main.ts`](#start-the-app-with-the-module-maints)
    - [Tell Angular the root component: `bootstrap`](#tell-angular-the-root-component-bootstrap)
  - [5. Declarations, Imports \& the BrowserModule](#5-declarations-imports--the-browsermodule)
    - [Every component used in a template must be registered](#every-component-used-in-a-template-must-be-registered)
    - [Standalone components go into the module's `imports`](#standalone-components-go-into-the-modules-imports)
    - [The BrowserModule](#the-browsermodule)
  - [6. Standalone Components Can Use Modules Too](#6-standalone-components-can-use-modules-too)
  - [7. Migrating All Components to the Module](#7-migrating-all-components-to-the-module)
  - [8. Shared Modules \& `exports`](#8-shared-modules--exports)
  - [9. Feature Modules: the TasksModule](#9-feature-modules-the-tasksmodule)
    - [`exports`: only what the importing module uses](#exports-only-what-the-importing-module-uses)
    - [Every module must work on its own](#every-module-must-work-on-its-own)
  - [10. The Final App Structure](#10-the-final-app-structure)
  - [11. Cheat Sheet](#11-cheat-sheet)

---

## 1. What Are Angular Modules?

- **Standalone components** (what you used so far) are the **recommended** and most modern way to build and combine components.
- **Angular modules** (**`NgModule`**) are another way to **group components** and **structure** the app. When **Angular 2** was released in **2016**, they were the **only** way. So you'll still meet them in many projects (older Angular versions, or teams that prefer them), and you can still use them today.

The idea: Angular modules **"make components (& more) available to each other"**.

| | Standalone components | Angular modules |
|---|---|---|
| Who says which components a template can use? | **each component**, in its own `imports` array | **a module**: it groups all components that need to work together |
| Component decorator | has `imports: [...]` | **leaner**: no `imports` |
| Downside | — | it's **not obvious** which component uses which other components, and you must create and manage **extra module files** |

You can also **mix and match** standalone components and modules ([§5](#5-declarations-imports--the-browsermodule), [§6](#6-standalone-components-can-use-modules-too)).

The goal of this section (from the slides): the same component tree as before, but held together by modules:

```mermaid
graph TD
  subgraph AM["AppModule"]
    App["App"] --> Header["Header"]
    App --> User["User"]
    App --> Tasks
    subgraph TM["TasksModule"]
      Tasks["Tasks"] --> Task["Task"]
      Tasks["Tasks"] --> NewTask["NewTask"]
    end
  end
```

---

## 2. Angular 19+: `standalone: false`

The `standalone` default **changed** in Angular 19:

| Angular version | No `standalone` in `@Component()` means… |
|---|---|
| **< 19** (the course's code: v18) | a **module-based** component (you had to write `standalone: true` to get a standalone one) |
| **19+** | a **standalone** component, which **won't work** in the module approach |

So check `@angular/core` in your **`package.json`**. With Angular 19+, **always add `standalone: false`** to every component you put into a module in this section:

```ts
// src/app/header/header.component.ts (Angular 19+)
@Component({
  selector: 'app-header',
  standalone: false,
  templateUrl: './header.component.html',
  styleUrl: './header.component.css',
})
export class HeaderComponent {}
```

The rest of the course uses standalone components again, so this only matters here.

> **v22:** forget `standalone: false` and the build fails when the component is in a module's `declarations`: `NG6008: Component App is standalone, and cannot be declared in an NgModule. Did you mean to import it instead?`

---

## 3. Creating the AppModule

An app that uses modules has a **root module**, the **`AppModule`**, typically **next to the root component**: **`src/app/app.module.ts`** (the file name says what's inside: a module).

```ts
// src/app/app.module.ts — first version
import { NgModule } from '@angular/core';

@NgModule({
  declarations: [],
})
export class AppModule {}
```

- A module is, as so often in Angular, **just an exported class**. The name: `App` (the root module) + what kind of class it is (`Module`) → **`AppModule`**. It's a convention, not a technical rule.
- The **`@NgModule`** decorator (from `@angular/core`) takes a **configuration object**.
- **`declarations`**: here you **declare and register** all the components that **need to work together** (directives too, they come later in the course). In this app: all of them. Bigger apps can have **several** modules that work together ([§8](#8-shared-modules--exports), [§9](#9-feature-modules-the-tasksmodule)).

---

## 4. Bootstrapping the App with a Module

### Declare the AppComponent

```ts
// src/app/app.module.ts
import { AppComponent } from './app.component';

@NgModule({
  declarations: [AppComponent],
})
export class AppModule {}
```

This gives an error: **the component is standalone and can't be declared in an NgModule**. Modules and standalone components are **rival concepts**: what's in `declarations` **can't be standalone**. So in the `AppComponent`:

1. remove `standalone: true` (Angular 19+: set **`standalone: false`**, see [§2](#2-angular-19-standalone-false));
2. now the **`imports` array** is an error too: **`imports` is only valid on a standalone component**. Remove it;
3. remove the unused `import { HeaderComponent } …`, `UserComponent`, `TasksComponent` lines at the top.

```ts
// src/app/app.component.ts — before (standalone)
@Component({
  selector: 'app-root',
  standalone: true,
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
  imports: [HeaderComponent, UserComponent, TasksComponent],
})

// after (module-based): leaner
@Component({
  selector: 'app-root',
  standalone: false,            // Angular 19+ (v18: just leave `standalone` out)
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
```

> **v22:** the exact error: `NG2010: 'imports' is only valid on a component that is standalone.` (with the hint `Did you forget to add 'standalone: true' to this @Component?`).

### Start the app with the module: `main.ts`

The app now crashes. `main.ts` runs first and tells Angular the **root component**: `bootstrapApplication(AppComponent)` only works if that component is **standalone**. With a root module, you start the app differently:

```ts
// src/main.ts — before
import { bootstrapApplication } from '@angular/platform-browser';

import { AppComponent } from './app/app.component';

bootstrapApplication(AppComponent).catch((err) => console.error(err));
```

```ts
// src/main.ts — after (course, Angular 18)
import { platformBrowserDynamic } from '@angular/platform-browser-dynamic';

import { AppModule } from './app/app.module';

platformBrowserDynamic().bootstrapModule(AppModule);
```

- import the **`platformBrowserDynamic`** function from **`@angular/platform-browser-dynamic`** and **execute** it;
- on its result, call **`bootstrapModule(...)`** with a **reference to the module class** (`AppModule`, the class name, not an instance).

> **v22:** new projects don't have the `@angular/platform-browser-dynamic` package, so the course's import fails: `TS2307: Cannot find module '@angular/platform-browser-dynamic' or its corresponding type declarations.` `platformBrowserDynamic` is **deprecated**: use **`platformBrowser`** from **`@angular/platform-browser`** instead (same `bootstrapModule` call). The `app.config.ts` file of a new project isn't used anymore (`bootstrapModule` doesn't take it).
>
> ```ts
> // src/main.ts (v22)
> import { platformBrowser } from '@angular/platform-browser';
>
> import { AppModule } from './app/app.module';
>
> platformBrowser()
>   .bootstrapModule(AppModule)
>   .catch((err) => console.error(err));
> ```
>
> 🔗 [Angular docs — platformBrowserDynamic (deprecated)](https://angular.dev/api/platform-browser-dynamic/platformBrowserDynamic)

### Tell Angular the root component: `bootstrap`

Angular now knows **which module** starts the app, but not which of its declared components is the **root component**. Soon there will be many components in `declarations`, so the **root module** also needs a **`bootstrap`** array:

```ts
// src/app/app.module.ts
@NgModule({
  declarations: [AppComponent],
  bootstrap: [AppComponent],
})
export class AppModule {}
```

- `bootstrap` takes an **array** of root components. It **could** be several, but it's **typically one**: an Angular app is usually **one component tree**.
- Only the **root module** (the one passed to `bootstrapModule`) has `bootstrap`.

The `ng serve` terminal still shows errors: Angular **doesn't know `app-tasks`** (and the other components used in the `AppComponent`'s template), for example `NG8001: 'app-tasks' is not a known element`.

---

## 5. Declarations, Imports & the BrowserModule

### Every component used in a template must be registered

Angular **doesn't scan your project** for components ([Section 2](NG_S02_1.md#6-using-a-component-the-component-tree)): you must tell it which components make up the app and which ones know each other. With standalone components that's the component's `imports` array; with **module-based** components it's **the module**: declare the `AppComponent` **and all components its template uses** (`HeaderComponent`, `UserComponent`, `TasksComponent`).

### Standalone components go into the module's `imports`

These three are still **standalone**, so they can't go into `declarations`. If you want to keep them standalone (for example while you **migrate a project step by step**), a module can also have an **`imports`** array:

| Module array | For |
|---|---|
| **`declarations`** | **non-standalone** (module-based) components |
| **`imports`** | **standalone** components, and **other modules** |

### The BrowserModule

No more build errors, but the screen is **empty**, and the browser's developer tools show:

```
NG0402: A required Injectable was not found in the dependency injection tree. If you are bootstrapping an NgModule, make sure that the `BrowserModule` is imported.
```

(this is the v22 console output; the course shows the same message.)

**Modules can import other modules.** The **`BrowserModule`** (from **`@angular/platform-browser`**) is a module built by the Angular team: a **collection of things every Angular app needs** to run correctly (some helpful directives and other crucial features). **Every** app that uses modules needs it, in the **root module's** `imports`:

```ts
// src/app/app.module.ts — snapshot 02-app-module-first-cmp-migrated
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppComponent } from './app.component';
import { HeaderComponent } from './header/header.component';
import { UserComponent } from './user/user.component';
import { TasksComponent } from './tasks/tasks.component';

@NgModule({
  declarations: [AppComponent],
  bootstrap: [AppComponent],
  imports: [BrowserModule, HeaderComponent, UserComponent, TasksComponent],
})
export class AppModule {}
```

The app works again: one **module-based** component (`AppComponent`, in `declarations`) and three **standalone** components (in `imports`), **in the same app**.

---

## 6. Standalone Components Can Use Modules Too

What you have learned so far: create a module, bootstrap the app with it, register non-standalone components (`declarations`), register other modules and standalone components (`imports`).

The other direction works too: **a standalone component can import a module**. You did that already in Section 2: the standalone `NewTaskComponent` imports the **`FormsModule`**, an `NgModule` built by the Angular team that provides a **collection of directives and features** (like `ngModel`):

```ts
// src/app/tasks/new-task/new-task.component.ts — still standalone
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-new-task',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './new-task.component.html',
  styleUrl: './new-task.component.css',
})
```

So you can **mix** module-based and standalone components as needed. That also makes **migrating** an app (standalone → modules, or modules → standalone) easier: one component at a time.

---

## 7. Migrating All Components to the Module

> **Exercise:** convert the `HeaderComponent`, then the `UserComponent` and `TasksComponent` (and every component they use) to non-standalone components.

For **every** component, the same steps:

1. remove `standalone: true` (Angular 19+: **`standalone: false`**);
2. remove its **`imports`** array and the now unused `import … from …` lines;
3. in `app.module.ts`: move it from `imports` to **`declarations`** (or add it there), **with its `import` line at the top**, otherwise Angular can't find the class;
4. every component **it uses** must be declared too, and converted as well.

| Component | What it uses | Note |
|---|---|---|
| `HeaderComponent` | nothing | the easy one: just move it to `declarations` |
| `UserComponent` | `CardComponent` | declare the `CardComponent` too, and convert it |
| `CardComponent` | nothing | `standalone: false`, remove `imports: []` |
| `TasksComponent` | `TaskComponent`, `NewTaskComponent` | declare both, convert both |
| `TaskComponent` | `CardComponent`, `DatePipe` | the card is already declared; the **`DatePipe`** comes with the **`BrowserModule`** |
| `NewTaskComponent` | `FormsModule` (`ngModel`, `ngSubmit`) | add **`FormsModule`** to the module's `imports` |

Example, the `UserComponent`:

```ts
// src/app/user/user.component.ts — before
import { Component, Input, Output, EventEmitter } from '@angular/core';

import { type User } from './user.model';
import { CardComponent } from '../shared/card/card.component';

@Component({
  selector: 'app-user',
  standalone: true,
  templateUrl: './user.component.html',
  styleUrl: './user.component.css',
  imports: [CardComponent],
})
export class UserComponent { /* … unchanged … */ }
```

```ts
// src/app/user/user.component.ts — after
import { Component, Input, Output, EventEmitter } from '@angular/core';

import { type User } from './user.model';

@Component({
  selector: 'app-user',
  standalone: false,            // Angular 19+
  templateUrl: './user.component.html',
  styleUrl: './user.component.css',
})
export class UserComponent { /* … unchanged … */ }
```

- **The `DatePipe`:** you **could** add it to the module's `imports`, but you **don't have to**: the **`BrowserModule`** automatically unlocks those pipes for all components declared in the module.
- **The `FormsModule`:** modules can be **merged** into each other. Added to the `AppModule`'s `imports`, all its features are available to **all components declared** in the `AppModule`. (The instructor moves its `import` line up to the other Angular imports: not required, just more readable.)

```ts
// src/app/app.module.ts — snapshot 03-migrated-all-cmp
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';

import { AppComponent } from './app.component';
import { HeaderComponent } from './header/header.component';
import { UserComponent } from './user/user.component';
import { TasksComponent } from './tasks/tasks.component';
import { CardComponent } from './shared/card/card.component';
import { TaskComponent } from './tasks/task/task.component';
import { NewTaskComponent } from './tasks/new-task/new-task.component';

@NgModule({
  declarations: [
    AppComponent,
    HeaderComponent,
    UserComponent,
    CardComponent,
    TasksComponent,
    TaskComponent,
    NewTaskComponent,
  ],
  bootstrap: [AppComponent],
  imports: [BrowserModule, FormsModule],
})
export class AppModule {}
```

Everything is migrated: adding and completing tasks works, without errors. **One** central file declares all the components that work together, so every component is a bit **leaner**.

**But** that's not necessarily an advantage: it's an **extra file** to manage, and adding used components to a component's `imports` wasn't hard (the IDE adds them almost automatically). That's why the module-based approach is **typically not recommended nowadays**, but you **still can** use it and you'll see it in many projects.

> **v22:** with the Angular 20+ file names, the classes are `App`, `Header`, `User`, `Card`, `Tasks`, `Task` and `NewTask` (files `app.ts`, `header/header.ts`, …), so the module imports `{ App } from './app'`, `{ Header } from './header/header'`, and so on. Each of these components needs `standalone: false`.

---

## 8. Shared Modules & `exports`

In bigger apps that use modules, you usually **split** the app into **several modules**, which are then **merged** together again. A common first step: a module for **shared components**, used across different features. The `CardComponent` is used by the user list **and** by the tasks, so it goes into a **`SharedModule`**, next to the `card` folder:

```ts
// src/app/shared/shared.module.ts
import { NgModule } from '@angular/core';

import { CardComponent } from './card/card.component';

@NgModule({
  declarations: [CardComponent],
  exports: [CardComponent],
})
export class SharedModule {}
```

- Just another class with **`@NgModule`**, like the root module.
- **No `bootstrap`**: only the **root module** (the one passed to `bootstrapModule`) has it.
- **`declarations`**: all the shared components (more would go here later). Only the card here, and the card uses no other components, so nothing else is needed.
- **`exports`**: what should **also be available to other modules that import this module**, not only inside it.

Then, in the `AppModule`: **remove** the `CardComponent` from `declarations` (and its `import` line), and **import the `SharedModule`** instead:

```ts
// src/app/app.module.ts — the changed parts
import { SharedModule } from './shared/shared.module';

@NgModule({
  declarations: [AppComponent, HeaderComponent, UserComponent, TasksComponent, TaskComponent, NewTaskComponent],
  bootstrap: [AppComponent],
  imports: [BrowserModule, FormsModule, SharedModule],
})
export class AppModule {}
```

Importing a module **merges** what it makes available into this module ("kind of" into its `declarations`, behind the scenes), but **only** what's in its **`exports`** array. That's why the `CardComponent` must be **declared and exported** by the `SharedModule`.

```mermaid
graph LR
  SM["SharedModule<br/>declarations: CardComponent<br/>exports: CardComponent"] -- "imports: SharedModule" --> AM["AppModule<br/>its components can use app-card"]
```

---

## 9. Feature Modules: the TasksModule

For practice, one more module: all the **task-related** components (the "tasks feature") go into a **`TasksModule`**, in the `tasks` folder. Cut `TasksComponent`, `TaskComponent` and `NewTaskComponent` from the `AppModule`'s `declarations` (and remove their `import` lines there), and declare them here.

### `exports`: only what the importing module uses

The three components work with **each other** (the `TasksComponent` uses the other two), so all three must be **declared**. But the `AppModule` only needs **one** of them: you only export the components **used by components of the importing module**. In the `AppModule`, the `HeaderComponent` and `UserComponent` don't use any task component, and the `AppComponent` only uses **`<app-tasks>`**. So: **export only the `TasksComponent`**.

Then add the `TasksModule` to the `AppModule`'s `imports`, next to the `SharedModule`.

### Every module must work on its own

Now the tasks don't show up, and there's an error: **the date pipe could not be found**. The `TaskComponent` uses the **`date`** pipe and **`<app-card>`**. The `AppModule` does provide both (the `BrowserModule` the pipe, the `SharedModule` the card), but things a module imports are only available **to the components declared in that module**, **not** to components of **other** modules it imports.

> **Rule:** every module must **work on its own**. If a module needs something, it must **declare or import it itself**: it can't get it from a parent module that uses it.

So the `TasksModule` needs its own **`imports`**:

- **`SharedModule`**: for `<app-card>`;
- **`CommonModule`** (from **`@angular/common`**): for the `date` pipe. You could import `DatePipe` alone, but you'd normally import this module. **Not** the `BrowserModule`: that one is special and **only** meant for the **root module** that bootstraps the app. For **all other modules** that need such common features (like the date pipe), Angular provides the `CommonModule`;
- **`FormsModule`**: the `NewTaskComponent` uses `ngSubmit` and the `ngModel` directive.

```ts
// src/app/tasks/tasks.module.ts
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { TasksComponent } from './tasks.component';
import { TaskComponent } from './task/task.component';
import { NewTaskComponent } from './new-task/new-task.component';
import { SharedModule } from '../shared/shared.module';

@NgModule({
  declarations: [TasksComponent, TaskComponent, NewTaskComponent],
  exports: [TasksComponent],
  imports: [CommonModule, FormsModule, SharedModule],
})
export class TasksModule {}
```

Now **no** component of the `AppModule` uses anything from the `FormsModule`, so remove it (and its `import` line) from the `AppModule`. **Keep** the `BrowserModule`: it's still required for the general setup.

```ts
// src/app/app.module.ts — final (snapshot 04-multiple-modules)
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppComponent } from './app.component';
import { HeaderComponent } from './header/header.component';
import { UserComponent } from './user/user.component';
import { SharedModule } from './shared/shared.module';
import { TasksModule } from './tasks/tasks.module';

@NgModule({
  declarations: [AppComponent, HeaderComponent, UserComponent],
  bootstrap: [AppComponent],
  imports: [BrowserModule, SharedModule, TasksModule],
})
export class AppModule {}
```

The app works as before, with **several nested modules**. For such a small app, this split is **overkill**, but it shows how modules work: you might meet module-based apps as an Angular developer, or simply **prefer** modules over standalone components (that's fine too).

> **v22:** a missing module in the `TasksModule`'s `imports` already **fails the build** (`ng serve` / `ng build`), each with its own error:
> - no `CommonModule`: `NG8004: No pipe found with name 'date'.` (`To fix this, import the "DatePipe" class from "@angular/common" and add it to the "imports" array of the module declaring the component.`)
> - no `SharedModule`: `NG8001: 'app-card' is not a known element:` `1. If 'app-card' is an Angular component, then verify that it is part of this module.`
> - no `FormsModule`: `NG8002: Can't bind to 'ngModel' since it isn't a known property of 'input'.`

---

## 10. The Final App Structure

```
src/
├── main.ts                       platformBrowserDynamic().bootstrapModule(AppModule)   (v22: platformBrowser())
└── app/
    ├── app.module.ts             AppModule: declares App, Header, User · bootstraps AppComponent
    ├── app.component.*           AppComponent (root, module-based)
    ├── header/header.component.* HeaderComponent
    ├── user/user.component.*     UserComponent (uses <app-card>)
    ├── shared/
    │   ├── shared.module.ts      SharedModule: declares + exports CardComponent
    │   └── card/card.component.*
    └── tasks/
        ├── tasks.module.ts       TasksModule: declares the 3 task components · exports TasksComponent
        ├── tasks.component.*     (uses <app-task>, <app-new-task>)
        ├── tasks.service.ts      unchanged (@Injectable({ providedIn: 'root' }))
        ├── task/task.component.*        (uses <app-card>, | date)
        └── new-task/new-task.component.* (uses ngModel, ngSubmit)
```

Who imports whom:

```mermaid
graph TD
  main["main.ts<br/>bootstrapModule(AppModule)"] --> AM
  AM["AppModule<br/>declarations: AppComponent, HeaderComponent, UserComponent<br/>bootstrap: AppComponent"]
  AM -- imports --> BM["BrowserModule<br/>(root module only)"]
  AM -- imports --> SM["SharedModule<br/>exports: CardComponent"]
  AM -- imports --> TM["TasksModule<br/>declarations: TasksComponent, TaskComponent, NewTaskComponent<br/>exports: TasksComponent"]
  TM -- imports --> CM["CommonModule<br/>(date pipe)"]
  TM -- imports --> FM["FormsModule<br/>(ngModel, ngSubmit)"]
  TM -- imports --> SM
```

---

## 11. Cheat Sheet

```ts
// a module-based component (Angular 19+: standalone: false is required)
@Component({
  selector: 'app-header',
  standalone: false,
  templateUrl: './header.component.html',
  styleUrl: './header.component.css',
})                                          // no `imports` (NG2010 if you keep it)
export class HeaderComponent {}
```

```ts
// the root module
@NgModule({
  declarations: [AppComponent, HeaderComponent, UserComponent],   // non-standalone components
  bootstrap: [AppComponent],                                       // root module only
  imports: [BrowserModule, SharedModule, TasksModule],             // modules + standalone components
})
export class AppModule {}

// a shared / feature module
@NgModule({
  declarations: [TasksComponent, TaskComponent, NewTaskComponent],
  exports: [TasksComponent],                       // only what the importing module's components use
  imports: [CommonModule, FormsModule, SharedModule],   // everything ITS components need
})
export class TasksModule {}
```

```ts
// src/main.ts
platformBrowserDynamic().bootstrapModule(AppModule);   // course (@angular/platform-browser-dynamic)
platformBrowser().bootstrapModule(AppModule);          // v22 (@angular/platform-browser)
bootstrapApplication(AppComponent);                    // standalone root component (Section 2)
```

```
NgModule        groups components that work together · exists for historic reasons (Angular 2, 2016)
                standalone = recommended today · modules = leaner components, but an extra file
declarations    module-based components (NG6008 if standalone)
imports         other modules + standalone components (mix & match is allowed)
exports         what modules that import this one may use (only exported things are merged)
bootstrap       root component(s) · only in the root module
BrowserModule   root module only · required (else NG0402) · also unlocks DatePipe & co.
CommonModule    all other modules (date pipe & co.)
FormsModule     ngModel, ngSubmit · import it where the components using it are declared
Rule            every module works on its own: it declares or imports all it needs
```

**Summary:** Angular modules are the older alternative to standalone components: a class with `@NgModule` groups the components that work together, so the components lose their `imports` array (and, since Angular 19, need `standalone: false`). The root `AppModule` declares the module-based components (`declarations`), imports the `BrowserModule`, other modules and any standalone components (`imports`), and names the root component (`bootstrap`); `main.ts` starts the app with `bootstrapModule(AppModule)` (`platformBrowserDynamic()` in the course, `platformBrowser()` in v22). Bigger apps split into several modules, like a `SharedModule` and a `TasksModule`: a module only shares what's in its `exports`, and every module must declare or import everything its own components need (the `CommonModule` instead of the `BrowserModule`, the `FormsModule`, the `SharedModule`).
