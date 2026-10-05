# TS Section 12 — Experimental Decorators (Quick Revision)


**The section:** the **experimental decorators** are the **older** decorator syntax, which TypeScript has supported for pretty much ever, and the one you'll see in **most existing projects** (the official ECMAScript decorators were [Section 11](TS_S11.md)). They're **TypeScript only** and need **`"experimentalDecorators": true`** in `tsconfig.json`. A decorator is still **just a function**, attached with **`@`**, and it runs **once, when the class is defined**, not when it's instantiated. What it **gets** depends on **where** you attach it: a **class** decorator gets the **constructor** (the class); a **property** decorator gets the **target** (the **prototype**, or the class for a `static` property) and the property **name**; **accessor** and **method** decorators also get a **property descriptor**; a **parameter** decorator gets the target, the **method name** and the parameter's **index**. A **decorator factory** (`@Logger('LOGGING')`) returns a decorator, so you can configure it; with several decorators, the **factories** run **top to bottom** and the **decorators bottom up**. Some decorators can **return a replacement**: a class decorator a **new class** (`class extends originalConstructor`, whose constructor runs for every new object), a method or accessor decorator a **new property descriptor**; property and parameter decorators can't return anything. The section builds a `Logger`, a `WithTemplate` decorator that renders HTML (like Angular's component decorator), an **`Autobind`** decorator (a getter that binds `this` to the object), and a small **validation** library: the property decorators **`@Required`** and **`@PositiveNumber`** write rules into a **registry** (keyed by **class name**, then **property name**), and a **`validate`** function reads them to check an object, like the **class-validator** package does.

---

## Table of Contents

1. [About This Section & the Starting Project](#1-about-this-section--the-starting-project)
2. [A First Class Decorator](#2-a-first-class-decorator)
3. [Working with Decorator Factories](#3-working-with-decorator-factories)
4. [Building More Useful Decorators: `WithTemplate`](#4-building-more-useful-decorators-withtemplate)
5. [Adding Multiple Decorators](#5-adding-multiple-decorators)
6. [Property Decorators](#6-property-decorators)
7. [Accessor & Parameter Decorators](#7-accessor--parameter-decorators)
8. [When Do Decorators Execute?](#8-when-do-decorators-execute)
9. [Returning (and Changing) a Class in a Class Decorator](#9-returning-and-changing-a-class-in-a-class-decorator)
10. [Other Decorator Return Types: Property Descriptors](#10-other-decorator-return-types-property-descriptors)
11. [Example: an `Autobind` Decorator](#11-example-an-autobind-decorator)
12. [Validation with Decorators: First Steps](#12-validation-with-decorators-first-steps)
13. [Validation with Decorators: Finished, Step by Step](#13-validation-with-decorators-finished-step-by-step)
14. [Fixing a Validator Bug: Several Validators per Property](#14-fixing-a-validator-bug-several-validators-per-property)
15. [Decorators in Libraries & Frameworks](#15-decorators-in-libraries--frameworks)
16. [The Complete `app.ts` & the Compiled JavaScript](#16-the-complete-appts--the-compiled-javascript)
17. [Cheat Sheet](#17-cheat-sheet)

---

## 1. About This Section & the Starting Project

[Section 11](TS_S11.md) got started with decorators: the official **ECMAScript** decorators. This section dives deeper and explores the **experimental decorators**, which TypeScript has supported for pretty much ever:

- They're the **older** decorators syntax.
- It's the syntax you'll probably see in **more projects** out there, because it has been around for a longer time period when working with TypeScript.
- The lectures were recorded a couple of years ago, but the syntax **hasn't changed**: they're still perfectly fine.

The slides compare the two kinds ([Section 11](TS_S11.md#two-kinds-of-decorators) has the full table):

| ECMAScript decorators | Experimental decorators |
|---|---|
| built into JavaScript | the previously planned implementation, which **did not make it** into JavaScript |
| can be used without TypeScript | **only** supported by TypeScript |
| | require the **`experimentalDecorators`** configuration |

### The starting project

The starting project is attached to the section (course repo: `attachments/12-experimental-decorators/starting-project/`; the finished code is in `code/12-experimental-decorators/`). The same setup as in [Section 5](TS_S05.md#the-starting-project):

```
starting-project/
├── src/
│   └── app.ts          ← empty: the code goes here
├── index.html          ← loads dist/app.js (empty <body>)
├── package.json        ← lite-server
└── tsconfig.json
```

- Download it, unzip it, run **`npm install`**. Starting the little development server with **`npm start`** (lite-server, the page is on `localhost:3000`) is optional: it serves `index.html`, and you see the output in the browser's **JavaScript console**.
- You mostly work in **`app.ts`**: run **`tsc`** to compile it, or **`tsc -w`** to enter watch mode ([Section 3](TS_S03.md#10-watch-mode)), which compiles it whenever it changes. You also don't have to care about this at all: VS Code shows you the errors anyway.

### Turning on `experimentalDecorators`

Before the first decorator, two things in `tsconfig.json`: the **`target`** is set to **`es6`**, and the **`experimentalDecorators`** line is **on**. In the starting project it's commented out: uncomment it, add a comma in front of it, and auto-format the file. This is important: otherwise you won't be able to use (these) decorators in your project. The options the finished project turns on:

```jsonc
{
  "compilerOptions": {
    "target": "es6",
    "module": "commonjs",
    "sourceMap": true,
    "outDir": "./dist",
    "rootDir": "./src",
    "removeComments": true,
    "noEmitOnError": true,
    "strict": true,
    "noUnusedLocals": true,
    "noUnusedParameters": true,
    "noImplicitReturns": true,
    "esModuleInterop": true,
    "experimentalDecorators": true      /* Enables experimental support for ES7 decorators. */
    // "emitDecoratorMetadata": true,   /* Enables experimental support for emitting type metadata for decorators. */
  },
  "exclude": ["node_modules"]
}
```

- `lib` isn't set, so TypeScript uses the default libraries for `es6`, which include the **DOM** types (`document`, `HTMLInputElement`, …).
- **`noUnusedParameters`** matters in this section: decorators must accept arguments they don't always use, and those parameters get the name **`_`** ([§4](#_-i-know-i-get-this-argument-but-i-dont-need-it)).
- `emitDecoratorMetadata` stays commented out: this section doesn't use it.

> **Note:** since TypeScript 5.0, the `@` syntax also compiles **without** `experimentalDecorators`, but then every decorator is an **ECMAScript** decorator ([Section 11](TS_S11.md)), which gets different arguments. This section's class decorators happen to compile both ways, the others don't. A method decorator → `error TS1241: Unable to resolve signature of method decorator when called as an expression. The runtime will invoke the decorator with 2 arguments, but the decorator expects 3.`; a parameter decorator → `error TS1206: Decorators are not valid here.`

---

## 2. A First Class Decorator

Decorators in general are all about classes. The first one is added to a class **as a whole**. A very trivial `Person` class: a `name`, pre-initialized with `'Max'`, and a constructor that logs something, so that you see when it's executed:

```ts
class Person {
  name = 'Max';

  constructor() {
    console.log('Creating person object...');
  }
}

const pers = new Person();
console.log(pers);
```

No surprises: it compiles without errors, and the console shows `Creating person object...` (from the constructor), then the `Person` object.

### A decorator is just a function

At the top of the file, add a decorator. A decorator, and that's really important to understand, is in the end **just a function**: a function you apply to something, for example to a class, in a certain way. It's named **`Logger`**:

- It starts with a **capital** character. That's **not a must**: a lowercase one works as well ([Section 11](TS_S11.md) used `logger`). You just see a lot of decorators in libraries that start with an uppercase character, so the lectures do the same.
- It logs `Logging...`, so that you see when the function runs: you **don't call it** directly.

Add it as a decorator to the class: an **`@`** symbol in front of the class, then the function:

```ts
function Logger() {
  console.log('Logging...');
}

@Logger
class Person {
  // ...
}
```

- The **`@`** symbol is a special identifier that TypeScript sees and recognizes.
- The thing **directly after** the `@` should **point at a function** (not execute it, point at it): your decorator.

The good thing: TypeScript understands that you want to use `Logger` as a decorator. The bad thing: it doesn't accept enough arguments.

```
error TS1329: 'Logger' accepts too few arguments to be used as a decorator here. Did you mean to call it first and write '@Logger()'?
```

### The argument: the constructor function

Decorators **receive arguments**. **How many** depends on **where** you use the decorator. A decorator added to a **class** gets **one** argument: the **target** of the decorator, which is the class's **constructor function**. So the type is `Function`, and a good name is `constructor`:

```ts
function Logger(constructor: Function) {
  console.log('Logging...');
  console.log(constructor);
}

@Logger
class Person {
  name = 'Max';

  constructor() {
    console.log('Creating person object...');
  }
}

const pers = new Person();
console.log(pers);
```

It compiles without errors. The console:

```
Logging...
[the Person class]            ← the browser console shows the class's code
Creating person object...
Person {name: 'Max'}
```

- You see the **whole class** as the constructor function: classes are in the end just **syntactic sugar** over constructor functions ([JS Section 14](../../js/md/JS_S14.md#9-es6-classes)).
- The decorator output (`Logging...` and the class) is printed **first**, before `Creating person object...` and the `Person` object.

Because, and that's really important, decorators execute **when your class is defined**, **not** when it's instantiated. You don't need to instantiate your class at all: remove the `new Person()` code, and you still get the decorator output. The decorator runs when JavaScript finds your class definition (your constructor function definition), not when you use that constructor function to instantiate an object.

> **Note:** an **experimental** class decorator gets **only** the class. An ECMAScript class decorator gets **two** arguments: the class and a context object ([Section 11](TS_S11.md#the-two-arguments-target--ctx)).

---

## 3. Working with Decorator Factories

Besides creating a decorator like this, you can also define a **decorator factory**: a function that **returns** a decorator function, but lets you **configure** it when you assign it as a decorator to something ([Section 11](TS_S11.md#12-configurable-decorators-with-factories) built one too).

Convert `Logger` into a factory: remove the `constructor` parameter, and instead **return a new, anonymous function**, which takes that `constructor` argument and holds the logging you want to execute inside the decorator. So `Logger` is a function that returns a new function:

```ts
function Logger(logString: string) {
  return function (constructor: Function) {
    console.log(logString);
    console.log(constructor);
  };
}

@Logger('LOGGING - PERSON')
class Person {
  // ...
}
```

- Now, to apply the decorator, you **execute** `Logger` as a function: `@Logger('LOGGING - PERSON')`. That executes the **outer** function, and attaches its **return value**, the **inner** function (a valid decorator function), as the decorator to the class.
- Why: the factory can accept arguments, here a `logString` (any argument of your choice, and as many arguments as you want), and the decorator function **uses** them: it shows your log string instead of the standard logging text.
- You're not executing the decorator function: you execute a function that **returns** such a decorator function. The advantage: you can pass in values, which are used by that inner, returned decorator function.

The same output as before, but with the custom log string:

```
LOGGING - PERSON
[the Person class]
Creating person object...
Person {name: 'Max'}
```

Decorator factories give you more power, and more possibilities of configuring what the decorator then does internally.

> **Note:** forget the parentheses on a factory (`@Logger` instead of `@Logger('…')`), and TypeScript treats the **factory** as the decorator, with the class as its `logString`: `error TS1238: Unable to resolve signature of class decorator when called as an expression. Argument of type 'typeof Person' is not assignable to parameter of type 'string'.`

---

## 4. Building More Useful Decorators: `WithTemplate`

With factories, you can do quite interesting stuff. A new decorator factory, **`WithTemplate`**: it expects a **`template`** (a string: some HTML code) and a **`hookId`** (also a string), and **renders** the template into the place in the DOM where it finds this id.

First, add such a place to `index.html`, a `div` with the id `app`:

```html
<body>
  <div id="app"></div>
</body>
```

Then the factory, which returns the anonymous function that's the actual decorator:

```ts
function WithTemplate(template: string, hookId: string) {
  return function (_: Function) {
    const hookEl = document.getElementById(hookId);
    if (hookEl) {
      hookEl.innerHTML = template;
    }
  };
}

@WithTemplate('<h1>My Person Object</h1>', 'app')
class Person {
  // ...
}
```

- Inside the decorator, reach out to the hook element with `document.getElementById(hookId)`. If it exists, set its `innerHTML` to the `template`. A very simple setup, but it does the trick.
- Use `@WithTemplate(…)` on the class, instead of `@Logger(…)`. The first argument is the HTML, the second one is `'app'`, the id of the `div`. It compiles without errors, and the `h1` is rendered on the screen.

### `_`: "I know I get this argument, but I don't need it"

The decorator isn't interested in the constructor. With `noUnusedParameters` on, a `constructor` parameter that's never used is an error:

```
error TS6133: 'constructor' is declared but its value is never read.
```

But you **have** to specify the parameter: the decorator gets the argument anyway. Name it with an **underscore**, **`_`**: that signals to TypeScript "yeah, I know I get this argument, but I don't need it. I have to specify it though, so with this underscore I tell you that I'm aware of it, but that I won't use it." ([Section 3](TS_S03.md#7-code-quality-checks))

### Metaprogramming

This hopefully shows you the **power** you have with decorators: a decorator that all of a sudden does some magic behind the scenes. That's what **metaprogramming** means:

- If this were a **third-party library** you share with other users, you could expose `WithTemplate` as part of that library.
- Anyone who uses the library can import this decorator function, add it to a class, and then **magically** render some content.
- You create a **tool** (a decorator function), which **other developers** use by adding it to a class; otherwise it does nothing. It has an impact on the end user (something rendered on the screen), but through an extra utility for developers, to, for example, conveniently render something on the screen for a given class.

### Using the class inside the decorator

You're not limited to that. To output the **name**, which is part of the class when it gets instantiated, use the argument: the decorator gets the **constructor** after all, so it can **create a new person** by calling it. With the type `Function`, TypeScript doesn't allow `new`:

```
error TS2351: This expression is not constructable.
  Type 'Function' has no construct signatures.
```

Convert it to **`any`**, so that TypeScript allows this and doesn't think it's a normal function:

```ts
function WithTemplate(template: string, hookId: string) {
  return function (constructor: any) {
    const hookEl = document.getElementById(hookId);
    const p = new constructor();
    if (hookEl) {
      hookEl.innerHTML = template;
      hookEl.querySelector('h1')!.textContent = p.name;
    }
  };
}
```

- `hookEl.querySelector('h1')` queries for the `h1` tag in the rendered template. In practice you won't always have one, but for demo purposes it's assumed there always is one: hence the **`!`** ([Section 2](TS_S02.md#the--operator-this-is-not-null)).
- Its `textContent` is set to `p.name`. The page now shows **Max**: the name, which is part of the object, output in the template.

You can of course write way more elaborate decorators than this.

> **Note:** `Creating person object...` is now logged **twice**: once by `new constructor()` inside the decorator (when the class is defined), and once by `new Person()`.

### The same idea in Angular

**Angular**, a very popular framework that uses TypeScript, uses decorators like its **component decorator**: you pass in an object where you specify things like the **template** for the component (some HTML code), and the **selector** in the DOM where this template should be rendered. That's relatively close to `WithTemplate`: a template, and a place where it should be rendered.

- Angular's decorators are of course way more advanced and elaborate, but the **core idea is the same**: Angular gives you decorators so that you can specify HTML code, connected to your component class, which is rendered to the DOM when the component gets rendered.
- You don't need to know how Angular works: it works with classes and decorators, and basically does what `WithTemplate` does, in a more advanced way. Something decorators are perfect for.

---

## 5. Adding Multiple Decorators

You can add **more than one decorator** to a class, or anywhere else where you can use a decorator. Add `Logger` back, above `WithTemplate`: it compiles without errors, and you see its log message as well.

That leaves one important question: **in which order** do the decorators execute? Throw log messages into both: into the **factories** (`LOGGER FACTORY`, `TEMPLATE FACTORY`), and into the inner function of `WithTemplate`, the decorator function (`Rendering template`); `Logger`'s decorator already logs:

```ts
function Logger(logString: string) {
  console.log('LOGGER FACTORY');
  return function (constructor: Function) {
    console.log(logString);
    console.log(constructor);
  };
}

function WithTemplate(template: string, hookId: string) {
  console.log('TEMPLATE FACTORY');
  return function (constructor: any) {
    console.log('Rendering template');
    const hookEl = document.getElementById(hookId);
    const p = new constructor();
    if (hookEl) {
      hookEl.innerHTML = template;
      hookEl.querySelector('h1')!.textContent = p.name;
    }
  };
}

@Logger('LOGGING - PERSON')
@WithTemplate('<h1>My Person Object</h1>', 'app')
class Person {
  name = 'Max';

  constructor() {
    console.log('Creating person object...');
  }
}

const pers = new Person();
console.log(pers);
```

```
LOGGER FACTORY
TEMPLATE FACTORY
Rendering template
Creating person object...      ← new constructor() in WithTemplate's decorator
LOGGING - PERSON
[the Person class]
Creating person object...      ← new Person()
Person {name: 'Max'}
```

| What | Order | Why |
|---|---|---|
| The **factories** (`Logger(…)`, `WithTemplate(…)`) | **top to bottom**, in the order you specify them | even with the `@` symbol in front, `@Logger('…')` **executes a function**, and regular JavaScript rules apply: the first function call happens before the second |
| The actual **decorator functions** | **bottom up** | the bottom-most decorator (`WithTemplate`'s) executes first, thereafter the decorators above it (`Logger`'s) |

So the **creation** of the actual decorator functions happens in the order in which you specify the factory functions, but the **execution** of the actual decorator functions happens bottom up. It's just something you have to know. (The compiled code shows why: [§16](#whats-left-in-the-compiled-javascript).)

---

## 6. Property Decorators

There are more places than classes where you can add decorators. You need a class for **any** decorator you want to use, but you don't have to add all decorators directly to the class. A new `Product` class:

```ts
class Product {
  title: string;
  private _price: number;

  set price(val: number) {
    if (val > 0) {
      this._price = val;
    } else {
      throw new Error('Invalid price - should be positive!');
    }
  }

  constructor(t: string, p: number) {
    this.title = t;
    this._price = p;
  }

  getPriceWithTax(tax: number) {
    return this._price * (1 + tax);
  }
}
```

- The `title` and the price get their values in the constructor: the longer route, instead of the constructor shortcut ([Section 6](TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript)).
- `getPriceWithTax` is a utility method that expects a tax rate (a number) and returns `this._price * (1 + tax)`.
- A **setter** for the price ([Section 6](TS_S06.md#6-getters--setters)) controls which values can be set: only values greater than zero (no negative prices). Otherwise, it throws an error. To make that work, the price property is renamed to **`_price`** and made **`private`**, so that you can't reach it directly.

So the class has **two properties**, an **accessor**, and a **method** with a **parameter**. You can add decorators to **all** of these.

### The `Log` decorator

Start with a good old friend: a log decorator, named **`Log`**, to not clash with `Logger`. It can't reuse `Logger`, which was fine-tuned to only work with classes: `Log` won't be added to a class, so it gets **different arguments**. Which arguments a decorator gets depends on **where** you add it. (`Log` is a plain decorator function, not a factory.)

Added to a **property**, the decorator receives **two arguments**:

```ts
function Log(target: any, propertyName: string | Symbol) {
  console.log('Property decorator!');
  console.log(target, propertyName);
}

class Product {
  @Log
  title: string;
  // ...
}
```

| Argument | What it is |
|---|---|
| `target` | for an **instance** property (one you use on an instance, like `title`): the **prototype** of the object that gets created. For a **`static`** property: the **constructor function** (the class). Its type is `any`: you don't know exactly which structure the object will have |
| `propertyName` | simply the **name** of the property: a string, or it could also be a symbol (you don't know what's used as the property identifier) |

It compiles without errors, and the console shows:

```
Property decorator!
[the prototype]  title
```

- The first value is the **prototype** of the object (`Product.prototype`). You know it's the prototype because you see `getPriceWithTax` (**methods** are registered on the prototype of an object, [JS Section 14](../../js/md/JS_S14.md#5-prototypes)), but not the fields (`title`, `_price`): they're stored on **each object**.
- The second value is the property name you're working with: `title`.

When exactly does it execute? No product is ever instantiated. It executes when your class definition is registered by JavaScript: when you define this property, as part of the class (the constructor function, which is created there in the end).

> **Note:** `Symbol` with a capital S is the type of Symbol **wrapper objects**. The type of a symbol key is **`symbol`** (lowercase), so `string | symbol` is the exact type (TypeScript's guidelines say not to use `Number`, `String`, `Boolean`, `Symbol` or `Object` as types). Both compile here.

---

## 7. Accessor & Parameter Decorators

### Accessor decorators

Besides properties, you can add decorators to **accessors** (getters and setters). A new decorator function, **`Log2`**, because it receives **three** arguments:

```ts
function Log2(target: any, name: string, descriptor: PropertyDescriptor) {
  console.log('Accessor decorator!');
  console.log(target);
  console.log(name);
  console.log(descriptor);
}

class Product {
  // ...
  @Log2
  set price(val: number) {
    // ...
  }
  // ...
}
```

| Argument | What it is |
|---|---|
| `target` | again the **prototype** for an instance accessor, or the **constructor function** for a `static` one (so `any`) |
| `name` | the name of the member: the name of the **accessor**, `price`. **Not** `_price`, the property it deals with internally |
| `descriptor` | the **property descriptor** of the accessor, of type **`PropertyDescriptor`**: a type built into TypeScript |

In the console: `Accessor decorator!`, the same prototype as for the property, the name `price`, and the property descriptor:

```js
{ get: undefined, set: [the setter function], enumerable: false, configurable: true }
```

- A **setter** function is defined (`set`), a **getter** isn't (`get: undefined`): `price` only has a setter, no getter.
- It's **not enumerable**, but it **is configurable**: you can change this definition, for example delete it.

([§10](#10-other-decorator-return-types-property-descriptors) explains property descriptors.)

> **Note:** with a getter **and** a setter of the same name, add the decorator to only **one** of them (the first one in the class): `error TS1207: Decorators cannot be applied to multiple get/set accessors of the same name.` The decorator then gets one descriptor with both `get` and `set`.

### Method decorators

You can also add decorators to **methods**: **`Log3`**, added to `getPriceWithTax`.

```ts
function Log3(target: any, name: string | Symbol, descriptor: PropertyDescriptor) {
  console.log('Method decorator!');
  console.log(target);
  console.log(name);
  console.log(descriptor);
}

class Product {
  // ...
  @Log3
  getPriceWithTax(tax: number) {
    return this._price * (1 + tax);
  }
}
```

A method decorator also receives **three** arguments, the **same** as the accessor decorator: the **target** (the prototype for an instance method, the constructor function for a `static` one), the **name** of the method (a string, or a symbol actually) and the **property descriptor**. You could reuse `Log2`, but a new function lets it print `Method decorator!`.

In the console: the same prototype, the name `getPriceWithTax`, and the descriptor of the method. The very same behavior as before basically, just the descriptor is a little bit different, since it's a **method descriptor**, not an **accessor descriptor**:

```js
{ value: [the getPriceWithTax function], writable: true, enumerable: false, configurable: true }
```

| Accessor descriptor | Method descriptor |
|---|---|
| `get` & `set` | `value` & `writable` |
| `enumerable`, `configurable` | `enumerable`, `configurable` |

That's just a **JavaScript** difference, nothing TypeScript specific.

### Parameter decorators

The last place you can add a decorator to: a **parameter**. **`Log4`**, added to the `tax` parameter. You could add one to **every** parameter you get: you don't have to, but you can add them independently to any parameter you want:

```ts
function Log4(target: any, name: string | Symbol, position: number) {
  console.log('Parameter decorator!');
  console.log(target);
  console.log(name);
  console.log(position);
}

class Product {
  // ...
  @Log3
  getPriceWithTax(@Log4 tax: number) {
    return this._price * (1 + tax);
  }
}
```

| Argument | What it is |
|---|---|
| `target` | the same as before (the prototype here) |
| `name` | **not** the name of the parameter, but the name of the **method** in which the parameter is used: `getPriceWithTax` (the same as in the method decorator) |
| `position` | the **position** of the argument: its index in the parameter list, **starting at 0**. `tax` is the first argument, so `0` |

The output of all four decorators, in order:

```
Property decorator!
Accessor decorator!
Parameter decorator!
Method decorator!
```

The parameter decorator isn't the very last output: the execution order is different. A parameter decorator runs **before** the decorator of its method ([§8](#the-full-order)).

> **Note:** on a **constructor** parameter (`constructor(@Log4 t: string, …)`), `target` is the **class** itself, and `name` is **`undefined`**.

These are **all** the places where you can add decorators in TypeScript, and you can do various things with them. The rest of the section shows examples, and libraries and frameworks that make heavy use of decorators, to give you an idea of the power decorators can have.

| Decorator on | Arguments |
|---|---|
| a **class** | the **constructor** function (the class) |
| a **property** | `target`, the property **name** |
| an **accessor** | `target`, the accessor **name**, the **property descriptor** |
| a **method** | `target`, the method **name**, the **property descriptor** |
| a **parameter** | `target`, the **method name**, the parameter's **index** |

`target` is the **prototype** for instance members, and the **class** for `static` members.

---

## 8. When Do Decorators Execute?

First of all: all these decorators run **without** instantiating a product. Create two products:

```ts
const p1 = new Product('Book', 19);
const p2 = new Product('Book 2', 29);
```

It compiles without errors, and the decorator code **doesn't run more often**. It's not the instantiation of the class that matters: no matter if it's a property, method, accessor or parameter decorator, they **all** executed when you **defined** the class.

- They're **not** decorators that run at **runtime**, when you call a method or work with a property. They're **not event listeners** you add to something, so that some code runs when you work with a property.
- Instead, decorators let you do additional **behind-the-scenes setup work** when a class is defined. Back to the **metaprogramming** concept: that's the idea behind decorators, their core use case.
- You **can** make something like that work with decorators, but by tweaking and editing something behind the scenes: the decorator itself really is just a function that executes when your class is defined, and you use it to **set up** some code that should run whenever the thing is called. Or to add **extra metadata**, or **store** some data about a property somewhere else in your project, or in the library you're creating.

That's the pattern of the following examples: decorators add extra functionality behind the scenes, which then sometimes executes when you do something with your class or your method, but which can also do totally different things.

That's also important for the `WithTemplate` decorator: it does **not** add the template whenever you instantiate a person; it adds it whenever you **define** the class. To change that, you'd need extra logic inside the decorator function: for example, store the template in some other data structure of the project, set up when the class is defined, and tap into it whenever you create a new person. Right now, the template is always rendered when the class is defined, not when you create a new instance ([§9](#9-returning-and-changing-a-class-in-a-class-decorator) changes that).

### The full order

When the class is defined, its decorators run in this order:

| Step | What runs |
|---|---|
| 1 | the **instance members**, in the order they're written in the class: for each member, the decorators of its **parameters** (the last parameter first), then its own decorator (property, accessor or method) |
| 2 | the **`static` members**, the same way |
| 3 | the decorators of the **constructor's parameters** |
| 4 | the **class** decorators |

Several decorators on the **same** thing: the **factories** run top to bottom, then the **decorators** bottom up ([§5](#5-adding-multiple-decorators)). (ECMAScript decorators also run when the class is defined, but in a different order: [Section 11](TS_S11.md#6-understanding-decorator-code-execution-order).)

---

## 9. Returning (and Changing) a Class in a Class Decorator

For more advanced things, note that **some** decorators are also capable of **returning** something: class decorators, and also method decorators, for example. Not the decorator function that a decorator factory returns: a **return value inside the decorator function** itself. None of the decorators so far has one.

What you can return, and what TypeScript is able to use, **depends on which kind of decorator** you're working with. In a decorator added to a **class**, you can return a **new constructor function**, which **replaces** the old one: it replaces the class you added the decorator to.

### Returning a new class

In `WithTemplate`'s decorator function, return a new class. The `class` keyword is just **syntactic sugar** to create a constructor function, so in the end you're returning a constructor function:

```ts
function WithTemplate(template: string, hookId: string) {
  return function (originalConstructor: any) {
    return class extends originalConstructor {
      constructor() {
        super();
        const hookEl = document.getElementById(hookId);
        if (hookEl) {
          hookEl.innerHTML = template;
          hookEl.querySelector('h1')!.textContent = this.name;
        }
      }
    };
  };
}
```

- The class **doesn't need a name**. But it can, and **should**, **extend** the constructor you're getting: it's based on the original constructor function, so you **keep all the properties** of the original class. You don't necessarily have to do that, but you don't want to lose your properties.
- To avoid confusion, the parameter is renamed **`originalConstructor`**: the class to which the decorator was added.
- The new class gets its own **constructor**, with **any logic you want**. If you add a constructor in a class that **extends** another class, you have to **call `super()`**: that calls the original constructor function from inside it ([Section 6](TS_S06.md#8-inheritance--protected)).
- The **template rendering logic** moves **out of the decorator function**, **into** this new constructor. Instead of calling the original constructor to get a person, it accesses **`this.name`**: the `name` property value of the instance being created.

So the decorator **replaces** the class, the constructor function it was added to, with a new class (a new constructor function), which still executes the old logic, but also adds its own new logic. Now the template should only be rendered to the DOM if you really **instantiate** the object, and not every time the decorator function is executed, which happens as soon as the class is defined.

### Fixing the types

There's a little complaint about the types not being correct. With `originalConstructor: any`, TypeScript doesn't know that the new class is based on `Person`:

```
error TS1270: Decorator function return type 'typeof (Anonymous class)' is not assignable to type 'void | typeof Person'.
  Type 'typeof (Anonymous class)' is not assignable to type 'typeof Person'.
    Property 'name' is missing in type '(Anonymous class)' but required in type 'Person'.
```

Fix it in three steps.

**1. Make the decorator function generic.** It gets a type `T`, set as the type of `originalConstructor` ([Section 8](TS_S08.md#7-generics--constraints)), and makes clear that this will be a **constructor function**, by using a special **object type** with a **`new`** "property":

```ts
return function <T extends { new (...args: any[]): {} }>(originalConstructor: T) {
  return class extends originalConstructor {
    constructor(...args: any[]) {
      super();
      // ...
    }
  };
};
```

- `new` is a **reserved** name of course, but here it tells TypeScript that `T` will be an object that **can be "newed"**: a constructor function, a function you can call with the `new` keyword to generate a new object.
- The `new` function gets **any amount of arguments** (a **rest parameter**, [Section 5](TS_S05.md#6-rest-parameters)), so it's really flexible regarding the arguments that can be passed to the constructor of the class you're changing. In the end, it returns an **object** (`{}`).
- The same rest parameter goes into the new constructor, so that it's also capable of accepting all the arguments you might get: you can instantiate `Person` with any arguments you want to pass in.

(The same idea as [Section 11](TS_S11.md#typing-target-a-class-type)'s `T extends new (...args: any[]) => any`, written as an object type.)

The only problem left: TypeScript doesn't know that a `name` property exists. Correctly so: you don't know to which class `WithTemplate` will be added, so you don't know if it will have a `name` property:

```
error TS2339: Property 'name' does not exist on type '(Anonymous class)'.
```

**2. Say that the constructor produces an object with a `name`.** The original constructor function won't just produce any object, but an object with a `name` property of type `string`:

```ts
return function <T extends { new (...args: any[]): { name: string } }>(originalConstructor: T) {
```

And that's correct: `WithTemplate` is added to a class that has a `name` property. Comment out `name = 'Max'` in `Person`, and you get an error, because the decorator is added to a class that doesn't fulfil this criterion:

```
error TS1238: Unable to resolve signature of class decorator when called as an expression.
  Argument of type 'typeof Person' is not assignable to parameter of type 'new (...args: any[]) => { name: string; }'.
    Property 'name' is missing in type 'Person' but required in type '{ name: string; }'.
```

**3. Rename the unused `args` to `_`.** `args` isn't used, so compiling fails (`noUnusedParameters`):

```
error TS6133: 'args' is declared but its value is never read.
```

`_` is a valid parameter name, just a special name which TypeScript takes as "I get it, I need to accept it, but I won't use it".

The finished decorator, with the `Rendering template` log from [§5](#5-adding-multiple-decorators) in the new constructor:

```ts
function WithTemplate(template: string, hookId: string) {
  console.log('TEMPLATE FACTORY');
  return function <T extends { new (...args: any[]): { name: string } }>(
    originalConstructor: T
  ) {
    return class extends originalConstructor {
      constructor(..._: any[]) {
        super();
        console.log('Rendering template');
        const hookEl = document.getElementById(hookId);
        if (hookEl) {
          hookEl.innerHTML = template;
          hookEl.querySelector('h1')!.textContent = this.name;
        }
      }
    };
  };
}
```

### Logic that runs when the class is instantiated

It all compiles, and the page still shows **Max**. The interesting thing: **remove** (comment out) the code that instantiates `Person`, so that you only **define** the class and never instantiate it. After the reload, **Max isn't on the screen**: all the decorators still execute, but nothing is rendered anymore.

- The decorator takes advantage of the feature where it **returns** a new value: in the case of the class decorator, a **new constructor function** (a new class), which **replaces** the original class.
- Since the new constructor calls `super()` and the new class **extends** the original one, everything the original class initializes still happens: you keep everything that was in the original class. You don't have to, but you don't want to lose that original data.
- But behind the scenes, the class is replaced by the new custom class, and that lets you add **extra logic that runs when the class is instantiated**, not when it's defined.

Comment the code back in, and Max is rendered again, with your own class that **extends and replaces** the old one. A great first example of the full power you can unleash with decorators: you can define them as functions, with factory functions, and in some decorators, like the class decorator, you can **return** something to replace the thing you added the decorator to, with a new class that keeps the old class but also adds its own custom logic.

With `@Logger('LOGGING')` above it, the console:

```
LOGGER FACTORY
TEMPLATE FACTORY
LOGGING
[the class returned by WithTemplate]
Creating person object...      ← the original constructor, through super()
Rendering template
Person {name: 'Max'}
```

> **Note:** the decorators run bottom up, so `Logger` gets the class **returned by `WithTemplate`**, not the original `Person`.

> **Warning!** `super()` passes **no arguments** to the original constructor. That's fine for this `Person` (its constructor has no parameters), but for a class with `constructor(public name: string)`, `new Person('Anna')` gives `{name: undefined}`. Forward them: `constructor(...args: any[]) { super(...args); … }` (then `args` is used, and it doesn't need the `_` name).

---

## 10. Other Decorator Return Types: Property Descriptors

The class decorator lets you replace the class with a totally different class, or, like here, with one that builds up on the existing class and adds some functionality. You can return values in other decorators too, but **not in all of them**: or rather, not in all of them is the return value **respected**.

| Decorator on | Can return | What TypeScript does with it |
|---|---|---|
| a class | a **new constructor function** (a class) | replaces the class ([§9](#9-returning-and-changing-a-class-in-a-class-decorator)) |
| a method (`Log3`) | a new **property descriptor** | replaces the method's descriptor |
| an accessor (`Log2`) | a new **property descriptor** | replaces the accessor's descriptor |
| a property (`Log`) | nothing | return values aren't supported (not used) |
| a parameter (`Log4`) | nothing | return values aren't supported (not used) |

> **Note:** TypeScript checks this. A property or parameter decorator that returns a typed value → `error TS1271: Decorator function return type is '{ enumerable: boolean; }' but is expected to be 'void' or 'any'.` A method decorator that returns something that isn't a descriptor (`return 5;`) → `error TS1270: Decorator function return type 'number' is not assignable to type 'void | TypedPropertyDescriptor<(tax: number) => number>'.`

### What's a property descriptor?

`Log2` and `Log3` both get the **descriptor** of the thing they're attached to: an accessor is kind of like a method, since a function gets executed there too. The property descriptor is a **vanilla JavaScript** thing: it lets you define a property in more detail. In the console, the accessor's descriptor has `configurable`, `enumerable`, `get` and `set`; the method's descriptor has `configurable`, `enumerable`, `value` and `writable`:

| Key | In | Meaning |
|---|---|---|
| `value` | method descriptor | the value of the property; for a method, the function (a method is just a property with a function as its value) |
| `writable` | method descriptor | whether it can be changed after the object has been created |
| `get` / `set` | accessor descriptor | the getter / setter function: runs when the property is read / assigned |
| `configurable` | both | whether you can change its configuration, and **delete** the property |
| `enumerable` | both | whether it **shows up when you loop** through the object, for example with a `for...in` loop |

For a method, `enumerable` is set to `false` by default: if you use a `for...in` loop on an object, the method isn't printed as a property. (A `for...in` loop on a `Product` object gives only `title` and `_price`.)

- On an **accessor**, you could return a new descriptor which assigns a brand new `set` method, or which suddenly also adds a `get` functionality.
- On a **method**, you return a new descriptor which changes how the method is configured.

Make it clear to TypeScript that you return one, by setting the return type to **`PropertyDescriptor`**: there you can set `get`, `set`, `configurable` or `enumerable`, and change how the accessor or method is configured. There's nothing interesting to do with the accessor here, so the example is a **method** decorator.

---

## 11. Example: an `Autobind` Decorator

A method decorator can return a descriptor, which lets you change the method, or its configuration. First, a very simple button in `index.html`:

```html
<button>Click me</button>
```

When the button is clicked, a method of an object should be executed. A simple dummy class, **`Printer`**:

```ts
class Printer {
  message = 'This works!';

  showMessage() {
    console.log(this.message);
  }
}

const p = new Printer();

const button = document.querySelector('button')!;
button.addEventListener('click', p.showMessage);
```

- `document.querySelector('button')!`: the `!` makes clear to TypeScript that this won't be `null`.
- A `click` event listener should trigger `showMessage`: `p.showMessage` **points at** the method (it isn't executed here).

Click the button, and you get **`undefined`**: the message isn't shown. With an event listener, when you point at a function that should be executed, `this` inside that function doesn't have the same reference as when you call `p.showMessage()` (where `this` is the printer). `addEventListener` binds `this` in the function it executes to the **element** of the event, the **button** ([JS Section 10](../../js/md/JS_S10.md#7-bind)), and the button has no `message`.

A common workaround: **`bind`** `showMessage` to `p`, so that when it executes, `this` inside it refers to `p` again, not to what `addEventListener` wants:

```ts
button.addEventListener('click', p.showMessage.bind(p));   // This works!
```

That's all default JavaScript. Now a decorator to add to this method: it **automatically** binds `this` to the object the method belongs to, **every time** it's called, **no matter where** it's called.

### The `Autobind` decorator

```ts
function Autobind(_: any, _2: string, descriptor: PropertyDescriptor) {
  const originalMethod = descriptor.value;
  const adjDescriptor: PropertyDescriptor = {
    configurable: true,
    enumerable: false,
    get() {
      const boundFn = originalMethod.bind(this);
      return boundFn;
    }
  };
  return adjDescriptor;
}
```

Step by step:

1. **The arguments** (a capital or a lowercase starting character, either works): the **target** (`any`: the prototype here, since it's added to an instance method; the constructor function for a `static` method), the **method name** (a string or a symbol; just `string` is fine here, depending on where you plan to add the decorator and how generic it should be), and the **descriptor** (`PropertyDescriptor`). The same three arguments as `Log3`. The target and the method name aren't needed, so they're named **`_`** and **`_2`**: just to tell TypeScript you're not interested in them, but need to accept them.
2. **`descriptor.value`** is the **original method**: in a method descriptor, the `value` key holds the original function.
3. **`adjDescriptor`**, the adjusted descriptor, is what gets returned: an object of type `PropertyDescriptor`, with everything you can add to a property descriptor. `configurable: true`, `enumerable: false` (so it doesn't show up in `for...in` loops), and, that's new, a **getter**, **instead of** a `value`.
   - With a getter (a method, or a property that holds a function, which is the same), you can execute **extra logic** when someone tries to **access** this property: instead of directly executing the value (the function), you step in and do some extra work first. A getter is basically like a `value` property, with extra logic that runs before the value is returned.
4. **Inside the getter**, `originalMethod.bind(this)` creates the **bound function**. What does `this` refer to in there? It's inside the getter, so `this` refers to whatever is responsible for **triggering** the getter. That's the trick: the getter is triggered by the **concrete object** it belongs to, so `this` is always the object on which the getter is defined. `addEventListener` doesn't overwrite that: the getter is an **extra layer** between the function being executed, the object it belongs to, and the event listener. So it's safe to bind `this` for the original method: `this` inside the original method refers to the exact same object.
5. The getter **returns** the bound function, and the decorator **returns** `adjDescriptor`. TypeScript **replaces** the old method's descriptor (its old configuration) with this new configuration, which adds the extra getter layer.

Add `@Autobind` to `showMessage`, and make sure `bind` is removed from the event listener:

```ts
class Printer {
  message = 'This works!';

  @Autobind
  showMessage() {
    console.log(this.message);
  }
}

const p = new Printer();
p.showMessage();   // This works!

const button = document.querySelector('button')!;
button.addEventListener('click', p.showMessage);   // click → This works!
```

Click `Click me`, and you see `This works!`: `this` is bound correctly. To verify it's really the decorator that makes the difference: remove the binding in the getter (`return originalMethod;`), and a click shows `undefined` again. It's the extra getter layer that ensures `this` is always bound correctly, no matter how you call `showMessage`: directly on the object, or with an event listener.

A neat example of how decorators can build quite amazing functionality, and save you the hassle of manually calling `bind` everywhere.

### When exactly `this` gets fixed

| When | What happens |
|---|---|
| the class is **defined** | `Autobind` runs once: `showMessage` on `Printer.prototype` becomes a **getter** (no `value` anymore) |
| `p.showMessage` is **read** (`addEventListener('click', p.showMessage)`) | the getter runs with `this` = `p` (the object before the dot), and returns `originalMethod.bind(p)`: that bound function is what `addEventListener` gets |
| the button is **clicked** | the button calls the function with `this` = the button, but a bound function ignores that: `this` stays `p` |

> **Note:** every **read** of `p.showMessage` creates a **new** bound function: `p.showMessage === p.showMessage` is `false`. So `button.removeEventListener('click', p.showMessage)` doesn't remove the listener, because it gets a different function. Store the function once (`const handler = p.showMessage;`) and pass `handler` to both.

> **Note:** [Section 11](TS_S11.md#9-a-decorator-based-solution-autobind)'s ECMAScript `autobind` works differently: `addInitializer` stores **one** bound copy on **each object** when it's created. Here, nothing is stored on the object (`Object.keys(p)` is `['message']`): the getter on the prototype binds on every read.

---

## 12. Validation with Decorators: First Steps

One last example: decorators for **validation**. At the bottom of the file, a new `Course` class, with a `title` (a string) and a `price` (a number):

```ts
class Course {
  title: string;
  price: number;

  constructor(t: string, p: number) {
    this.title = t;
    this.price = p;
  }
}
```

It deliberately doesn't use the constructor shortcut, so that **property decorators** can easily be added.

> **Note:** a decorator in front of a constructor-shortcut parameter is a **parameter** decorator, not a property decorator: `constructor(@Required public title: string)` → `error TS1239: Unable to resolve signature of parameter decorator when called as an expression. The runtime will invoke the decorator with 3 arguments, but the decorator expects 2.`

### The problem: data you can't trust

To instantiate a course, you have to pass in a valid title and a valid price. A common scenario in some applications: you **fetch** data from a web resource, and you guess it contains a couple of courses, but you don't know for sure. Or users **enter** the data, and you simply want to create a new course with it: you assume it's right, but it's not guaranteed, so you want to **validate** the input.

To fake that, a simple form in `index.html` (not styled, so not that beautiful, but it has everything needed):

```html
<form>
  <input type="text" placeholder="Course title" id="title" />
  <input type="text" placeholder="Course price" id="price" />
  <button type="submit">Save</button>
</form>
```

(The price input is also of type `text`.) A listener for the form's `submit` event, in `app.ts`:

```ts
const courseForm = document.querySelector('form')!;
courseForm.addEventListener('submit', event => {
  event.preventDefault();
  const titleEl = document.getElementById('title') as HTMLInputElement;
  const priceEl = document.getElementById('price') as HTMLInputElement;

  const title = titleEl.value;
  const price = +priceEl.value;

  const createdCourse = new Course(title, price);
  console.log(createdCourse);
});
```

- `querySelector('form')!`: there will be a form, so this won't be `null`.
- The function gets the **event** object automatically. **`event.preventDefault()`** makes sure the form isn't submitted, so no HTTP request is sent.
- The inputs have ids, so `getElementById`, with **type casting** to `HTMLInputElement` ([Section 2](TS_S02.md#12-type-casting-with-as)) to let TypeScript know about `value`. The constants hold the **elements**: `titleEl` and `priceEl`.
- The **`+`** in front of `priceEl.value` converts it to a **number** ([Section 1](TS_S01.md#the-same-code-in-typescript)).
- TypeScript accepts `new Course(title, price)`: `title` is a string, and `price` a number.

Enter `JavaScript - The Complete Guide` and `199`, click Save, and the course is logged: it seems to work. Unfortunately, it **also** works if you don't enter **anything**:

```
Course {title: '', price: 0}
```

Technically a valid course, but not really valid for the application: you probably want a title that's **not empty**, and a price **greater than zero** (`+''` is `0`). So you want to add **validation**.

Of course, you could add an `if` check before creating the course: is `title.trim().length` greater than zero (not empty), is the price valid, and so on. But then, **whenever** you create a new course, you have to add that validation logic first. Wouldn't it be nice if the validation logic were **included in the `Course` class**, with the help of decorators?

### The plan

A basic idea of how this could be implemented with your own decorators (the course later uses a package that does it in a way more elaborate way: [§15](#class-validator)):

- Two decorators, **`Required`** and **`PositiveNumber`**, added to the properties: `@Required` in front of `title`, `@PositiveNumber` in front of `price`. They **register** this somewhere.
- A third function, **`validate`**: you pass it any object, it looks for the validations **registered** earlier for the object's class, and applies the validation logic. It returns **`true`** if the object is valid, **`false`** if it's not.

```ts
class Course {
  @Required
  title: string;
  @PositiveNumber
  price: number;
  // ...
}

// in the submit listener:
const createdCourse = new Course(title, price);

if (!validate(createdCourse)) {
  alert('Invalid input, please try again!');
  return;
}
console.log(createdCourse);
```

If the result isn't `true`, show an alert (or throw an error) and `return`: only otherwise continue. All of this could be part of a third-party library: you just import `Required`, `PositiveNumber` and `validate`, set up the validators first, and call `validate` at some point. So there are a couple of things to do:

1. When you add a decorator, this must be **stored** somewhere. In the library, that's some kind of **storage** which stores that, for this class and this `title` property, you want it to be required.
2. In `validate`, check the storage: for the **class the object is based on**, is a validator registered for the title, for the price, and so on? Then run the validation logic.

---

## 13. Validation with Decorators: Finished, Step by Step

The lecture builds this quickly, without showing what's inside the registry. This section goes through it step by step.

### The big picture: two moments

The decorators **can't** check a course themselves: they run only **once**, when the class is **defined** ([§8](#8-when-do-decorators-execute)), before any course exists. So the work is split in two:

1. **The decorators write down the rules.** When the `Course` class is defined, `@Required` and `@PositiveNumber` run, and they store "which property of which class needs which check" in one global object: the **registry**, `registeredValidators`.
2. **`validate` applies the rules.** Each time the form is submitted, a new course is created (no decorator runs there), and `validate` looks up the rules for the object's class in the registry, and checks the object's values against them.

```
① ONCE, when the script loads and the class is defined
   class Course {
     @Required        title   →  Required(Course.prototype, 'title')
     @PositiveNumber  price   →  PositiveNumber(Course.prototype, 'price')
   }
   registeredValidators = { Course: { title: ['required'], price: ['positive'] } }

② EVERY time the form is submitted
   new Course(title, price)    →  no decorator runs
   validate(createdCourse)     →  reads registeredValidators.Course, checks title & price → true / false
```

### Step 1: the shape of the registry, `ValidatorConfig`

First, an interface to configure that storage:

```ts
interface ValidatorConfig {
  [property: string]: {
    [validatableProp: string]: string[]; // ['required', 'positive']
  };
}
```

Two **index types** ([Section 7](TS_S07.md#8-index-types)), one inside the other: any number of keys, with any names.

| Level | Key | Value |
|---|---|---|
| outer | the **class name** for which validated properties are registered (e.g. `'Course'`). The placeholder is called `property`, but the key is a **class name** | another object: the inner level |
| inner | the name of a **property** of that class that has validators attached (`validatableProp`, e.g. `'title'`) | an **array of strings**: the list of validators, like `['required']` or `['required', 'positive']` |

The registry, after the `Course` class is defined:

```ts
{
  Course: {
    title: ['required'],
    price: ['positive'],
  },
}
```

### Step 2: the registry, `registeredValidators`

```ts
const registeredValidators: ValidatorConfig = {};
```

- Initially an **empty object**: when the app starts (when the third-party library gets loaded), no validators have been registered yet.
- It's created **once**, outside of all functions, so the decorators and `validate` all work with the **same** object.

### Step 3: the decorators write into the registry

```ts
function Required(target: any, propName: string) {
  registeredValidators[target.constructor.name] = {
    ...registeredValidators[target.constructor.name],
    [propName]: ['required']
  };
}

function PositiveNumber(target: any, propName: string) {
  registeredValidators[target.constructor.name] = {
    ...registeredValidators[target.constructor.name],
    [propName]: ['positive']
  };
}
```

Both are **property decorators**, so they get two arguments ([§6](#6-property-decorators)): the **target** (the **prototype** of the object the property sits on, or the constructor function for a `static` property) and the **property name**. There's no descriptor for properties. Piece by piece:

**`target.constructor.name`: the class name, as the key.**

| Expression | Value | Why |
|---|---|---|
| `target` | `Course.prototype` | the target of a property decorator on an instance property |
| `target.constructor` | `Course` | the **prototype** of the instance has a **`constructor`** key, which points at the constructor function that was used to create the object |
| `target.constructor.name` | `'Course'` | the constructor is a **function**, and every function in JavaScript has a **`name`** property: the function's name |

So the class name is registered as a key in `registeredValidators`. (`target: any`: the decorator works for any class.)

**`[propName]: ['required']`: the property name, as the key.** A dynamically assigned property: a **computed property name** ([JS Section 9](../../js/md/JS_S09.md#10-enhanced-object-literals)), where the key is the **value** of `propName` (`'title'`), not the word `propName`. Its value is an array of strings with the validator, `'required'`. `PositiveNumber` is basically the same, with `'positive'` (or whatever identifier you want to use), and of course it accepts the right arguments.

**`...registeredValidators[target.constructor.name]`: keep what's already there.** The **spread operator** ([Section 5](TS_S05.md#spreading-an-object)) takes the existing key-value pairs registered for this class name, and adds them to the new object **first**; then the new property is added.

- The first time a class registers something, that value is `undefined`. Spreading `undefined` into an object is allowed: `{ ...undefined }` is just `{}`.

What happens when the class is defined (the property decorators run in the order of the properties, `title` first):

| Step | Call | `registeredValidators` after it |
|---|---|---|
| start | | `{}` |
| 1 | `Required(Course.prototype, 'title')` | `{ Course: { title: ['required'] } }` |
| 2 | `PositiveNumber(Course.prototype, 'price')` | `{ Course: { title: ['required'], price: ['positive'] } }` |

So when the class is defined, the properties and their validators are registered in the global config.

### Step 4: `validate` reads the registry and checks the object

`validate` goes through all the registered validators for the object, and runs different logic depending on which validators it finds:

```ts
function validate(obj: any) {
  const objValidatorConfig = registeredValidators[obj.constructor.name];
  if (!objValidatorConfig) {
    return true;
  }
  let isValid = true;
  for (const prop in objValidatorConfig) {
    for (const validator of objValidatorConfig[prop]) {
      switch (validator) {
        case 'required':
          isValid = isValid && !!obj[prop];
          break;
        case 'positive':
          isValid = isValid && obj[prop] > 0;
          break;
      }
    }
  }
  return isValid;
}
```

Line by line:

1. **`registeredValidators[obj.constructor.name]`**: the configuration for the concrete object (`objValidatorConfig`). First find out which constructor function the object is based on: the same logic as in the decorators. The `constructor` property exists on the **prototype** of the object, and thanks to the **prototype chain** ([JS Section 14](../../js/md/JS_S14.md#6-prototypal-inheritance-and-the-prototype-chain)), you can access it directly on the object: JavaScript doesn't find it on the object itself, so it looks in the prototype. `createdCourse.constructor` is `Course`, and its `name` is `'Course'`: the **same key** the decorators used. So `objValidatorConfig` is `{ title: ['required'], price: ['positive'] }`.

   ```
   createdCourse ──prototype──► Course.prototype ──constructor──► Course
   { title, price }             { constructor, … }                name: 'Course'
   ```

2. **`if (!objValidatorConfig) return true;`**: you might try to validate an object for which **nothing** was registered. Then there's nothing to validate, so the object certainly is valid.
3. **`let isValid = true;`**: start with "valid"; a failed check turns it into `false`.
4. **`for (const prop in objValidatorConfig)`**: a **`for...in`** loop goes through the **keys** of an object: all the property names for which validators are registered, `'title'` and `'price'`.
5. **`for (const validator of objValidatorConfig[prop])`**: a **`for...of`** loop ([JS Section 9](../../js/md/JS_S09.md#9-for-of-loop)) goes through the **items** of the array: all the validators of this property, like `'required'` or `'positive'`. It's always an array, even if only one validator was added.
6. **`switch (validator)`** ([JS Section 2](../../js/md/JS_S02.md#19-switch-statement)): one case per validator. (You could also call external functions, based on which validator you find.)
   - **`'required'`**: `obj[prop]` is the property's value on this object (`obj['title']`). It should have a **non-empty** value, so the check is: is it **truthy** ([JS Section 2](../../js/md/JS_S02.md#14-truthy--falsy-values))? The **double bang** `!!` converts it to a real `true` or `false`: the first `!` turns the value into a boolean and flips it, the second one flips it back. `!!''` is `false`, `!!'Max'` is `true`.
   - **`'positive'`**: `obj[prop] > 0` is `true` if the value is greater than zero, otherwise `false`.
7. **`isValid = isValid && …`**: `true && false` is `false`, and once `isValid` is `false`, it stays `false` (`false && anything` is `false`). So the result is only `true` if **every** check passes.
8. **`break`**: leaves the `switch` after the case, so the code doesn't **fall through** into the next case.
9. **`return isValid;`**: after all the loops.

**`obj: any`**: with a more exact type, like `object`, TypeScript complains that it doesn't know whether the object has this property:

```
error TS7053: Element implicitly has an 'any' type because expression of type 'string' can't be used to index type '{}'.
  No index signature with a parameter of type 'string' was found on type '{}'.
```

You could work on the types: for example, turn the validator identifiers into clearly defined types, with [enums](TS_S02.md#enums). But `validate` should work with **any** object, so it's hard to improve this in a way TypeScript likes: with generic types, you'd need to restrict which objects they accept. So `any` might be the best option here, to be really flexible.

A trace, with an empty title and the price `199`:

| `prop` | `validator` | Check | `isValid` |
|---|---|---|---|
| | | | `true` |
| `'title'` | `'required'` | `!!''` → `false` | `true && false` → `false` |
| `'price'` | `'positive'` | `199 > 0` → `true` | `false && true` → `false` |
| | | **result** | `false` → the alert `Invalid input, please try again!` |

### Step 5: the first version, and its two bugs

The lecture doesn't write the final version right away. The **first** version has no spread in the decorators, and **`return`s** inside the `switch`:

```ts
function Required(target: any, propName: string) {
  registeredValidators[target.constructor.name] = {
    [propName]: ['required']
  };
}
// PositiveNumber: the same, with 'positive'

function validate(obj: any) {
  const objValidatorConfig = registeredValidators[obj.constructor.name];
  if (!objValidatorConfig) {
    return true;
  }
  for (const prop in objValidatorConfig) {
    for (const validator of objValidatorConfig[prop]) {
      switch (validator) {
        case 'required':
          return !!obj[prop];
        case 'positive':
          return obj[prop] > 0;
      }
    }
  }
  return true;
}
```

- The **`return true`** at the end: if you don't make it into the loops (for example, a property was registered with an empty array), it's valid by default. With it, the function returns something in all circumstances; without it, `noImplicitReturns` complains: `error TS7030: Not all code paths return a value.`
- The decorators are a very naive version on purpose: "if other validators were registered for this property already, they'd be overwritten; it would be better to first retrieve any existing validators" (to save time, and just show the general idea).

The lecture's tests:

| Title | Price | First version | Final version |
|---|---|---|---|
| (empty) | (empty) | ❌ invalid | ❌ invalid |
| `JavaScript - The Complete Guide` | (empty) | ❌ invalid (the number is wrong) | ❌ invalid |
| `JavaScript - The Complete Guide` | `-1` | ❌ invalid (not positive) | ❌ invalid |
| `JavaScript - The Complete Guide` | `199` | ✅ valid | ✅ valid |
| (empty) | `199` | ✅ **valid: wrong!** | ❌ invalid |

To find the problem, log the property in the `for...in` loop (`console.log(prop)`; breakpoints in the developer tools work too). Click Save, and **only `price`** is logged. There are **two separate bugs**:

**Bug 1: `return` inside the `switch`.** `validate` returns the first time it finds any validator, with its `true` or `false`, and doesn't care about the other validators.

- In the `false` case, that's okay: if one property is invalid, the object is invalid, so there's no need to even look at the others.
- In the `true` case, it's a problem: it returns `true` the first time **one** property meets the expectations, and the other properties are never checked.
- The fix: an **`isValid`** variable, initially `true`, updated with `isValid = isValid && …` instead of returning immediately, then **`break`** (to not fall through), and `return isValid` after all the loops ([Step 4](#step-4-validate-reads-the-registry-and-checks-the-object)). Now all properties are checked, not just the first one JavaScript looks at.

**Bug 2: the decorators overwrite each other.** Without the spread, each decorator assigns a **brand new object** to the class name. `Required` registers the title, then `PositiveNumber` **replaces** the whole `Course` object:

| Step | Call | `registeredValidators` after it |
|---|---|---|
| 1 | `Required(Course.prototype, 'title')` | `{ Course: { title: ['required'] } }` |
| 2 | `PositiveNumber(Course.prototype, 'price')` | `{ Course: { price: ['positive'] } }` ← the title rule is **gone** |

- The fix: the **spread** `...registeredValidators[target.constructor.name]` in both decorators ([Step 3](#step-3-the-decorators-write-into-the-registry)): it takes any existing key-value pairs for that class name and adds them first, before the new one.

**Bug 2** is why the log shows **only** `price`: `title` isn't in the registry at all, so `validate` never even looks at it. (With only bug 1, `title` would be logged first.) That's also why you need **both** fixes:

| Version | Registry for `Course` | Empty title, price `199` | A title, price `-1` |
|---|---|---|---|
| first version | `price` only | ✅ valid (wrong) | ❌ invalid |
| only bug 1 fixed (`isValid`) | `price` only | ✅ valid (wrong) | ❌ invalid |
| only bug 2 fixed (spread) | `title` & `price` | ❌ invalid | ✅ valid (wrong: `return` after the title check) |
| both fixed | `title` & `price` | ❌ invalid | ❌ invalid |

With both fixes, all the tests pass: both fields empty fails, a valid price with an invalid title fails, a valid title with an invalid (or negative) price fails, and both valid succeeds.

> **Warning!** don't forget the **`break`**. Without it, the `'required'` case falls through into the `'positive'` case, so a title is also checked with `> 0` (`'JavaScript - The Complete Guide' > 0` is `false`): **every** course is invalid, even a correct one. The `noFallthroughCasesInSwitch` option ([Section 3](TS_S03.md#7-code-quality-checks)) reports it (`error TS7029: Fallthrough case in switch.`), but this project doesn't turn it on.

### What the end user sees

All of this (the decorators, `validate` and the registry) would be **hidden away** from you, in a third-party library, of course in a more elaborate way. As an end user, you just import these things, add the decorators and call `validate`: a very convenient way of adding validation to your classes.

```ts
class Course {
  @Required
  title: string;
  @PositiveNumber
  price: number;
  // ...
}

if (!validate(createdCourse)) {
  // ...
}
```

### Limits of this naive version

- **One validator per property**: a second decorator on the same property replaces the first one ([§14](#14-fixing-a-validator-bug-several-validators-per-property) fixes it).
- **`!!` is a loose check**: `!!'   '` (only spaces) is `true`, so such a title passes; and on a number property, `@Required` rejects `0`.
- **The key is the class name**: two classes with the same name share one entry. And a class decorator that returns a new anonymous class (like `WithTemplate`) gives the objects a class without a name (`''`): `validate` then finds no rules, and returns `true`.
- **Validator names are plain strings**: a typo like `'requird'` isn't caught by TypeScript.

---

## 14. Fixing a Validator Bug: Several Validators per Property

A text lecture. In the current form, the validation logic still isn't entirely correct: only **one** validator value is stored in the array (e.g. `'required'`), because `[propName]: ['required']` always creates a **new** array. Multiple values should be stored instead, at least potentially.

Add both decorators to the same property, `@Required` and `@PositiveNumber` on `price`. They run bottom up ([§5](#5-adding-multiple-decorators)), so `PositiveNumber` runs first:

| Step | Call | `registeredValidators.Course` after it |
|---|---|---|
| 1 | `Required` on `title` | `{ title: ['required'] }` |
| 2 | `PositiveNumber` on `price` | `{ title: ['required'], price: ['positive'] }` |
| 3 | `Required` on `price` | `{ title: ['required'], price: ['required'] }` ← `'positive'` is **gone** |

Here's how to adjust the code to make that work:

```ts
const registeredValidators: ValidatorConfig = {};

function Required(target: any, propName: string) {
  registeredValidators[target.constructor.name] = {
    ...registeredValidators[target.constructor.name],
    [propName]: [...(registeredValidators[target.constructor.name]?.[propName] ?? []), 'required']
  };
}

function PositiveNumber(target: any, propName: string) {
  registeredValidators[target.constructor.name] = {
    ...registeredValidators[target.constructor.name],
    [propName]: [...(registeredValidators[target.constructor.name]?.[propName] ?? []), 'positive']
  };
}
```

The new array, from the inside out:

| Part | Gives |
|---|---|
| `registeredValidators[target.constructor.name]` | the rules of this class, or `undefined` if nothing is registered for the class yet |
| `?.[propName]` | **optional chaining** with square brackets ([Section 2](TS_S02.md#the--operator-optional-chaining)): `undefined` instead of an error if the class has no entry yet; otherwise the validators of this property, or `undefined` |
| `?? []` | **nullish coalescing** ([Section 2](TS_S02.md#15-nullish-coalescing)): an empty array instead of `undefined` |
| `[...( … ), 'required']` | a **new array**: the existing validators of the property, then `'required'` |

- Without `?.`: for the first property of a class, `registeredValidators['Course']` is `undefined`, and reading `['title']` from it crashes: `TypeError: Cannot read properties of undefined (reading 'title')`.
- Without `?? []`: spreading `undefined` into an **array** crashes: `TypeError: undefined is not iterable`. (Unlike an object: `{ ...undefined }` is fine.)

With the fix, step 3 in the table gives `price: ['positive', 'required']`, and `validate` runs both checks for `price`. (For even more possible refactorings, the lecture links to a thread in the course's Q&A.)

---

## 15. Decorators in Libraries & Frameworks

That was a lot of decorators: how you work with them, configure them, and what you can do with them. This hopefully shows the complexity, but also the power of decorators, and how you can think about them. You're not only able to create your own: there's a rich **ecosystem** of packages and frameworks that rely on decorators.

### class-validator

Search for "ts class validator", and you find **class-validator**: a package with a more elaborate implementation of this section's custom validation logic.

- Add it to any project, import a bunch of decorators, or **decorator factories** (you execute them, like `@Length(10, 20)` in [Section 11](TS_S11.md#2-what-are-decorators-ecmascript-vs-experimental-decorators)), and add them to your properties, with or without some extra configuration, depending on the validator.
- Behind the scenes, it manages such a **registry** (a configuration object, in the end), which stores your validator setup for the different properties in your different classes.
- It gives you a **`validate`** method, which you also import from the package: execute it and pass your object to it, to apply all the validation logic you set up in the class.

So it's basically doing what this section did, just with more validators, and with all the heavy lifting done for you. But it helps to understand how this generally works, since you built a more naive version on your own.

### Angular

**Angular** ([§4](#the-same-idea-in-angular)) heavily relies on decorators, like the **component** decorator, which lets you assign some **dynamic HTML** code that taps into properties of your classes (with a special syntax added by Angular), to render dynamic content onto the screen. Angular does more than just offer these decorators, but the decorators are a **core part** of Angular.

### NestJS

**NestJS** is a **server-side** JavaScript framework for **Node.js**, which also heavily uses TypeScript and embraces decorators:

- decorators define **controllers** and **routes**: the methods (HTTP methods) users have to use on their HTTP requests to trigger certain functions,
- and a lot of other decorators **extract data** from incoming requests, and so on.

The framework offers all these decorators, so you just add them to your properties, methods and classes to add extra functionality, which the framework in turn takes into account when it executes your code.

So again: decorators are used for **metaprogramming**, to add extra configuration and extra logic, which is then taken into account by the code of the framework that executes your code, or works together with it.

### Useful resources

- More on decorators: `https://www.typescriptlang.org/docs/handbook/decorators.html`

---

## 16. The Complete `app.ts` & the Compiled JavaScript

### `index.html`

```html
<body>
  <div id="app"></div>
  <button>Click me</button>
  <form>
    <input type="text" placeholder="Course title" id="title" />
    <input type="text" placeholder="Course price" id="price" />
    <button type="submit">Save</button>
  </form>
</body>
```

### `src/app.ts`

The finished code (`code/12-experimental-decorators/src/app.ts` in the course repo), with the [§14](#14-fixing-a-validator-bug-several-validators-per-property) fix in `Required` and `PositiveNumber`:

```ts
function Logger(logString: string) {
  console.log('LOGGER FACTORY');
  return function(constructor: Function) {
    console.log(logString);
    console.log(constructor);
  };
}

function WithTemplate(template: string, hookId: string) {
  console.log('TEMPLATE FACTORY');
  return function<T extends { new (...args: any[]): { name: string } }>(
    originalConstructor: T
  ) {
    return class extends originalConstructor {
      constructor(..._: any[]) {
        super();
        console.log('Rendering template');
        const hookEl = document.getElementById(hookId);
        if (hookEl) {
          hookEl.innerHTML = template;
          hookEl.querySelector('h1')!.textContent = this.name;
        }
      }
    };
  };
}

// @Logger('LOGGING - PERSON')
@Logger('LOGGING')
@WithTemplate('<h1>My Person Object</h1>', 'app')
class Person {
  name = 'Max';

  constructor() {
    console.log('Creating person object...');
  }
}

const pers = new Person();

console.log(pers);

// ---

function Log(target: any, propertyName: string | Symbol) {
  console.log('Property decorator!');
  console.log(target, propertyName);
}

function Log2(target: any, name: string, descriptor: PropertyDescriptor) {
  console.log('Accessor decorator!');
  console.log(target);
  console.log(name);
  console.log(descriptor);
}

function Log3(
  target: any,
  name: string | Symbol,
  descriptor: PropertyDescriptor
) {
  console.log('Method decorator!');
  console.log(target);
  console.log(name);
  console.log(descriptor);
}

function Log4(target: any, name: string | Symbol, position: number) {
  console.log('Parameter decorator!');
  console.log(target);
  console.log(name);
  console.log(position);
}

class Product {
  @Log
  title: string;
  private _price: number;

  @Log2
  set price(val: number) {
    if (val > 0) {
      this._price = val;
    } else {
      throw new Error('Invalid price - should be positive!');
    }
  }

  constructor(t: string, p: number) {
    this.title = t;
    this._price = p;
  }

  @Log3
  getPriceWithTax(@Log4 tax: number) {
    return this._price * (1 + tax);
  }
}

const p1 = new Product('Book', 19);
const p2 = new Product('Book 2', 29);

function Autobind(_: any, _2: string, descriptor: PropertyDescriptor) {
  const originalMethod = descriptor.value;
  const adjDescriptor: PropertyDescriptor = {
    configurable: true,
    enumerable: false,
    get() {
      const boundFn = originalMethod.bind(this);
      return boundFn;
    }
  };
  return adjDescriptor;
}

class Printer {
  message = 'This works!';

  @Autobind
  showMessage() {
    console.log(this.message);
  }
}

const p = new Printer();
p.showMessage();

const button = document.querySelector('button')!;
button.addEventListener('click', p.showMessage);

// ---

interface ValidatorConfig {
  [property: string]: {
    [validatableProp: string]: string[]; // ['required', 'positive']
  };
}

const registeredValidators: ValidatorConfig = {};

function Required(target: any, propName: string) {
  registeredValidators[target.constructor.name] = {
    ...registeredValidators[target.constructor.name],
    [propName]: [...(registeredValidators[target.constructor.name]?.[propName] ?? []), 'required']
  };
}

function PositiveNumber(target: any, propName: string) {
  registeredValidators[target.constructor.name] = {
    ...registeredValidators[target.constructor.name],
    [propName]: [...(registeredValidators[target.constructor.name]?.[propName] ?? []), 'positive']
  };
}

function validate(obj: any) {
  const objValidatorConfig = registeredValidators[obj.constructor.name];
  if (!objValidatorConfig) {
    return true;
  }
  let isValid = true;
  for (const prop in objValidatorConfig) {
    for (const validator of objValidatorConfig[prop]) {
      switch (validator) {
        case 'required':
          isValid = isValid && !!obj[prop];
          break;
        case 'positive':
          isValid = isValid && obj[prop] > 0;
          break;
      }
    }
  }
  return isValid;
}

class Course {
  @Required
  title: string;
  @PositiveNumber
  price: number;

  constructor(t: string, p: number) {
    this.title = t;
    this.price = p;
  }
}

const courseForm = document.querySelector('form')!;
courseForm.addEventListener('submit', event => {
  event.preventDefault();
  const titleEl = document.getElementById('title') as HTMLInputElement;
  const priceEl = document.getElementById('price') as HTMLInputElement;

  const title = titleEl.value;
  const price = +priceEl.value;

  const createdCourse = new Course(title, price);

  if (!validate(createdCourse)) {
    alert('Invalid input, please try again!');
    return;
  }
  console.log(createdCourse);
});
```

When the page loads, the console shows (one decorated thing after the other: `Person`, then `Product`, then `Printer`):

```
LOGGER FACTORY
TEMPLATE FACTORY
LOGGING
[the class returned by WithTemplate]
Creating person object...
Rendering template
Person {name: 'Max'}
Property decorator!
[the prototype]  title
Accessor decorator!
[the prototype]
price
{ get: undefined, set: [the setter], enumerable: false, configurable: true }
Parameter decorator!
[the prototype]
getPriceWithTax
0
Method decorator!
[the prototype]
getPriceWithTax
{ value: [the method], writable: true, enumerable: false, configurable: true }
This works!
```

Then a click on the button logs `This works!`, and the form logs the course, or shows the alert.

### What's left in the compiled JavaScript

`tsc` (with `target` `es6`) adds two **helper functions** at the top of `dist/app.js`:

```js
"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __param = (this && this.__param) || function (paramIndex, decorator) {
    return function (target, key) { decorator(target, key, paramIndex); }
};
```

Each decorated thing becomes a **plain function call**, right **after** the class definition (shortened):

```js
let Person = class Person {
    constructor() {
        this.name = 'Max';
        console.log('Creating person object...');
    }
};
Person = __decorate([
    Logger('LOGGING'),
    WithTemplate('<h1>My Person Object</h1>', 'app')
], Person);

// ...
__decorate([
    Log
], Product.prototype, "title", void 0);
__decorate([
    Log2
], Product.prototype, "price", null);
__decorate([
    Log3,
    __param(0, Log4)
], Product.prototype, "getPriceWithTax", null);
```

- The calls come right after the class: decorators run **once**, when the class is **defined** ([§8](#8-when-do-decorators-execute)).
- `[Logger('LOGGING'), WithTemplate(…)]`: the array is built **top to bottom**, so the **factories** run in the written order. `__decorate` loops from the **last** element to the first (`i = decorators.length - 1; i >= 0; i--`), so the **decorators** run **bottom up** ([§5](#5-adding-multiple-decorators)).
- **Class**: `d(r)` gets only the class. `|| r`: if a decorator returns nothing, the class stays; if it returns a class, that one is used, and `Person = __decorate(…)` puts it in place of the original class ([§9](#9-returning-and-changing-a-class-in-a-class-decorator)).
- **Accessor & method** (`null`): `__decorate` reads the current descriptor with `Object.getOwnPropertyDescriptor`, passes it as the third argument, and `Object.defineProperty` puts the descriptor (the returned one, if there is one) on the prototype. That's how `Autobind`'s getter replaces the method.
- **Property** (`void 0`, which is `undefined`): there's no descriptor.
- **Parameter**: `__param(0, Log4)` wraps `Log4`, so that it gets the index `0` as its third argument. It's listed **after** `Log3`, so it runs **before** it.
- `Reflect.decorate` only exists when a library such as `reflect-metadata` adds it; otherwise, the `for` loop runs.

With `target` `es6`, newer syntax is rewritten too: the object spread in `Required` and `PositiveNumber` becomes `Object.assign(…)`, and `?.` and `??` become `=== null || … === void 0` checks. Fields with a value (`name = 'Max'`) become assignments in the constructor, and fields without a value (`title: string;`) aren't in the JavaScript at all.

---

## 17. Cheat Sheet

| Decorator on | Arguments | Return value |
|---|---|---|
| a **class** | `constructor` (the class) | a **new class** (`class extends originalConstructor`) replaces the class |
| a **property** | `target`, `propertyName` | not supported (❌ TS1271) |
| an **accessor** | `target`, `name`, `descriptor` (`get`, `set`, …) | a new **`PropertyDescriptor`** |
| a **method** | `target`, `name`, `descriptor` (`value`, `writable`, …) | a new **`PropertyDescriptor`** |
| a **parameter** | `target`, the **method** name, `position` (index from 0) | not supported (❌ TS1271) |

`target` is the **prototype** for instance members, and the **class** for `static` members (and for constructor parameters).

| Rule | Detail |
|---|---|
| `"experimentalDecorators": true` | required; without it, decorators are ECMAScript decorators ([Section 11](TS_S11.md)), with different arguments |
| A decorator is just a **function** | `@Logger` **points at** it; accepting too few arguments → ❌ TS1329 |
| **Decorator factory** | a function that returns a decorator; `@Logger('…')` **executes** it; forgetting `()` → ❌ TS1238 |
| Runs **once** | when the class is **defined**, not when it's instantiated |
| Order | instance members in class order (parameters before their method), `static` members, constructor parameters, class |
| Several on one thing | **factories** top → bottom, **decorators** bottom → up |
| Unused parameters | name them `_`, `_2` (`noUnusedParameters`, ❌ TS6133) |
| A class type for a generic | `T extends { new (...args: any[]): { name: string } }` |
| Get / set pair | decorate only one of them (❌ TS1207) |

| | ECMAScript decorators ([Section 11](TS_S11.md)) | Experimental decorators |
|---|---|---|
| `experimentalDecorators` | off | `true` |
| A class decorator gets | the class + a `ClassDecoratorContext` | the class |
| A method decorator gets | the method + a `ClassMethodDecoratorContext` | `target`, name, descriptor |
| A field / property decorator gets | `undefined` + a `ClassFieldDecoratorContext` | `target`, name |
| Getters & setters | separate getter and setter decorators | one accessor decorator per `get`/`set` pair |
| Parameter decorators | ❌ TS1206 | ✅ `target`, method name, index |
| Changing a method | return a new function | return a new descriptor |
| Order | methods → fields → class | members in class order → `static` members → constructor parameters → class |
| `autobind` | `addInitializer` + `bind`: a bound copy on each object | a getter in the descriptor: binds on every read |

```ts
// What each decorator gets:
//   class:      (constructor)
//   property:   (target, propertyName)
//   accessor:   (target, name, descriptor)     descriptor: { get, set, enumerable, configurable }
//   method:     (target, name, descriptor)     descriptor: { value, writable, enumerable, configurable }
//   parameter:  (target, methodName, position)
// target = the prototype (instance members) or the class (static members)

// CLASS DECORATOR in a FACTORY: return a new class to run code for every new object
function WithTemplate(template: string, hookId: string) {          // the factory: @WithTemplate('…', 'app')
  return function <T extends { new (...args: any[]): { name: string } }>(originalConstructor: T) {
    return class extends originalConstructor {                      // replaces the class
      constructor(...args: any[]) {
        super(...args);                                             // forward the arguments
        const hookEl = document.getElementById(hookId);             // runs for EVERY new object
        if (hookEl) {
          hookEl.innerHTML = template;
          hookEl.querySelector('h1')!.textContent = this.name;
        }
      }
    };
  };
}

// METHOD DECORATOR returning a descriptor: `this` is always the object
function Autobind(_: any, _2: string, descriptor: PropertyDescriptor) {
  const originalMethod = descriptor.value;          // the original method
  const adjDescriptor: PropertyDescriptor = {
    configurable: true,
    enumerable: false,
    get() {                                         // runs on every read of obj.method
      return originalMethod.bind(this);             // this = the object the method is read from
    }
  };
  return adjDescriptor;                             // replaces the method's descriptor
}

// VALIDATION: the decorators write the rules (once), validate() applies them (every time)
interface ValidatorConfig {
  [className: string]: {
    [validatableProp: string]: string[];            // e.g. { Course: { title: ['required'] } }
  };
}

const registeredValidators: ValidatorConfig = {};

function Required(target: any, propName: string) {  // target = Course.prototype
  registeredValidators[target.constructor.name] = {                  // key: 'Course'
    ...registeredValidators[target.constructor.name],                // keep the other properties' rules
    [propName]: [...(registeredValidators[target.constructor.name]?.[propName] ?? []), 'required']  // keep this property's rules
  };
}

function validate(obj: any) {
  const objValidatorConfig = registeredValidators[obj.constructor.name];   // found through the prototype
  if (!objValidatorConfig) {
    return true;                                    // nothing registered → valid
  }
  let isValid = true;
  for (const prop in objValidatorConfig) {          // keys: 'title', …
    for (const validator of objValidatorConfig[prop]) {   // items: 'required', …
      switch (validator) {
        case 'required':
          isValid = isValid && !!obj[prop];         // not `return`: check every property
          break;                                    // no fall-through
      }
    }
  }
  return isValid;
}

@WithTemplate('<h1>My Person Object</h1>', 'app')
class Person {
  name = 'Max';
}

class Printer {
  message = 'This works!';

  @Autobind
  showMessage() {
    console.log(this.message);
  }
}

class Course {
  @Required
  title: string;

  constructor(t: string) {
    this.title = t;
  }
}

new Person();                                                   // renders the template
document.querySelector('button')!.addEventListener('click', new Printer().showMessage);   // This works!
console.log(validate(new Course('')));                          // false
```

**Summary:** **experimental decorators** are the **older**, TypeScript-only decorators (**`"experimentalDecorators": true`**), the kind most existing projects use. A decorator is a **function** attached with **`@`**, and it runs **once, when the class is defined**. Its arguments depend on where it's attached: a **class** decorator gets the **constructor**; **property** decorators get the **target** (the prototype, or the class for `static` members) and the **name**; **accessor** and **method** decorators also get the **property descriptor**; **parameter** decorators get the target, the **method name** and the **index**. A **decorator factory** returns a decorator, so it can be configured (`@Logger('LOGGING')`); several decorators: **factories top to bottom, decorators bottom up**. A class decorator can **return a new class** that extends the original (`T extends { new (...args: any[]): { name: string } }`), to run logic **for every new object**; method and accessor decorators can **return a new property descriptor**, like **`Autobind`**, whose **getter** returns the method **bound** to the object. Validation with decorators: **`@Required`** and **`@PositiveNumber`** store rules in a **registry** keyed by **`target.constructor.name`** and the property name (with **spread** so they don't overwrite each other, and **`?.`** + **`??`** for several validators per property), and **`validate`** looks up `obj.constructor.name` and checks **every** property (`isValid = isValid && …`, `break`), as **class-validator**, **Angular** and **NestJS** do on a bigger scale.
