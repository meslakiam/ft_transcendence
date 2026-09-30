# TS Section 06 — Classes & Interfaces (Quick Revision)


**The section:** **classes** are a **JavaScript** feature (**blueprints** for objects) that TypeScript **enhances**; **interfaces** are a **TypeScript-only** feature that works well together with classes. For classes: where TypeScript wants the **properties** (in the class body), the **constructor shortcut** (`public name: string` in the parameter list), who may access a property (**`public`**, **`private`**, **`protected`**), **`readonly`**, **getters & setters**, **static** properties and methods, **inheritance** (`extends`, `super()`) and **abstract classes**. For interfaces: using them as **object types**, how they differ from `type` aliases (**declaration merging**), **function types**, **implementing** them in a class as a **contract** (`implements`), using them as **parameter types**, **extending** them, and why they're **gone** in the compiled JavaScript.

---

## Table of Contents

1. [About This Section & the Project Setup](#1-about-this-section--the-project-setup)
2. [Creating a First Class](#2-creating-a-first-class)
3. [The Constructor Shortcut & Compiling to JavaScript](#3-the-constructor-shortcut--compiling-to-javascript)
4. [`public` & `private`](#4-public--private)
5. [`readonly`](#5-readonly)
6. [Getters & Setters](#6-getters--setters)
7. [Static Properties & Methods](#7-static-properties--methods)
8. [Inheritance & `protected`](#8-inheritance--protected)
9. [Abstract Classes](#9-abstract-classes)
10. [What Are Interfaces?](#10-what-are-interfaces)
11. [Interfaces as Object Types](#11-interfaces-as-object-types)
12. [Interfaces vs Type Aliases & Declaration Merging](#12-interfaces-vs-type-aliases--declaration-merging)
13. [Interfaces for Function Types](#13-interfaces-for-function-types)
14. [Implementing Interfaces](#14-implementing-interfaces)
15. [Extending Interfaces](#15-extending-interfaces)
16. [How Interfaces Get (Not) Compiled](#16-how-interfaces-get-not-compiled)
17. [Cheat Sheet](#17-cheat-sheet)

---

## 1. About This Section & the Project Setup

In some JavaScript, and therefore also TypeScript, projects you'll work with **classes**. This section explores how TypeScript helps you work with them, and what it **adds** to vanilla JavaScript classes. Then it explores **interfaces**.

- **Classes** are a **JavaScript** feature (the concept exists in many other programming languages too). TypeScript **enhances** them with some extra features.
- **Interfaces** are a **TypeScript-only** feature, which can be used together with classes.

### What are classes?

Classes are **blueprints for objects**. You create a class definition **once**, then create **multiple objects** (**object instances**) based on it. These objects have the **same shape** (the same properties and methods), but **different data**: different values in their properties.

The example from the slides:

```ts
class User {
  name: string;
  age: number;

  constructor(name: string, age: number) {
    this.name = name;
    this.age = age;
  }

  greet() {
    console.log('Hi, I am ' + this.name);
  }
}

const max = new User('Max', 38);
max.greet();    // Hi, I am Max

const fred = new User('Fred', 35);
fred.greet();   // Hi, I am Fred
```

How classes work in vanilla JavaScript (prototypes, getters & setters, `#` private fields, …) is covered in the JS course notes: [JS Section 14](../../js/md/JS_S14.md). This section is about **TypeScript** classes and how they **differ** from vanilla JavaScript classes.

### The project setup

A brand-new, pretty much empty project with the standard `tsconfig.json` (the one `tsc --init` creates), except for the **`target`**, which is set to **`ES2022`** (any target works). The file is attached to the section (course repo: `attachments/06-classes-interfaces/tsconfig.json`; the finished code is in `code/06-classes-interfaces/`). The options it turns on:

```jsonc
{
  "compilerOptions": {
    "target": "ES2022",
    "module": "commonjs",
    "esModuleInterop": true,
    "forceConsistentCasingInFileNames": true,
    "strict": true,
    "skipLibCheck": true
  }
}
```

- The code goes into `.ts` files next to it (the names are up to you): **`basics.ts`** ([§2](#2-creating-a-first-class)–[§5](#5-readonly)), **`advanced.ts`** ([§6](#6-getters--setters)–[§9](#9-abstract-classes)) and **`interfaces.ts`** ([§10](#10-what-are-interfaces)–[§16](#16-how-interfaces-get-not-compiled)). The finished code has no `basics.ts`: it gets deleted in [§6](#6-getters--setters).
- **`tsc`** compiles all of them. There's no `outDir`, so each `.js` file lands **next to** its `.ts` file, and **`node basics.js`** runs one.

---

## 2. Creating a First Class

You create a class with the **`class`** keyword (in vanilla JavaScript **and** in TypeScript), then the **name** of the class (the name of your blueprint), then a pair of **curly braces**:

```ts
class User {}
```

- The name is up to you. The **convention** is to start it with an **uppercase** character: not a technical requirement, but typically done.
- This class isn't too useful yet. Typically you add **properties** (also called **fields**) to a class, so that **every** object created from it has the **same properties** (they might hold different values).

### The JavaScript way: properties in the constructor

In vanilla JavaScript, you add properties in the **constructor**: a special method (a function inside the class that belongs to it) that runs **automatically** whenever you **instantiate** the class with the **`new`** keyword. In TypeScript, that's an error:

```ts
class User {
  constructor() {
    this.name = 'Max';   // ❌
  }
}
```

```
error TS2339: Property 'name' does not exist on type 'User'.
```

### The TypeScript way: properties in the class body

In TypeScript, properties are added in a different way. Instead of creating them on the fly in the constructor, you add them **directly in the class definition**, **outside** the constructor (like in many other programming languages). That's one **key difference** to JavaScript:

```ts
class User {
  name = 'Max';
}
```

- You can assign an **initial value** right there.
- If all you want is such a **fixed** property, you don't need a constructor at all: a much leaner class.

### Different values: accept them in the constructor

Often you want clearly defined properties that are the **same for all instances**, but with **different values**. Otherwise all your objects are exactly equal clones, holding exactly the same values, and that's typically not too useful. So it's quite common to have a constructor that **accepts** the values:

```ts
class User {
  name: string;
  age: number;

  constructor(n: string, a: number) {
    this.name = n;
    this.age = a;
  }
}
```

- The properties are declared **without** an initial value, only with a **type** (`name: string`).
- The constructor expects two parameters of the same types. Their **names** (`n`, `a`) don't have to match the property names (they're different here to make that very clear).
- **`this`** (a standard JavaScript feature) accesses the properties: `this.name = n` assigns the value received for `n` to the `name` property.

Without these assignments, the properties are **uninitialized**, and TypeScript doesn't like that:

```
error TS2564: Property 'name' has no initializer and is not definitely assigned in the constructor.
error TS2564: Property 'age' has no initializer and is not definitely assigned in the constructor.
```

With them, the errors go away: the constructor gets called **right when an instance is created**, so the properties always receive a value. (This check is **`strictPropertyInitialization`**, one of the options `strict` turns on.)

---

## 3. The Constructor Shortcut & Compiling to JavaScript

With vanilla JavaScript, the same class would actually be **shorter**:

```js
class User {
  constructor(n, a) {
    this.name = n;
    this.age = a;
  }
}
```

So that creating classes isn't harder than in vanilla JavaScript, TypeScript offers a convenient **shortcut**: don't declare the properties in the class body, add the **`public`** keyword in front of the **constructor parameters** instead:

```ts
class User {
  constructor(public name: string, public age: number) {}
}
```

- For a parameter with `public` (or `private`, [§4](#4-public--private)), TypeScript **creates a property of the same name** in the class behind the scenes...
- ...and **assigns** the value received on that parameter to it. So the `this.name = …` lines aren't needed either.
- The properties carry the **parameter names**, so use **meaningful** names (`name`, `age`).
- The constructor body is **empty**. The class is super concise, and definitely **shorter** than with vanilla JavaScript.

> **Note:** these shortcut parameters are called **parameter properties**. Any modifier in front of a parameter creates one: `public`, `private`, `protected` ([§8](#8-inheritance--protected)) or `readonly` ([§5](#5-readonly)).

### Creating instances

```ts
const max = new User('Max', 36);
const fred = new User('Fred', 35);

console.log(max, fred);
```

- `new User(…)` creates a concrete **instance** of the class, stored in a constant (or variable). The values between the parentheses are passed to the **constructor**.
- That's exactly how you'd do it in vanilla JavaScript: standard JavaScript code, not TypeScript-specific.
- For a second user, repeat that code with **different input values**.

The constructor is also **just a function**, so all the features you learned about functions work here too:

```ts
constructor(public name: string, public age?: number) {}   // optional: age is number | undefined
constructor(public name: string, public age = 30) {}       // a default value
```

### Compiling & running

With a `tsconfig.json` in the folder, run **`tsc`**. It produces `basics.js`:

```js
"use strict";
class User {
    name;
    age;
    constructor(name, age) {
        this.name = name;
        this.age = age;
    }
}
const max = new User('Max', 36);
const fred = new User('Fred', 35);
console.log(max, fred);
```

- The class uses the JavaScript code from above: the shortcut became `this.name = name` assignments, and the types are gone. The rest is the same as in the TypeScript file.
- `name;` and `age;` at the top reference the properties. You could delete them, and it would still work in vanilla JavaScript.

> **Note:** `name;` and `age;` are JavaScript **class fields** (ES2022). With an older `target` like `es6`, TypeScript leaves them out and only writes the assignments in the constructor.

`node basics.js` prints the two objects, with the same shape and different values:

```
User { name: 'Max', age: 36 } User { name: 'Fred', age: 35 }
```

---

## 4. `public` & `private`

The `public` keyword is more than a shortcut enabler: you can also use it on a property created **outside** the constructor. Say a user also has **hobbies**, a string array:

```ts
class User {
  public hobbies: string[] = [];

  constructor(public name: string, public age: number) {}
}
```

Without the `= []`, the property is uninitialized (`error TS2564: Property 'hobbies' has no initializer and is not definitely assigned in the constructor.`); an empty array fixes that.

> **Good practice:** this is a perfect place for an **explicit type**, even though there's an initial value. From an **empty array**, TypeScript only knows that `hobbies` holds **some** array, not **which kind** of values will live in it. With `string[]` it's clear: empty at first, but eventually it may only hold strings. (Without the type, `hobbies` is a `never[]`, and `max.hobbies.push('Sports')` fails: `error TS2345: Argument of type '"Sports"' is not assignable to parameter of type 'never'.`)

The shortcut is just a nice extra. The **main idea** behind `public` and `private`: **control how a property may be accessed** on the objects created from the class.

### `public`: accessible everywhere

A **public** property can be used with the **dot notation** after the object's name, and it can be **reassigned**:

```ts
const max = new User('Max', 36);

console.log(max.age);   // ✅
max.age = 37;           // ✅ perfectly valid
```

### `private`: only inside the class

Mark `age` as **private** with the **`private`** keyword:

```ts
class User {
  public hobbies: string[] = [];

  constructor(public name: string, private age: number) {}

  greet() {
    console.log('Hi, I am ' + this.name + ' and I am ' + this.age + ' years old.');   // ✅ inside the class
  }
}

const max = new User('Max', 36);

max.greet();            // ✅ Hi, I am Max and I am 36 years old.
console.log(max.age);   // ❌
max.age = 37;           // ❌
```

```
error TS2341: Property 'age' is private and only accessible within class 'User'.
```

- **Outside** the class, a private property can't be used at all: assigning it doesn't work, and **printing** it isn't allowed either.
- **Inside** the class, it can: e.g. in a **method**, with the `this` keyword. Methods are added to TypeScript classes just like to JavaScript classes.
- Besides `public` and `private` there's **`protected`**: like `private`, but also accessible in classes that **inherit** from this class ([§8](#8-inheritance--protected)).

### Only TypeScript has `public` & `private`

`public` and `private` are **TypeScript-only** features (like in some other programming languages): these keywords don't exist in vanilla JavaScript. JavaScript does have private properties, though. All properties are **public by default**, and a property whose name starts with a **hash** (`#`) is **private**:

```ts
class User {
  #age = 36;   // a JavaScript private field
}
```

This vanilla JavaScript approach works in TypeScript as well, but in TypeScript you **typically use `public` and `private`**.

> **Note:** `private` is only checked by **TypeScript**. The compiled JavaScript has a normal property: `console.log(max)` shows `age: 36`, and plain JavaScript can still read and change it. A `#` field is private in **JavaScript itself**: using it outside the class is an error in TypeScript (`error TS18013: Property '#age' is not accessible outside class 'User' because it has a private identifier.`) **and** when the code runs (`SyntaxError: Private field '#age' must be declared in an enclosing class`).

### Leaving out `public`

- On a property defined **outside** the constructor, you can omit `public`: it's **public by default**. If you want it to be private, you need to add `private`.
- In the **constructor**, omitting it is **not** a good idea: you **lose the shortcut**. TypeScript doesn't create a property for that parameter, so keep `public` there.

```ts
class User {
  hobbies: string[] = [];   // public by default

  constructor(name: string, public age: number) {}   // no modifier → no name property
}

const max = new User('Max', 36);
console.log(max.name);   // ❌ error TS2339: Property 'name' does not exist on type 'User'.
```

---

## 5. `readonly`

Besides `public` and `private`, you can use the **`readonly`** keyword on properties: **together with** `public` or `private`, or **on its own**. It ensures that a property may be **read** (accessed), but **not changed**: to be precise, it can't be **reassigned**.

```ts
class User {
  readonly hobbies: string[] = [];   // public (defined outside the constructor) and readonly

  constructor(public name: string, private age: number) {}
}

const max = new User('Max', 36);

console.log(max.hobbies);     // ✅ reading works
max.hobbies = ['Sports'];     // ❌
max.hobbies.push('Sports');   // ✅
```

```
error TS2540: Cannot assign to 'hobbies' because it is a read-only property.
```

**Why does `push` work?** It doesn't assign a **new value** to the property: it **mutates the existing array** in memory. That's how JavaScript works: arrays are **objects**, stored in memory, and the property holds a **pointer** to that place in memory. `push` manipulates the original array there. Setting a **new** array with an equal sign is what `readonly` forbids.

- Other combinations: `public readonly …`, `private readonly …`, and in the constructor shortcut: `constructor(readonly id: string) {}`.
- A `readonly` property can still get its value in the **constructor**. In any other method, `this.hobbies = …` is the same TS2540 error.
- Like `public` and `private`, `readonly` only exists in TypeScript: the compiled JavaScript has a normal property.

---

## 6. Getters & Setters

With the crucial class essentials out of the way: some more **advanced** class features, in a new **`advanced.ts`** file.

### Getters: computed properties

Again a `User` class, this time with two **private** properties, `firstName` and `lastName` (both strings). Users of the class should also be able to get the **full name**, the combination of the first and last name, as a **publicly available** property. That's what a **getter** is for:

```ts
class User {
  constructor(private firstName: string, private lastName: string) {}

  get fullName() {
    return this.firstName + ' ' + this.lastName;
  }
}

const max = new User('Max', 'Schwarzmüller');

console.log(max.fullName);    // Max Schwarzmüller
console.log(max.firstName);   // ❌ error TS2341: Property 'firstName' is private and only accessible within class 'User'.
```

- A getter is a special kind of property (or method, depending on how you look at it). The **`get`** keyword, then the **name** of the property you want to create (`fullName`), then **parentheses** and **curly braces**: you create the property **like a method**.
- Inside, you **must return** a value. Otherwise:
  ```
  error TS2378: A 'get' accessor must return a value.
  ```
- A getter is a **calculated** (**computed**) property: its value is **derived on the fly** when it's accessed.
- `fullName` is **public**: there's no `private` in front of it (you could add one).
- You use it **like a property**, **not** like a method: `max.fullName`, not `max.fullName()`. Because of the `get` **accessor** (as it's called), it's treated and used like a property, but calculated when you access it. (With parentheses: `error TS6234: This expression is not callable because it is a 'get' accessor. Did you mean to use it without '()'?`)

> **Note:** a getter **without** a setter is **read-only**: `max.fullName = 'Maximilian';` → `error TS2540: Cannot assign to 'fullName' because it is a read-only property.` (In JavaScript it throws: `TypeError: Cannot set property fullName of #<User> which has only a getter`.)

Compile, and `node advanced.js` prints the full name: `Max Schwarzmüller`.

> **Warning!** In the lecture, the new `advanced.ts` first shows a bunch of errors, because `basics.ts` uses the **same class name** and the **same constant name**:
> ```
> error TS2300: Duplicate identifier 'User'.
> error TS2451: Cannot redeclare block-scoped variable 'max'.
> ```
> Files **without** `import`/`export` are **scripts**: their top-level names share **one global scope**, even across files. The lecture deletes `basics.ts` to get rid of the errors. Different names work too, or turning each file into a **module** with an empty `export {};` line, so that its names are local to the file.

### Setters: run code before a value is stored

A **setter** is also a method, you could say, that's called **right before a property is set**. The class is built in a slightly different way: **no constructor**; the properties are defined in the class body instead. They'd be uninitialized, so they get **empty strings** as initial values right from the start. And whenever a name is **set**, the input value should be **checked** before it's actually stored in a property. A setter is perfect for that:

```ts
class User {
  private _firstName: string = '';
  private _lastName: string = '';

  set firstName(name: string) {
    if (name.trim() === '') {
      throw new Error('Invalid name.');
    }
    this._firstName = name;
  }

  set lastName(name: string) {
    if (name.trim() === '') {
      throw new Error('Invalid name.');
    }
    this._lastName = name;
  }

  get fullName() {
    return this._firstName + ' ' + this._lastName;
  }
}
```

- The **`set`** keyword, then the **property name** you want to use **outside** the class (`firstName`), written like a method (just like a getter).
- **Name clash:** a property and a setter can't have the same name (`error TS2300: Duplicate identifier 'firstName'.`). A common fix: prefix the property that really stores the value with an **underscore**: `_firstName`.
- A setter must have **exactly one parameter**: it's all about **setting** a value, so that value must be accepted as a parameter. You can name it whatever you want. Otherwise:
  ```
  error TS1049: A 'set' accessor must have exactly one parameter.
  ```
- Inside the setter, you can do whatever you want, e.g. **check** the received value and **throw an error** if it's not valid, with the built-in **`Error`** class of JavaScript. Here, `trim()` removes the whitespace at the beginning and end, and an empty string is invalid. But ultimately, you should **store** the value in some property.
- `_firstName` and `_lastName` are the properties that eventually **store** the values, so the **getter** uses them.

This class has no constructor that accepts arguments (you could add one), so the values are set **manually**:

```ts
const max = new User();

max.firstName = 'Max';   // runs the firstName setter
max.lastName = '';       // runs the lastName setter → throws
console.log(max.fullName);
```

- `firstName` and `lastName` are written like methods too, but you **don't call** them: you use them like **properties** and assign to them. The `set` keyword turns them into **enhanced properties**, if you want to call it like this.
- They're **public** (no `private` in front of the setters), so they can be set from outside the class.

Compile and run `node advanced.js`: the empty last name throws the custom error.

```
Error: Invalid name.
```

> **Warning!** A property with **only a setter** can be **read** without a TypeScript error (as a `string`), but at runtime the value is **`undefined`**. Add a getter if it should be readable.

---

## 7. Static Properties & Methods

Besides setters and getters, there's one other kind of property (and method) you can add to classes: **static** ones. Added below the setters and the getter:

```ts
class User {
  // ... _firstName, _lastName, the setters & the getter

  static eid = 'USER';

  static greet() {
    console.log('Hello!');
  }
}

console.log(User.eid);   // USER
User.greet();            // Hello!
```

- The **`static`** keyword, then any property name of your choice: `eid` (for "entity ID", or whatever), with the value `'USER'`. It's just an example. It looks pretty much like a regular property, but with `static` in front of it (not `public`, not `private`).
- The special thing: you access it **on the class itself** (`User.eid`), **not** on an object created from the class. It works even **before** any object is created.
- There's **no `new`** here: `new` uses the class as a blueprint to create a **new instance**. Here you use the class itself.
- The other way around, `firstName`, `lastName` and `fullName` belong to **concrete instances** of the class, so you can't access them on the class.

```ts
const max = new User();

console.log(max.eid);         // ❌ error TS2576: Property 'eid' does not exist on type 'User'. Did you mean to access the static member 'User.eid' instead?
console.log(User.fullName);   // ❌ error TS2339: Property 'fullName' does not exist on type 'typeof User'.
```

- A **static method** makes sense when it **doesn't need instance-specific data** (no access to `firstName` and `lastName`, for example). Then you can call it directly on the class.
- Especially useful for **utility classes** that group a bunch of utility methods. (Built-in JavaScript examples: `Array.isArray(…)`, `Date.now()`.)
- A feature you'll likely not use all the time, but from time to time it can be useful.

---

## 8. Inheritance & `protected`

### `extends`: building on a base class

One other important thing you can do with classes (not just in TypeScript, also in vanilla JavaScript): **extend** them, with **inheritance**. The `User` class is a **base class**: a user is an object with a first and last name, the `fullName` getter, the static `eid` property and the static `greet` method. What if another class should **build on** that? An `Employee` should have all these things too, **plus** a **job title** and maybe a **`work`** method:

```ts
class Employee extends User {
  constructor(public jobTitle: string) {
    super();
  }

  work() {
    // ...
  }
}
```

- The **`extends`** keyword (a JavaScript feature too), then the **base class** this class should build on.
- `Employee` **inherits all the properties and methods** of `User`, and can **add** its own (the `jobTitle` property, the `work` method). It could also **overwrite** (override) properties and methods of the base class.
- When a class that **inherits** from another class has a **constructor**, it **must call** the special **`super`** function (a built-in keyword): it makes sure the **constructor of the base class** is called too. Without it:
  ```
  error TS2377: Constructors for derived classes must contain a 'super' call.
  ```
- If the base class constructor takes **parameters**, pass them to `super(…)` ([§9](#9-abstract-classes)). `User` has no custom constructor, so it's just `super()`.
- `super` also gives access to the **base class** from inside the extending class, e.g. `super.firstName = 'Max';` (the base class's setter).

```ts
const emp = new Employee('Developer');

emp.firstName = 'Max';            // inherited setter
emp.lastName = 'Schwarzmüller';   // inherited setter
console.log(emp.fullName, emp.jobTitle);   // Max Schwarzmüller Developer
Employee.greet();                          // Hello! (static members are inherited too)
```

> **Note:** call `super()` **before** you use `this` in the constructor (`error TS17009: 'super' must be called before accessing 'this' in the constructor of a derived class.`). And a class can extend only **one** class (`error TS1174: Classes can only extend a single class.`); interfaces can extend several ([§15](#15-extending-interfaces)).

### The problem: `private` properties in an extending class

Say that inside `work`, you need the user's **first name**. That's not easy: `User` has **setters** for the first and last name, but only a **getter** for the **full** name. The first name is stored in the **private** `_firstName` property, and the extending class **can't access** it:

```ts
work() {
  console.log(this._firstName);   // ❌
}
```

```
error TS2341: Property '_firstName' is private and only accessible within class 'User'.
```

- With `this`, an extending class **can** access the `firstName` and `lastName` setters, the `fullName` getter and `jobTitle`, but **not** `_firstName`: private means only accessible **within the class `User`**, not inside the extending class.
- `super` doesn't change that: `_firstName` can't be accessed with it either.
- Making `_firstName` **public** gets rid of the error, but then it can also be accessed **outside** the class: `max._firstName = 'Max 2';` works. Might not be what you want.

### `protected`: like `private`, plus extending classes

What you should use instead is **`protected`**:

```ts
class User {
  protected _firstName: string = '';
  private _lastName: string = '';
  // ...
}

class Employee extends User {
  constructor(public jobTitle: string) {
    super();
  }

  work() {
    console.log(this._firstName);   // ✅ inside an extending class
  }
}

const max = new User();
max._firstName = 'Max 2';   // ❌
```

```
error TS2445: Property '_firstName' is protected and only accessible within class 'User' and its subclasses.
```

**`protected`** works like `private`, but gives **extending classes** access. That's the key difference: access from **outside** the class is still not possible. Another crucial keyword, for when an inheriting class needs a property that should otherwise be private.

> **Note:** `super._firstName` stays an error even with `protected` (`error TS2855: Class field '_firstName' defined by the parent class is not accessible in the child class via super.`). Properties like `_firstName` are stored on the **object** itself, so use `this._firstName`. `super.…` is for the base class's **methods**, **getters** and **setters**.

| Modifier | Inside the class | In extending classes | Outside the class |
|---|---|---|---|
| `public` (the default) | ✅ | ✅ | ✅ |
| `protected` | ✅ | ✅ | ❌ TS2445 |
| `private` | ✅ | ❌ TS2341 | ❌ TS2341 |
| `#name` (JavaScript) | ✅ | ❌ TS18013 | ❌ TS18013 |

> **Note:** to **override** a member, define it again in the extending class. The **`override`** keyword marks it, and TypeScript then checks that the base class really has that member (otherwise `error TS4113: This member cannot have an 'override' modifier because it is not declared in the base class 'User'.`):
> ```ts
> class Employee extends User {
>   // ...
>   override get fullName() {
>     return super.fullName + ' (' + this.jobTitle + ')';   // super.fullName: the base class's getter
>   }
> }
> ```
> With **`noImplicitOverride`** (the option Section 3's example config suggests for classes & inheritance), the keyword is **required**: `error TS4114: This member must have an 'override' modifier because it overrides a member in the base class 'User'.`

---

## 9. Abstract Classes

Last but not least, one other kind of class that, **unlike** the classes so far, **only exists in TypeScript** (it's not a vanilla JavaScript feature): the **abstract class**.

Say you want a **`UIElement`** class: a **base class** for the various UI elements you might have on your website. Such an element has an **`identifier`** property that identifies it (set up with a constructor), and a **`clone`** method to duplicate it. `clone` takes a `targetLocation` (a string here; it could be any other type):

```ts
abstract class UIElement {
  constructor(public identifier: string) {}

  clone(targetLocation: string) {
    // logic to duplicate the UI element
  }
}
```

The actual elements are **more specialized** classes that build on `UIElement`: one for a **login form**, one for **tabs**, one for a **side drawer**, … That's exactly the idea behind abstract classes: you **can't directly instantiate** them.

```ts
let uiElement = new UIElement('main-menu');   // ❌
```

```
error TS2511: Cannot create an instance of an abstract class.
```

Abstract classes are meant to **only** work as **base classes** that other classes **inherit** from. They shouldn't be usable (instantiable) themselves; they should be **extended**:

```ts
class SideDrawerElement extends UIElement {
  constructor(public identifier: string, public position: 'left' | 'right') {
    super(identifier);
  }

  // ...
}
```

- `SideDrawerElement` has the `clone` method (it can be used) and the `identifier` property, and it can add more. Here: a constructor that accepts the `identifier` (as in the base class) **and** a **`position`** property, `'left'` or `'right'`: where exactly the side drawer is shown.
- Inside the constructor, you must call **`super`** and **forward** `identifier` to it: the base class constructor takes one parameter, so it must get that value. (`super()` without it → `error TS2554: Expected 1 arguments, but got 0.`)
- Then you can add more properties and methods.

> **Good practice:** the `public` in front of `identifier` isn't needed here: the base class constructor already creates and sets `identifier`. With it, the compiled class declares and sets `identifier` a **second** time, and with `noImplicitOverride` it's an error (`error TS4115: This parameter property must have an 'override' modifier because it overrides a member in base class 'UIElement'.`). A plain parameter is enough: `constructor(identifier: string, public position: 'left' | 'right')`.

- A more advanced feature you might not need all the time. But especially in **more complex projects**, or when building **third-party libraries**, you might have classes that shouldn't be usable directly, only as base classes: mark them with the **`abstract`** keyword.
- `abstract` is a **pure TypeScript** feature: you won't find it in the compiled JavaScript (`class UIElement { … }`).

> **Note:** an abstract class can also have **abstract methods**: only a **signature**, **no body**. Every extending class **must** implement them:
> ```ts
> abstract class UIElement {
>   constructor(public identifier: string) {}
>
>   abstract render(): void;
> }
> ```
> An extending class without a `render` method → `error TS2515: Non-abstract class 'SideDrawerElement' does not implement inherited abstract member render from class 'UIElement'.` Abstract methods are only allowed in abstract classes (`error TS1244: Abstract methods can only appear within an abstract class.`).

---

## 10. What Are Interfaces?

After classes: **interfaces**. First of all, an interface is a **TypeScript-only** feature: there's **no interface in JavaScript**. An interface:

1. defines the **type of an object** ([§11](#11-interfaces-as-object-types)), and at the same time
2. is essentially a **contract** that can be **implemented** by **classes** ([§14](#14-implementing-interfaces)).

| | Class | Interface |
|---|---|---|
| Exists in | JavaScript (enhanced by TypeScript) | TypeScript only |
| Contains | **values** and **logic** (initial values, method bodies, setters, …) | **neither**: only the **shape** (property types, method signatures) |
| Used for | creating objects with `new` | describing the shape of objects; a contract for classes |
| In the compiled JavaScript | stays | removed ([§16](#16-how-interfaces-get-not-compiled)) |

### Creating a first interface

In a new file, `interfaces.ts`:

```ts
interface Authenticatable {
  email: string;
  password: string;

  login(): void;
  logout(): void;
}
```

- The **`interface`** keyword (you can't define interfaces in JavaScript), then the **name** of the interface, then a pair of **curly braces**, just as if you were defining a class. Pretty similar up to this point.
- The name is up to you. `Authenticatable` describes what the interface is about: making something (a user object, for example) **authenticatable**, with properties and methods that help with **authentication**. You'll see different naming conventions in different projects.
- Between the curly braces, you **only describe a type**: an **object type**, to be precise. No actual implementation, **no values**. Inside a class you have values and logic; inside an interface, **neither**.
- Objects that **adhere to** this interface (that have its **shape**) should have an `email` field and a `password` field (strings), and a **`login`** and a **`logout`** method. (They could also have other fields; here it's these.)
- For a method, you **don't add curly braces** or any logic: you only describe its **shape**, its **type**: whether it has **parameters** (here: none) and its **return value type** (here: `void`, nothing).

An initial value is an error (`error TS1246: An interface property cannot have an initializer.`), and so is a method body (a syntax error: `error TS1005: ';' expected.`).

> **Note:** a method can also be written as a property with a **function type**: `logout: () => void;`. Both forms work.

---

## 11. Interfaces as Object Types

One very common way of using an interface: **just like an object type**. A new `user` variable of the type `Authenticatable`:

```ts
let user: Authenticatable;

user = {
  email: 'test@example.com',
  password: 'abc1',
  login() {
    // reach out to a database, check credentials, create a session
  },
  logout() {
    // clear the session
  },
};
```

- The value you assign must be an **object** with this **shape**: an `email` property, a `password` property, **and** the two methods (they're part of the interface too).
- Here you define a **concrete value** (a regular, normal object value), so this is where you add the **actual implementation** of the methods: your **logic**. E.g. reach out to a database, check the credentials and create a session in `login`; clear the session in `logout`.

A missing property or method is an error:

```
error TS2741: Property 'logout' is missing in type '{ email: string; password: string; login(): void; }' but required in type 'Authenticatable'.
```

> **Note:** an object literal assigned to an interface type can't have **extra** properties either: `userName: 'max'` in it → `error TS2353: Object literal may only specify known properties, and 'userName' does not exist in type 'Authenticatable'.` A **class** that implements the interface **can** have more ([§14](#14-implementing-interfaces)).

---

## 12. Interfaces vs Type Aliases & Declaration Merging

When you use interfaces as object types, you might ask: **why an interface?** You could also create a custom object type with the **`type`** keyword (Section 2):

```ts
type Authenticatable = {
  email: string;
  password: string;

  login(): void;
  logout(): void;
};
```

A `type` alias, an equal sign, and you're done: exactly the **same** logic, the same feature, just with the `type` keyword.

A fair question: if all you want is to **define the shape of an object** (a custom object type), you can absolutely do that with `type` as well, in **most** cases at least. So in most cases it comes down to **personal preference**. There are some **subtle differences** that can matter in certain scenarios, but honestly, in many scenarios they won't.

### Declaration merging

One difference that **could** matter is **declaration merging**: with interfaces, you can easily add extra properties or methods to an object type by **defining the same interface again** (exactly the same name):

```ts
interface Authenticatable {
  email: string;
  password: string;

  login(): void;
  logout(): void;
}

interface Authenticatable {
  role: string;
}
```

- **No** error that the name is already taken. Instead, TypeScript **merges** the two interface definitions **into one** behind the scenes.
- That's why the `user` object ([§11](#11-interfaces-as-object-types)) gets an error: it must have the `role` property too.
  ```
  error TS2741: Property 'role' is missing in type '{ email: string; password: string; login(): void; logout(): void; }' but required in type 'Authenticatable'.
  ```
- Why would that be useful, when you could just add `role` to the first definition? Declaration merging is mostly useful for interfaces that come from **another file** or, more commonly, from some **library**: when you want to add a property to an interface you **don't directly control**.

That's something you **can't** do with `type` aliases. Define the same `type` again, and you get an error that the name is already taken:

```
error TS2300: Duplicate identifier 'Authenticatable'.
```

So that's one pretty **niche** scenario where you **must** use `interface` instead of `type`. In many other cases it simply won't matter: personal preference. You'll see both out there in the wild: lots of `interface` usage in some projects, almost none in others (custom `type`s everywhere instead). Use whatever you want; it's just important to know both features and their subtle differences.

| | `interface` | `type` |
|---|---|---|
| Object types | ✅ | ✅ |
| Function types | ✅ ([§13](#13-interfaces-for-function-types)) | ✅ |
| Union types, literal types, tuples, … | ❌ | ✅ (`type Role = 'admin' \| 'user';`) |
| The same name again | ✅ merged into one (**declaration merging**) | ❌ TS2300 Duplicate identifier |
| Build on another type | `extends` ([§15](#15-extending-interfaces)) | `&` (intersection types, Section 7) |
| `implements` in a class | ✅ | ✅ (object types) |

---

## 13. Interfaces for Function Types

A lesser-known but interesting feature: interfaces can also define **function types**. E.g. the type of a `sum` function that takes two numbers as input and returns their sum:

```ts
type SumFn = (a: number, b: number) => number;   // function type

let sum: SumFn;           // sum can only store values of that function type

sum = (a, b) => a + b;    // a value that adheres to that function type
```

The same `SumFn` type as an interface:

```ts
interface SumFn {
  (a: number, b: number): number;
}
```

- Inside the curly braces: the **parameter list** with **no name** in front of it, then a **colon** and the **return type** (not an arrow `=>`).
- With both versions, `a` and `b` in the assigned arrow function get their type (`number`) from `SumFn`.
- It's up to you which one you prefer. Typically you'll see the **`type` version more often**, but it's worth knowing the alternative.

---

## 14. Implementing Interfaces

Besides object types, one other **super useful** thing you can do: use interfaces **together with classes**. Say you want an **`AuthenticatableUser`** class: a user where you might store all kinds of user data (the name, the address, …), but that also has **all the logic** that makes it authenticatable: a `login` and a `logout` method.

To **force** yourself (and other developers working on the same project) to build this class in a certain way, with clearly defined property and method names, **implement** an interface with the **`implements`** keyword:

```ts
class AuthenticatableUser implements Authenticatable {
  constructor(
    public userName: string,
    public email: string,
    public password: string
  ) {}

  login() {
    // ...
  }

  logout() {
    // ...
  }
}
```

- **`implements`** is another TypeScript feature that works together with `interface`: it **forces** a class to implement the **structure** of the interface.
- As long as the class doesn't implement the interface correctly, you get an error. With an empty class body:
  ```
  error TS2420: Class 'AuthenticatableUser' incorrectly implements interface 'Authenticatable'.
    Type 'AuthenticatableUser' is missing the following properties from type 'Authenticatable': email, password, login, logout
  ```
  To fix it: add the `email` and `password` properties (here in the constructor), and the **concrete implementations** of the `login` and `logout` methods, with all the logic inside.
- You can implement **multiple** interfaces: separate them with **commas** (`class AdminUser implements Authenticatable, Loggable { … }`).
- The class can have **more** than the interface defines, like the `userName` property here. But it must have **at least** the properties and methods of the interface: a great way of ensuring that a class has a certain **minimal shape**.

So you can use interfaces as **contracts** that force a class to have a certain shape. That's useful when you work in **bigger projects** with other developers, or when you build a **third-party library** that should be used in a certain way.

> **Note:** everything in an interface is **public**, so a **private** property can't implement it: `constructor(private email: string, …)` → `error TS2420: Class 'AuthenticatableUser' incorrectly implements interface 'Authenticatable'. Property 'email' is private in type 'AuthenticatableUser' but not in type 'Authenticatable'.`

### Interfaces as parameter types (base types)

This contract feature is very useful when some **other part** of your code (a function or method somewhere else in the codebase) relies on getting an object with **at least a certain base structure**. Say an `authenticate` function expects a user object with a `login` method. You could define an object type **on the fly**:

```ts
function authenticate(user: { login(): void }) {
  user.login();
}
```

Even better: use the **interface** as the type.

```ts
function authenticate(user: Authenticatable) {
  user.login();
}

authenticate(new AuthenticatableUser('Max', 'test@example.com', 'abc1'));   // ✅
```

This forces anyone who uses `authenticate` to pass a user object with the `Authenticatable` shape. You're **guaranteed** to get an object with a `login` method, because that's clearly defined by the interface.

> **Note:** TypeScript checks the **shape**, not the name: an object of a class **without** `implements`, or a plain object like `user` ([§11](#11-interfaces-as-object-types)), can be passed too, as long as it has all the members. What `implements` adds: the **class itself** is checked where it's defined, so a missing or misspelled member is an error right there, not later where the object is used.

Inside an interface, you can use **all the TypeScript features** you already learned: any types, **nested object types**, **optional** properties with a question mark, …:

```ts
interface UserData {
  readonly id: number;       // can't be reassigned
  name: string;
  role?: 'admin' | 'user';   // optional
  address: {                 // a nested object type
    street: string;
    city: string;
  };
}
```

Interfaces add the little extra features described above (like declaration merging), but in many cases you'd be fine with the `type` keyword too.

---

## 15. Extending Interfaces

One way to kind of extend an interface is **declaration merging** ([§12](#12-interfaces-vs-type-aliases--declaration-merging)): repeat the definition, and TypeScript merges the two behind the scenes. The other way: the **`extends`** keyword, the same keyword classes use to inherit from other classes. So **inheritance** works with interfaces too:

```ts
interface AuthenticatableAdmin extends Authenticatable {
  role: 'admin' | 'superadmin';
}
```

- After `extends`: the interface you want to **inherit from**.
- This defines a **new** interface, based on `Authenticatable`: it gets **all** its properties and methods, **plus** additional ones, like **`role`** (`'admin'` or `'superadmin'`, or anything like that).
- An `AuthenticatableAdmin` object needs `email`, `password`, `login`, `logout` **and** `role`. It also fits everywhere an `Authenticatable` is expected.

| Declaration merging | `extends` |
|---|---|
| the **same name** again | a **new** name |
| changes the **original** interface | the original **stays the way it is**: **two** interfaces in total |
| adds to something you **don't control** (another file, a library) | a new interface that **builds on** another one |

> **Note:** an interface can extend **several** interfaces (a class only one class): `interface LoggableAdmin extends Authenticatable, Loggable { … }`.

---

## 16. How Interfaces Get (Not) Compiled

To complete the interfaces part (and the section): what happens when this file is compiled? The finished `interfaces.ts` (`code/06-classes-interfaces/interfaces.ts`) has the `Authenticatable` and `AuthenticatableAdmin` interfaces, the `AuthenticatableUser` class, the `authenticate` function and the `user` object. Running `tsc` gives this `interfaces.js` (the comments come from the `.ts` file):

```js
"use strict";
class AuthenticatableUser {
    userName;
    email;
    password;
    constructor(userName, email, password) {
        this.userName = userName;
        this.email = email;
        this.password = password;
    }
    login() {
        // ...
    }
    logout() {
        // ...
    }
}
// ...
function authenticate(user) {
    user.login();
}
// type Authenticatable = {
//   role: string;
// }
let user;
user = {
    email: 'test@example.com',
    password: 'abc1',
    login() {
        // reach out to a database, check credentials, create a session
    },
    logout() {
        // clear the session
    },
};
```

- You'll find the **class**, the **`authenticate`** function and the **`user`** object.
- But you won't find the **`interface`** keyword **anywhere**: `Authenticatable` and `AuthenticatableAdmin` are gone, and so are `implements Authenticatable` and all the types.
- `interface` is a **pure TypeScript** feature: it doesn't exist in vanilla JavaScript, so it simply gets **compiled away** (lost during the compilation step). It only exists in the TypeScript world, to help you with the use cases above.

The same goes for the TypeScript-only class features. What's left of this section's code in the compiled JavaScript:

| In TypeScript | In the compiled JavaScript (`ES2022`) |
|---|---|
| `class`, `constructor`, methods, `get`/`set`, `static`, `extends`/`super`, `#` fields | stay: JavaScript features |
| `constructor(public name: string)` | a `name;` field + `this.name = name;` |
| `public`, `private`, `protected`, `readonly`, `abstract`, `override` | removed: only checked by TypeScript |
| `interface`, `implements`, all the types | removed |

---

## 17. Cheat Sheet

| Keyword | Use it on | Meaning | Kept in JavaScript? |
|---|---|---|---|
| `public` | properties, methods, constructor parameters | accessible everywhere (the **default**) | ❌ |
| `private` | properties, methods, constructor parameters | only inside the class (JavaScript version: `#name`) | ❌ |
| `protected` | properties, methods, constructor parameters | inside the class **and** extending classes | ❌ |
| `readonly` | properties, constructor parameters | can't be reassigned (mutating still works) | ❌ |
| `static` | properties, methods | on the **class** itself, not on instances | ✅ |
| `get` / `set` | methods | used like a property: a computed value / runs before a value is stored | ✅ |
| `extends` | classes, interfaces | build on **one** class / on one or more interfaces | ✅ for classes |
| `abstract` | classes, methods | only a base class (no `new`) / must be implemented by extending classes | ❌ |
| `override` | members of an extending class | marks an overridden member (checked) | ❌ |
| `interface` / `implements` | – / classes | describes a shape / the class must have that shape | ❌ |

```ts
// CLASS = a blueprint for objects (a JavaScript feature, enhanced by TypeScript)
class User {
  readonly hobbies: string[] = [];        // properties go in the CLASS BODY; explicit type for an empty array
                                          //   (not initialized → TS2564; this.x = … without it → TS2339)
  constructor(public name: string, private age: number) {}   // SHORTCUT: creates + assigns name & age
                                                             //   (no modifier → no property)
  greet() {
    console.log('Hi, I am ' + this.name + ' and I am ' + this.age + ' years old.');   // private: OK inside
  }
}

const max = new User('Max', 36);          // new → runs the constructor
max.greet();
max.hobbies.push('Sports');               // ✅ mutating a readonly array
// max.hobbies = [];                      // ❌ TS2540 read-only
// max.age;                               // ❌ TS2341 private
```

```ts
// GETTERS & SETTERS, STATIC, INHERITANCE
class User {
  protected _firstName: string = '';      // protected: this class + extending classes
  private _lastName: string = '';         // private: this class only

  set firstName(name: string) {           // exactly ONE parameter (TS1049); not the property's name (TS2300)
    if (name.trim() === '') {
      throw new Error('Invalid name.');   // validate before storing
    }
    this._firstName = name;
  }

  set lastName(name: string) {
    this._lastName = name;
  }

  get fullName() {                        // must return (TS2378); only a getter → read-only (TS2540)
    return this._firstName + ' ' + this._lastName;
  }

  static eid = 'USER';                    // on the CLASS: User.eid (max.eid → TS2576)

  static greet() {
    console.log('Hello!');
  }
}

class Employee extends User {             // ONE base class; inherits everything, statics too
  constructor(public jobTitle: string) {
    super();                              // required (TS2377), before `this` (TS17009); pass the base's arguments
  }

  work() {
    console.log(this._firstName);         // protected ✅ (private → TS2341; super._firstName → TS2855)
  }

  override get fullName() {               // override: checked (required with noImplicitOverride)
    return super.fullName + ' (' + this.jobTitle + ')';
  }
}

const emp = new Employee('Developer');
emp.firstName = 'Max';                    // a setter: assign, don't call
emp.lastName = 'Schwarzmüller';
console.log(emp.fullName);                // a getter: no () → Max Schwarzmüller (Developer)
User.greet();                             // static: on the class, no new
```

```ts
// ABSTRACT CLASS (TypeScript only): only a base class
abstract class UIElement {
  constructor(public identifier: string) {}

  clone(targetLocation: string) {
    // logic to duplicate the UI element
  }

  abstract render(): void;                // no body: extending classes MUST implement it (TS2515)
}

// new UIElement('main-menu');            // ❌ TS2511 Cannot create an instance of an abstract class.

class SideDrawerElement extends UIElement {
  constructor(identifier: string, public position: 'left' | 'right') {
    super(identifier);                    // the base constructor needs it (TS2554)
  }

  render() {
    // ...
  }
}
```

```ts
// INTERFACE (TypeScript only, compiled away): only the SHAPE, no values or logic (TS1246)
interface Authenticatable {
  email: string;
  password: string;

  login(): void;                          // a method signature: no body
  logout(): void;
}
// interface Authenticatable { role: string; }   // DECLARATION MERGING: same name → merged (a type → TS2300)

interface AuthenticatableAdmin extends Authenticatable {   // EXTENDS: a new interface, the original stays
  role: 'admin' | 'superadmin';
}

// 1) an OBJECT TYPE: all the members (TS2741), no extra ones in an object literal (TS2353)
let user: Authenticatable = {
  email: 'test@example.com',
  password: 'abc1',
  login() {},
  logout() {},
};

// 2) a CONTRACT: at least these members, public (TS2420); several: implements A, B
class AuthenticatableUser implements Authenticatable {
  constructor(public userName: string, public email: string, public password: string) {}

  login() {}
  logout() {}
}

// 3) a PARAMETER TYPE: a guaranteed base structure
function authenticate(user: Authenticatable) {
  user.login();
}

// 4) a FUNCTION TYPE (the type version is more common: type SumFn = (a: number, b: number) => number;)
interface SumFn {
  (a: number, b: number): number;
}
```

**Summary:** classes are JavaScript **blueprints** for objects. TypeScript wants their properties declared in the **class body** (or created with the **constructor shortcut**, `public name: string`), and adds **`public`**/**`private`**/**`protected`** (who may access a property), **`readonly`** (no reassigning) and **`abstract`** (only a base class), all checked while you write the code and removed from the compiled JavaScript. **Getters** and **setters** are methods used like properties (computed values, validation before storing), **`static`** members live on the class itself, and **`extends`** + **`super()`** build a class on a base class. **Interfaces** (TypeScript only) describe the **shape** of objects: use them as **object types** (like `type` aliases, plus **declaration merging**), as **function types**, as **contracts** for classes (`implements`) and as **parameter types** that guarantee a base structure; `extends` builds a new interface on another one, and they're **compiled away** completely.
