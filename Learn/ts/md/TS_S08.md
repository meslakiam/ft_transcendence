# TS Section 08 — Generic Types (Quick Revision)


**The section:** **generic types** (or **generics**) can look intimidating, but the idea is simple: they're types that **work together with other types** to describe a value, like **`Array<string>`**, an array full of strings. You build your own by adding a **placeholder** (a **type parameter**, usually **`T`**) between **angle brackets** after the name, and using it inside the definition. That works for **types** (`type DataStore<T>`), **functions** (`function merge<T, U>(a: T, b: U)`), **classes** (`class User<T>`) and **interfaces**. The **concrete** type is decided where the generic type is **used**, not where it's defined: you set it yourself (`DataStore<string>`), or TypeScript **infers** it from the values you pass. Unlike `any`, this keeps the type information. You can use **multiple** placeholders, and **constraints** (`T extends object`) limit which types a placeholder accepts.

---

## Table of Contents

1. [About This Section & the Project Setup](#1-about-this-section--the-project-setup)
2. [A Generic Type You Already Know](#2-a-generic-type-you-already-know)
3. [Understanding Generic Types](#3-understanding-generic-types)
4. [Creating & Using a Generic Type](#4-creating--using-a-generic-type)
5. [Generic Functions & Inference](#5-generic-functions--inference)
6. [Working with Multiple Generic Parameters](#6-working-with-multiple-generic-parameters)
7. [Generics & Constraints](#7-generics--constraints)
8. [Constraints & Multiple Generic Types](#8-constraints--multiple-generic-types)
9. [Generic Classes & Interfaces](#9-generic-classes--interfaces)
10. [Cheat Sheet](#10-cheat-sheet)

---

## 1. About This Section & the Project Setup

This section is about **generics**, or **generic types**: a concept that can look complex and complicated, and one that some developers are afraid of. But it's actually **not that hard to grasp**, it's pretty important, and by the end of the section it's clear why it exists. The section covers:

- **what** generic types are, and **why** the feature exists ([§2](#2-a-generic-type-you-already-know)–[§3](#3-understanding-generic-types)),
- how to **build** and **use** your own generic types ([§4](#4-creating--using-a-generic-type)),
- generic **functions** and **type inference** ([§5](#5-generic-functions--inference)), with **multiple** placeholders ([§6](#6-working-with-multiple-generic-parameters)),
- **constraints** ([§7](#7-generics--constraints)–[§8](#8-constraints--multiple-generic-types)),
- generic **classes** and **interfaces** ([§9](#9-generic-classes--interfaces)).

### The project setup

A brand-new project, as always, with a basic `tsconfig.json` (the same options as in [Section 6](TS_S06.md#the-project-setup): the standard `tsc --init` file with `target` set to `es2022` and `strict` on) and one **`generics.ts`** file for all the code. In the course repo, the finished code is in `code/08-generics/`; this section has no attached files.

`tsc` compiles it into `generics.js`, next to the `.ts` file (there's no `outDir`), and `node generics.js` runs it.

---

## 2. A Generic Type You Already Know

An array of names (two names here, but you could add more):

```ts
let names = ['Max', 'Anna'];
```

As you know from [Section 2](TS_S02.md#6-array-types--tuples), the type of `names` is an **array of strings**, written `string[]`. To set that type explicitly:

```ts
let names: string[] = ['Max', 'Anna'];
```

Section 2 also showed an [alternative way](TS_S02.md#alternative-syntax-array-a-first-look-at-generic-types) of writing this type: the **`Array`** type, followed by these weird **angle brackets** (`<` and `>`), with the type of the values stored in the array **between** them:

```ts
let names: Array<string> = ['Max', 'Anna'];
```

That's another perfectly valid way of describing this array type: `string[]` and `Array<string>` are **the same** type. In the end, `string[]` is just a **shortcut**, a convenience feature provided by TypeScript, for the `Array<string>` form. And `Array<string>` uses the **generics** feature: **`Array`** is a **generic type**.

---

## 3. Understanding Generic Types

So what are generic types? What's special about `Array<string>`?

You could come up with pretty complex descriptions and explanations, but in the end, generic types are **types that work together with other types**: **multiple types** work together to **accurately describe** a certain value type.

The value `['Max', 'Anna']` is an **array full of strings**, so two types work together here: the **array** type and the **string** type.

- The **generic type** is always the thing **in front of** the angle brackets: here, `Array`. That's the actual generic type, if you want to be correct.
- `Array` is pretty **flexible**: you can use it to describe **all kinds of arrays**, containing **all kinds of value types** (`Array<number>`, `Array<boolean>`, `Array<string | number>`, …).
- `Array<string>` makes clear that this generic, flexible array type works together with the `string` type, to describe a value that's an array full of strings.

That's the entire idea behind generic types: they're about **combinations of types**, and about building **flexible types** where multiple types work together.

> **Note:** `Record` ([Section 2](TS_S02.md#flexible-objects-with-record), [Section 7](TS_S07.md#9-revisiting-the-record-type)) is a generic type too, one that works together with **two** types: in `Record<string, number>`, the type of the keys and the type of the values.

---

## 4. Creating & Using a Generic Type

Now build your own generic type: a type named `DataStore`, created with the `type` keyword. The idea: an **object type** where the developer who uses it can add **as many properties as they want, with any names**, so it can be used as a data store. That's the **index type** feature from [Section 7](TS_S07.md#8-index-types): square brackets with any placeholder of your choice (like `key` or `prop`) and the type of the **key names** (often `string`, but `number` or `symbol` work too), followed by the type of the **values** stored under those keys. Here, strings and numbers are allowed:

```ts
type DataStore = {
  [key: string]: string | number;
};

let store: DataStore = {};
store.name = 'Max';          // ✅
store.isInstructor = true;   // ❌
```

```
error TS2322: Type 'boolean' is not assignable to type 'string | number'.
```

`DataStore` is only configured to accept **strings and numbers**, not booleans. The value type is **hard-coded** in the type definition, so every store must use `string | number`. That's exactly where the generic type feature helps: make `DataStore` a bit more **flexible** by turning it into a generic type.

### Defining a generic type: a placeholder

To turn `DataStore` into a generic type, a type that works together with other types, add **angle brackets after the type name**:

```ts
type DataStore<T> = {
  [key: string]: T;
};
```

- It's the same notation as `Array<string>`, but with an important difference. With `Array<string>`, you **use** an **existing** generic type (defined internally by TypeScript) and tell it which **concrete** type to work with for this specific value. Here, you **set up** a **custom** generic type.
- So between the angle brackets, you **don't** pass a type like `string` or `number`: you set up a **placeholder** for the concrete type that `DataStore` will be used with **later**, where the type is used.
- Very often you'll see an uppercase **`T`** as the placeholder, T for **type**. That's a common **convention**, but you could use anything: any other name or character (`<Value>`, `<V>`, …) is valid too.
- Inside the type definition, use the placeholder. Instead of hard-coding `string | number`, the value type is `T`: `DataStore` can be used with **some other type**, and it's **that** type that the values stored under the properties have.
- You can also accept **multiple** placeholders, if a more complex type needs to work together with multiple other types ([§6](#6-working-with-multiple-generic-parameters)). To get started, one is enough.

> **Note:** don't mix up the two placeholders. `key` (from the index type) stands for the **property names** of the object; `T` stands for a **type**. The placeholders in `<>` are also called **type parameters**: they're the **parameters** of the generic type you're building ([§7](#7-generics--constraints)).

### Using the generic type: a concrete type

Where you **use** the type, you add the angle brackets as well, just like with `Array`. But between them, you put the **concrete type** you want to use:

```ts
let store: DataStore<string | boolean> = {};
store.name = 'Max';          // ✅
store.isInstructor = true;   // ✅

let nameStore: DataStore<string> = {};
```

- `DataStore<string>` is a data store full of strings: it **only** accepts string values (`nameStore.isInstructor = true;` → `error TS2322: Type 'boolean' is not assignable to type 'string'.`).
- `DataStore<string | boolean>` allows strings **or** booleans (a union type), so the error goes away.

The benefit of the generic type: one **very flexible** `DataStore` type, which you can use for **as many stores as you want**. It's always the place where you **create** a store that decides which concrete values it holds, and you can set up any store based on any internally stored type you want. You don't have to decide about **all** the types that will interact with your type at the point where you **define** it: you decide at the point where you **use** it. That's sometimes a useful pattern.

| | Defining a generic type | Using a generic type |
|---|---|---|
| Between the `<>` | a **placeholder** (`T`) | a **concrete** type (`string`, `string \| boolean`, …) |
| Your own type | `type DataStore<T> = { [key: string]: T };` | `let store: DataStore<string \| boolean> = {};` |
| Built into TypeScript | `interface Array<T> { … }` (see below) | `let names: Array<string> = ['Max', 'Anna'];` |

> **Note:** a generic type can't be used **without** its concrete type (the concrete types you pass are called **type arguments**): `let store: DataStore = {};` → `error TS2314: Generic type 'DataStore' requires 1 type argument(s).` Unless the placeholder has a **default** type: with `type DataStore<T = string>`, `DataStore` means `DataStore<string>`.

> **Note:** TypeScript's own type definitions (the `lib` files, [Section 3](TS_S03.md#lib-which-built-in-type-libraries-typescript-knows); Ctrl+click `Array` in VS Code to see them) define `Array` just like that: as a generic **interface** with a `T` placeholder, used by its properties and methods:
> ```ts
> interface Array<T> {
>   length: number;
>   pop(): T | undefined;
>   push(...items: T[]): number;
>   // ...
> }
> ```
> So for an `Array<string>`, `push` only accepts strings (`names.push(5)` → `error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.`) and `pop` returns a `string | undefined`.

---

## 5. Generic Functions & Inference

You're not limited to building generic **types** like `DataStore`: you can also build generic **functions**. For example, a `merge` function that accepts two parameters and merges them together, simply into an array. (Obviously a kind of redundant function, just a simple demo: it could do anything, including more complex tasks.)

One problem: you don't necessarily know **in advance** which kinds of values you'll get. Will `a` and `b` be strings, numbers, booleans, objects? Will `a` be a string and `b` an object? It's all possible. So you could use the `any` type:

```ts
function merge(a: any, b: any) {
  return [a, b];
}

const ids = merge(1, 2);   // any[]
```

That allows using `merge` with all kinds of values, but it causes a problem: `ids` is of type **`any[]`**, an array full of anything.

- That makes sense: TypeScript only knows that `a` and `b` are any kind of value, so `merge` returns an array full of any kinds of values.
- As a consequence, you get **no autocompletion** when you work with the merged values: TypeScript doesn't know whether they're numbers, strings, …
- The concrete type information (that these are **numbers**) gets **lost** after `merge` is done with the values, because the parameters are set to `any`. That's simply how TypeScript works.

That's another scenario where generics help: turn `merge` into a **generic function**, in the same way as `DataStore`. Add **angle brackets after the function name**, with a placeholder (`T` again) between them:

```ts
function merge<T>(a: T, b: T) {
  return [a, b];
}

const ids = merge<number>(1, 2);   // number[]
```

- `T` is the placeholder, not a concrete type like `string`: here you **define** the generic function, and you don't know yet the exact kind of value it will eventually work with. `merge` should be usable with **all kinds of value types**.
- The parameters use the placeholder instead of `any`. As a result, TypeScript understands that `merge` returns an **array full of values of the placeholder's type**: the inferred return type is `T[]`.
- So when you **use** `merge`, add the angle brackets with `number`, since you pass numbers. TypeScript understands that `ids` is a **`number[]`**, because `number` is the concrete type plugged in for the placeholder.

### Type inference

Even better: in situations like this, you can **omit** the angle brackets (you can add them, as you saw, but you don't have to):

```ts
const ids = merge(1, 2);   // number[]
```

TypeScript is able to **infer** that `merge` returns an array of numbers: it takes a look at the **types of the two arguments** you pass. Since the parameters use the placeholder, TypeScript understands that if you pass numbers, `number` is the type used for the placeholder in **this** call of `merge`. Hover over `merge` in the call to see what TypeScript picked:

```ts
function merge<number>(a: number, b: number): number[]
```

Quite often when working with generics, you can rely on TypeScript's inference: it's quite good at inferring types when generic types are used. The `names` array from [§2](#2-a-generic-type-you-already-know) could have omitted its annotation too: TypeScript infers that it's an array full of strings anyway. (The annotation is only there for the example.)

> **Note:** a generic **arrow function** ([Section 5](TS_S05.md#3-arrow-functions)) has the angle brackets **before** the parameter list: `const merge = <T>(a: T, b: T) => [a, b];`.

---

## 6. Working with Multiple Generic Parameters

When defining generic types or generic functions (doesn't matter which), you're **not limited to one placeholder**. For a more complex type or function, you can have **as many as you need**.

`merge` doesn't allow **different** kinds of values yet: it uses the **same** placeholder for both parameters, so they must have the same type. If the first argument is a number, the second one must be a number as well:

```ts
const ids = merge(1, 'Max');   // ❌
```

```
error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
```

That's a scenario for multiple placeholders. Where you **define** the generic function (or type), add a **comma** between the angle brackets, and a **second placeholder** after it, for example **`U`**:

```ts
function merge<T, U>(a: T, b: U) {
  return [a, b];
}

const ids = merge(1, 'Max');                   // (string | number)[]
const ids2 = merge<number, string>(1, 'Max');  // the same, set explicitly
```

- `T` is used for the first parameter and `U` for the second, so they can have **different types**, and the error goes away.
- Add as many placeholders as you need (here, two are enough), separated by commas.
- You could also set the concrete types for the placeholders explicitly, with a comma between them too: `merge<number, string>(…)`. But again, that's really not necessary here: TypeScript **infers** them.
- The inferred return type is `(T | U)[]`: an array full of values that are a `T` or a `U`. So `ids` is a `(string | number)[]`.

> **Note:** set **all** the type arguments or **none**: `merge<number>(1, 'Max')` → `error TS2558: Expected 2 type arguments, but got 1.`

> **Note:** with `(T | U)[]`, TypeScript doesn't know which value is at which position: `ids[0]` is a `string | number` (plus `undefined` with `noUncheckedIndexedAccess`). A **tuple** return type ([Section 2](TS_S02.md#tuples)) keeps the type of each position:
> ```ts
> function merge<T, U>(a: T, b: U): [T, U] {
>   return [a, b];
> }
>
> const pair = merge(1, 'Max');   // [number, string]
> const first = pair[0];          // number
> ```

---

## 7. Generics & Constraints

Sometimes, when working with generic types and building generic functions, you want **some** flexibility, but you're **not happy** with getting **all kinds of values** for the placeholders.

For example, a `mergeObj` function (merge **object**): it gets two values and merges them, but into a **new object**. It creates a new object, and uses the standard JavaScript **spread operator** ([Section 5](TS_S05.md#spreading-an-object)) to spread all the properties of the first value into it, and all the properties of the second value. A utility function you might want to build:

```ts
function mergeObj(a: any, b: any) {
  return { ...a, ...b };
}

console.log(mergeObj(1, 2));   // {}
```

The types are missing, and `any` isn't ideal, for the reasons from [§5](#5-generic-functions--inference). It's also not ideal because merging two **numbers** doesn't work with the spread operator: if you log the result, compile the code and run the compiled JavaScript file, you'll see an **empty object**. Merging two numbers doesn't really do anything like this.

Again, turn it into a generic function with a placeholder (multiple placeholders would work too, but start with one):

```ts
function mergeObj<T>(a: T, b: T) {
  return { ...a, ...b };
}

const merged = mergeObj(1, 2);   // no error
```

You can **still** use the function with numbers, and that might be exactly what you **don't** want to allow. You might be happy with getting **different** kinds of values, but not **all** kinds of values.

> **Warning!** TypeScript even gets the result wrong here: the inferred return type is `T`, so it says `merged` is a **`number`**, but when the code runs, it's `{}`.

### Adding a constraint with `extends`

That's why TypeScript lets you add a so-called **constraint** to your placeholders, your **generic type parameters**, as they're also called (these placeholders are essentially **parameters** for the generic type you're building). You add a constraint with the **`extends`** keyword after the placeholder: a special keyword provided by TypeScript, in this context, to define a constraint for this placeholder.

`extends` tells TypeScript that the **actual type** used for the placeholder when `mergeObj` is used (so, the type of these parameters in the end) **must extend** a certain other type of your choice. For example `number`: it must be something that has something to do with the number type, to put it like this.

```ts
function mergeObj<T extends number>(a: T, b: T) {
  return { ...a, ...b };   // ❌
}
```

```
error TS2698: Spread types may only be created from object types.
```

With `number`, you get an error: the spread operator makes no sense on a number. Of course, you don't want `number` here, it's just an example. Instead, say that `T` must extend the **`object`** type:

```ts
function mergeObj<T extends object>(a: T, b: T) {
  return { ...a, ...b };
}

const merged = mergeObj(1, 2);   // ❌
```

```
error TS2345: Argument of type 'number' is not assignable to parameter of type 'object'.
```

- This tells TypeScript that the actual type used for `T` must be **some object**: any kind of object, but it has to be an object. A number doesn't qualify, hence the error: a value of type `number` is not an `object`.
- Setting the type yourself fails too: `mergeObj<number>(1, 2)` → `error TS2344: Type 'number' does not satisfy the constraint 'object'.`
- Pass objects instead: one with a `userName` property, and one with an `age` property, so that two objects are fed into `mergeObj`:

```ts
const merged = mergeObj({ userName: 'Max' }, { age: 35 });
console.log(merged);   // { userName: 'Max', age: 35 }
```

> **Note:** this `extends` has nothing to do with **class inheritance** ([Section 6](TS_S06.md#8-inheritance--protected)). After a placeholder, `T extends object` means: `T` must be a type that **fits** `object` (a value of type `T` can be assigned to an `object`). So `T` can be `object` itself, or any more **specific** object type, like `{ userName: string }`.

> **Note:** a constraint also tells TypeScript what you **can do** with the value **inside** the function. Without one, `T` could be any type:
> ```ts
> function countItems<T>(value: T) {
>   return value.length;   // ❌ error TS2339: Property 'length' does not exist on type 'T'.
> }
> ```
> With `<T extends { length: number }>`, `value.length` works, and only values that have a `length` (strings, arrays, …) can be passed: `countItems(5)` → `error TS2345: Argument of type 'number' is not assignable to parameter of type '{ length: number; }'.`

---

## 8. Constraints & Multiple Generic Types

One interesting thing: the **inferred type** in [§7](#7-generics--constraints) is rather **complex**. Hover over `merged`:

```ts
const merged: {
    userName: string;
    age?: undefined;
} | {
    age: number;
    userName?: undefined;
}
```

(Hover over `mergeObj` in the call, and the same union shows up for `T`, for both parameters, and for the return type.)

It's a **union type** of two different object types. The reason: **one single** placeholder `T` is used for **two** parameters, and **two different objects** are passed into `mergeObj`. Sure, they're both objects, but the **concrete object types** are different: the first one has a `userName` property that holds a string, and the second one is a totally different object, with an `age` property of type number.

TypeScript **could** throw an error (one placeholder, but two different types), but it doesn't. Instead, it decides that there's probably **one shared type** common to both objects: each object type gets the **other** object's property as an **optional** property of type `undefined`. So it's an object that has both a `userName` and an `age` property, where `userName` can be a string or `undefined`, and `age` a number or `undefined` (`merged.userName` is a `string | undefined`). That's the only way of making both values work based on **one** shared type, and that's why the inferred type is so complex.

> **Note:** TypeScript only does this for **object literals** written directly in the call. With two constants, `const person = { userName: 'Max' };` and `const info = { age: 35 };`, the call `mergeObj(person, info)` is an error, like `merge(1, 'Max')` in [§6](#6-working-with-multiple-generic-parameters): `Property 'userName' is missing in type '{ age: number; }' but required in type '{ userName: string; }'.`

> **Note:** with `exactOptionalPropertyTypes` (on in the file tsc 7's `tsc --init` creates), the added properties show up as `age?: never` and `userName?: never`: they can only be **missing**.

### A second constrained placeholder

So add a second placeholder, **`U`**, which should **also** extend `object`, and use it for the second parameter:

```ts
function mergeObj<T extends object, U extends object>(a: T, b: U) {
  return { ...a, ...b };
}

const merged = mergeObj({ userName: 'Max' }, { age: 35 });
```

The inferred type is still not trivial, but definitely a bit less to read:

```ts
const merged: {
    userName: string;
} & {
    age: number;
}
```

- `mergeObj` gets **two different object types** and returns a **new** object type: the **combination** of the two objects, an **intersection type** of the two object types ([Section 7](TS_S07.md#2-intersection-types)). The inferred return type of `mergeObj` is `T & U`.
- So `merged.userName` is a `string`, and `merged.age` a `number`.

Long story short: a generic `mergeObj` function with **multiple placeholders**, which allows **all kinds of different object types**, but **needs** object types: it doesn't work with numbers, strings or anything like that. **Type constraints** like these are another crucial feature when working with generic types, generic functions, or anything like that.

> **Warning!** `object` means any **non-primitive** value ([Section 2](TS_S02.md#flexible-objects-with-record)), so **arrays** pass the constraint too: `mergeObj([1, 2], [3])` compiles, and TypeScript says the result is a `number[]` (`T & U`). But the spread operator creates a plain **object**: `{ '0': 3, '1': 2 }`.

---

## 9. Generic Classes & Interfaces

Besides generic types and generic functions, you can also build **generic classes**. For example, a `User` class where every user has an `id` property, defined with the help of the **constructor shortcut** ([Section 6](TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript)). That ID may be a string, but it may also be a number, maybe even some object: you don't know in advance. You could accept a **union type** that describes all the possibilities, but this is another great place for a generic type.

Turn it into a generic class by adding **angle brackets after the class name**, with the placeholder between them, and use the placeholder, as always:

```ts
class User<T> {
  constructor(public id: T) {}
}

const user = new User('i1');   // User<string>
user.id;                       // string

const user2 = new User(5);     // User<number>
```

- You can instantiate `User` with a **string** ID or with a **number** ID. Both work, thanks to the generic class feature.
- When you access `id`, TypeScript understands that it's a **string** in this example, because a string is passed to `new User(…)`: the concrete type is **inferred** from the constructor argument, like for a generic function. (Hover over `User` in the `new` expression: `constructor User<string>(id: string): User<string>`.)
- Or set the concrete type yourself: `new User<string | number>('i1')` is a `User<string | number>`, so its `id` can be set to a number later.

### Generic interfaces

You could also build **generic interfaces**, if you need to: define a placeholder the same way, and use it anywhere inside the interface where you need it:

```ts
interface Identifiable<T> {
  id: T;
}

const product: Identifiable<number> = { id: 1 };
```

- Like a generic type ([§4](#4-creating--using-a-generic-type)), it needs its concrete type in a type annotation: `const product: Identifiable = { id: 1 };` → `error TS2314: Generic type 'Identifiable<T>' requires 1 type argument(s).` TypeScript only infers the concrete types for **calls** (a function call or `new`), where it can look at the arguments.
- A generic class can implement it ([Section 6](TS_S06.md#14-implementing-interfaces)) and pass its own placeholder on: `class User<T> implements Identifiable<T> { constructor(public id: T) {} }`.

Essentially, in **any** place in TypeScript where you **define** some kind of type (a class, a function, a standalone type, an interface), you can use the generic type feature.

### What's left in the compiled JavaScript

Generics, like all types, only exist in TypeScript. In the compiled `generics.js`, `DataStore` is gone, and so are all the `<…>` parts (placeholders, constraints and concrete types): `merge`, `mergeObj` and `User` are plain JavaScript.

```js
"use strict";
let names = ['Max', 'Anna'];
let store = {};
store.name = 'Max';
store.isInstructor = true;
let nameStore = {};
function merge(a, b) {
    return [a, b];
}
const ids = merge(1, 'Max');
function mergeObj(a, b) {
    return { ...a, ...b };
}
const merged = mergeObj({ userName: 'Max' }, { age: 35 });
console.log(merged);
class User {
    id;
    constructor(id) {
        this.id = id;
    }
}
const user = new User('i1');
user.id;
```

So a placeholder can't be used as a **value** in your code, e.g. in a runtime check: `value instanceof T` → `error TS2693: 'T' only refers to a type, but is being used as a value here.`

---

## 10. Cheat Sheet

| Term | Meaning | Example |
|---|---|---|
| Generic type | a type that **works together with other types**; the name in front of the `<>` | `Array`, `Record`, `DataStore` |
| Placeholder (type parameter) | stands for a type that's chosen **later**, used inside the definition. `T` by convention, then `U`, … | `T` in `type DataStore<T>` |
| Concrete type (type argument) | the type plugged in for the placeholder where the generic type is **used** | `string` in `DataStore<string>` |
| Inference | TypeScript picks the concrete types from the **arguments** of a function call or `new` | `merge(1, 'Max')` → `T` = `number`, `U` = `string` |
| Constraint | `extends` after a placeholder: the concrete type must **fit** that type | `T extends object` |

| Generic … | Define | Use |
|---|---|---|
| type | `type DataStore<T> = { [key: string]: T };` | `let store: DataStore<string \| boolean> = {};` |
| function | `function merge<T, U>(a: T, b: U) { … }` | `merge(1, 'Max')` or `merge<number, string>(1, 'Max')` |
| arrow function | `const merge = <T>(a: T, b: T) => [a, b];` | `merge(1, 2)` |
| class | `class User<T> { constructor(public id: T) {} }` | `new User('i1')` or `new User<string>('i1')` |
| interface | `interface Identifiable<T> { id: T; }` | `const product: Identifiable<number> = { id: 1 };` |

```ts
// GENERIC TYPE = a type that works together with other types
let names: Array<string> = ['Max', 'Anna'];   // = string[] (the shortcut); inferred anyway

// DEFINE with a PLACEHOLDER (type parameter, T by convention) ...
type DataStore<T> = {
  [key: string]: T;                           // index type: any keys, values of type T
};

// ... USE with a CONCRETE type (type argument): decided where the type is USED
let store: DataStore<string | boolean> = {};
store.name = 'Max';
store.isInstructor = true;                    // ✅ (hard-coded string | number: ❌ TS2322)
let nameStore: DataStore<string> = {};        // only strings
// let noType: DataStore = {};                // ❌ TS2314 requires 1 type argument(s) (unless <T = string>)
```

```ts
// GENERIC FUNCTIONS: placeholders after the function name
function merge<T, U>(a: T, b: U) {            // inferred return type: (T | U)[]
  return [a, b];
}
const ids = merge(1, 'Max');                  // INFERRED: T = number, U = string → (string | number)[]
const ids2 = merge<number, string>(1, 'Max'); // explicit: all or none (merge<number>(…) → ❌ TS2558)
// with any:           merge(1, 2) → any[] (the type information is lost)
// with one <T>:       merge(1, 'Max') → ❌ TS2345 (both parameters must have the same type)
// tuple return type:  merge<T, U>(a: T, b: U): [T, U] → [number, string]
```

```ts
// CONSTRAINTS: extends → the concrete type must fit that type
function mergeObj<T extends object, U extends object>(a: T, b: U) {   // returns T & U
  return { ...a, ...b };
}
const merged = mergeObj({ userName: 'Max' }, { age: 35 });   // { userName: string } & { age: number }
// mergeObj(1, 2);                     // ❌ TS2345 not assignable to 'object' (mergeObj<number>: ❌ TS2344)
// no constraint:      mergeObj(1, 2) compiles, typed number, but {} when it runs
// <T extends number>: { ...a } → ❌ TS2698 Spread types may only be created from object types
// one T for both:     { userName: string; age?: undefined } | { age: number; userName?: undefined }
// arrays pass object: mergeObj([1, 2], [3]) typed number[], but { '0': 3, '1': 2 } when it runs
// inside the function: <T extends { length: number }> → value.length works (no constraint: ❌ TS2339)
```

```ts
// GENERIC CLASSES & INTERFACES
class User<T> {
  constructor(public id: T) {}
}
const user = new User('i1');                  // User<string> → user.id is a string
const user2 = new User<string | number>(5);   // explicit

interface Identifiable<T> {
  id: T;                                      // use the placeholder anywhere inside
}
const product: Identifiable<number> = { id: 1 };

// COMPILED JAVASCRIPT: all <…> parts are removed → a placeholder can't be used as a value (TS2693)
```

**Summary:** **generic types** look intimidating at first, but in a nutshell they're only about building **flexible types where multiple types work together**: `Array<string>` is an array of strings (`string[]` is its shortcut). Build your own with a **placeholder** (type parameter, `T` by convention) in angle brackets after the name of a **type**, **function**, **class** or **interface**, and use it inside. The **concrete** type is decided where it's **used**: set explicitly (`DataStore<string>`) or, for function calls and `new`, **inferred** from the arguments. Unlike `any`, generics keep the type information. Use **multiple placeholders** (`<T, U>`) when the types can differ, and **constraints** (`T extends object`) to allow flexibility, but not **all** kinds of values. Like all types, generics are removed in the compiled JavaScript. It takes practice to find out when exactly to use them; more about generics and types in general comes in the next sections.
