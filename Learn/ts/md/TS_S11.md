# TS Section 11 — ECMAScript Decorators (Quick Revision)


**The section:** a **decorator** is code that you **attach to other code** to **change how it works**: a **metaprogramming** feature (code that interacts with other code). A decorator is **just a function**, attached with an **`@`** and its name (`@logger`), and only to **classes** and their **methods**, **fields**, **getters** and **setters** (never to a plain function or a variable). TypeScript supports **two kinds**: the official **ECMAScript decorators** (a JavaScript feature, which TypeScript already compiles for older engines) and the older **experimental decorators** (TypeScript only, they need `"experimentalDecorators": true`, covered in the next section). This section is about the ECMAScript ones. Each decorator gets **two arguments**: the **`target`** (the class, the method function, or `undefined` for a field) and a **context object** (`ClassDecoratorContext`, `ClassMethodDecoratorContext`, `ClassFieldDecoratorContext`) with the `kind`, the `name` and **`addInitializer`**, among others. Decorator code runs **once, when the class is defined**, not when it's instantiated. A decorator can **return a replacement**: a **new class** (`class extends target`), a **new method** (which calls the original with `target.apply(this)`), or, for a field, a **function** that gets the **initial value** and returns the value to use. The section builds a **`logger`** class decorator, an **`autobind`** method decorator (keeps `this` working when a method is passed around, with `addInitializer` and `bind`) and a field decorator, turned into a configurable **decorator factory** (`@replacer('')`): a function that **returns** a decorator.

---

## Table of Contents

1. [About This Section & the Project Setup](#1-about-this-section--the-project-setup)
2. [What Are Decorators? ECMAScript vs Experimental Decorators](#2-what-are-decorators-ecmascript-vs-experimental-decorators)
3. [The Different Types of Decorators](#3-the-different-types-of-decorators)
4. [Building a First Decorator](#4-building-a-first-decorator)
5. [A Class Decorator That Changes the Class](#5-a-class-decorator-that-changes-the-class)
6. [Understanding Decorator Code Execution Order](#6-understanding-decorator-code-execution-order)
7. [Creating a Method Decorator](#7-creating-a-method-decorator)
8. [Using Decorators to Solve a Common Problem: Losing `this`](#8-using-decorators-to-solve-a-common-problem-losing-this)
9. [A Decorator-based Solution: `autobind`](#9-a-decorator-based-solution-autobind)
10. [Replacing Methods with Decorators](#10-replacing-methods-with-decorators)
11. [Introducing the Field Decorator](#11-introducing-the-field-decorator)
12. [Configurable Decorators with Factories](#12-configurable-decorators-with-factories)
13. [The Complete `decorators.ts`](#13-the-complete-decoratorsts)
14. [Cheat Sheet](#14-cheat-sheet)

---

## 1. About This Section & the Project Setup

This section explores **decorators**: what exactly they are, why this feature exists, and how you can build and use your own decorators. Class, method and field decorators, to be precise. It also covers:

- the idea behind **decorator factories**, and their purpose ([§12](#12-configurable-decorators-with-factories)),
- the **two different kinds** of decorators in TypeScript: the official **ECMAScript decorators**, and the **experimental** (or **legacy**) decorators. Why both kinds exist, and what the differences are ([§2](#2-what-are-decorators-ecmascript-vs-experimental-decorators)).

The slides sum it up as: decorators **what & why**, creating **class, method & property decorators**, **decorator factories**, and **official decorators vs experimental decorators**. This section builds **ECMAScript** decorators; the experimental ones get their own section (Section 12).

### The project setup

A brand-new, basically empty project: a standard `tsconfig.json` and one empty code file, **`decorators.ts`**. In the course repo, the finished code is in `code/11-decorators/` (this section has no attached files). The `tsconfig.json` is the standard `tsc --init` file with `target` set to `es2022` and `strict` on, like in [Section 6](TS_S06.md#the-project-setup). The options it turns on, plus the one that matters most in this section:

```jsonc
{
  "compilerOptions": {
    "target": "es2022",
    // "experimentalDecorators": true,   /* Enable experimental support for legacy experimental decorators. */
    "module": "commonjs",
    "esModuleInterop": true,
    "forceConsistentCasingInFileNames": true,
    "strict": true,
    "skipLibCheck": true
  }
}
```

**`experimentalDecorators` is not set to `true`**: it's commented out. If it were `true`, you'd be building the older kind of decorators ([§2](#two-kinds-of-decorators)), and this section's code wouldn't compile.

`tsc` compiles `decorators.ts` into `decorators.js`, next to it (there's no `outDir`), and `node decorators.js` runs it.

> **Note:** tsc 7's `tsc --init` file doesn't list `experimentalDecorators` at all. An option that isn't set is `false`, which is exactly what ECMAScript decorators need.

---

## 2. What Are Decorators? ECMAScript vs Experimental Decorators

Decorators, not just in TypeScript but in programming in general (other programming languages have this feature too), are a **metaprogramming** feature. Metaprogramming is simply **code that you write that interacts with other code**, where that other code makes up the actual application, so to say.

Typically, decorators look something like this (this is how they're used in TypeScript; this one comes from **class-validator**, a third-party library):

```ts
import { Length } from 'class-validator';

class Post {
  @Length(10, 20)
  title = '';
}
```

- They start with an **`@`** symbol, in front of the **decorator name**.
- They **may take arguments**, but they don't have to.
- They're **attached to things**: here, to a property of a class ([§3](#3-the-different-types-of-decorators) lists what you can attach them to).
- The decorator that's attached to a thing **changes** that thing. `@Length` adds **validation logic** to the `title` property: it ensures that `title` has a certain **min and max length**, and can reject values you might want to assign to it.

You can implement **any kind of logic** with decorators. The core idea: **decorators let you write code that changes the behavior of other code**.

Another very popular example is the **Angular** framework. It uses decorators on classes and other things, to turn those classes into reusable HTML elements (kind of) and to do other things: decorators change the behavior of a class, and turn it into something **more than a simple class**.

Decorators are a **totally optional** feature: you'll typically write many applications that don't use decorators at all. But they can be useful.

> **Note:** class-validator is built for the **experimental** decorators. With this section's setup, `@Length(10, 20)` fails: `error TS1240: Unable to resolve signature of property decorator when called as an expression. Argument of type 'undefined' is not assignable to parameter of type 'Object'.` With `"experimentalDecorators": true`, it compiles.

### Two kinds of decorators

TypeScript supports **two kinds** of decorators: two different approaches, or ways of writing them. You can build both kinds with TypeScript.

| | ECMAScript decorators | Experimental decorators |
|---|---|---|
| What they are | the **official** decorators: a **JavaScript** feature | an **older version** of the decorators proposal, which **didn't make it** into JavaScript |
| Without TypeScript? | yes, once JavaScript engines implement them | no: **only TypeScript** supports them |
| `tsconfig.json` | `experimentalDecorators` **not** `true` | `"experimentalDecorators": true` is **required** |
| The decorator function gets | `target` & a context object ([§4](#the-two-arguments-target--ctx)) | different arguments (a different syntax) |
| Where you see them | the **future** of decorators | **existing** projects that use decorators in TypeScript |
| In this course | **this section** | Section 12 |

**ECMAScript decorators:**

- You don't need TypeScript to build them. To be precise: at the time of the recording, the feature was a **stage 3 proposal**. That means it has been **recommended for implementation**: the browser engines, and all the other engines that execute JavaScript code, should support it in the future. Once they do, you can build these decorators with **just JavaScript**.
- TypeScript **already** supports them (since TypeScript 5.0). Before all engines implement the feature, and depending on the **`target`** in `tsconfig.json` ([Section 3](TS_S03.md#target-which-javascript-version-is-produced)), TypeScript compiles the decorator code to code that also works in older engines and browsers. So you can use the feature **today**, with TypeScript.

**Experimental decorators:**

- Built with a **different syntax**, and **only available in TypeScript**.
- They reflect an **older version** of the implementation proposal for decorators: one that didn't make it to stage 3, and that's not going to be implemented in vanilla JavaScript.
- TypeScript started supporting this old proposal many, many years ago, still does, and will for the foreseeable future.
- To build them, you **must** set **`experimentalDecorators`** to **`true`** in `tsconfig.json`.
- Definitely still worth learning: existing projects that use decorators in TypeScript use this older approach.

> **Note:** the `target` decides what happens to ECMAScript decorators. With `es2022` (and older), TypeScript rewrites them into plain JavaScript ([§13](#whats-left-in-the-compiled-javascript)). With `esnext`, it keeps the `@` syntax as it is, and Node.js 24 can't run that: `SyntaxError: Invalid or unexpected token` at `@logger`.

> **Note:** with `"experimentalDecorators": true`, this section's decorators don't compile, because experimental decorators get **different arguments**: `error TS1238: Unable to resolve signature of class decorator when called as an expression. The runtime will invoke the decorator with 1 arguments, but the decorator expects 2.`

---

## 3. The Different Types of Decorators

Not the two **kinds** (the two syntaxes from [§2](#two-kinds-of-decorators)), but the different **types** of decorators. Decorators are an **object-oriented programming** feature: the decorators you build can only be used with **classes**, their **methods**, their **fields**, or **getters and setters**. So you can build decorators that are attached to:

- entire **classes** ([§4](#4-building-a-first-decorator)–[§6](#6-understanding-decorator-code-execution-order)),
- class **methods** ([§7](#7-creating-a-method-decorator)–[§10](#10-replacing-methods-with-decorators)),
- class **fields** ([§11](#11-introducing-the-field-decorator)–[§12](#12-configurable-decorators-with-factories)),
- **getters** and/or **setters** ([Section 6](TS_S06.md#6-getters--setters)).

You **can't** build a decorator that's attached to a **function** that's not part of a class, or to a **variable**: there's no such feature for non-class things in your code.

```ts
@fieldLogger
function greet() {}   // ❌

@fieldLogger
const age = 35;       // ❌
```

```
error TS1206: Decorators are not valid here.
```

This section builds **class**, **method** and **field** decorators: how to build them, type them, and use them.

> **Note:** getter and setter decorators (not built in the lectures) work like method decorators: the `target` is the getter or setter function, and the context is a `ClassGetterDecoratorContext` or a `ClassSetterDecoratorContext` (`kind: 'getter'` / `'setter'`). Return a function to replace the getter or setter.

> **Note:** every type of decorator gets its **own context type** ([§4](#the-two-arguments-target--ctx)), so TypeScript checks that a decorator is attached to the right kind of thing. A method decorator on a class → `error TS1238: Unable to resolve signature of class decorator when called as an expression.`; a field decorator on a method → `error TS1241: Unable to resolve signature of method decorator when called as an expression.` (… `Type '"method"' is not assignable to type '"field"'.`).

---

## 4. Building a First Decorator

Decorators are an OOP feature, so start with a **class** to attach a decorator to. A very simple `Person` class (it's just a demo): a public `name` property and a `greet` method:

```ts
class Person {
  name = 'Max';

  greet() {
    console.log('Hi, I am ' + this.name);
  }
}
```

Now a decorator that's attached to the **entire class**, to interact with it. For that, create a **function**, because **decorators are just functions**. That's super important: a decorator is a function written in a certain way, receiving a certain amount of arguments, and so on, but **just a function** in the end. It's named `logger` (the name is up to you), because it should log information about the class it's attached to:

```ts
function logger() {}

@logger
class Person {
  // ...
}
```

- Add a decorator with the **`@`** symbol, then the **name of the function** you want to use as a decorator. Put it in front of the class: in the same line (`@logger class Person {`) or in the line before it.
- You **don't execute** the function (no parentheses): you just **point at it**, so to say.
- The same `@` adds a decorator to a class, a field, a method, a getter or a setter.

That's the general idea: code that interacts with other code. Here, the `logger` function interacts with the `Person` class, potentially changing it or its behavior. (class-validator works the same way: it exposes a bunch of decorators which you add to class properties, so that the validation rules you attach run whenever you assign a value to one of these properties.)

But `logger` isn't a valid decorator function yet. A pretty clear error message:

```
error TS1329: 'logger' accepts too few arguments to be used as a decorator here. Did you mean to call it first and write '@logger()'?
```

### The two arguments: `target` & `ctx`

An **ECMAScript** decorator accepts **two arguments** (it's different for the experimental decorators):

1. **`target`**: the **thing you're attaching the decorator to**. Here, the **class**. Its type is a bit more complex, so it's `any` for the moment ([§5](#typing-target-a-class-type) types it properly). With just this parameter, the error already goes away.
2. **`ctx`** (context): an **object with information** about that thing. Its type is **`ClassDecoratorContext`**, a type built into TypeScript.

```ts
function logger(target: any, ctx: ClassDecoratorContext) {
  console.log('logger decorator');
  console.log(target);
  console.log(ctx);
}

@logger
class Person {
  name = 'Max';

  greet() {
    console.log('Hi, I am ' + this.name);
  }
}
```

That's a valid class decorator. The class is **only defined**: there's no other code in the file, and the class is never instantiated. Theoretically, this program doesn't do much, since defining a class on its own doesn't. But compile it and run `decorators.js`, and you get output:

```
logger decorator
[class Person]
{
  kind: 'class',
  name: 'Person',
  metadata: undefined,
  addInitializer: [Function (anonymous)]
}
```

`logger decorator`, then the **class** itself (the `target`), then the **context object**:

| Property | Value | Meaning |
|---|---|---|
| `kind` | `'class'` | the kind of thing the decorator is attached to |
| `name` | `'Person'` | the name of that class |
| `metadata` | `undefined` | could hold extra information about the decorated thing; not the case here |
| `addInitializer` | a function | becomes important later ([§9](#9-a-decorator-based-solution-autobind)) |

So the decorator runs even though the class is never used: it runs when the class is **defined** ([§6](#6-understanding-decorator-code-execution-order)).

> **Note:** the compiled code only creates the `metadata` object when the JavaScript engine has `Symbol.metadata`. Node.js 24 doesn't have it, hence `undefined`.

---

## 5. A Class Decorator That Changes the Class

`logger` logs information about the class, at the point of time where it's **defined**. But you can also use decorators to **change** the thing you attach them to: the class, for example. How? By **returning a new class**, one that's **based on the old class**. With a syntax that might look strange, but that's valid JavaScript: an **anonymous class** that **extends `target`**:

```ts
function logger(target: any, ctx: ClassDecoratorContext) {
  // ...
  return class extends target {
    age = 35;
  };
}
```

- The **`class`** keyword right after `return`, without a name: an anonymous class, created temporarily, just to return it.
- **`extends target`**: it's based on the original class ([Section 6](TS_S06.md#8-inheritance--protected)).
- Between the curly braces, just as in any class: your extra class code. Here, an `age` property set to `35`.

As soon as you do that, `@logger` gets a pretty complex error. In the end, it tells you that the class you're returning is not in line with the class the decorator is attached to:

```
error TS1270: Decorator function return type 'typeof (Anonymous class)' is not assignable to type 'void | typeof Person'.
  Type 'typeof (Anonymous class)' is not assignable to type 'typeof Person'.
    Property 'name' is missing in type '(Anonymous class)' but required in type 'Person'.
```

A class decorator may return **nothing** (`void`) or a class that **fits the original class** (`typeof Person`). With `target: any`, TypeScript doesn't know which class the new class extends, so it doesn't see `name` in it.

### Typing `target`: a class type

Fix it with better types instead of `any`: a **generic type** `T` ([Section 8](TS_S08.md)) that must **extend a class type** (a [constraint](TS_S08.md#7-generics--constraints)):

```ts
function logger<T extends new (...args: any[]) => any>(target: T, ctx: ClassDecoratorContext) {
  console.log('logger decorator');
  console.log(target);
  console.log(ctx);

  return class extends target {
    age = 35;
  };
}
```

- **`new`**, then a **function type** ([Section 2](TS_S02.md#function-types)): it might look weird to use the `new` keyword here, but that's how you tell TypeScript that you want to interact with a **class**. The function type represents the class **constructor**.
- `logger` should work on **any kind of class**, so the constructor may accept **any amount of arguments of any type**: `(...args: any[])`, the rest parameter syntax ([Section 5](TS_S05.md#6-rest-parameters)). It's a way of defining a function type that doesn't care how many arguments of which type it receives.
- It also returns **any** kind of value (`=> any`): again, you don't know in advance which class `logger` will be attached to.
- So `T` is based on some class whose constructor accepts any arguments, and `target` is of type `T`.

The error goes away, and `logger` **replaces** the class. To see if that works, instantiate the class and log the object:

```ts
const max = new Person();
console.log(max);
max.greet();
```

```
Person { name: 'Max', age: 35 }
Hi, I am Max
```

- The object has an **`age` of 35**, which `Person` doesn't define: it comes from the class returned by `logger`.
- The original class doesn't get replaced **completely**: the new class extends it, so they're **merged**, you could say. `age` is added **in addition** to `name`, and `greet` can still be called.

That's where decorators can come in handy: you can **manipulate the code you attach them to**. This is just a demo: typically, you'll only need decorators in more complex use cases, like more complex applications, or libraries with classes.

> **Note:** returning a value that isn't a class fails too: `return 5;` → `error TS1270: Decorator function return type 'number' is not assignable to type 'void | typeof Person'.`

---

## 6. Understanding Decorator Code Execution Order

Adding an `age` isn't the behavior you'd expect from a decorator named `logger`. Instead, the returned class gets a **constructor** that **logs** information:

```ts
function logger<T extends new (...args: any[]) => any>(target: T, ctx: ClassDecoratorContext) {
  console.log('logger decorator');
  console.log(target);
  console.log(ctx);

  return class extends target {
    constructor(...args: any[]) {
      super(...args);
      console.log('class constructor');
      console.log(this);
    }
  };
}
```

- The constructor accepts **any amount of arguments of any type**.
- It first executes the constructor of the **base class** (`Person`) with `super`, **forwarding all the arguments** with the **spread operator** on the `args` rest parameter ([Section 5](TS_S05.md#5-the-spread-operator)).
- Then it logs `'class constructor'`, and `this`: the **concrete instance** that has been created.

So `logger` logs information at **different points of time**: when the class is **defined** and the decorator first runs, and whenever a **new instance** of the class is created. Create two instances:

```ts
const person1 = new Person();
const person2 = new Person();
```

```
logger decorator
[class Person]
{
  kind: 'class',
  name: 'Person',
  metadata: undefined,
  addInitializer: [Function (anonymous)]
}
class constructor
Person { name: 'Max' }
class constructor
Person { name: 'Max' }
```

| Code | Runs when | How often |
|---|---|---|
| **directly** in the decorator (`logger decorator`, `target`, `ctx`) | JavaScript parses the class **definition** (where the decorator is attached) | **once** |
| in the **returned class's constructor** (`class constructor`, `this`) | the class is **instantiated** | once for **every instance** |

The code directly in the decorator is executed right when the thing the decorator is attached to is **defined**.

> **Warning!** `super(...args)`, with the three dots. `super(args)` compiles too (`args` is `any[]`), but it passes **one array** as the first argument. With `constructor(public name: string, public age: number)` in `Person`, `new Person('Max', 35)` gives `Person { name: [ 'Max', 35 ], age: undefined }`.

---

## 7. Creating a Method Decorator

You can do anything you want with a class decorator, since it can return an enhanced version of the class: with more properties, methods, … That makes it a **really powerful** feature. You could, for example, create a decorator that enhances any class it's added to (with extra methods or anything like that), and **share it as a library**, so that other developers can use it.

There's more than class decorators: next, a decorator for **methods**, for `greet`. Again a function (decorators are functions, no matter which kind you build), named **`autobind`** (why: [§8](#8-using-decorators-to-solve-a-common-problem-losing-this)), attached with `@` in front of the method (in the same line or in the line before it):

```ts
function autobind(target: Function, ctx: ClassMethodDecoratorContext) {
  console.log(target);
  console.log(ctx);
}

@logger
class Person {
  name = 'Max';

  @autobind
  greet() {
    console.log('Hi, I am ' + this.name);
  }
}
```

- Without parameters: the same "accepts too few arguments" error as in [§4](#4-building-a-first-decorator) (TS1329). Just as before, you must accept a `target`.
- **`target`** is the **method**, and a method is just a function: its type is **`Function`**, a type built into TypeScript. Alternatively, define your own function type that accepts any amount of arguments and returns anything: `(...args: any[]) => any`.
- **`ctx`** is a **`ClassMethodDecoratorContext`**.

Inside the decorator function, you can do **whatever you want**: log something whenever the decorator is executed (whenever it's attached), or manipulate the method you attach it to. Start by logging. With the rest of the code unchanged (the two instances from [§6](#6-understanding-decorator-code-execution-order)), the **very first** logs come from the **method decorator**:

```
[Function: greet]
{
  kind: 'method',
  name: 'greet',
  static: false,
  private: false,
  access: { has: [Function: has], get: [Function: get] },
  metadata: undefined,
  addInitializer: [Function (anonymous)]
}
logger decorator
[class Person]
...
```

The method gets initialized **before** the class initialization is done. That's why the method decorator executes **before** the class decorator: decorators only execute once the thing they're attached to is done initializing.

`target` is the `greet` method. The context object has a bit more information than the class context:

| Property | Value | Meaning |
|---|---|---|
| `kind` | `'method'` | the decorator is attached to a method |
| `name` | `'greet'` | the name of that method |
| `static` | `false` | `true` with the `static` keyword in front of the method ([Section 6](TS_S06.md#7-static-properties--methods)) |
| `private` | `false` | `true` for a private method |
| `access` | `{ has, get }` | **indirect** access to the method, through `has` and `get` methods (not needed here) |
| `metadata` | `undefined` | as for the class |
| `addInitializer` | a function | becomes important next ([§9](#9-a-decorator-based-solution-autobind)) |

> **Note:** `private` is `true` only for JavaScript's **`#`** private methods (`#greet() {}`). TypeScript's `private` keyword ([Section 6](TS_S06.md#4-public--private)) doesn't exist when the code runs, so `private greet() {}` gives `private: false`.

> **Note:** the full order when the class is defined: **all method** decorators (getters and setters too), then **all field** decorators ([§11](#11-introducing-the-field-decorator)), then the **class** decorator, whatever the order of the members in the class. (`static` members come first in each group.)

---

## 8. Using Decorators to Solve a Common Problem: Losing `this`

Why the name `autobind`? This decorator should solve a problem you could sometimes encounter when working with classes and objects in JavaScript, related to the **`this`** keyword and how JavaScript works.

Create one object, `max`, and store a **pointer** to its `greet` method in a separate constant. You don't execute `greet`, you just point at it:

```ts
const max = new Person();
const greet = max.greet;
greet();
```

You might need to do this to pass the method as an **argument** to another function: as a **callback** function, for example. But executing `greet` like this doesn't output the name. Compile and run:

```
TypeError: Cannot read properties of undefined (reading 'name')
```

The error comes from reading `name` on `this` (`max.greet()` didn't have this problem). It's related to how **`this`** works in JavaScript: **not TypeScript specific** at all ([JS Section 8](../../js/md/JS_S08.md#8-the-this-keyword)):

- `this` points to the thing on which the function is **executed**.
- `max.greet()`: `greet` is executed **on `max`**, so `this` refers to this instance of `Person`.
- `greet()`: `greet` isn't executed on anything, so **`this` is `undefined`**: it doesn't point at the `max` instance, or at anything else.

> **Note:** TypeScript doesn't catch this: the code compiles without errors. The error only appears when the code runs.

### The JavaScript solution: `bind` in the constructor

JavaScript has a solution: **bind `this`** to the instances created based on the class. Add a constructor to `Person`:

```ts
class Person {
  name = 'Max';

  constructor() {
    this.greet = this.greet.bind(this);
  }

  greet() {
    console.log('Hi, I am ' + this.name);
  }
}
```

- **`bind`** is a function built into JavaScript ([JS Section 10](../../js/md/JS_S10.md#7-bind)) that lets you **pre-configure a function for future execution**: you define what `this` inside the function refers to when it gets executed in the future.
- `this.greet = this.greet.bind(this)` might look a bit weird, but it says: this `greet` method is always bound to the instance created by this class.

With that, `greet()` works:

```
Hi, I am Max
```

That's one way of solving this. But it's a bit annoying to add code like this for **every method** of **every class** in your application. That's where a decorator can come in handy.

---

## 9. A Decorator-based Solution: `autobind`

The idea: put the code from the constructor **into the decorator**, so that the decorator automatically binds the method it's attached to, to the class the method belongs to. Remove the constructor from `Person`, and use the context object's **`addInitializer`** method:

```ts
function autobind(target: (...args: any[]) => any, ctx: ClassMethodDecoratorContext) {
  ctx.addInitializer(function (this: any) {
    this[ctx.name] = this[ctx.name].bind(this);
  });
}
```

- **`addInitializer`** is a utility method on the context object (which JavaScript passes to the decorator automatically). It lets you run code related to the decorated thing **after the surrounding class is done initializing**. Think of it as a way of getting access to the **constructor** of the class the method belongs to.
- You pass it a function, which is executed **as part of the class constructor**, you could say: for **every new instance** (at the start, before the fields get their values). So the code from the constructor goes into this function.
- It must be a **normal function**, with the **`function`** keyword (anonymous or not, it doesn't matter). An **arrow function** won't work, because the `this` keyword behaves differently in there.
- Inside it, **`this`** refers to the object created from the class that the method belongs to.
- **`ctx.name`** is the name of the method. Access the method **dynamically** with it, because the decorator can be added to **any** method, not just to `greet`. Otherwise, it's nearly the same code as in the constructor.

Without `this: any`, there's a type error related to `this` (in the function passed to `addInitializer`, `this` is `unknown`):

```
error TS2571: Object is of type 'unknown'.
```

To fix it, add **`this`** as a **"parameter"** of the function, with type **`any`**. That's a special syntax for telling TypeScript what `this` inside a function refers to: here, it can refer to anything. It's not a real parameter: it's gone in the compiled JavaScript (`function () { … }`).

> **Note:** with an arrow function, `this` comes from `autobind`, not from the new object: `error TS2683: 'this' implicitly has type 'any' because it does not have a type annotation.`

With that, you can add `autobind` to **any method** you want, to ensure that `this` inside the method always refers to the object it belongs to. The code from [§8](#8-using-decorators-to-solve-a-common-problem-losing-this) works without further changes:

```ts
@logger
class Person {
  name = 'Max';

  @autobind
  greet() {
    console.log('Hi, I am ' + this.name);
  }
}

const max = new Person();
const greet = max.greet;
greet();   // Hi, I am Max
```

That's one possible use case for a method decorator.

> **Note:** the bound copy is stored **on each object**, next to its fields, while the original method stays on the class's prototype ([JS Section 14](../../js/md/JS_S14.md#5-prototypes)): `console.log(max)` shows `Person { greet: [Function: bound greet], name: 'Max' }`.

---

## 10. Replacing Methods with Decorators

Just as with the class decorator, the method decorator can **return** an enhanced version of the method, or a version that **replaces** the original method. Return a **function** from the decorator: that function replaces the original method (the original function the decorator was added to).

```ts
function autobind(target: (...args: any[]) => any, ctx: ClassMethodDecoratorContext) {
  ctx.addInitializer(function (this: any) {
    this[ctx.name] = this[ctx.name].bind(this);
  });

  return function () {
    console.log('Executing original function');
    target();
  };
}
```

- You control what happens in this function. For example, it can simply **execute the original function**, `target`. Then you're **wrapping** the original function with another function.
- A powerful pattern: you **preserve and execute** the original function, but **add extra code** to it, in front of it or after it, depending on what you want to do. Decorators are about manipulating other code: here, you're enhancing the code of the method.
- You're not limited to logging: you can send HTTP requests, write to a file, whatever you need to do.

### Careful with `this`: `target.apply(this)`

One thing to be careful about: execute `target` like this, and the `greet()` call from [§8](#8-using-decorators-to-solve-a-common-problem-losing-this) fails again:

```
Executing original function
TypeError: Cannot read properties of undefined (reading 'name')
```

The initializer has no effect on `target`:

- The initializer tweaks the method **in the object** that's created based on the class: it binds the **replacement** function, which is the method the object has.
- **`target`** is the **original** method, without that tweak: the decorator received it **before** anything was bound or replaced. That's simply how JavaScript works.
- So `target()` executes the original method **on nothing**, and `this` inside it is `undefined`.

If you replace a method, execute the original method, and `this` matters to you, execute it in a way that sets `this` appropriately: with **`apply`** ([JS Section 10](../../js/md/JS_S10.md#6-call-and-apply)):

```ts
  return function (this: any) {
    console.log('Executing original function');
    target.apply(this);
  };
```

- **`apply`** is like `bind`, but it doesn't prepare the function for future execution: it **executes it right away**. And it lets you set what `this` inside the function refers to, by passing `this` to it, just as with `bind`.
- `this` in the replacement function is the object (the replacement is the method that got bound), so the original method runs on that object.
- Just as before, tell TypeScript that `this` can refer to anything (`this: any`). Without it: `error TS2683: 'this' implicitly has type 'any' because it does not have a type annotation.`

That's the proper way of executing the original method, if the `this` keyword matters. It works, with the extra log, since the original method is **replaced**:

```
Executing original function
Hi, I am Max
```

> **Good practice:** for a method with **parameters** or a **return value**, forward both: `return function (this: any, ...args: any[]) { return target.apply(this, args); };` (`apply` takes the arguments as an **array**; `target.call(this, ...args)` does the same). `greet` has neither, so `target.apply(this)` is enough here.

---

## 11. Introducing the Field Decorator

The last type of decorator in this section: the **field** decorator, which can be added to fields like `name`. Another new function (a decorator is still a function), named **`fieldLogger`**, to keep it simple and just log something:

```ts
function fieldLogger(target: undefined, ctx: ClassFieldDecoratorContext) {
  console.log(target);
  console.log(ctx);
}

@logger
class Person {
  @fieldLogger
  name = 'Max';

  @autobind
  greet() {
    console.log('Hi, I am ' + this.name);
  }
}
```

- Added with the `@` symbol, like before. And like before, it must accept the appropriate arguments: a `target` and a context.
- For fields, the type of **`target`** is always **`undefined`**: the decorator code is executed **before the field is done initializing**. That's important. For comparison: the target of the method decorator was the actual **method function**, and the target of the class decorator was the **finished class**. When creating an ECMAScript field decorator, `target` is `undefined`.
- The context isn't `undefined`: it's a **`ClassFieldDecoratorContext`** object.

Compile and run, and **at the very beginning** (before the class decorator's logs), `undefined` is logged, then the context object:

```
undefined
{
  kind: 'field',
  name: 'name',
  static: false,
  private: false,
  access: { has: [Function: has], get: [Function: get], set: [Function: set] },
  metadata: undefined,
  addInitializer: [Function (anonymous)]
}
```

Again: the **kind** of decorator, the field **name**, whether it's **static** or **private**, an **`access`** object to check (`has`), **get** or **set** the field **indirectly**, and **`addInitializer`**, in case you want to manipulate the field from inside the constructor, so to say.

### Changing the field's value

Just as with class and method decorators, you can **return** something to change the thing you attach the decorator to: the field, or to be precise, its **value**. But you don't return a value:

```ts
function fieldLogger(target: undefined, ctx: ClassFieldDecoratorContext) {
  return '';   // ❌
}
```

```
error TS1270: Decorator function return type 'string' is not assignable to type 'void | ((this: Person, value: string) => string)'.
```

Instead, you return a **function**, which JavaScript executes for you **after the field has been initialized**. It receives the **initial value**, and it returns the **value you want to set instead**:

```ts
function fieldLogger(target: undefined, ctx: ClassFieldDecoratorContext) {
  console.log(target);
  console.log(ctx);

  return (initialValue: any) => {
    console.log(initialValue);
    return '';
  };
}
```

- If you need access to the **actual value** stored in the field inside your decorator, this returned function is how you get it: here you get the actual value, `'Max'`.
- Whatever it returns is the value used **instead**: an empty string here. That's how you overwrite the value of the field the decorator is added to. Useful if you do more than this, like fetching a value from a database.

Run it with the same `greet()` code: `Max` is logged (the initial value), and the greeting is `Hi, I am ` with nothing after it. The returned empty string is the value used in that instance, for all the other code, like the greeting.

That's another powerful feature: changing the value of a field with a field decorator.

> **Note:** the error message shows what TypeScript expects: nothing, or a function `(this: Person, value: string) => string`. It gets the initial value, and must return a value of the **field's type** (`string` for `name`). This function runs for every new instance.

---

## 12. Configurable Decorators with Factories

You'll see more decorators and more use cases with the experimental decorators. But first, another important concept you'll often see together with decorators: **decorator factories**. A decorator factory is just a **function that produces a decorator**.

Why would you do that? In the field decorator that changes the value, you want to **set the new value** right where you **attach** the decorator. First, a better name: **`replacer`**, which makes more sense if it replaces the value. But that still gives you no way of setting the value. What you'd want: **execute** the decorator as a function, and pass the new value as an argument:

```ts
class Person {
  @replacer('')
  name = 'Max';
  // ...
}
```

(Of course, you could also just set the value in the class: it's a basic example. Imagine a decorator that sends an HTTP request: there, you might want to set the URL like this.)

But that's not how you can use a decorator function. Decorator functions like `logger`, `autobind` and `replacer` **shouldn't be executed by you** in your code: you just **point at them**, and JavaScript executes them for you. Call the decorator itself, and TypeScript complains: `error TS2554: Expected 2 arguments, but got 1.`

To use it like this, **wrap** it in another function: a **factory function**. A new function named `replacer`, and the decorator, renamed to `replacerDecorator`, goes **into** it and is **returned** there:

```ts
function replacer<T>(initValue: T) {
  return function replacerDecorator(target: undefined, ctx: ClassFieldDecoratorContext) {
    console.log(target);
    console.log(ctx);

    return (initialValue: any) => {
      console.log(initialValue);
      return initValue;
    };
  };
}
```

- When you execute `replacer`, you get the **actual decorator function** back.
- `@replacer('')` executes the **outer** function. Its return value, the **inner** function (the actual decorator), is what's placed after the `@`. So you again **point at a function** that's added as a decorator, simply by wrapping it in another function. Standard JavaScript in the end.
- `replacer` accepts the **`initValue`**: of type `string`, or `any` to be more flexible, or better a **generic type** `T`, to get a bit more type support. The function returned by the decorator returns `initValue`.

Same behavior as before: `name` is changed to an empty string, with a decorator factory this time. In the end, it's just the decorator, wrapped and returned inside another function; and it's that other function that `@replacer('')` executes, to get the actual decorator that's added to the field.

You can do this for **all** decorators: method, class, and the others too.

| | Decorator | Decorator factory |
|---|---|---|
| What it is | the function that gets `target` & `ctx` | a function that **returns** a decorator |
| Attached with | `@autobind` (pointing at it) | `@replacer('')` (executing it) |
| Configurable | no | yes, with the factory's parameters |

> **Note:** with the generic `T`, TypeScript checks the value against the field: `@replacer(10)` on the string field `name` → `error TS1270: Decorator function return type '(initialValue: any) => number' is not assignable to type 'void | ((this: Person, value: string) => string)'.` With `initValue: any`, there's no error, and `name` holds a number when the code runs.

---

## 13. The Complete `decorators.ts`

The finished code (`code/11-decorators/decorators.ts` in the course repo):

```ts
function logger<T extends new (...args: any[]) => any>(
  target: T,
  ctx: ClassDecoratorContext
) {
  console.log('logger decorator');
  console.log(target);
  console.log(ctx);

  return class extends target {
    constructor(...args: any[]) {
      super(...args);
      console.log('class constructor');
      console.log(this);
    }
  };
}

function autobind(
  target: (...args: any[]) => any,
  ctx: ClassMethodDecoratorContext
) {
  ctx.addInitializer(function (this: any) {
    this[ctx.name] = this[ctx.name].bind(this);
  });

  return function (this: any) {
    console.log('Executing original function');
    target.apply(this);
  };
}

function replacer<T>(initValue: T) {
  return function replacerDecorator(
    target: undefined,
    ctx: ClassFieldDecoratorContext
  ) {
    console.log(target);
    console.log(ctx);

    return (initialValue: any) => {
      console.log(initialValue);
      return initValue;
    };
  };
}

@logger
class Person {
  @replacer('')
  name = 'Max';

  @autobind
  greet() {
    console.log('Hi, I am ' + this.name);
  }
}

const max = new Person();
const greet = max.greet;
greet();
```

`tsc`, then `node decorators.js`:

```
undefined
{
  kind: 'field',
  name: 'name',
  static: false,
  private: false,
  access: { has: [Function: has], get: [Function: get], set: [Function: set] },
  metadata: undefined,
  addInitializer: [Function (anonymous)]
}
logger decorator
[class Person]
{
  kind: 'class',
  name: 'Person',
  metadata: undefined,
  addInitializer: [Function (anonymous)]
}
Max
class constructor
Person { greet: [Function: bound ], name: '' }
Executing original function
Hi, I am 
```

1. When the class is **defined**, the decorators run: `autobind` (it doesn't log anything), then `replacerDecorator` (`undefined` and the field context), then `logger`.
2. `new Person()`: the field's initializer function logs the initial value, `Max`, and returns `''`. Then the constructor of the class returned by `logger` logs the object: `name` is `''`, and `greet` is the bound copy from `autobind`'s initializer. It's a copy of the **replacement** function, which has no name, hence `bound `.
3. `greet()`: the bound replacement function logs `Executing original function`, then runs the original `greet` on the object, with `apply`.

### What's left in the compiled JavaScript

With `target` `es2022` ([§2](#two-kinds-of-decorators)), the decorator functions stay as they are, without the types (`function (this: any)` becomes `function ()`). The class is rewritten: TypeScript adds two helper functions at the top of the file, **`__esDecorate`** (calls the decorators) and **`__runInitializers`** (runs the functions they returned or registered with `addInitializer`), and wraps the class (shortened):

```js
let Person = (() => {
    let _classDecorators = [logger];
    // ...
    var Person = class {
        static { _classThis = this; }
        static {
            // ...
            _name_decorators = [replacer('')];
            _greet_decorators = [autobind];
            __esDecorate(this, null, _greet_decorators, { kind: "method", name: "greet", static: false, private: false, access: { has: obj => "greet" in obj, get: obj => obj.greet }, metadata: _metadata }, null, _instanceExtraInitializers);
            __esDecorate(null, null, _name_decorators, { kind: "field", name: "name", /* ... */ }, _name_initializers, _name_extraInitializers);
            __esDecorate(null, _classDescriptor = { value: _classThis }, _classDecorators, { kind: "class", name: _classThis.name, metadata: _metadata }, null, _classExtraInitializers);
            Person = _classThis = _classDescriptor.value;
            // ...
        }
        name = (__runInitializers(this, _instanceExtraInitializers), __runInitializers(this, _name_initializers, 'Max'));
        greet() {
            console.log('Hi, I am ' + this.name);
        }
        // ...
    };
    return Person = _classThis;
})();
```

- The **context objects** from the logs are created right here: `{ kind: "method", name: "greet", … }`.
- The decorators run in a **static block**, so **once**, when the class is defined: method, field, class. `Person = _classThis = _classDescriptor.value;` puts the class returned by `logger` in place of the original one.
- `replacer('')` is executed here too: the **factory** runs first, and its result is the decorator.
- The `name = (…)` line runs for **every new object**: first the `addInitializer` functions (the `bind` from `autobind`), then the field's initializer functions, with `'Max'`.

### Onwards to experimental decorators

That's it for this introduction to the **ECMAScript decorators**. The next section explores the **experimental decorators**: the older approach, which has been around for a longer time, and is therefore the approach you'll probably see in most projects today that use TypeScript decorators. But it's also important to know about the feature in general, and about this **official** approach, which is the **future** of decorators, you could say.

---

## 14. Cheat Sheet

| | Class decorator | Method decorator | Field decorator |
|---|---|---|---|
| Attached to | a class: `@logger class Person {}` | a method: `@autobind greet() {}` | a field: `@replacer('') name = 'Max';` |
| `target` | the **class** | the **method** (a function) | always **`undefined`** |
| Type of `target` | `T extends new (...args: any[]) => any` | `Function` or `(...args: any[]) => any` | `undefined` |
| Context type | `ClassDecoratorContext` | `ClassMethodDecoratorContext` | `ClassFieldDecoratorContext` |
| `ctx.kind` | `'class'` | `'method'` | `'field'` |
| Context properties | `name`, `metadata`, `addInitializer` | the same + `static`, `private`, `access` (`has`, `get`) | the same + `static`, `private`, `access` (`has`, `get`, `set`) |
| Return (optional) | a **new class**: `class extends target { … }` | a **new function** (calls the original: `target.apply(this)`) | a **function**: initial value → value to use |

Getter and setter decorators work like method decorators (`ClassGetterDecoratorContext`, `ClassSetterDecoratorContext`).

| Rule | Detail |
|---|---|
| A decorator is just a **function** | attached with `@name`: you point at it, JavaScript executes it |
| Only on **classes** and their members | classes, methods, fields, getters & setters; a function or a variable → ❌ TS1206 |
| An ECMAScript decorator gets **2 arguments** | `target` & `ctx`; too few parameters → ❌ TS1329 |
| `experimentalDecorators` | **not `true`** for ECMAScript decorators; `true` → experimental decorators (TypeScript only, next section) |
| Runs **once** | when the class is **defined**: method → field → class decorators |
| Runs for **every instance** | the returned class's constructor, `addInitializer` functions, a field's initializer function |
| Decorator factory | a function that **returns** a decorator: `@replacer('')` |

```ts
// CLASS DECORATOR: target = the class; return a new class to replace it (or return nothing)
function logger<T extends new (...args: any[]) => any>(target: T, ctx: ClassDecoratorContext) {
  console.log('logger decorator');        // ONCE, when the class is defined
  return class extends target {           // with target: any → ❌ TS1270
    constructor(...args: any[]) {
      super(...args);                     // the spread: super(args) passes one array
      console.log('class constructor');   // for EVERY new instance
    }
  };
}

// METHOD DECORATOR: target = the method; return a function to replace it
function autobind(target: (...args: any[]) => any, ctx: ClassMethodDecoratorContext) {
  ctx.addInitializer(function (this: any) {        // a function, not an arrow function; runs for every new instance
    this[ctx.name] = this[ctx.name].bind(this);    // ctx.name: the method's name (without this: any → ❌ TS2571)
  });

  return function (this: any) {                    // replaces the method
    console.log('Executing original function');
    target.apply(this);                            // not target(): this would be undefined in the original
  };
}

// FIELD DECORATOR in a FACTORY: target = undefined; return a function: initial value → new value
function replacer<T>(initValue: T) {               // the factory: @replacer('') executes it
  return function replacerDecorator(target: undefined, ctx: ClassFieldDecoratorContext) {
    return (initialValue: any) => initValue;       // return '' directly → ❌ TS1270
  };
}

@logger
class Person {
  @replacer('')
  name = 'Max';

  @autobind
  greet() {
    console.log('Hi, I am ' + this.name);
  }
}

const max = new Person();
const greet = max.greet;   // a pointer to the method, e.g. to pass it as a callback
greet();                   // works thanks to @autobind (without it: TypeError, this is undefined)
```

**Summary:** **decorators** are functions that change other code (metaprogramming), attached with **`@`** to **classes**, **methods**, **fields**, **getters** and **setters**, never to plain functions or variables. TypeScript supports the official **ECMAScript decorators** (a JavaScript feature, compiled by TypeScript for older engines; `experimentalDecorators` off) and the older **experimental decorators** (TypeScript only, next section). An ECMAScript decorator gets the **`target`** (the class, the method, or `undefined` for a field) and a **context object** (`kind`, `name`, `addInitializer`, …), runs **once when the class is defined** (method, then field, then class decorators), and can **return a replacement**: a new class that **extends** `target`, a function that wraps the original method (call the original with **`target.apply(this)`**), or a function that turns a field's **initial value** into a new one. **`addInitializer`** runs code for every new instance, like `autobind`'s `this[ctx.name] = this[ctx.name].bind(this)`, which keeps `this` working when a method is passed around. A **decorator factory** is a function that **returns** a decorator, so it can be configured where it's attached: `@replacer('')`.
