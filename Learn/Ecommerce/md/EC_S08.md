# E-commerce Section 08 — Angular Basics (Quick Revision)

> Lectures 64–74 · the client app (`client/`) of the **Skinet** shop · the section was recorded on **Angular 18**, with parts added or re-recorded for **Angular 20/21**: the file names (lecture 65), Material theming (lecture 67) and zoneless change detection (lecture 73). My project, [src/client/](../../../src/client/), is on **Angular 22.2** (Material 22, Tailwind 4.3, TypeScript 6), so everything it does differently is in a **src/client:** note.

**This part:** the app gets its first real pieces. You set up the **folder structure** (`core/`, `shared/`, `features/`, `layout/`), generate a **header component** with the CLI (`ng g c layout/header`) and build it with **Tailwind**'s flexbox classes and three **Angular Material** components: a badge, an icon and a stroked button. Then the app talks to the API: you provide **`HttpClient`**, inject it, send a GET request for the products in **`ngOnInit`**, and **subscribe** to the **observable** it returns. Two theory lectures explain **observables** (vs promises, RxJS) and **TypeScript** (pros & cons, a small to-do demo). Then the API's data gets real types: **`Product`** and a generic **`Pagination<T>`**. The last lecture shows what the **zoneless** version of this code needs: a **signal** for the products.

---

## Table of Contents

1. [What This Section Covers](#1-what-this-section-covers)
2. [Folder Structure](#2-folder-structure)
3. [Creating Components with the Angular CLI](#3-creating-components-with-the-angular-cli)
4. [The Header: Layout with Tailwind](#4-the-header-layout-with-tailwind)
5. [The Header: Angular Material Components](#5-the-header-angular-material-components)
6. [Improving the Header](#6-improving-the-header)
7. [Making HTTP Requests](#7-making-http-requests)
8. [Observables](#8-observables)
9. [TypeScript](#9-typescript)
10. [Using Types in the Project](#10-using-types-in-the-project)
11. [Committing the Section](#11-committing-the-section)
12. [Zoneless Change Detection](#12-zoneless-change-detection)
13. [Section Recap & FAQ](#13-section-recap--faq)
14. [Cheat Sheet](#14-cheat-sheet)

---

## 1. What This Section Covers

| Topic | What for |
|---|---|
| **Components** | the header (navbar): the logo, nav links, the cart, login & register. How you create a component and use it inside another one |
| **`HttpClient`** | HTTP requests to the .NET API, to get the products |
| **Observables** | what `HttpClient` returns. Angular uses observables for async data, where most other libraries use promises |
| **TypeScript** | types for the API's data, so the compiler catches mistakes while you type |

**The goal:** get the products from the API with `HttpClient`, and understand the basics of observables and TypeScript.

- **Observables vs signals:** in early Angular, observables were the only option for state that other components could react to. Today **signals** are the better option for that (later in the course), but observables are still what you use for **async** communication, like a request to the API: you send it, then wait for the response.

---

## 2. Folder Structure

Four folders in `src/app/`, created now "so that we start off organized":

```
src/app/
├── core/       services, guards, interceptors…
├── shared/     shared components, directives, models
├── features/   one folder per feature: the shop, the cart, the checkout…
└── layout/     the header (and a footer, if you add one)
```

> **src/client:** all four folders are there, plus `services/` with `app.service.ts` (the course puts services in `core/`).

---

## 3. Creating Components with the Angular CLI

A component is usually three files: the **class** with the `@Component` decorator, the **HTML template** and a **stylesheet**. The CLI creates them for you:

```bash
ng help                             # everything the CLI can do
ng generate --help                  # the schematics: component, service, guard, interceptor, pipe…
ng g c layout/header --dry-run      # g = generate, c = component · --dry-run lists the files and writes nothing
ng g c layout/header --skip-tests   # creates it, without the .spec.ts test file (the course writes no tests)
```

`layout/header` creates a `header/` folder inside `layout/`, with the component's files in it.

### The v20+ file names (and the `type` option)

Angular 20's style guide dropped the type from the file names. Many developers were upset about it, and in the end the Angular team said you can do what you want. The demos use the old names, so on Angular 20+ the instructor adds a **`type`** in `angular.json`:

```json
// angular.json → projects.client
"schematics": {
  "@schematics/angular:component": {
    "type": "component"          // next to the options already there
  },
  "@schematics/angular:service": {
    "type": "service"
  }
}
```

| Command | Angular 20+ default | With `type` (the course's names) |
|---|---|---|
| `ng g c layout/header` | `header.ts`, class `Header` | `header.component.ts`, class `HeaderComponent` |
| `ng g s core/services/shop` | `shop.ts`, class `Shop` | `shop.service.ts`, class `ShopService` |

- **`"skipTests": true`** in the same objects makes `--skip-tests` unnecessary. The instructor shows it but keeps typing `--skip-tests` in the demos.

> **Tip:** guards, interceptors, pipes and resolvers changed differently: they got a **dash** instead of a dot (`ng g g core/guards/auth` → `auth-guard.ts`). Their option is **`typeSeparator`**: `"typeSeparator": "."` gives `auth.guard.ts`, the course's name.

> **src/client:** I kept the **v20+ names** (no `type`): `ng g c layout/header` made `header.ts` with class `Header`. `angular.json` has `"skipTests": true` for every schematic (component, service, guard, interceptor, pipe, directive, class, resolver), so there's no `.spec.ts` and no need for `--skip-tests`.

### VS Code: nested folders

**Compact Folders** (`explorer.compactFolders`) shows a folder that only holds one subfolder on a single line (`layout/header`). The instructor turns it **off** to see `layout` and `header` as a real tree (it's already off in my VS Code).

### Using the component

```ts
// src/app/layout/header/header.component.ts (generated)
@Component({
  selector: 'app-header',              // "app" = the "prefix" in angular.json
  imports: [],
  templateUrl: './header.component.html',
  styleUrl: './header.component.css',
})
export class HeaderComponent {}
```

The generated template is just `<p>header works!</p>`. To show the header, put its selector in the app component's template, above the `<h2>`:

```html
<!-- app.component.html -->
<app-header></app-header>
```

```ts
// app.component.ts: standalone, so every component used in the template goes in imports
imports: [HeaderComponent],
```

- The **Angular Language Service** lists your components as you type `<app-…`, and should add the import for you. If it doesn't, add it yourself.
- Right-click the selector → **Go to Definition** to jump to the component.

---

## 4. The Header: Layout with Tailwind

```html
<!-- layout/header/header.component.html -->
<header class="border-b p-3 w-full">
  <div class="flex items-center justify-between max-w-screen-2xl mx-auto">
    <img src="/images/logo.png" alt="app logo" class="max-h-16">
    <nav class="flex gap-3 my-2 uppercase text-xl">
      <a>Home</a>                                <!-- no href yet: just text for now -->
      <a>Shop</a>
      <a>Contact</a>
    </nav>
    <div class="flex gap-3 align-middle">
      <a matBadge="5" matBadgeSize="large">       <!-- the cart is a link · a hard-coded number for now -->
        <mat-icon>shopping_cart</mat-icon>
      </a>
      <button mat-stroked-button>Login</button>
      <button mat-stroked-button>Register</button>
    </div>
  </div>
</header>
```

The Material parts (`matBadge`, `mat-icon`, `mat-stroked-button`) are in the [next part](#5-the-header-angular-material-components). The Tailwind classes:

| Class | CSS | Why |
|---|---|---|
| `border-b` | `border-bottom-width: 1px` | a line under the header (swapped for `shadow-md` in lecture 67) |
| `p-3` | `padding: 0.75rem` (12px) | padding on all four sides |
| `w-full` | `width: 100%` | the header spans the whole screen |
| `flex` | `display: flex` | the flex layout (below) |
| `items-center` | `align-items: center` | centers the logo, the nav and the buttons **vertically** |
| `justify-between` | `justify-content: space-between` | equal space **between** the logo, the nav and the buttons |
| `max-w-screen-2xl` | `max-width: 96rem` (1536px) | the content stops growing on very wide screens |
| `mx-auto` | `margin-inline: auto` | centers the div on the screen |
| `max-h-16` | `max-height: 4rem` (64px) | the logo's height |
| `gap-3` | `gap: 0.75rem` (12px) | space between the items. Only works on a flex (or grid) container |
| `my-2` | `margin-block: 0.5rem` | margin top & bottom |
| `uppercase` | `text-transform: uppercase` | |
| `text-xl` | `font-size: 1.25rem` (20px) | "extra large" text |
| `align-middle` | `vertical-align: middle` | |

**Flexbox in two lines** (the course uses it everywhere):

- `flex` lines the children up in a **row** (`flex-row` is the default, so you don't write it). `flex-col` stacks them in a **column**.
- In a row, `justify-*` places the items **horizontally** and `items-*` aligns them **vertically**.

> **Tip:** `align-middle` is `vertical-align: middle`, which has no effect on flex items. In a flex row, `items-center` does the vertical centering. The course moves the cart icon into place with `mt-2` instead ([lecture 67](#the-cart-icon-plain-css)).

---

## 5. The Header: Angular Material Components

| Component | Import | In the template |
|---|---|---|
| **Badge** | `MatBadge` from `@angular/material/badge` | `matBadge="5" matBadgeSize="large"`: a small indicator overlaid on another element. Here: the number of items in the cart |
| **Icon** | `MatIcon` from `@angular/material/icon` | `<mat-icon>shopping_cart</mat-icon>`: the text inside is the icon's name |
| **Button** | `MatButton` from `@angular/material/button` | `<button mat-stroked-button>`: a directive on a normal `<button>` (the "stroked" variety: an outline) |

The **Angular Language Service doesn't help** with Material: there's no IntelliSense for `matBadge` or `mat-stroked-button`, and the Quick Fix doesn't add the imports. You import them **by hand**:

```ts
// layout/header/header.component.ts
import { MatBadge } from '@angular/material/badge';
import { MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';

@Component({
  selector: 'app-header',
  imports: [MatIcon, MatButton, MatBadge],
  templateUrl: './header.component.html',
  styleUrl: './header.component.css',
})
export class HeaderComponent {}
```

- Once the first Material import is written, VS Code finds the other ones more easily.
- `import { MatIcon } from '@angular/material'` doesn't work: the package's root has nothing to import (it's for Sass: `@use '@angular/material' as mat`). Each component has its own entry point: `@angular/material/icon`, `/button`, `/badge`…
- **Without the imports:** `<mat-icon>` is an error (**NG8001**: `'mat-icon' is not a known element`). `matBadge` and `mat-stroked-button` give **no error**: they're just unknown attributes, so you get no badge and a plain button. "It looks like it's going to be fine but it isn't."

Now there's a navbar, with things left to fix: the logo (no image yet), the cart (not lined up with the buttons) and the very round buttons.

> **src/client:** `Header` imports the same three (`imports: [MatIcon, MatBadge, MatButton]`), and the badge's number comes from a signal (`cartProductCount = signal(10)`).

---

## 6. Improving the Header

### The images: the `public/` folder

Copy the course assets' **`images/`** folder (the logo, the hero images, the product pictures) into **`client/public/`**. Pasting into VS Code's explorer didn't work, so the instructor pastes it with Finder/Explorer (**Reveal in Finder**).

- `public/` holds the **static files** (images and other assets): they're **served as they are**, and **copied as-is** into the production build.
- Its files are served from the **root** of the site: `public/images/logo.png` → **`/images/logo.png`** (no `public` in the URL). That comes from `angular.json`: `"assets": [{ "glob": "**/*", "input": "public" }]`.
- **404 for the logo?** Restart `ng serve`: the dev server didn't pick up the new folder until it restarted.

### The cart icon: plain CSS

"The only way I've found to do this is to use actual CSS." A class on the badge, plus a nudge with Tailwind:

```html
<a matBadge="5" matBadgeSize="large" class="custom-badge mt-2 mr-2">
  <mat-icon>shopping_cart</mat-icon>
</a>
```

```css
/* layout/header/header.component.css */
.custom-badge .mat-badge-content {   /* the badge's number (a span that MatBadge adds) */
  width: 24px;
  height: 24px;
  font-size: 14px;
  line-height: 24px;
}

.custom-badge .mat-icon {            /* a bigger cart icon */
  font-size: 32px;
  width: 32px;
  height: 32px;
}
```

### Material theming: the button shape & the badge color

The instructor wants **less rounded** buttons, and on **every** Material button, not only the header's. Angular Material 20 made this easier: each component's docs page has a **Styling** tab with an **overrides mixin** and the list of **tokens** you can override.

- There's no single "shape" token for all buttons: each button type has its own (**filled**, **outlined**, **protected**, **text**), so you set the ones you use.
- Careful: the button page also lists `mat.fab-overrides` (for floating action buttons). These buttons need **`mat.button-overrides`** (the instructor copied the FAB one first).
- The **badge is red** by default in Material 3: its background is the theme's **error** color. The rest of the course shows a **blue** badge, so it gets an override too.
- **Where:** before Angular 21, the overrides went in the global stylesheet. Since **21**, `ng add` creates **`material-theme.scss`**, which already has `@use '@angular/material' as mat;`, so they go there.

```scss
// src/material-theme.scss (below the html { @include mat.theme(...) } block)
:root {
  @include mat.button-overrides((
    filled-container-shape: 6px,       // still a bit rounded, but not a pill
    outlined-container-shape: 6px,
  ));
  @include mat.badge-overrides((
    background-color: blue,
  ));
}
```

The mixins only set **CSS variables**. The SCSS above compiles to this, so the same variables set in plain CSS work too:

```css
:root {
  --mat-button-filled-container-shape: 6px;
  --mat-button-outlined-container-shape: 6px;
  --mat-badge-background-color: blue;
}
```

| Button (course) | Material 3 appearance (`matButton="…"`) | Its tokens |
|---|---|---|
| `mat-button` | text | `text-*` |
| `mat-flat-button` | filled | `filled-*` |
| `mat-raised-button` | elevated | `protected-*` |
| `mat-stroked-button` | outlined | `outlined-*` |

> **Tip:** newer Material versions (22 in src/client) also accept `<button matButton="outlined">`. The old attributes still work, and Material maps them to the new appearances (the table), which is why `mat-stroked-button` takes the **outlined** tokens. `matButton="tonal"` is new, with `tonal-*` tokens.

### A softer line under the header

The `border-b` line is much darker than in the demos coming up, so the header gets **`shadow-md`** instead:

```html
<header class="shadow-md p-3 w-full">
```

> **Why darker:** Tailwind v4 draws borders in `currentColor` (the text color) by default; v3 used a light gray (`gray-200`).

> **src/client:** my header goes further than the course's. It's `fixed` at the top (`<app-header class="block h-22">` in `app.html` keeps its space), it has a light/dark **theme switch**, and below Tailwind's `xl` breakpoint (`matchMedia('(width < 80rem)')`) the links and buttons move into a **side panel** opened by a menu button. The links are `<li>`s in a `<ul>` (the course: `<a>`s in a `<nav>`). The styles are in `header.css` with `@apply`, and `@reference "../../../styles.css"` (instead of `"tailwindcss"`) lets `@apply` use the theme colors defined in `styles.css` (`bg-surface`, `bg-primary`…) and the `dark:` variant.

> **src/client:** no `mat.button-overrides` or `mat.badge-overrides` yet. The badge is styled through its span in `header.css` (`a span { @apply bg-primary text-on-primary w-7 h-7 … }`), and `button { @apply rounded-lg; }` rounds the **header's** buttons only. Material buttons added in later sections will be fully round again, unless the `mat.button-overrides` above goes into `material-theme.scss`.

---

## 7. Making HTTP Requests

Make sure the **API is running** first (`dotnet watch` in the API project).

### Provide `HttpClient`

To use Angular's **`HttpClient`**, you **provide** it to the whole app in `app.config.ts`:

```ts
// src/app/app.config.ts
import { provideHttpClient } from '@angular/common/http';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(),        // ← now HttpClient can be injected anywhere in the app
  ],
};
```

### Inject it

Angular uses **dependency injection**, like C#, including **constructor injection**. There are two ways, and "it really doesn't make any difference":

```ts
// 1. constructor injection (the old way, still fine)
constructor(private http: HttpClient) {}

// 2. the inject() function from @angular/core (what the course uses)
private http = inject(HttpClient);
```

### Where to send the request: `ngOnInit`

The constructor would work, but it's "always been considered too soon" in the component's life. Angular recommends the **initialization lifecycle hook**: **`ngOnInit`** runs once, after the constructor, when the component is initialized.

- Implement the **`OnInit`** interface (from `@angular/core`): `export class AppComponent implements OnInit`.
- Then add the method with the Quick Fix (**Implement interface**), or start typing `ngOnInit` inside the class and pick the completion (quicker).

> **Tip:** one concrete reason: a component's **inputs** aren't set yet in the constructor. They are in `ngOnInit`.

### `get()` + `subscribe()`

```ts
// src/app/app.component.ts
export class AppComponent implements OnInit {
  baseUrl = 'https://localhost:5001/api/';
  private http = inject(HttpClient);
  title = 'Skinet';
  products: any[] = [];                          // no types yet: lecture 72

  ngOnInit(): void {
    this.http.get<any>(this.baseUrl + 'products').subscribe({
      next: response => this.products = response.data,   // the data arrived
      error: error => console.log(error),                 // the request failed
      complete: () => console.log('complete'),            // it's finished (no value)
    });
  }
}
```

- Inside the class, you reach its members with **`this.`**: `this.http`, `this.baseUrl`.
- `get()` returns an **`Observable<Object>`**: think of it as a **stream** of data you **subscribe** to. **Nothing happens until you subscribe**: no subscribe, no request.
- `subscribe()` takes an **observer object** with up to three callbacks: **`next`**, **`error`**, **`complete`**.
- **Unsubscribe?** Most observables need it, or you stay subscribed. An HTTP request doesn't: it **completes** after the response, and that ends the subscription.
- At first `next` only logs the data. The DevTools **console** shows the **paginated** response (refresh the page to run the component again), and `data` holds **6** products: the API's default page size.
- **`any` for now:** the project is in **strict mode**, and `response.data` on an `Object` is an error (`Property 'data' does not exist on type 'Object'.`). `get<any>` and `products: any[]` bypass TypeScript until the real types exist ([lecture 72](#10-using-types-in-the-project)).

### Show the products

```html
<!-- app.component.html -->
<app-header></app-header>
<div class="container mt-6">
  <h2 class="text-3xl font-bold underline">Welcome to {{ title }}</h2>
  <ul>
    @for (product of products; track product.id) {
      <li>{{ product.name }}</li>
    }
  </ul>
</div>
```

- **`@for`** is Angular's **built-in control flow**. It needs a **`track`** expression: how Angular tells the items apart (`product.id`).
- `h2`, `h3`, `p`… make no difference with Tailwind: the size comes from the utility classes.

### Tailwind's `container`: centered, with padding

`container` gives `width: 100%` and a `max-width` at each breakpoint (40rem, 48rem, 64rem, 80rem, 96rem), but it doesn't center anything and adds no padding, so the list touches the edge of the screen. You extend the class in the global stylesheet:

```css
/* src/styles.css */
@import 'tailwindcss';

.container {
  @apply mx-auto px-6;      /* @apply: Tailwind utility classes inside CSS */
}
```

Every `container` is now centered, with `1.5rem` of padding on each side.

### VS Code: "Unknown at rule @apply"

VS Code's CSS linter doesn't know Tailwind's at-rules. It's only a warning, but the instructor turns it off:

```json
// settings.json
"css.lint.unknownAtRules": "ignore"
```

> **Tip:** with the Tailwind CSS IntelliSense extension, `"files.associations": { "*.css": "tailwindcss" }` makes VS Code read `.css` files as Tailwind CSS, which knows `@apply`, `@theme`, `@reference`…, so the warning never appears. My VS Code uses that.

> **src/client:** `provideHttpClient()` is in `app.config.ts`, with no zone provider (the app is zoneless). In Angular 22, `HttpClient` is `providedIn: 'root'`, so `inject(HttpClient)` would work even without it, but `provideHttpClient()` is where you configure it, e.g. with interceptors (`withInterceptors(...)`) later in the course.

> **src/client:** `App` uses **constructor injection** (`constructor(private http: HttpClient)`) and sends the request **in the constructor**: `OnInit` is imported but not implemented. `baseUrl` is the API's HTTP address, `http://127.0.0.1:5000/api/`. The products go into a **signal**, the zoneless way from [lecture 73](#12-zoneless-change-detection): `productList = signal<Product[]>([])`, `.set(response.data)` and `@for (product of productList(); track product.id)`, with each name in a `<p>`.

---

## 8. Observables

**Observable** = a sequence of items that arrive **asynchronously over time**.

- JavaScript and TypeScript are **synchronous**: a file runs one line after the other. An HTTP request is **asynchronous**: there's code before and after it, and the execution can't just stop while the response is on its way.
- JavaScript has two ways to deal with that: **promises** (what almost every other library uses) and **observables** (what Angular uses, and more powerful).

| | Promise | Observable |
|---|---|---|
| Values | one (a single pipeline): typically an async request that returns data | a **stream**: many values over time (multiple pipelines) |
| Cancel | not easy | **cancellable** |
| Result | `.then()`: success or failure | `subscribe()`: `next`, `error`, `complete` |
| Starts | when it's created | only when something **subscribes**: no subscriber, no HTTP request |

- Observables support **array-like operations** (`map`, `filter`…): you could sort or filter the products on the client **before** the data reaches the component that subscribed.
- They can come from **other sources** than `HttpClient`, e.g. **events**.
- With `HttpClient` you won't see much difference from a promise: one request, one response, then it **completes** (success or failure). The extra power shows with real streams of data.

### The flow the course uses

The HTTP call usually lives in an **Angular service** (next section), not in the component:

```
ShopService      http.get(...)  →  an observable  →  map(...) into a Product[]
ShopComponent    subscribe()    →  the Product[] goes into a property  →  the template shows it
```

### RxJS

**RxJS** (Reactive Extensions for JavaScript) = a **utility library** for observables, the way Lodash or Underscore are for objects and arrays. Its **operators** go inside the observable's **`pipe()`**:

```ts
// the shape of it (the course uses it later)
import { map } from 'rxjs';

this.http.get<Pagination<Product>>(url).pipe(
  map(response => response.data)          // Observable<Pagination<Product>> → Observable<Product[]>
);
```

---

## 9. TypeScript

### Why TypeScript (and why it can be annoying)

Angular is **built on TypeScript**. Early on, Angular said you could use as much or as little TypeScript as you wanted; over time it got **stricter**. The course types "99.9%" of the code and doesn't cheat with `any`, to get the full benefit.

| Pro | |
|---|---|
| **Strong typing** | type safety: fewer typos and common mistakes |
| **Object-oriented** | classes, like C# |
| **Better IntelliSense** | VS Code knows the types, so it completes your code |
| **Access modifiers** | `private`/`public` members: better encapsulation |
| **Future JavaScript features** | e.g. **decorators** (`@Component`), not in standard JavaScript yet |
| **Mistakes caught early** | the compiler flags them **while you type**. In JavaScript, a typo can reach the browser, or even production |
| **Third-party support** | most JavaScript libraries ship a **type definition file** (`.d.ts`) that describes their classes and methods, and doubles as documentation |
| **Easy to learn** | a **superset** of JavaScript: everything you know in JS still applies |

| Con | The answer |
|---|---|
| More **up-front code**, especially in strict mode | set the type at the **highest level** possible and let TypeScript **infer** the rest |
| A few libraries have **no type definitions** | rare nowadays |
| **Strict mode** shows more errors | they're caught while you type, not at runtime |

Think of TypeScript as **insurance**: nobody likes paying for it, but it's better to have it and not need it than to need it and not have it.

### The basics: a demo

A throwaway file, `src/demo.ts`, for people who've never used TypeScript (skip it if you have).

| Code | Type | Then |
|---|---|---|
| `let message: string = 'hello'` | `string` (explicit) | `message = '1'` ✓ · `message = 1` ✗ |
| `let message: string \| number = 'hello'` | `string \| number` (a **union**) | `message = 1` ✓ · `message = true` ✗ |
| `let isComplete = false` | `boolean` (**inferred**) | `isComplete = 1` ✗ `Type 'number' is not assignable to type 'boolean'.` |

You don't have to write every type: TypeScript **infers** it from the value. Write it when you want something else, like a union.

```ts
// src/demo.ts: a tiny to-do app
type Todo = {                  // or interface Todo { … }: the same thing, without the "="
  id: number;
  title: string;
  completed: boolean;          // completed?: boolean would make it optional
};

let todos: Todo[] = [];

function addTodo(title: string): Todo {      // a typed parameter and a return type
  const newTodo: Todo = {
    id: todos.length + 1,
    title,
    completed: false,
  };
  todos.push(newTodo);                       // IntelliSense knows todos is an array
  return newTodo;
}

function toggleTodo(id: number): void {      // void: returns nothing
  const todo = todos.find((todo) => todo.id === id);   // Todo | undefined
  if (todo) {
    todo.completed = !todo.completed;
  }
}

addTodo('Build API');
addTodo('Publish app');
toggleTodo(1);
console.log(todos);
```

What the compiler catches along the way:

| Mistake | Error |
|---|---|
| `addTodo` says `: Todo` but has no `return` yet | `A function whose declared type is neither 'undefined', 'void', nor 'any' must return a value.` |
| `const newTodo: Todo = {}` | `Type '{}' is missing the following properties from type 'Todo': id, title, completed` |
| `todo.completed = …` without the `if (todo)` | `'todo' is possibly 'undefined'.` (`find()` may find nothing) |
| `addTodo(1)` | `Argument of type 'number' is not assignable to parameter of type 'string'.` |

- The return type also **documents** the function: anyone reading it knows what it returns.
- **Semicolons** are optional: TypeScript doesn't care. The instructor adds them out of habit (C#).
- **`type` or `interface`?** You use them the same way. The instructor prefers `type`.

### Compile & run

TypeScript has to be **compiled to JavaScript** before it runs:

```bash
npx tsc src/demo.ts     # → src/demo.js. A type error stops the compile and shows where it is
node src/demo.js        # [ { id: 1, title: 'Build API', completed: true }, { id: 2, title: 'Publish app', completed: false } ]
```

`demo.js` has **no type information** left, and a "bad" todo written in it gets no complaint: JavaScript has no compiler to stop you. Delete both files after the demo.

> **src/client:** TypeScript **6.0** refuses `npx tsc src/demo.ts` inside `client/`: **TS5112** `tsconfig.json is present but will not be loaded if files are specified on commandline. Use '--ignoreConfig' to skip this error.` Run **`npx tsc src/demo.ts --ignoreConfig`**.

---

## 10. Using Types in the Project

`any` gives **no type safety, no IntelliSense, no autocompletion**: none of TypeScript's benefits. So the product and the paginated response get real types, in **`shared/models/`**:

```ts
// src/app/shared/models/products.ts
export type Product = {
  id: number;
  name: string;
  description: string;
  price: number;             // TypeScript has no decimal type
  pictureUrl: string;
  type: string;
  brand: string;
  quantityInStock: number;
};
```

```ts
// src/app/shared/models/pagination.ts
export type Pagination<T> = {   // generic: T is the type of the items
  pageIndex: number;
  pageSize: number;
  count: number;
  data: T[];                   // a paginated response always holds a list
};
```

- **Names & casing:** TypeScript properties are **camelCase**, and so is the API's JSON. The names must **match exactly** so the API's data fits the type.
- `type` or `interface`, semicolons or not: your choice. Format Document neither adds nor removes semicolons.

The app component uses the types:

```ts
// app.component.ts
products: Product[] = [];

ngOnInit(): void {
  this.http.get<Pagination<Product>>(this.baseUrl + 'products').subscribe({
    next: response => this.products = response.data,     // response: Pagination<Product>
    error: error => console.log(error),
    complete: () => console.log('complete'),
  });
}
```

- `response.` now suggests `count`, `data`, `pageIndex` and `pageSize`, and `product.` in the template suggests the `Product` properties.
- A property that doesn't exist is an error **as you type**, in the class and in the template. In JavaScript you'd only find out in the browser.

> **Warning:** a type is a promise **you** make about the JSON: nothing checks the response at runtime. A misspelled property (`pictureURL` instead of `pictureUrl`) compiles fine, and its value is `undefined` in the browser. Copy the names from the API's response.

> **src/client:** both models are **interfaces** (`export interface Product { … }`), which work the same. `tsconfig.json` has no `"strict": true` and no `"strictTemplates": true`: both are on by default now (TypeScript 6, Angular 22), so the project is in strict mode like the course's.

---

## 11. Committing the Section

The header, the HTTP request and the types are done. In **Source Control**, stage all the changes (most of them are the images), commit them as **"End of section 8"**, and sync with GitHub.

> **Tip:** git doesn't track **empty folders**: `core/` and `features/` won't be in the commit until there's a file in them.

> **src/client:** before "stage all", check that `/ssl` is in `.gitignore` ([Section 7](EC_S07.md#10-committing-the-section)), or the certificate's private key goes into the commit.

---

## 12. Zoneless Change Detection

In [Section 7](EC_S07.md#5-back-to-zonejs-the-courses-setup) the course turned **zone.js** back on (`provideZoneChangeDetection` in `app.config.ts`, plus the `zone.js` package), so the code written before Angular 21 keeps working. This lecture shows what that choice means.

| | zone.js | Zoneless |
|---|---|---|
| How Angular knows something changed | zone.js watches **browser events** (clicks, timers, HTTP responses…) | Angular's **own APIs** (signals…) tell it. No zone.js, no browser events |
| When | the default up to Angular 20 | added in **Angular 20**, the **default since 21** |
| A plain property set in `subscribe` | shown: zone.js sees the response and change detection runs | **not shown**: nothing tells Angular it changed |
| Efficiency | works fine, but less efficient | **fine-grained**: more efficient |

### The demo

Comment out `provideZoneChangeDetection(...)` (the same as removing zone.js) and the app is **zoneless**: the product list **stays empty**. `products` is a plain class property, with nothing reactive about it.

The zoneless fix is a **signal**:

```ts
// app.component.ts
products = signal<Product[]>([]);                // a signal of Product[], starting empty

ngOnInit(): void {
  this.http.get<Pagination<Product>>(this.baseUrl + 'products').subscribe({
    next: response => this.products.set(response.data),   // write: .set()
    error: error => console.log(error),
    complete: () => console.log('complete'),
  });
}
```

```html
<!-- app.component.html: you read a signal by calling it -->
@for (product of products(); track product.id) {
  <li>{{ product.name }}</li>
}
```

- Without the `()`, the template gets the signal, not the list: `Type 'WritableSignal<Product[]>' must have a '[Symbol.iterator]()' method that returns an iterator.`
- With the signal, the list is back, without zone.js: when the signal changes, Angular updates the page.

**The course stays on zone.js** (changing every lesson would be a massive update). If you'd rather go zoneless, it's "quite a simple, straightforward change" in most cases: make the class properties the template shows **signals**, and update them with `.set()`.

> **src/client:** zoneless from the start, so `App` already uses a signal (`productList`). And Angular 22 goes one step further: components are **OnPush by default** (`ChangeDetectionStrategy.Default` became `Eager`, and `Default` is deprecated). An OnPush component is only refreshed when a signal its template reads changes, an input changes, or an event bound in its template fires. So on Angular 22, a plain property set in `subscribe` isn't shown **even with zone.js**, unless the component sets `changeDetection: ChangeDetectionStrategy.Eager`. Signals work in every setup.

---

## 13. Section Recap & FAQ

- **Done:** `HttpClient` gets the products from the API, and the app has its first component (the header).
- You've seen the basics of **observables** and **TypeScript**.
- **Observables** used to be everywhere in Angular: whenever one part of the app had to react to a state change in another (a component reacting to a service, say). Modern Angular has an alternative (signals, later in the course), but HTTP requests still return observables, even though this app won't use their real power.

| FAQ | Answer |
|---|---|
| Can I use another CSS framework instead of Angular Material and Tailwind? | "Only with incredible difficulty": they're heavily integrated into the app. Any Angular-compatible library *can* work, but the course had to pick one and stick with it. The previous version used **ngx-bootstrap** (Valor Software), which was slow to support new Angular versions (sometimes months), and that caused students all sorts of problems. **Angular Material** is made by the Angular team and released with Angular, so it's always compatible. **Tailwind** has no Angular dependency, so the question doesn't apply |
| Is the app responsive? | **No.** Tailwind is mobile-first, so it wouldn't be a huge step, but the number of utility classes would grow a lot, and it's not a web design course |

- **Rule of thumb:** a package that **depends on Angular** may or may not be updated with each Angular version.
- **Next:** building the **shop's user interface**.

> **src/client:** a responsive (mobile-first) layout is one of my additions: the header already switches to a menu panel below `xl`.

---

## 14. Cheat Sheet

```bash
# components (inside client/)
ng help                                # every CLI command
ng generate --help                     # every schematic (component, service, guard, interceptor, pipe…)
ng g c layout/header --dry-run         # list the files it would create, write nothing
ng g c layout/header --skip-tests      # no .spec.ts

# the API must be running
dotnet watch                           # in the API project

# the TypeScript demo
npx tsc src/demo.ts                    # → src/demo.js (TypeScript 6: add --ignoreConfig)
node src/demo.js
```

```json
// angular.json → projects.client.schematics (the course's file names on Angular 20+)
"@schematics/angular:component": { "type": "component" },   // header.component.ts + HeaderComponent
"@schematics/angular:service": { "type": "service" },       // shop.service.ts + ShopService
// + "skipTests": true instead of --skip-tests · guards, interceptors, pipes: "typeSeparator": "."

// VS Code settings.json
"explorer.compactFolders": false,
"css.lint.unknownAtRules": "ignore"    // or "files.associations": { "*.css": "tailwindcss" }
```

```ts
// app.config.ts
providers: [provideZoneChangeDetection({ eventCoalescing: true }), provideRouter(routes), provideHttpClient()]

// app.component.ts
export class AppComponent implements OnInit {
  baseUrl = 'https://localhost:5001/api/';
  private http = inject(HttpClient);            // or constructor(private http: HttpClient) {}
  products: Product[] = [];                     // zoneless: products = signal<Product[]>([])

  ngOnInit(): void {
    this.http.get<Pagination<Product>>(this.baseUrl + 'products').subscribe({
      next: response => this.products = response.data,   // zoneless: this.products.set(response.data)
      error: error => console.log(error),
      complete: () => console.log('complete'),
    });
  }
}

// header.component.ts: Material is imported by hand
imports: [MatIcon, MatButton, MatBadge]         // from @angular/material/icon, /button, /badge

// shared/models/products.ts & pagination.ts
export type Product = { id: number; name: string; description: string; price: number;
  pictureUrl: string; type: string; brand: string; quantityInStock: number };
export type Pagination<T> = { pageIndex: number; pageSize: number; count: number; data: T[] };
```

```scss
// material-theme.scss (Angular Material 21+)
:root {
  @include mat.button-overrides((filled-container-shape: 6px, outlined-container-shape: 6px));
  @include mat.badge-overrides((background-color: blue));
}
```

```css
/* header.component.css */
.custom-badge .mat-badge-content { width: 24px; height: 24px; font-size: 14px; line-height: 24px; }
.custom-badge .mat-icon { font-size: 32px; width: 32px; height: 32px; }

/* styles.css */
.container { @apply mx-auto px-6; }
```

```html
<!-- the header -->
<header class="shadow-md p-3 w-full">
  <div class="flex items-center justify-between max-w-screen-2xl mx-auto">…</div>
</header>
<a matBadge="5" matBadgeSize="large" class="custom-badge mt-2 mr-2"><mat-icon>shopping_cart</mat-icon></a>
<button mat-stroked-button>Login</button>

<!-- the list (zoneless: products()) -->
@for (product of products; track product.id) { <li>{{ product.name }}</li> }
```

```
Folders      core/ services, guards, interceptors · shared/ components, directives, models
             features/ shop, cart, checkout… · layout/ header, footer
Components   class + @Component, template, stylesheet · selector app-… (the prefix in angular.json)
             standalone: a component used in a template goes in the parent's imports
v20+ names   header.ts / Header · course: header.component.ts / HeaderComponent ("type" in angular.json)
Material     no IntelliSense, no auto-import: import MatBadge, MatIcon, MatButton by hand
             <mat-icon> not imported → NG8001 · matBadge / mat-stroked-button not imported → silently nothing
Theming      Material 20+: mat.<component>-overrides((token: value)) → CSS variables · 21+: material-theme.scss
             M3 badge = the error color (red) · mat-stroked-button = outlined → outlined-container-shape
public/      static files, served from / (public/images/logo.png → /images/logo.png) · 404 → restart ng serve
Tailwind     flex = a row (flex-col = a column) · items-center = vertical · justify-between = space between
             gap-* only on flex/grid · align-middle = vertical-align (no effect on flex items)
             container = width 100% + a max-width per breakpoint (no centering, no padding)
             v4 borders = currentColor (v3: gray-200) → shadow-md for a softer line
HTTP         provideHttpClient() · inject(HttpClient) · the request goes in ngOnInit, not the constructor
             get<T>() → Observable<T> · nothing happens until subscribe({ next, error, complete })
             HTTP observables complete on their own → no unsubscribe
Observables  async values over time · lazy · cancellable · RxJS operators (map, filter…) in pipe()
             vs a promise: one value, .then(), hard to cancel
TypeScript   superset of JS · type at the top, inference does the rest · union string | number
             optional prop?: · return types (void) · find() → T | undefined · tsc → .js (no types left)
Types        type ≈ interface · generics: Pagination<T> · camelCase names = the JSON's · no runtime check
Zoneless     plain property + no zone.js → no update · signal: read products(), write .set()
             Angular 22: OnPush by default → plain properties don't refresh, even with zone.js
Git          "End of section 8" · empty folders aren't committed
```

**Summary:** the app gets its folder structure (`core/`, `shared/`, `features/`, `layout/`) and its first component, a header generated with `ng g c layout/header --skip-tests` (on Angular 20+, `"type": "component"` in `angular.json` gives the course's `header.component.ts` names) and shown through its selector `<app-header>` plus the parent's `imports`. The header is a Tailwind flex row (`flex items-center justify-between`) with the logo from `public/images`, three nav links and Angular Material's badge, icon and stroked buttons, imported by hand (`MatBadge`, `MatIcon`, `MatButton`). Plain CSS sizes the badge, Material 20+ overrides in `material-theme.scss` give 6px buttons and a blue badge, and `shadow-md` softens the line under the header. `provideHttpClient()` makes `HttpClient` injectable (`inject(HttpClient)`). In `ngOnInit`, `get()` returns an observable that does nothing until you `subscribe({ next, error, complete })`, and HTTP observables complete on their own. Observables are async streams (lazy, cancellable, with RxJS operators in `pipe()`), more powerful than promises. TypeScript catches mistakes while you type: the `Product` type and the generic `Pagination<T>` replace `any`, which brings IntelliSense to the class and the template. Zoneless, a plain property doesn't update the page, so it becomes a signal (`signal<Product[]>([])`, `.set()`, `products()`). The course keeps zone.js.
