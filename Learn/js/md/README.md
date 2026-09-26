# The Complete JavaScript Course — study notes

> My own quick-revision notes for each section of *The Complete JavaScript Course* (Jonas Schmedtmann). Each file starts with a list of its sources and its own table of contents, and ends with a cheat sheet. Course repo: `https://github.com/jonasschmedtmann/complete-javascript-course/`.

## Sections

| # | Section | Main topics |
|---|---|---|
| 2 | [Fundamentals Part 1](JS_S02.md) | Values and variables, data types, `let`/`const`/`var`, operators and precedence, template literals, `if`/`else`, coercion, truthy/falsy, `==` vs `===`, logical operators, `switch`, ternary, ES versions |
| 3 | [Fundamentals Part 2](JS_S03.md) | Strict mode, declarations vs expressions vs arrow functions, arrays and basic methods, objects, dot vs bracket, methods and `this`, `for`/`while`, `break`/`continue` |
| 7 | [JavaScript in the Browser: DOM & Events](JS_S07.md) | What the DOM is, selecting and manipulating elements, click and keyboard events, styles and classes, Guess My Number, Modal Window, Pig Game |
| 8 | [How JavaScript Works Behind the Scenes](JS_S08.md) | Engine and runtime, execution contexts and call stack, scope chain, hoisting and TDZ, `this`, regular vs arrow functions, primitives vs objects, shallow vs deep copies, garbage collection |
| 8+ | [Deep Dive: AST → Machine Code](JS_S08_AST_to_Machine_Code.md) | Companion to §2 of section 8: source/AST/machine code, a tiny interpreter and JIT in C++, `mmap`/`mprotect`, disassembly, benchmark, how V8 really does it |
| 9 | [Data Structures, Modern Operators & Strings](JS_S09.md) | Destructuring, spread and rest, short-circuiting, `??`, logical assignment, `for-of`, enhanced object literals, optional chaining, Sets and Maps, string methods |
| 10 | [A Closer Look at Functions](JS_S10.md) | Default parameters, value vs reference, first-class and higher-order functions, callbacks, `call`/`apply`/`bind`, IIFE, closures |
| 11 | [Working With Arrays (Bankist)](JS_S11.md) | `slice`/`splice`/`at`, `forEach`, `map`/`filter`/`reduce`, chaining, `find`/`findIndex`, `some`/`every`, `flat`/`flatMap`, sorting, grouping, `Array.from`, non-destructive alternatives, Bankist app logic |
| 12 | [Numbers, Dates, Intl & Timers (Bankist)](JS_S12.md) | Converting and checking numbers, `Math` and rounding, `%`, numeric separators, `BigInt`, dates and date math, `Intl` for dates and numbers, `setTimeout`/`setInterval`, logout timer |
| 13 | [Advanced DOM and Events (Bankist website)](JS_S13.md) | How the DOM really works, creating/deleting elements, styles and attributes, smooth scrolling, bubbling and capturing, event delegation, DOM traversing, tabs, sticky nav, Intersection Observer, lazy loading, slider, lifecycle events, `defer`/`async` |
| 14 | [Object-Oriented Programming With JavaScript](JS_S14.md) | OOP principles, prototypes and the prototype chain, constructor functions and `new`, ES6 classes, getters/setters, static methods, `Object.create`, inheritance with all three approaches, encapsulation and private fields, method chaining |
| 16 | [Asynchronous JavaScript: Promises, Async/Await and AJAX](JS_S16.md) | Sync vs async, AJAX and APIs, `XMLHttpRequest`, how the web works, callback hell, promises and `fetch`, chaining, `.catch`/`.finally`, throwing errors, the event loop and microtasks, building and promisifying promises, `async`/`await`, `try...catch`, `Promise.all`/`race`/`allSettled`/`any`, my local countries API |
| 17 | [Modern JS Development: Modules, Tooling & Functional JS](JS_S17.md) | Build process overview, ES6 modules, named/default/namespace imports, live connections, top-level `await`, module pattern, CommonJS, command line, npm, Parcel and npm scripts, HMR, Parcel 1 vs 2, Babel and polyfilling, clean code review, imperative vs declarative, functional programming, fixing bad code |

Sections 1, 4–6 (welcome, navigating the course, developer skills, HTML & CSS crash course) have no notes. My own section code lives in the sibling `../Section-XX-…` folders; the instructor's starter and final code is in [../complete-javascript-course-master/](../complete-javascript-course-master/).
