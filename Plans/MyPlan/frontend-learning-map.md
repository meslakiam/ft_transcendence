# Front-End Learning Map

Three courses — JavaScript, TypeScript, Angular — ordered into a single path: from the language,
through the type system, to an Angular app you can put on a server.

The C# and .NET track is a separate list: [csharp-learning-map.md](csharp-learning-map.md).
The two run side by side. Neither waits for the other.

## The material

| Material | What it is | Size |
|---|---|--:|
| **JS** | The JavaScript course — 21 sections | the language |
| **TS** | The TypeScript course — 25 sections | types over the language |
| **NG** | The Angular course — 46 sections | the framework |

## Where you are today

- **JavaScript** — Sections 1 and 2 done. Inside Section 3, lecture 38, "Reviewing Functions".
- **TypeScript** — not started.
- **Angular** — Section 1 started, 2 lectures of 9.

## How the three courses fit

JavaScript is the language everything runs on. TypeScript is a layer over it that adds types and
compiles away. Angular assumes both and adds structure, rendering and tooling on top.

The list interleaves them in that order: enough JavaScript to write real code, enough TypeScript
to read it, then Angular — with the harder JavaScript returning once you have something to apply
it to.

## How to read the list

Go down from the top. One line at a time.

- **CORE** — a front-end developer is expected to know this.
- **DEPTH** — take it once the CORE lines around it are done. It is the difference between an app
  that works and an app that holds up.

Everything not on the list is in **Optional** at the bottom, with one line on what it is.

The **◆ CHECKPOINT** rows are the real work. Stop there and build something of your own before
moving on; a section you have not applied is a section you have not learned.

## The hours

Counting only the **CORE** lines:

| At this checkpoint | Watching behind you |
|---|--:|
| Plain JavaScript, no framework | **~30 h** |
| The same code typed | **~36 h** |
| A small Angular app | **~45 h** |
| Data fetched, modules understood | **~62 h** |
| Forms, routing and HTTP in one app | **~78 h** |
| Guarded, split, built and deployed | **~83 h** |

The **DEPTH** lines add about 30 more hours.

At 24 hours a week — 4 hours a day, 6 days — the CORE track is about three and a half months,
spread through the building rather than taken in one block.

---

## The list

| # | Course · Section | Time | Need | Why here |
|---|---|--:|:--:|---|
| 1 | **JS 3** — Fundamentals Part 2 *(rest: lectures 39–52)* | 3 h 20 | CORE | Arrays, objects, loops, functions. The floor under everything |
| 2 | **JS 4** — How to Navigate This Course | 4 min | CORE | Free |
| 3 | **JS 5** — Developer Skills & Editor Setup | 2 h 39 | CORE | Debugging and problem solving — the skill the rest of the course rests on |
| 4 | **JS 6** — HTML & CSS Crash Course | 56 min | CORE | The document your JavaScript is going to change |
| 5 | **JS 7** — DOM and Events | 3 h 54 | CORE | Elements, listeners, the event object. Angular hides this; it does not remove it |
| 6 | **JS 8** — How JavaScript Works Behind the Scenes | 3 h 26 | CORE | `this`, scope, hoisting, closures. The section that separates guessing from knowing |
| 7 | **JS 9** — Data Structures, Modern Operators, Strings | 5 h 51 | CORE | Destructuring, spread, optional chaining, Maps and Sets. Modern code is written in these |
| 8 | **JS 10** — A Closer Look at Functions | 2 h 40 | CORE | Closures, callbacks, higher-order functions |
| 9 | **JS 11** — Working with Arrays | 7 h 09 | CORE | `map`, `filter`, `reduce`. Every list on every screen is one of these |
| ◆ | **CHECKPOINT — plain JavaScript** · *~30 h* | | | Build a page with no framework: state in a variable, the DOM updated by hand, events wired yourself. Do it once and Angular stops being magic |
| 10 | **TS 1** — Getting Started | 24 min | CORE | What TypeScript is and how it runs |
| 11 | **TS 2** — Basics & Basic Types | 1 h 46 | CORE | The type system you will read all day |
| 12 | **TS 3** — The Compiler & Its Configuration | 28 min | CORE | `tsconfig.json`, strict mode, what the compiler actually emits |
| 13 | **TS 4** — Essentials Demo Project | 31 min | CORE | The types applied to something running |
| 14 | **TS 5** — Next-generation JavaScript & TypeScript | 34 min | CORE | Arrow functions, spread, destructuring, modules, in one sitting |
| 15 | **TS 6** — Classes & Interfaces | 1 h 03 | CORE | Every Angular component and service is a class |
| 16 | **TS 7** — Advanced Types | 46 min | CORE | Union and literal types — how a value is narrowed to what it can actually be |
| 17 | **TS 8** — Generic Types | 28 min | CORE | Typed services, typed signals, typed responses |
| 18 | **TS 9** — Classes & Generics Demo | 26 min | CORE | Practice with both |
| ◆ | **CHECKPOINT — the same code, typed** · *~36 h* | | | Convert the page from the last checkpoint to TypeScript with `strict` on. Fix every error rather than silencing it |
| 19 | **NG 1** — Getting Started *(rest: 7 lectures)* | 32 min | CORE | The CLI, creating a project, what boots the app |
| 20 | **NG 2** — Essentials: Components, Templates, Services & More | 4 h 51 | CORE | The heart of the framework. Components, inputs, signals, services, `@if` and `@for` |
| 21 | **NG 3** — Working with Modules | 40 min | CORE | Modules and standalone components, and how to tell which style a codebase uses |
| 22 | **NG 4** — Time To Practice | 1 h 37 | CORE | The first sections applied without help |
| 23 | **NG 5** — Debugging Angular Apps | 16 min | CORE | Where to look when the screen is blank |
| ◆ | **CHECKPOINT — a small Angular app** · *~45 h* | | | A list, a detail view, a service holding the data. Yours, not the course's |
| 24 | **JS 12** — Numbers, Dates, Intl and Timers | 3 h 30 | CORE | Number and date formatting per language and country. Every app hits this |
| 25 | **JS 13** — Advanced DOM and Events | 5 h 23 | DEPTH | Bubbling, delegation, the intersection observer. The framework sits on top of it |
| 26 | **JS 14** — Object-Oriented Programming with JavaScript | 4 h 11 | CORE | Prototypes, classes, inheritance — what TS 6 compiles down to |
| 27 | **JS 15** — Mapty App *(project)* | 3 h 59 | DEPTH | Practice, and the gate to JS 16 |
| 28 | **JS 16** — Asynchronous JavaScript: Promises, Async/Await, AJAX | 5 h 02 | CORE | Promises, `fetch`, error handling. Observables and HTTP are built on this |
| 29 | **JS 17** — Modern JavaScript Development: Modules, Tooling, Functional | 3 h 50 | CORE | Modules, npm, bundlers, lockfiles — what the CLI is doing on your behalf |
| 30 | **JS 19** — Setting Up Git and Deployment | 59 min | CORE | Version control and getting a build onto the internet |
| ◆ | **CHECKPOINT — data from somewhere else** · *~62 h* | | | The small app again, this time fetching from a public API: loading state, error state, empty state |
| 31 | **NG 6** — Components & Templates Deep Dive | 4 h 16 | CORE | View encapsulation, content projection, lifecycle, host bindings |
| 32 | **NG 7** — Directives Deep Dive | 1 h 11 | CORE | Built-in directives, and writing one of your own |
| 33 | **NG 8** — Pipes Deep Dive | 47 min | CORE | Formatting inside a template, and writing a pipe |
| 34 | **NG 9** — Services & Dependency Injection Deep Dive | 1 h 29 | CORE | Injection tokens, providers, scope. How state is shared without passing it down |
| 35 | **NG 10** — Change Detection Deep Dive | 1 h 08 | CORE | Why the screen redraws when it does, and what makes it redraw too often |
| 36 | **NG 11** — RxJS / Observables Deep Dive | 52 min | CORE | Streams, operators, subscriptions, and unsubscribing |
| 37 | **NG 12** — HTTP Requests & Responses | 1 h 45 | CORE | Talking to an API: interceptors, headers, errors |
| 38 | **NG 13** — Forms, Template-driven & Reactive | 2 h 15 | CORE | Reactive forms, validators, and showing a user what is wrong |
| 39 | **NG 14** — Routing & Multi-page Single Page Applications | 2 h 29 | CORE | Routes, parameters, lazy routes, `canActivate` guards |
| ◆ | **CHECKPOINT — a real app** · *~78 h* | | | Several routes, a form that validates, an API behind it, and a page you cannot reach without logging in |
| 40 | **NG 36** — Authentication & Route Protection | 2 h 12 | CORE | The full auth story: token storage, interceptors, protecting a whole area |
| 41 | **NG 15** — Code Splitting & Deferrable Views | 36 min | CORE | Loading only the part of the app the user opened |
| 42 | **NG 16** — Deploying Angular Apps: CSR, SSR, SSG | 49 min | CORE | The three rendering modes and what each costs |
| 43 | **NG 44** — A Basic Introduction to Unit Testing | 45 min | CORE | Testing a component and a service. Untested front-end code is the norm and it should not be |
| 44 | **NG 17** — Course Roundup & Next Steps | 5 min | CORE | The main Angular course ends here |
| ◆ | **CHECKPOINT — deployed** · *~83 h core* | | | Built, split, containerised or on a static host, reachable by someone who is not you |
| 45 | **NG 40** — Angular Signals | 28 min | DEPTH | The reactive primitive, on its own. Take it if NG 2 left it fuzzy |
| 46 | **NG 41** — Bonus: NgRx | 1 h 55 | DEPTH | Central state management. What large teams reach for, and what it costs |
| 47 | **NG 42** — Angular Animations | 40 min | DEPTH | The framework's animation API, next to plain CSS |
| 48 | **NG 45** — Angular as a Platform & Closer Look at the CLI | 1 h 07 | DEPTH | Builders, schematics, and the tool you have used since line 19 |
| 49 | **TS 10** — Deriving Types From Types | 1 h 19 | DEPTH | Mapped and conditional types — how a response type is shaped from another |
| 50 | **TS 17** — 3rd Party Libraries & TypeScript | 38 min | DEPTH | Type definitions, `@types`, and libraries that ship none |
| 51 | **TS 15, 16** — Vite · Webpack with TypeScript | 1 h 00 | DEPTH | What a bundler does once the CLI is not doing it for you |
| 52 | **JS 18** — Forkify App *(project)* | 8 h 23 | DEPTH | The largest project in the JavaScript course. Architecture practice without a framework |

---

## Optional

| Course · Section | Time | What it is |
|---|--:|---|
| **NG 18–35, 37, 38** — every section marked `[Angular < 16]` | 19 h 30 | The course again in the NgModule style. Line 21 covers modules; take this block if you join a codebase built that way |
| **NG 39** — Standalone Components | 46 min | Standalone on its own. NG 2 teaches it from the first minute |
| **NG 43** — Service Workers | 27 min | Offline support and installable apps |
| **NG 46** — TypeScript Introduction | 1 h 01 | A short pass for people who skipped the TypeScript course |
| **TS 11, 12** — ECMAScript · Experimental Decorators | 2 h 08 | How `@Component` works from the inside |
| **TS 13** — Drag & Drop Project | 2 h 42 | Practice |
| **TS 14** — Modules & Namespaces | 51 min | Module systems the CLI configures for you |
| **TS 18** — Select & Share a Place App | 28 min | Practice |
| **TS 19** — React.js & TypeScript | 47 min | A second framework, typed |
| **TS 20** — Node.js + Express & TypeScript | 1 h 07 | TypeScript on a server |
| **TS 21 · JS 20** — Course roundups | 5 min | Closing sections |
| **TS 22–25** — every section marked `[LEGACY]` | 5 h 05 | The same ground as TS 2, 3, 6 and 8 |
| **JS 21** — `[LEGACY]` Access the Old Course | 1 min | A link to the retired course |

## What this material does not cover

These are part of the job and no line above teaches them. Each one is its own reading.

- **CSS in depth.** One crash-course hour is not a front end. The cascade, specificity, flexbox,
  grid, custom properties, container queries — this is half of what the role is judged on.
- **Semantic HTML and native forms** — the elements, their built-in behaviour, and what a label
  actually does.
- **Responsive design** — breakpoints, fluid type, touch targets, and testing on a real phone.
- **Accessibility** — keyboard navigation, focus order, ARIA, contrast, screen readers. It is a
  legal requirement in most markets, not a finishing touch.
- **Browser devtools past the console** — the network, performance, memory and application panels.
- **Performance** — bundle size, lazy loading, image formats, fonts, Core Web Vitals.
- **Browser security** — XSS, CSRF, content security policy, and where a token is safe to keep.
- **Testing in earnest** — component tests, mocking HTTP, and end-to-end with Playwright or Cypress.
- **Internationalisation** — translation files, plurals, dates per locale, and right-to-left layout.
- **Design systems** — tokens, theming, and consuming or building a component library.
- **The delivery chain** — Docker multi-stage builds, nginx, the single-page fallback, cache
  headers, CDNs, and CI.
- **Working with a designer** — reading a Figma file and knowing which parts of it are decisions.

## How to know a line landed

Close the editor and answer these out loud, without looking anything up. A line you cannot answer
is the line to go back to — not the next four.

- **The language:** What does `this` refer to inside a callback? What is a closure, and where have
  you used one on purpose?
- **Async:** What does `await` do to the function around it? What happens to an error thrown inside
  a promise nobody catches?
- **Types:** What does `strict` turn on? When is `any` the wrong answer, and what replaces it?
- **Components:** What causes a component to re-render? Why is a signal read in a template
  different from a value read once?
- **Services:** Where does the instance live when a service is provided in root, and what changes
  when it is provided in a component?
- **Streams:** What happens to a subscription when the component is destroyed?
- **Routing:** How does a guard block a route, and what does the user see while it decides?
- **The browser:** What is in the network tab when your page is slow? Which of it is your fault?
