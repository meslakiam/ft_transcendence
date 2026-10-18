# E-commerce Section 07 — Setting up the Angular Project (Quick Revision)

> Lectures 57–63 · the client app (`client/`) of the **Skinet** shop, next to the .NET API · the section was recorded on **Angular 18**, and lectures 58–59 were re-recorded for **Angular 21**. My project, [src/client/](../../../src/client/), is on **Angular 22.2**, so everything it does differently is in a **src/client:** note.

**This part:** the client side starts here. You install **Node.js** and the **Angular CLI**, create the project with **`ng new client`** (Tailwind CSS, no SSR, no AI tools) and run it with **`ng serve`**. Then you go through the project files: `index.html` with its `<app-root>`, the root component, `main.ts` and `app.config.ts`. The course renames the files back to the old naming (`app.component.ts`, class `AppComponent`) and puts back **zone.js** change detection, so the Angular 21 project matches the Angular 18 code in the rest of the course. After that you run the dev server over **HTTPS** with a **mkcert** certificate (Stripe needs it later), add **Angular Material** (`ng add @angular/material`: components plus a theme in `material-theme.scss`) next to **Tailwind CSS** (utility classes), and set up VS Code: the Angular Language Service, Tailwind CSS IntelliSense, linked editing and auto-closing brackets.

---

## Table of Contents

1. [What This Section Sets Up](#1-what-this-section-sets-up)
2. [Node.js & the Angular CLI](#2-nodejs--the-angular-cli)
3. [Creating & Running the Project](#3-creating--running-the-project)
4. [The Project Files](#4-the-project-files)
5. [Back to zone.js (the Course's Setup)](#5-back-to-zonejs-the-courses-setup)
6. [Running Angular over HTTPS with mkcert](#6-running-angular-over-https-with-mkcert)
7. [Tailwind CSS: the Styling Tweaks](#7-tailwind-css-the-styling-tweaks)
8. [Angular Material: the Components](#8-angular-material-the-components)
9. [VS Code Setup](#9-vs-code-setup)
10. [Committing the Section](#10-committing-the-section)
11. [Section Recap](#11-section-recap)
12. [Cheat Sheet](#12-cheat-sheet)

---

## 1. What This Section Sets Up

| Piece | Why |
|---|---|
| **Node.js** + **Angular CLI** | the CLI creates the project (`ng new`) and runs the Angular **dev server** (`ng serve`), and it needs Node.js to run |
| **VS Code** extensions & settings | code help for Angular templates and Tailwind classes (what the C# Dev Kit does for C#) |
| **HTTPS** in development | the app takes **card payments** with **Stripe**, and Stripe's client package complains about plain HTTP, even on `localhost`. The API already runs on HTTPS, and the published app will too |
| **Angular Material** | a component library with ready-made **buttons, tables, cards**, form fields, date pickers… a big head start |
| **Tailwind CSS** | utility classes for the **individual styling tweaks**, much quicker than writing CSS by hand |

**The goal:** a working Angular app running on HTTPS, built with **standalone components**.

- **Standalone components:** Angular used to be **modular**: every feature lived inside an `NgModule`. Angular moved away from that, and new apps use **standalone components**. Each component stands on its own and imports what it uses, with no module behind it.
- **Release schedule:** a **major** version every **6 months** (it can contain breaking changes), **1–3 minor** releases per major, and a **patch** almost every week.
- **Future-proofing:** to avoid breaking on new Angular versions, the course uses **no third-party package that depends on a specific Angular version**, except **Angular Material**, which the Angular team releases together with Angular. The course should therefore keep working on Angular 19, 20, 21…
- **IDE:** the instructor normally uses Rider for C# and WebStorm for Angular, but the course uses **VS Code** (free, lightweight, popular). The full Visual Studio wasn't a good Angular experience, so you can use VS Code just for the Angular part.

---

## 2. Node.js & the Angular CLI

**Node.js** = the JavaScript runtime the **Angular dev server** runs in. It comes with **npm** (Node Package Manager), which installs the packages into the project. You don't install **TypeScript** and **RxJS** yourself: they come with the Angular project template.

Your Node.js version has to match what Angular needs (see the version compatibility page on `angular.dev`):

| Angular | Node.js |
|---|---|
| 21 (released 19 Nov 2025) | ^20.19, ^22.12 or ^24 |

> **src/client:** Angular CLI **22.2** needs Node.js **^22.22.3**, **^24.15.0** or **>=26.0.0**.

> **Tip:** use **nvm** (Node Version Manager) to switch Node.js versions from the command line instead of reinstalling Node every time, since some projects need older or newer versions. The quick way is to download the installer from `nodejs.org` (the LTS was 22.17 at the time of recording).

```bash
npm install -g @angular/cli       # the latest CLI, installed globally
npm install -g @angular/cli@21    # or a specific major version
node --version                    # v22.17.x
npm --version                     # 10.9.2
ng version                        # Angular CLI: 21.0.4
```

---

## 3. Creating & Running the Project

Run this in the **solution folder**, next to the .NET projects:

```bash
ng new client       # keep the name simple: client
```

| Question | Answer | Why |
|---|---|---|
| Stylesheet format | **Tailwind CSS** (new in v21) | Tailwind comes installed **and configured**, which is a pain to do by hand |
| Server-side rendering (SSR)? | **No** | it's a **client-side** app. The server side is the .NET API |
| AI tools? | **None** | up to you. AI helps once you know the code, but not much while you're learning |

It takes a minute or two. Then `client/` sits next to the .NET projects. In VS Code, the **Solution Explorer** only shows the .NET side, so use the **File Explorer** view to see the client.

```bash
cd client
ng serve            # → http://localhost:4200 (the default Angular page)
```

---

## 4. The Project Files

### `index.html`: the single page

It's a **single-page application (SPA)**: one HTML page loads the JavaScript, and everything after that happens in the browser. `index.html` looks like normal HTML except for one element:

```html
<head>
  <title>Client</title>     <!-- the browser tab's text: change it whenever you want -->
</head>
<body>
  <app-root></app-root>     <!-- the Angular app is rendered in here -->
</body>
```

### The root component

`<app-root>` is a **component** in `src/app/`. **Angular 20**'s new style guide dropped the `.component` part of the file names, so a v20+ project has `app.ts` with a class `App`. The course was written with the **old** naming, so the instructor renames the files (and recommends you do the same):

| v20+ name | Course name |
|---|---|
| `app.ts`, `export class App` | `app.component.ts`, `export class AppComponent` |
| `app.html` | `app.component.html` |
| `app.css` | `app.component.css` |

Then update the paths in the decorator, and the import in `main.ts`:

```ts
// src/app/app.component.ts
@Component({
  selector: 'app-root',                    // ← the <app-root> in index.html
  imports: [],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent {
  protected readonly title = signal('client');
}
```

> **Tip:** the lecture mentions tweaking the **schematics** so the CLI generates the old names, but doesn't show the change. This setting in `angular.json` (under `projects.client`) does it: `"schematics": { "@schematics/angular:component": { "type": "component" } }`. After that, `ng g c product` creates `product.component.ts` with class `ProductComponent`. For a single command, use `ng g c product --type=component`.

> **src/client:** I kept the **v22 names** (`app.ts`, class `App`, `app.html`, `app.css`).

- **All components are standalone.** Components used to need `standalone: true`, but it's been the **default since v19**. Components written for v18 still have the line, and it doesn't hurt.

### `main.ts` and `app.config.ts`

```ts
// src/main.ts: start the app with the ROOT component (the top of the component tree)
bootstrapApplication(AppComponent, appConfig).catch((err) => console.error(err));
```

`appConfig` (in `src/app/app.config.ts`) holds the **app-wide configuration**: the `providers` (`provideRouter(routes)`, …).

### `protected`, `private` and signals

```ts
protected readonly title = signal('client');
```

| Keyword | Meaning |
|---|---|
| `protected` | available in the class, in its **subclasses** and in the **template** |
| `private` | only inside the class, so the **template can't use it** |
| `readonly` | the property can't be reassigned (the signal's value can still change with `.set()`) |
| `signal('client')` | a **signal**. You **read** it with parentheses: `title()` |

The instructor deletes the whole default template and writes:

```html
<!-- app.component.html -->
<h2>Welcome to {{ title() }}</h2>
```

> **Warning:** once the template no longer uses `<router-outlet>`, you get **"RouterOutlet is not used within the template"**. It's only a warning. Routing comes later, so just remove the import.

---

## 5. Back to zone.js (the Course's Setup)

**Change detection** = Angular updating the template when the component's data changes.

- Until v20, Angular relied on **zone.js**: it notices that *something* happened (an event, a timer, an HTTP response), and then Angular checks the component and its template. That's not efficient, because it works on the whole class/template.
- Angular now has its own change detection, which relies on **signals**. Since **v21**, projects are **zoneless by default**, which is why the template uses `title()`.
- That's a **breaking change**: code that relies on zone.js stops updating the screen when zone.js isn't there.

The rest of the course was written with zone.js and plain properties, so the instructor turns zone.js back on:

```ts
// 1. src/app/app.config.ts
providers: [
  provideZoneChangeDetection({ eventCoalescing: true }),   // how Angular always worked before v21
  provideRouter(routes),
],
```

```bash
# 2. install zone.js INSIDE client/ (the Angular app), not at the solution level
cd client
npm install zone.js       # → "zone.js" in package.json's dependencies
```

```ts
// 3. load it: the lecture writes import 'zone.js' (in quotes) in "this file", without naming it.
//    src/main.ts is the usual place; v18–v20 projects had "polyfills": ["zone.js"] in angular.json instead
import 'zone.js';
```

```ts
// 4. a plain property instead of a signal…
title = 'client';
```

```html
<!-- …so no parentheses in the template -->
<h2>Welcome to {{ title }}</h2>
```

| | v21+ default (zoneless) | The course (zone.js) |
|---|---|---|
| `package.json` | no `zone.js` | `zone.js` |
| `app.config.ts` | no zone provider | `provideZoneChangeDetection(...)` |
| The title | `title = signal('client')`, `{{ title() }}` | `title = 'client'`, `{{ title }}` |

> **src/client:** I **stayed zoneless**: no `zone.js`, and `title = signal('skinet')`. Watch out in the next sections: whenever the course sets a **plain property inside an async callback** (e.g. in an HTTP `subscribe`), a zoneless app **won't update the template** (until something else triggers change detection). Make that property a **signal** and call `.set()`, or add zone.js as shown above.

---

## 6. Running Angular over HTTPS with mkcert

Browsers really don't like **self-signed certificates**, and you won't buy a certificate and a domain just for development. The way out is **mkcert** (`github.com/FiloSottile/mkcert`), a zero-config tool that creates a **local certificate authority (CA)**, adds it to your system's **trust store**, and then signs certificates that your system (and therefore the browser) trusts.

### Install mkcert (once per computer)

| OS | How |
|---|---|
| macOS | `brew install mkcert` |
| Linux | follow the README: install `certutil` (`sudo apt install libnss3-tools`), then Homebrew or the prebuilt binary |
| Windows | **Chocolatey**: `choco install mkcert` (the easiest), or **Scoop**: `scoop bucket add extras` + `scoop install mkcert` |

### Create the certificate

```bash
mkcert -install        # once: installs the local CA in the system trust store (asks for your password, maybe several times)
cd client
mkdir ssl
cd ssl
mkcert localhost       # spell localhost correctly! → localhost.pem + localhost-key.pem
cd ..
```

The certificate is valid for a couple of years, and you can generate a new one at any time.

### Tell Angular to use it: `angular.json`

In the **`serve`** section, under `builder`, add the `options`:

```json
"serve": {
  "builder": "@angular/build:dev-server",
  "options": {
    "ssl": true,
    "sslCert": "ssl/localhost.pem",
    "sslKey": "ssl/localhost-key.pem"
  },
  "configurations": { ... }
}
```

The paths are relative to `client/` and must match where you created the two files. Stop and restart **`ng serve`**, and the app runs on **`https://localhost:4200`**. The browser says the connection is secure and the certificate is valid.

> **If mkcert won't install:** re-read the docs carefully and try another option (e.g. Scoop if Chocolatey failed). If your computer's security (a work computer, for example) doesn't let you install it, run the app over **HTTP**. Stripe will show warnings later, but it should still work.

> **src/client:** my certificate comes from **openssl** (`gen-secrets.sh`) instead of mkcert, so `angular.json` points to `./ssl/localhost.crt` and `./ssl/localhost.key`. No trusted CA signed it, so the browser warns ("Your connection is not private") until you accept or trust it. `"ssl": true` **without** `sslCert`/`sslKey` also works: the dev server then makes its own self-signed certificate, with the same warning.

---

## 7. Tailwind CSS: the Styling Tweaks

`ng new` with the Tailwind option already set everything up (Tailwind v4: `@import 'tailwindcss';` in `src/styles.css` and a `.postcssrc.json`). Tailwind's base styles (**Preflight**) reset the browser defaults. That's why the font changed slightly and why `<h1>` and `<h2>` look **exactly the same**. Typography now comes from **utility classes**, not from the semantic tags:

```html
<h2 class="text-3xl font-bold underline">Welcome to {{ title }}</h2>
```

| Class | CSS |
|---|---|
| `text-3xl` | `font-size: 1.875rem` (30px), `line-height: 2.25rem` |
| `font-bold` | `font-weight: 700` |
| `underline` | `text-decoration-line: underline` |
| `bg-red-800` | a dark red background (Tailwind's color scale goes from `50` to `950`) |

The instructor also changes the title from `'client'` to **`'Skinet'`**, the name of the app.

> **src/client:** I style the `h2` in the **component stylesheet** with `@apply`. With Tailwind v4, a component stylesheet needs **`@reference "tailwindcss";`** at the top, because it's compiled on its own and doesn't see the global `@import`:
> ```css
> @reference "tailwindcss";
> h2 { @apply text-center p-6 text-3xl font-bold; }
> ```

---

## 8. Angular Material: the Components

**Tailwind** = the **styling**. **Angular Material** = the **functionality**: ready-made components from the Angular team, such as buttons (with animations), cards, form fields, date pickers, button toggles and tables. Material is released **together with Angular** (Material 21 was out on the same day as Angular 21), so its `ng add` schematic works well. Schematics of third-party packages can be "a bit funny".

```bash
# inside client/
ng add @angular/material
#   Would you like to proceed? → Yes
#   Choose a prebuilt color palette → Azure/Blue (the first one), changeable later
```

| What `ng add` changes | |
|---|---|
| `package.json` | adds `@angular/material` and `@angular/cdk` |
| `angular.json` | adds the theme file to the build's `styles` |
| `index.html` | adds Google Fonts links: **Roboto** and the **Material Symbols** icons (Tailwind overrides the font anyway) |
| `src/material-theme.scss` | **new since v21**: the theme. Earlier versions didn't generate this file |

```scss
// src/material-theme.scss
@use '@angular/material' as mat;

html {
  @include mat.theme((
    color: (primary: mat.$azure-palette, tertiary: mat.$blue-palette),
    typography: Roboto,
    density: 0,
  ));
}
```

- Material's theming uses **Sass** (SCSS): `@use`, **mixins** (`@include mat.theme(...)`), which plain CSS doesn't have. So you have **two styling systems** side by side, and they work fine together:
  - **override Material component styles** → `material-theme.scss`;
  - **every other global style** → `styles.css` (the file with `@import 'tailwindcss';`).
- The Material components aren't used yet. Later the course uses most of them ("almost a kitchen-sink approach").

> **src/client:** `"styles": ["src/material-theme.scss", "src/styles.css"]` in `angular.json`.

---

## 9. VS Code Setup

### Extensions

| Extension | What it gives you |
|---|---|
| **Angular Language Service** (`angular.ng-template`) | completions, error messages, quick info and go to definition **in templates**: "the C# Dev Kit for Angular". Hovering `title` shows `(property) AppComponent.title: string`, and a typo gets underlined in the HTML |
| **Tailwind CSS IntelliSense** (`bradlc.vscode-tailwindcss`) | **hover** a class → the CSS it applies. Inside `class="…"`, start typing (or press space) → **autocomplete** of all the classes, with color previews (`bg-…`) |

### Settings

| Setting | Value | Why |
|---|---|---|
| **Linked Editing** (`editor.linkedEditing`) | `true` | change `<h1>` to `<h2>` and the closing tag changes too. It's off by default, and this used to need an extension |
| **Auto Closing Brackets** (`editor.autoClosingBrackets`) | `"always"` (default: `"languageDefined"`) | typing `{{` in an HTML template adds the closing `}}`. This doesn't come from the Angular extension, and `languageDefined` doesn't do it in HTML |

```json
// settings.json
{
  "editor.linkedEditing": true,
  "editor.autoClosingBrackets": "always"
}
```

> **Don't expect perfection** from the Angular Language Service: **auto-imports** work maybe 50–70% of the time (the instructor finds WebStorm the closest to perfect). When a component doesn't work, check its `imports` array yourself.

---

## 10. Committing the Section

The Angular project comes with its **own `.gitignore`** (in `client/`). Most importantly it excludes **`node_modules/`**, which is huge and can be recreated at any time with **`npm install`**. Stage the changes, commit them as **"End of section 7"**, and sync with GitHub.

> **src/client:** `ssl/` (with the private key) **isn't** in `.gitignore`. Add `/ssl` there so the key doesn't get committed. Everyone generates their own certificate.

---

## 11. Section Recap

- The **Angular CLI** is installed, and you use it to **create** and **run** projects.
- **VS Code** is set up for Angular (and the Language Service is helpful, though not perfect).
- The app runs on **HTTPS**. Some students can't install mkcert (often on locked-down work computers), and **HTTP** is fine: Stripe will warn, but it should work.
- **Angular Material** and **Tailwind CSS** are installed, and the course uses both a lot.
- **Next:** Angular basics, and getting the app to **consume data from the API**.

---

## 12. Cheat Sheet

```bash
# Node.js & the CLI
node --version                       # Angular 21: ^20.19/^22.12/^24 · CLI 22.2: ^22.22.3/^24.15.0/>=26
npm install -g @angular/cli          # or @angular/cli@21 for a specific major
ng version

# the project (in the solution folder)
ng new client                        # stylesheet → Tailwind CSS · SSR → No · AI → None
cd client
ng serve                             # http://localhost:4200 (https:// once ssl is set up)

# back to zone.js (the course's setup), inside client/
npm install zone.js                  # + provideZoneChangeDetection() + import 'zone.js'

# HTTPS
mkcert -install                      # once per computer: the local CA → the trust store
mkdir ssl && cd ssl && mkcert localhost && cd ..   # → ssl/localhost.pem + ssl/localhost-key.pem

# Angular Material
ng add @angular/material             # Yes · Azure/Blue → material-theme.scss + fonts in index.html
```

```json
// angular.json → projects.client.architect.serve
"options": { "ssl": true, "sslCert": "ssl/localhost.pem", "sslKey": "ssl/localhost-key.pem" }

// angular.json → projects.client: generate the old file names (product.component.ts + ProductComponent)
"schematics": { "@schematics/angular:component": { "type": "component" } }

// VS Code settings.json
{ "editor.linkedEditing": true, "editor.autoClosingBrackets": "always" }
```

```ts
// src/app/app.config.ts (the course's zone.js setup)
providers: [provideZoneChangeDetection({ eventCoalescing: true }), provideRouter(routes)]

// src/main.ts
import 'zone.js';                    // or "polyfills": ["zone.js"] in angular.json
bootstrapApplication(AppComponent, appConfig).catch((err) => console.error(err));

// src/app/app.component.ts
title = 'Skinet';                    // course: plain property → {{ title }}
title = signal('Skinet');            // v21+ default: signal → {{ title() }}
```

```
Files        index.html       the single page · <app-root></app-root> · <title> = the tab's text
             main.ts          bootstrapApplication(root component, appConfig)
             app.config.ts    app-wide providers (router, zone change detection, …)
             styles.css       global styles + @import 'tailwindcss';
             material-theme.scss   Material theme (Sass: @use, mixins) + Material overrides
Naming       v20+  app.ts / App · course  app.component.ts / AppComponent (rename + fix the paths)
Standalone   every component (default since v19: no standalone: true needed) · no NgModules
Access       protected → class, subclasses, template · private → class only (not the template)
zone.js      v21+ = zoneless (signals) by default · the course turns zone.js back on
             zoneless + plain property set in an async callback → the template doesn't update
HTTPS        Stripe needs it · mkcert = locally trusted certificates · fallback: plain HTTP
Styling      Tailwind = utility classes (Preflight: h1 = h2) · Material = ready-made components
VS Code      Angular Language Service · Tailwind CSS IntelliSense
             editor.linkedEditing: true · editor.autoClosingBrackets: "always"
Git          client/.gitignore excludes node_modules/ (npm install recreates it)
```

**Summary:** the client is an Angular SPA created with the **Angular CLI** (`npm install -g @angular/cli`, which needs a matching **Node.js** version) using `ng new client` (Tailwind CSS, no SSR, no AI tools), and you run it with `ng serve`. `index.html` holds `<app-root>`, which `main.ts` fills by bootstrapping the root component with `appConfig`. All components are **standalone**. The course renames the v20+ files back to `app.component.*`/`AppComponent` and turns **zone.js** back on (`provideZoneChangeDetection`, `npm install zone.js`, a plain `title` property), because v21+ projects are zoneless and rely on signals. The dev server runs on **HTTPS** with a **mkcert** certificate (`ssl`, `sslCert`, `sslKey` in `angular.json`'s `serve` options), because Stripe complains about HTTP. **Tailwind** handles the styling with utility classes, and **Angular Material** (`ng add @angular/material`, theme in `material-theme.scss`) provides the components. The **Angular Language Service** and **Tailwind CSS IntelliSense** extensions, plus linked editing and `autoClosingBrackets: "always"`, finish the VS Code setup.
