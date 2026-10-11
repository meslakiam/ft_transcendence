# Angular Section 01 — Getting Started (Quick Revision)


**The section:** what **Angular** is: a **frontend JavaScript framework** (a collection of packages and rules for building highly interactive web user interfaces) **plus a collection of tools** (the **Angular CLI**, debugging tools, editor plugins). Why use it: for complex apps, it lets you write **declarative** code (you describe the UI states, Angular updates the DOM), split the UI into **components**, use **object-oriented** ideas like classes and **dependency injection**, and write **TypeScript**. Angular is **stable but keeps evolving**: a new major version every ~6 months, always **backward-compatible** (v14 brought standalone components, v16 signals). Then the setup: Angular code doesn't run in the browser as it is, so you install **Node.js** and the **Angular CLI** (`npm install -g @angular/cli`), create a project with **`ng new`**, open it in **VS Code** with the **Angular Language Service** extension, and preview it with **`npm start`**: a development server at `http://localhost:4200/` that reloads the page every time you save.

---

## Table of Contents

1. [What Is Angular?](#1-what-is-angular)
2. [Why Would You Use Angular?](#2-why-would-you-use-angular)
3. [Angular's Evolution & Stability](#3-angulars-evolution--stability)
4. [Creating a New Angular Project](#4-creating-a-new-angular-project)
5. [Editor Setup (VS Code)](#5-editor-setup-vs-code)
6. [Running the Project: the Development Server](#6-running-the-project-the-development-server)
7. [Cheat Sheet](#7-cheat-sheet)

---

## 1. What Is Angular?

Angular is actually **two things**:

1. First and most importantly, a **frontend JavaScript framework**: a collection of **packages** and **rules** you follow when you use it. It helps you build advanced, feature-rich and **highly interactive web user interfaces**, and makes that **simpler and easier** than with just JavaScript (no framework).
2. A **collection of tools & features** that come together with the framework, for example:
   - a **command line interface** (**CLI**) that creates Angular projects and starts **development servers** to preview them;
   - **debugging tools**;
   - **plugins for IDEs and code editors**, for a better development experience.

Framework + tools = a **platform** you can build anything on: from basic, trivial web apps all the way up to complex **enterprise-level** web applications.

---

## 2. Why Would You Use Angular?

Why use a framework like Angular at all, instead of just JavaScript?

- For pretty **trivial** websites and web apps, **you might not need it**.
- Frameworks like Angular **shine as your applications get more complex**: they **simplify building complex, highly interactive web user interfaces**.

Angular gives you many useful features, rules and concepts, but most importantly **four things**:

| # | What | In short |
|---|---|---|
| 1 | **Declarative code** | you describe the UI states, Angular updates the DOM |
| 2 | **Components** | separation of concerns: the UI is split into building blocks |
| 3 | **Object-oriented programming** concepts | classes, dependency injection |
| 4 | **TypeScript** | types catch errors early, during development |

### 2.1 Declarative code instead of imperative code

**Imperative code** is what you write with **vanilla JavaScript** (= "just JavaScript", no framework): **step-by-step instructions** that tell the browser what to do. For example: reach out to some DOM element, check certain conditions, and depending on which condition is met or what happened, change something in the DOM. You have to write all of it down explicitly.

Example (imperative):

```
1) Find DOM element & store in variable
2) Add event listener to element
3) In triggered function: Find another element
4) Set CSS visibility of that element to 0
5) Create a new <p> DOM element
6) Set text content of <p> to "Hello World!"
7) Find element into which the <p> should be inserted
8) Insert <p> element
And so on …
```

**Declarative code** is what you write with Angular: you **define the target UI state(s)** and how they change, and **let Angular do the rest**:

- You write **markup** with **special instructions** that **Angular unlocks**. The browser alone wouldn't understand them: they don't work with vanilla JavaScript.
- You write some **logic** that activates or deactivates those states, for example when certain events occur.
- It's **Angular's job** to figure out **which steps must be taken** to update the visible UI, so the target states are reflected on the screen. You **don't reach out to DOM elements** yourself: Angular does the heavy lifting.

Example (declarative, some tabs):

```
1) Manage "activeTab" state property
2) Depending on "activeTab", show different content
3) Change "activeTab" upon click on tab element
```

### 2.2 Components: separation of concerns

With Angular, you build a lot of **components**:

- **Component** = a **custom HTML element**, you could say: a combination of **markup**, **styling** and **logic**.
- You use components to build the **overall user interface**: you **break** a complex UI **up into simpler parts**, then **compose** them together again.

Why components?

| Modular applications | A better development process |
|---|---|
| Break up complex applications into **simple building blocks** | Assign **different team members** to **different components** |
| Split up **responsibilities & concerns** | **Share** components & logic across the team |
| Build a component **once** and **re-use** it as often as needed | **Reduce dependencies** |

Breaking the UI into simpler building blocks also breaks up **complex problems**: it reduces the complexity of the whole web UI and simplifies development. And since the UI is split into components anyway, it's easy to give different parts of it to different team members.

### 2.3 Object-oriented programming concepts

Angular embraces **some** (not all) **object-oriented programming** (**OOP**) concepts and principles. With features like **classes** and **dependency injection**, it gives you tools that make it a bit easier to build **complex and scalable** web applications.

### 2.4 TypeScript

**Angular uses TypeScript, not vanilla JavaScript**: as an Angular developer, you write **TypeScript code**.

- **TypeScript** = a **JavaScript superset** (an extension of JavaScript): JavaScript with **strict and strong typing** added.
- TypeScript **enforces types**: for example, you **can't easily switch the type of a value**.
- The advantage: **simple errors are easier to catch**, like:
  - working with a value that's **not set yet**;
  - passing the **wrong kind of value** to a function or method.
- **Without TypeScript**, those errors go **undetected** and may only show up **at runtime**, when your app **crashes** or **behaves incorrectly**.
- **With TypeScript**, you catch them **early, during development** → better code quality and fewer errors.

TypeScript is **not an Angular feature**: you can use it on its own. But Angular embraces it, so **all Angular projects use TypeScript**.

### 2.5 Why Angular in particular?

Angular is **highly scalable**, **well maintained**, **innovative** and **"batteries included"**:

- it's **developed & used by Google**;
- improvements, fixes and features are **added continuously**: the framework keeps evolving;
- **backward compatibility & stability** is the **number 1 priority** ([§3](#3-angulars-evolution--stability));
- it's an **all-in-one package**: lots of core features are **built in** (routing, forms, HTTP requests, …). For example, a new project's `package.json` already lists `@angular/router` and `@angular/forms`.

---

## 3. Angular's Evolution & Stability

Angular **keeps evolving and innovating**, but in a very **stable** and **backward-compatible** way. That matters: you don't want to relearn Angular every year or so.

### Angular vs AngularJS

- **Angular 2**, released in **2016**, is the **first version of Angular**.
- It's "Angular **2**" and not "Angular 1" because **Angular 1** is technically a **totally different framework**, now called **AngularJS**. It was created by the same team (or at least some of the same team members), but **Angular 2 was a total rewrite**.

> **Warning!** When you look for help online, check that it's about **Angular** (2 and up), not **AngularJS** (1.x): the code is completely different. AngularJS's npm package is `angular`; Angular's packages are named `@angular/…` (`@angular/core`, `@angular/cli`, …). Official support for AngularJS ended in January 2022.

### A new major version every ~6 months

The Angular team has a **versioning & release policy**: they try to release a **new major version every ~6 months** (two per year).

That does **not** mean that Angular changes every 6 months, or that what you learned is obsolete after 6 months. **The opposite is the case**: Angular has been a **super stable** framework.

- Even though they're labeled **major versions**, these releases **don't break your code** or "change the framework".
- If you learned **Angular 2** today, **most of the code** you'd write would **still work** with the **latest** Angular version.
- The Angular team did change some things over time and added new features, but **always in a backward-compatible way**: what you learned back then is still relevant today.

| Year | Version | What's new |
|---|---|---|
| 2016 | Angular 2 | the first version of Angular |
| 2017 | Angular 4 | version 3 is skipped |
| 2017 | Angular 5 | |
| … | Angular 6 – 13 | |
| 2022 | Angular 14 & 15 | **v14** introduces **standalone components** |
| 2023 | Angular 16 | introduces **signals** |

Version 3 was skipped because the router package (`@angular/router`) was already at version 3 while the other packages were at 2: jumping to 4 gave all the packages the same version number.

> **v22:** the next versions (npm release dates): **17** (Nov 2023), **18** (May 2024), **19** (Nov 2024), **20** (May 2025), **21** (Nov 2025) and **22** (June 2026), the current one. Since **v21**, `ng new` creates **zoneless** projects by default ([§4](#zoneless-vs-zonejs---no-zoneless)).

### Different projects, different versions

Because there are all these versions, **not all teams and companies use the latest one**. Quite a big chunk of them still use **older or even very old Angular versions**, so they don't have access to all the features added over time.

For example, **standalone components** (v14) and **signals** (v16) are two very important features. They were added as **optional** features: not a must, so you could keep writing code as you always did. But in a project that's stuck on an older version, they're **not available**.

> **Tip:** to see which Angular version a project uses, look at `@angular/core` in its `package.json`, or run `ng version` inside the project folder ([§4](#the-cli-inside-a-project)).

---

## 4. Creating a New Angular Project

### Why you need a project setup

To write and run Angular code, you need an **Angular project**. You **can't** just create an empty folder with an HTML file and maybe a JavaScript file, because Angular uses many features that **don't work in the browser out of the box**:

- a certain **non-standard syntax in the HTML** code;
- **TypeScript**, which has to be **converted to JavaScript** first.

So an Angular project comes with **tools** that **compile** your code to code that **does run in the browser**, and **optimize** it along the way.

### The Angular CLI

The Angular team created the **Angular CLI** (Angular **command-line interface**) for this. It's a tool that:

- **simplifies creating** Angular projects, and
- is **used behind the scenes** by those projects whenever you run the **development server** or **build your app for production**, to do those **compilations and optimizations**.

It's a crucial tool you'll work with all the time, though most of the time it runs **behind the scenes, automatically**. You still need to **install** it to create Angular projects and to work on them. Docs: `angular.dev/tools/cli` (installation: the **Local set-up** page).

### Install Node.js (and npm)

The command that installs the Angular CLI needs **Node.js** first:

- **Node.js** = a **JavaScript runtime**: it runs JavaScript **outside the browser**.
- You don't write Node.js code for Angular: **Angular is not a Node.js framework**, it's a **browser-side** framework. But the **Angular CLI needs Node.js** to work.
- You also need **npm**, the **package manager** that comes **together with Node.js**, to run the install command.

Download the **LTS** version from **`nodejs.org`** (the site picks the right installer for your operating system) and go through the installer, accepting the defaults. Node.js and Angular work on Windows, macOS and Linux.

> **v22:** Angular CLI 22.2 needs Node.js **^22.22.3**, **^24.15.0** or **>=26.0.0** (check yours with `node --version`). With an older Node.js, every `ng` command stops with:
>
> ```
> Node.js version v12.22.9 detected.
> The Angular CLI requires a minimum Node.js version of v22.22.3 or v24.15.0 or v26.0.0.
> ```

### Install the Angular CLI

In the default system terminal (command prompt on Windows):

```bash
npm install -g @angular/cli
```

- `-g` = install it **globally** on your system, so the **`ng`** command works in any folder.
- On **macOS and Linux** you might need **`sudo`** in front (`sudo npm install -g @angular/cli`) to get the right permissions; you may be asked for your password. On **Windows**, `sudo` isn't needed.

Check it with `ng version`: outside a project, it shows the versions of the Angular CLI, Node.js, the package manager and the operating system.

### Create a project with `ng new`

In the terminal, **navigate into the folder** where you want to create the project, then:

```bash
ng new first-angular-app
```

- **`ng`** = the Angular CLI's command (available once the CLI is installed). **`new`** = one of its commands: **create a new Angular project**.
- **The project name** can be anything you like, but:
  - **no whitespace**;
  - convention: **all lowercase**, words separated with **dashes** (`first-angular-app`).
- It creates a **folder** with that name, with the new project inside.

Then you get asked a **couple of questions**. They depend on the Angular CLI version and change from time to time:

| Question | Pick |
|---|---|
| Create a **zoneless** application? (only in some versions) | the default (**No** when the course was recorded) |
| Which **stylesheet format**? (plain **CSS**, **SCSS**, **Sass**, …) | **CSS** |
| Enable **server-side rendering** (**SSR**) and **static site generation** (**SSG**)? | **N** (no) |
| Any other question | the **default**: just press **Enter** |

- **Zoneless** or not mostly changes how Angular works **behind the scenes** (how the app is built and optimized), not the Angular code you write. See [below](#zoneless-vs-zonejs---no-zoneless).
- **SSR** and **SSG** are explained later in the course; for now: no.

> **v22:** Angular CLI 22 asks **three** questions (plus the name, if you don't type one), and **none about zoneless**: new projects are **zoneless by default** (since v21).
>
> ```
> ? Which stylesheet system would you like to use?
>     CSS · Tailwind CSS · Sass (SCSS) · Sass (Indented) · Less
> ? Do you want to enable Server-Side Rendering (SSR) and Static Site Generation (SSG/Prerendering)? (y/N)
> ? Which AI tools should Angular integrate with?
>     None · Claude Code · Cursor · Gemini CLI · Open AI Codex · VSCode
> ```
>
> Pressing **Enter** each time picks **CSS**, **No** and **None**. The AI question is a multi-select (**Space** selects): for each tool you pick, it creates an instruction file (`CLAUDE.md`, `AGENTS.md` or `GEMINI.md`) and an Angular MCP server config.

### Zoneless vs zone.js (`--no-zoneless`)

**zone.js** = a library Angular uses to find out when something happened (a user event, an expired timer, …), so it can check what to update on the screen. A **zoneless** app doesn't use it. How Angular detects changes (**change detection**) is explained later in the course.

To get the **same setup as the course** (with zone.js) in Angular 21 and up, create projects with the `--no-zoneless` flag:

```bash
ng new first-angular-app --no-zoneless
```

It adds three things, so that's how you can tell which mode a project uses:

| File | With `--no-zoneless` (zone.js) | Zoneless (the default since v21) |
|---|---|---|
| `package.json` | `"zone.js": "~0.16.0"` in `dependencies` | no `zone.js` |
| `angular.json` | `"polyfills": ["zone.js"]` in the build options | no `polyfills` |
| `src/app/app.config.ts` | `provideZoneChangeDetection({ eventCoalescing: true })` in `providers` | not there |

(The test file `src/app/app.spec.ts` is also a little different.)

> **Tip:** `--defaults` skips the questions and takes the defaults (CSS, no SSR, no AI files): `ng new first-angular-app --no-zoneless --defaults`.

> **Tip:** the **Tailwind CSS** stylesheet option (or `--style=tailwind`) sets up **Tailwind v4**: it adds `tailwindcss`, `@tailwindcss/postcss` and `postcss` to the `devDependencies`, a `.postcssrc.json` file that loads the `@tailwindcss/postcss` plugin, and `@import 'tailwindcss';` in `src/styles.css`. Component style files stay `.css`.

### What else `ng new` does

- It **installs the packages** (`npm install`), so the new folder gets a `node_modules` folder. `--skip-install` skips that.
- It creates a **Git repository** with an **"initial commit"**, unless the folder is **already inside a Git repository**: then it prints `Directory is already under version control. Skipping initialization of git.` (`--skip-git` skips it too.)

### The CLI inside a project

`@angular/cli` is also a **dev dependency of every project** (in its `package.json`, together with `@angular/build`): that's the CLI the project uses **behind the scenes** to compile and build. Inside a project folder, the global `ng` **hands over** to the project's own copy. So `ng version` there shows the project's CLI version, the **Angular version**, and a table of the project's packages:

```
Angular CLI       : 22.2.2
Angular           : 22.2.1
Node.js           : 24.21.0
...
┌───────────────────────────┬───────────────────┬───────────────────┐
│ Package                   │ Installed Version │ Requested Version │
├───────────────────────────┼───────────────────┼───────────────────┤
│ @angular/build            │ 22.2.2            │ ^22.2.1           │
│ @angular/cli              │ 22.2.2            │ ^22.2.1           │
│ @angular/common           │ 22.2.1            │ ^22.2.0           │
│ @angular/core             │ 22.2.1            │ ^22.2.0           │
...
```

---

## 5. Editor Setup (VS Code)

To work on the code you need a code editor. Any editor or IDE works. Without a clear preference: **Visual Studio Code**, a **free**, highly **extensible** IDE for all operating systems.

Open the project folder created by `ng new`. It has quite a few **sub-folders and configuration files**: the project needs them for the extra **compilation steps**. (The exact files change over time.)

### Extensions

Before running the code, go to VS Code's **Extensions** area and search for **Angular**:

| Extension | What it does |
|---|---|
| **Angular Language Service** (install **at least** this one) | better IDE support for Angular: it **finds errors** in your Angular code and gives **code completions** |
| **Angular Essentials** (optional) | an extension pack: it bundles a couple of useful Angular extensions |

> **Tip:** every new project has a `.vscode/extensions.json` that **recommends** the Angular Language Service (extension ID `angular.ng-template`), so VS Code offers to install it when you open the project.

---

## 6. Running the Project: the Development Server

While writing code, you **preview it all the time**, to test your changes locally before you deploy anything to production.

### Start it: `npm start`

1. Open VS Code's **integrated terminal**: **Terminal → New Terminal**. It's your default system terminal (or command prompt), inside the editor, and it's **already in the project folder**. That matters: you must **be in the project folder** to run the project.
2. Start a **local development server**:

   ```bash
   npm start
   ```

3. Visit the address it prints in your browser: **`http://localhost:4200/`**.

```
> first-angular-app@0.0.0 start
> ng serve
...
Application bundle generation complete. [0.772 seconds]

Watch mode enabled. Watching for file changes...
  ➜  Local:   http://localhost:4200/
  ➜  press h + enter to show help
```

`npm start` runs the **`start` script** of the project's `package.json`, which is **`ng serve`** (so `ng serve` does the same):

```json
"scripts": {
  "ng": "ng",
  "start": "ng serve",
  "build": "ng build",
  "watch": "ng build --watch --configuration development",
  "test": "ng test"
}
```

You should see the automatically generated **starting app**. Its content and look change over time, and that doesn't matter much (it gets replaced), but **seeing something proves** that the Angular app was **created correctly** and runs.

### Keep it running while you work

- **Keep the development server running** while you work on your code: you can **hide** the terminal, but **don't quit** the process.
- As long as it runs, it **watches your code for changes**: whenever you **save** a change, it **automatically reloads the website** with your changes. That speeds up development a lot.
- **Done for the day?** Stop the server with **Ctrl+C** in its terminal, or by closing (killing) the terminal. Hiding the terminal panel doesn't stop it.
- **Restart** it any time with `npm start`.

### Dev server shortcuts

In the terminal where the server runs, type a letter + **Enter** (`h` + Enter lists them):

| Keys | What it does |
|---|---|
| `o` + Enter | **open** the app in the browser |
| `r` + Enter | force a browser **reload** |
| `u` + Enter | show the server **URL** |
| `c` + Enter | **clear** the console |
| `q` + Enter | **quit** (stop the server) |

> **Tip:** if port 4200 is already in use (for example, another project's dev server is running), `ng serve` asks `Port 4200 is already in use. Would you like to use a different port? (Y/n)`. **Y** picks a random free port: read the `Local:` line for the address. To choose the port yourself: `ng serve --port 4300` (or `npm start -- --port 4300`).

### Running a project you didn't create

A project cloned from Git, or a downloaded course code snapshot, has **no `node_modules` folder** (`.gitignore` excludes it). Inside the project folder, **install the dependencies first**:

```bash
npm install     # re-creates node_modules from package.json
npm start       # or: ng serve
```

---

## 7. Cheat Sheet

```bash
# 1) Node.js LTS from nodejs.org (includes npm)
node --version                  # Angular CLI 22.2 needs ^22.22.3, ^24.15.0 or >=26.0.0

# 2) the Angular CLI, globally (maybe sudo on macOS/Linux)
npm install -g @angular/cli
ng version                      # outside a project: CLI, Node.js, npm, OS
                                # inside a project: + the Angular version & its packages

# 3) a new project (name: lowercase, words-with-dashes, no spaces)
ng new first-angular-app                   # v21+: zoneless (no zone.js) by default
ng new first-angular-app --no-zoneless     # with zone.js = the course's setup
#   v22 questions: stylesheet → CSS · SSR/SSG → No · AI tools → None   (Enter = default)
#   --defaults           skip the questions, take the defaults
#   --style=tailwind     Tailwind v4 (@tailwindcss/postcss + @import 'tailwindcss')
#   also runs npm install + git init (skipped inside an existing Git repo)

# 4) run it (inside the project folder)
npm start                       # = ng serve → http://localhost:4200/
                                # watches files: save → page reloads
                                # o+Enter open browser · q+Enter quit · Ctrl+C stop
ng serve --port 4300            # another port (or answer Y when 4200 is busy)

# a cloned project / code snapshot (no node_modules)
npm install
npm start
```

```
Angular    = a frontend JavaScript framework (packages + rules)
             + tools (CLI, debugging tools, IDE plugins)
Why        declarative code: describe the UI states, Angular updates the DOM
           components = custom HTML elements: markup + styling + logic → split up & re-use
           OOP concepts: classes, dependency injection
           TypeScript: types → errors caught during development, not at runtime
           batteries included (routing, forms, HTTP, …), by Google, backward-compatible
Versions   AngularJS = 1.x, a different framework · Angular = 2 (2016) and up
           a major version every ~6 months, backward-compatible (v3 skipped)
           v14 standalone components · v16 signals · v21 zoneless by default · v22 (2026)

zone.js vs zoneless: what --no-zoneless adds
  package.json             "zone.js" dependency
  angular.json             "polyfills": ["zone.js"]
  src/app/app.config.ts    provideZoneChangeDetection({ eventCoalescing: true })

VS Code    Angular Language Service (angular.ng-template): errors + code completions
           Angular Essentials: a pack of useful Angular extensions
```

**Summary:** Angular is a frontend JavaScript framework plus tools (above all the **Angular CLI**) for building complex, interactive web UIs with **declarative** code, **components**, OOP ideas like **dependency injection**, and **TypeScript**; it gets a new major version every ~6 months but stays **backward-compatible** (AngularJS, 1.x, is a different framework). You install **Node.js** and the CLI (`npm install -g @angular/cli`), create a project with **`ng new`** (add `--no-zoneless` for the course's zone.js setup, since v21 projects are zoneless by default), add the **Angular Language Service** to VS Code, and preview the app with **`npm start`** at `http://localhost:4200/`, which reloads on every save.
