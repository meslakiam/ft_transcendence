# TS Section 07 — Advanced Types (Quick Revision)


**The section:** with the core TypeScript features out of the way, the course dives deeper into more **advanced** features and patterns. **Intersection types** (`&`) combine several types into one. **Type guards** find out which type of a **union** you're dealing with, so the right code runs and TypeScript **narrows** the type: the **`in`** operator, **discriminated unions** (a shared property with a different **literal type** in each type), **`instanceof`** for objects created from classes, and reusable guard functions whose return type is a **type predicate** (`source is FileSource`). **Function overloads** tell TypeScript which **return type** each way of calling a function produces. **Index types** (`[prop: string]: …`) allow any number of properties with any names, just like **`Record`**. **`as const`** makes TypeScript infer the **narrowest** possible type, and **`satisfies`** checks a value against a type but keeps the more **specific** type inferred from the value.

---

## Table of Contents

1. [About This Section & the Project Setup](#1-about-this-section--the-project-setup)
2. [Intersection Types](#2-intersection-types)
3. [More on Type Guards: the `in` Operator](#3-more-on-type-guards-the-in-operator)
4. [Discriminated Unions](#4-discriminated-unions)
5. [Type Guards with `instanceof`](#5-type-guards-with-instanceof)
6. [Outsourcing Type Guards: Type Predicates](#6-outsourcing-type-guards-type-predicates)
7. [Function Overloads](#7-function-overloads)
8. [Index Types](#8-index-types)
9. [Revisiting the `Record` Type](#9-revisiting-the-record-type)
10. [Constant Types with `as const`](#10-constant-types-with-as-const)
11. [The `satisfies` Keyword](#11-the-satisfies-keyword)
12. [Cheat Sheet](#12-cheat-sheet)

---

## 1. About This Section & the Project Setup

Now that various core TypeScript features are out of the way, it's time to dive a bit deeper, into some more **advanced features and patterns**. (All the following sections are more advanced too.) This section covers:

- **intersection types** ([§2](#2-intersection-types)),
- **type guards**, and what exactly they are ([§3](#3-more-on-type-guards-the-in-operator)–[§6](#6-outsourcing-type-guards-type-predicates)),
- **discriminated unions** ([§4](#4-discriminated-unions)),
- **function overloads** ([§7](#7-function-overloads)),
- and a couple of other patterns: **index types**, the **`Record`** type, **`as const`** and **`satisfies`** ([§8](#8-index-types)–[§11](#11-the-satisfies-keyword)).

### The project setup

Another basic starting project with a basic `tsconfig.json`: the same options as in [Section 6](TS_S06.md#the-project-setup) (the standard `tsc --init` file with `target` set to `es2022` and `strict` on). In the course repo, the finished code is in `code/07-advanced-types/`, and the files attached to the lectures are in `attachments/07-advanced-types/`.

| File | Used in | Content |
|---|---|---|
| `intersection.ts` | [§2](#2-intersection-types) | intersection types |
| `guards.ts` | [§3](#3-more-on-type-guards-the-in-operator)–[§6](#6-outsourcing-type-guards-type-predicates) | type guards. Attached twice: `guards.ts` is the start of §3, `guards-updated.ts` the start of §5 |
| `functions.ts` | [§7](#7-function-overloads) | function overloads |
| `advanced.ts` | [§8](#8-index-types)–[§11](#11-the-satisfies-keyword) | index types, `Record`, `as const`, `satisfies` |

The file names don't matter. `tsc` compiles all of them, and each `.js` file lands next to its `.ts` file (there's no `outDir`).

---

## 2. Intersection Types

Say you have two custom types, created with the `type` keyword:

```ts
type FileData = {
  path: string;      // the path to some file
  content: string;   // the file content
};

type Status = {
  isOpen: boolean;
  errorMessage?: string;   // optional: a string if it's set, undefined if it's not
};
```

Now you want a third type that **combines** the two: `AccessedFileData`, or anything like that. You could create a new object type and manually add all four properties to it, but that would be quite a bit of annoying work. Instead, use TypeScript's **intersection type** feature: combine the two types with the **ampersand** character (`&`, the "and" symbol):

```ts
type AccessedFileData = FileData & Status;
```

`AccessedFileData` is the **combination** of the two types: an object type that has **all four** properties.

```ts
const file: AccessedFileData = {
  path: 'some/path/to/file.csv',
  content: 'some content',
  isOpen: true,   // errorMessage is optional
};
```

Without `isOpen`:

```
error TS2322: Type '{ path: string; content: string; }' is not assignable to type 'AccessedFileData'.
  Property 'isOpen' is missing in type '{ path: string; content: string; }' but required in type 'Status'.
```

> **Note:** with **`exactOptionalPropertyTypes`** (turned on in the file tsc 7's `tsc --init` creates), an optional property may be **missing**, but you can't set it to `undefined` yourself: `{ isOpen: true, errorMessage: undefined }` → `error TS2375: Type '{ isOpen: true; errorMessage: undefined; }' is not assignable to type 'Status' with 'exactOptionalPropertyTypes: true'. …`. Reading it still gives `string | undefined`.

### Why not one type with all four properties?

Of course, you could simply define **one** type with all four properties, instead of splitting that information across two types. But what if you **also** have a `DatabaseData` type, with a `connectionUrl` and a `credentials` property, and you also want an `AccessedDatabaseData` type?

```ts
type DatabaseData = {
  connectionUrl: string;
  credentials: string;
};

type AccessedDatabaseData = DatabaseData & Status;
```

Now one type with all these properties would not make sense: you either have a **file** data source or a **database** data source. But either way, you might want to combine it with the **shared** information. That's where intersection types really shine: you **outsource** the shared information into one type (`Status`), then **combine** it with all the other types that need it (`FileData`, `DatabaseData`).

### The alternative: interfaces with `extends`

You could solve the same problem with **interfaces** ([Section 6](TS_S06.md#15-extending-interfaces)). If `FileData`, `DatabaseData` and `Status` were interfaces, the combined interfaces could **extend** two interfaces each:

```ts
interface FileData {
  path: string;
  content: string;
}

interface DatabaseData {
  connectionUrl: string;
  credentials: string;
}

interface Status {
  isOpen: boolean;
  errorMessage?: string;
}

interface AccessedFileData extends FileData, Status {}
interface AccessedDatabaseData extends DatabaseData, Status {}
```

That's absolutely fine too. But if you'd rather create custom types with the `type` keyword instead of interfaces, use intersection types.

> **Note:** `&` can combine **more than two** types, including an object type written right there: `type AccessedFileData = FileData & Status & { accessedAt: Date };`. (With interfaces, extra properties go between the `{}` of the extending interface.)

> **Note:** why "intersection"? A value of `FileData & Status` must fit **both** types at the same time, so it needs the properties of both. With union types, that means `&` keeps only what they have **in common**: `(string | number) & (number | boolean)` is `number`.

| | Union type `A \| B` | Intersection type `A & B` |
|---|---|---|
| A value must be | **one** of the types (A **or** B) | **all** of the types at once (A **and** B) |
| With object types, you can use | only the properties that **all** of them have, until a type guard narrows the type ([§3](#3-more-on-type-guards-the-in-operator)) | **all** the properties of all of them |
| Example | `type Source = FileSource \| DBSource;` | `type AccessedFileData = FileData & Status;` |

The compiled `intersection.js` contains only `"use strict";`: types, intersection types included, only exist in TypeScript.

---

## 3. More on Type Guards: the `in` Operator

Sometimes you work with **multiple possible types**, like in `guards.ts` (attached to the lecture):

```ts
type FileSource = { path: string };
const fileSource: FileSource = {
  path: 'some/path/to/file.csv',
};

type DBSource = { connectionUrl: string };
const dbSource: DBSource = {
  connectionUrl: 'some-connection-url',
};

type Source = FileSource | DBSource;

function loadData(source: Source) {
  // Open + read file OR reach out to database server
}
```

- `loadData` wants a data **source** of type `Source`: a **union type**, so it's **one of** two types, either a `FileSource` or a `DBSource`.
- In this basic example, a `FileSource` is an object with a `path` property, and a `DBSource` is an object with a `connectionUrl` property: **different properties**, different **shapes**.

Inside `loadData`, you want to load data from these sources, but the code you write **depends on which source** you get. For a file source, you need the `path` to open the file; for a database source, you need to establish a connection to the URL. So you can't write just **one** piece of code, and TypeScript doesn't let you use `path` directly:

```ts
function loadData(source: Source) {
  source.path;   // ❌
}
```

```
error TS2339: Property 'path' does not exist on type 'Source'.
  Property 'path' does not exist on type 'DBSource'.
```

You need to find out which kind of value you got: you need a **type guard**. That's an `if` check that ensures the **proper piece of code** is executed, depending on which kind of value you get. Inside it, TypeScript **narrows** the type ([Section 2](TS_S02.md#11-null-undefined--type-narrowing)). There are different kinds of type guards you can write.

You already saw a quite complex one with the [`unknown` type](TS_S02.md#13-the-unknown-type): it checked the **runtime type** of the incoming value (`typeof`) and looked for the **existence of certain properties** (`in`). Here, it's again the existence of a property. To open a file at a certain path, you need the `path` property, so check whether it exists in `source` with the JavaScript **`in`** operator:

```ts
function loadData(source: Source) {
  if ('path' in source) {
    source.path;           // ✅ => use that to open the file
    return;
  }
  source.connectionUrl;    // ✅ => to reach out to the database
}
```

- `'path' in source` is `true` if the `source` object has a `path` property. Inside the `if`, `source` is a `FileSource`, so `source.path` can be accessed.
- Unlike in the `unknown` example, you **don't** need to check `typeof source === 'object'` too. You could add that check, but it's **redundant**: the parameter type isn't `unknown`, it's `Source`, and both possible types are **object types** (that's how they're defined). So `source` is **always an object**; the only question is **which kind** of object: the one with the `path` property, or the one with the `connectionUrl` property. That's why the `in` check suffices.
- After the file code, **`return`**. TypeScript understands that `source` is either a `FileSource` or a `DBSource`, that the `FileSource` case is **handled** inside the `if`, and that because of the `return`, there's **no way** to make it past the `if` with a `FileSource`. So after the `if`, it **must** be a `DBSource`, and TypeScript allows access to `connectionUrl`.

Without the `return`, a `FileSource` could reach the last line:

```
error TS2339: Property 'connectionUrl' does not exist on type 'Source'.
  Property 'connectionUrl' does not exist on type 'FileSource'.
```

(An `else` block works too.)

So type guards aren't only for `unknown`. A **union type** of types that are **not fully compatible** with each other is another **super common** use case. And it can be easy, thanks to TypeScript understanding how your code works and how you evaluate the types.

---

## 4. Discriminated Unions

Checking for the `path` property with the `in` operator is an absolutely fine way of writing this type guard. In general, you can become creative: any `if` check, any condition that makes sense to you, works, if it helps you find out whether you're dealing with a `FileSource` or a `DBSource`.

One common pattern you'll see in many TypeScript projects: **discriminated unions**. Instead of checking for the existence of properties like `path` or `connectionUrl` (their **names might change** in the future), add a **shared property** that exists in **all** the types combined in the union. For example, a **`type`** property (the name is up to you):

```ts
type FileSource = { type: 'file'; path: string };
const fileSource: FileSource = {
  type: 'file',
  path: 'some/path/to/file.csv',
};

type DBSource = { type: 'db'; connectionUrl: string };
const dbSource: DBSource = {
  type: 'db',
  connectionUrl: 'some-connection-url',
};

type Source = FileSource | DBSource;
```

- In the **type definitions**, the `type` property uses a **literal type** ([Section 2](TS_S02.md#literal-types)): not **any** string, but exactly the string `'file'` for `FileSource`, and exactly `'db'` for `DBSource`.
- The actual **values** must be adjusted too: set `type: 'file'` and `type: 'db'` in the objects, so they're correctly built objects of those types. Without it: `error TS2741: Property 'type' is missing in type '{ path: string; }' but required in type 'FileSource'.`

`source` is still either a `FileSource` or a `DBSource`, so it's an object whose `type` is either `'file'` or `'db'`. Take advantage of that:

```ts
function loadData(source: Source) {
  if (source.type === 'file') {
    source.path;           // ✅ => use that to open the file
    return;
  }
  source.connectionUrl;    // ✅ => to reach out to the database
}
```

- `source.type` can be accessed **safely**, no matter which source it is: **both** types have a `type` property. Its inferred type is `'file' | 'db'`: a string that says either `'file'` or `'db'`. TypeScript's inference is really powerful here: it correctly infers this union type from how the types are configured.
- Inside the `if`, TypeScript understands that you're dealing with a `FileSource` (its `type` is `'file'`): `source.path` works, with autocompletion and without an error.
- After the `if` with its `return`, it must be a `DBSource`: `source.connectionUrl` works.

That's the **discriminated union** pattern: add a **shared property** to all the types you combine in a union, and use its values (which are **different** for the different types) to find out which **concrete** type you're dealing with. You **discriminate** based on that shared property: you run different code based on it.

> **Note:** the value you compare with is checked too. A typo is an error, not a check that's silently always `false`:
> ```
> if (source.type === 'files') { … }
> error TS2367: This comparison appears to be unintentional because the types '"file" | "db"' and '"files"' have no overlap.
> ```

> **Note:** unlike the types, the `type` property is a **real property** of the objects: it's still there in the compiled JavaScript, so the check works when the code runs. A `switch` on it works as well:
> ```ts
> switch (source.type) {
>   case 'file':
>     source.path;            // FileSource
>     break;
>   case 'db':
>     source.connectionUrl;   // DBSource
>     break;
> }
> ```

---

## 5. Type Guards with `instanceof`

Another common kind of type guard is useful when dealing with **classes**, or with objects created from classes. The `guards.ts` for this lecture (attached as `guards-updated.ts`) has two classes and a union type:

```ts
class User {
  constructor(public name: string) {}

  join() {
    // ...
  }
}

class Admin {
  constructor(permissions: string[]) {}

  scan() {
    // ...
  }
}

const user = new User('Max');
const admin = new Admin(['ban', 'restore']);

type Entity = User | Admin;

function init(entity: Entity) {
  // .join() OR .scan() ...
}
```

- `User` and `Admin` are instantiated to create concrete `User` and `Admin` objects.
- `Entity` is a union type: a value of type `User` **or** `Admin`. That's what `init` gets.
- Inside `init`, you want to call either the **`join`** method (it exists on a `User`) or the **`scan`** method (it exists on an `Admin`). So again you need an `if` check, to find out which **concrete** kind of value you're working with. Without it: `error TS2339: Property 'join' does not exist on type 'Entity'. Property 'join' does not exist on type 'Admin'.`

With classes, you can take advantage of an operator that's built into **JavaScript** (not TypeScript-specific): **`instanceof`**.

```ts
function init(entity: Entity) {
  if (entity instanceof User) {
    entity.join();   // ✅ a User
    return;
  }

  entity.scan();     // ✅ must be an Admin
}
```

- `entity instanceof User` checks whether `entity` is an **instance** of `User`. You only make it into the `if` block if `entity` is an object created with the `User` constructor (or, to be precise, based on the `User` class in some way, e.g. created from a class that extends `User`).
- So inside it, `join` can be used safely. And because of the `return`, you can't make it past the `if` with a `User` object: TypeScript understands that after the `if`, it must be an `Admin`, so `scan` can be called without issues.

> **Warning!** `instanceof` only works with **classes**: they still exist in the compiled JavaScript. `type` aliases and interfaces are removed ([Section 6](TS_S06.md#16-how-interfaces-get-not-compiled)), so they can't be used in a runtime check:
> ```
> if (source instanceof FileSource) { … }
> error TS2693: 'FileSource' only refers to a type, but is being used as a value here.
> ```
> For object types like these, use `in` ([§3](#3-more-on-type-guards-the-in-operator)) or a discriminated union ([§4](#4-discriminated-unions)).

---

## 6. Outsourcing Type Guards: Type Predicates

Sometimes you want to **outsource** the type checking logic into a **separate function**: maybe you use it in **different functions** and don't want to repeat it every time. Back to the `Source` example from [§4](#4-discriminated-unions):

```ts
function isFile(source: Source) {
  return source.type === 'file';
}
```

`isFile` accepts a source and returns the result of the check: `true` if `source.type` is `'file'`, `false` otherwise.

The great thing about **modern** TypeScript (it wasn't always like this): the inferred return type isn't just `boolean`, but this strange-looking type (hover over `isFile` in the editor to see it):

```ts
function isFile(source: Source): source is FileSource
```

That's a **type predicate**. Under the hood it's a **boolean**, but a boolean with **extra information** attached: if the function returns `true`, the input argument (`source`, the value the check that produces the return value is about) is of type **`FileSource`**. So wherever you use `isFile`, TypeScript has this extra information, and you can **reuse** the function wherever you need it:

```ts
function loadData(source: Source) {
  if (isFile(source)) {
    source.path;           // ✅ FileSource
    return;
  }
  source.connectionUrl;    // ✅ DBSource
}
```

If you make it into the `if`, `source` is a `FileSource`. (It works the other way around too: when `isFile` returns `false`, it's a `DBSource`, so `connectionUrl` works after the `if`.)

In **older** TypeScript versions (before **5.5**), it didn't work like this. The inferred return type was only `boolean`: TypeScript knew that `isFile` returns `true` or `false`, but not that `true` means "`source` is a `FileSource`". So using `isFile` somewhere else didn't narrow anything. The same happens today if you set the return type to `boolean` yourself:

```ts
function isFile(source: Source): boolean {
  return source.type === 'file';
}

function loadData(source: Source) {
  if (isFile(source)) {
    source.path;   // ❌
  }
}
```

```
error TS2339: Property 'path' does not exist on type 'Source'.
  Property 'path' does not exist on type 'DBSource'.
```

That might sound like it **should** behave like this, and nowadays it does. But it wasn't always like this, so it's important to know that now you **can** outsource type guard logic into reusable functions.

> **Note:** you can also **write** the type predicate yourself, after the parameter list: `parameterName is Type`. That's how it was done before TypeScript 5.5, and it's still needed when TypeScript doesn't infer it (for example, in a function with more than one `return`):
> ```ts
> function isFile(source: Source): source is FileSource {
>   return source.type === 'file';
> }
> ```

> **Warning!** A type predicate you write yourself is **trusted**, like `as` ([Section 2](TS_S02.md#12-type-casting-with-as)): TypeScript doesn't check that the function really proves it. `function isFile(source: Source): source is FileSource { return true; }` compiles without an error, and then `loadData` treats every source as a file.

> **Note:** type predicates work with array methods too: for a `sources` array of type `Source[]`, `sources.filter(isFile)` is a `FileSource[]`.

---

## 7. Function Overloads

Another, a bit more **niche** TypeScript feature that can sometimes come in handy, and that you might encounter out there in the wild: **function overloading**, or **function overloads** as it's also called. The code goes into a new `functions.ts` file.

### The problem: a union return type

A `getLength` function gets a value that's either a **string** or an **array of anything** (`any[]`). This is a case where `any` is fine: you really don't care about what's inside the array.

```ts
function getLength(val: string | any[]) {
  if (typeof val === 'string') {
    const numberOfWords = val.split(' ').length;
    return `${numberOfWords} words`;
  }
  return val.length;
}
```

- You could simply return `val.length`: strings also have a `length` property in JavaScript. But for a **string**, the function should return a text that says **"X words"**: the number of words in that string, as a string.
- The `typeof val === 'string'` check is a **type guard**. Inside it, `val.split(' ')` splits the string at the blank spaces between the words, and the `length` of the resulting array is the number of words. (Not perfect, but one naive implementation of this feature.) A **template literal**, a standard JavaScript feature, produces the `'X words'` text.
- Past the `if` check, `val` is not a string, but some **array**: return `val.length`, the number of items in that array.

So `getLength` returns either a **string** or a **number**, depending on how you use it:

```ts
const numOfWords = getLength('does this work?');     // '3 words'
const numItems = getLength(['Sports', 'Cookies']);   // 2
```

This code works, and it uses features you already learned about: union types, type guards, and so on. But one thing could be improved. TypeScript correctly infers that `getLength` returns a **union type** value, `string | number`. However, it doesn't understand that `numOfWords` will be a **string**, even though that code ran because a string was passed in. It still thinks it's either a string or a number (generally correct, but you know it's a string here). So if you want to work with that string, e.g. get its `length` (the number of characters in it), you get an error: in the number case, there wouldn't be a `length` property.

```ts
numOfWords.length;   // ❌
```

```
error TS2339: Property 'length' does not exist on type 'string | number'.
  Property 'length' does not exist on type 'number'.
```

You could use **type casting** to convince TypeScript and get rid of the error: `(numOfWords as string).length`. But that's not ideal: there has to be a better way. That's exactly one scenario for function overloading.

### The fix: overload signatures

TypeScript allows you to add **multiple function signatures** to **one and the same function**. You have **one** function body, but you can add multiple signatures: multiple `function` keywords followed by the name (which must **always be the same**), a parameter list and a return type, with **no body**:

```ts
function getLength(val: any[]): number;
function getLength(val: string): string;
function getLength(val: string | any[]) {
  if (typeof val === 'string') {
    const numberOfWords = val.split(' ').length;
    return `${numberOfWords} words`;
  }
  return val.length;
}

const numOfWords = getLength('does this work?');     // string
numOfWords.length;                                   // ✅ no casting needed
const numItems = getLength(['Sports', 'Cookies']);   // number
```

- The **bottom-most** signature, the one with the body, is the **main** function signature (the **implementation**), with the more generic, more flexible parameter: `string | any[]`.
- The signatures above it may define **different parameter lists**, as long as they all work with that main definition: `val: string` is in line with `string | any[]`, and so is `val: any[]`.
- And that's the important part: each of them also tells TypeScript the **return value type** for when the function is called **like this**: a `string` if it gets a string, a `number` if it gets an array.
- So TypeScript doesn't have to infer the union type. It uses `number` or `string`, depending on which definition is **active**, and which one is active simply depends on **how you call** the function. That's why TypeScript knows that `numOfWords` is a `string`, and that `numItems` is a `number` when you pass an array.

A signature that doesn't fit the main definition is an error, e.g. `function getLength(val: number): number;`:

```
error TS2394: This overload signature is not compatible with its implementation signature.
```

> **Note:** only the overload signatures can be **called**: the main signature is hidden from the code that uses the function. So every call must match one of the overloads. A number doesn't (`getLength(5)`), and neither does a value of type `string | any[]` (it could be either):
> ```
> error TS2769: No overload matches this call.
> ```
> For such a value, add a third overload: `function getLength(val: string | any[]): string | number;`.

The compiled JavaScript has **one** function; the overload signatures are removed:

```js
function getLength(val) {
    if (typeof val === 'string') {
        const numberOfWords = val.split(' ').length;
        return `${numberOfWords} words`;
    }
    return val.length;
}
```

A feature you might not use all the time, but it can be very helpful in certain situations.

---

## 8. Index Types

Another useful TypeScript feature, in a new `advanced.ts` file. Say you want a custom object type called `DataStore` (or storage, the name doesn't matter) that should be a **relatively flexible** object type. Instead of clearly predefined properties like `name` and `age`, developers who work with the type may add **as many properties as they want**, as long as the values have a certain **shared value type**. To build such a flexible type, TypeScript offers the **index type** feature (officially called an **index signature**, the name you'll see in error messages):

```ts
type DataStore = {
  [prop: string]: number | boolean;
};
```

- In the object type, the property name goes between **square brackets**. You can name it `key` or `prop`, it doesn't matter: `prop` is **not** the name of a property that exists in this object type, but a **placeholder**. It stands for **any** property with **any** name, and actually any **amount** of properties with any names the developer who uses the type chooses: dynamic properties whose names you don't know in advance, and you don't even know how many there will be.
- After the placeholder, **inside** the brackets: a colon and the type of the **property name itself** (the key), **not** the type of the value stored under that property. That's confusing at first. In most cases it's **`string`**, but JavaScript objects also allow **`number`** properties and the special **`symbol`** value (all vanilla JavaScript). `string` means: any properties of any names can be added, as long as the names can be treated as strings.
- After the **closing** bracket: a colon and the type of the **values** that can be stored under those dynamic properties: booleans, numbers, numbers or booleans, whatever you need. Union types, object types, array types, … all work here.

Now use the type. Initially, you can even create an **empty** object, run some other code, and eventually add more properties to the store:

```ts
let store: DataStore = {};

// ...

store.id = 5;
store.isOpen = false;
store.name = 'Max';   // ❌
```

```
error TS2322: Type '"Max"' is not assignable to type 'number | boolean'.
```

- This is something TypeScript normally **doesn't allow**: you can't just add properties to an object without defining them in the object type first (`let data = {}; data.id = 5;` → `error TS2339: Property 'id' does not exist on type '{}'.`).
- With an index type, it **is** allowed: there may be **as many properties as needed**, with **any names** you want. TypeScript doesn't care, as long as they only contain **number or boolean** values. That's why `name` fails: `'Max'` is a string.

A pretty important feature: it allows you to create **very flexible, dynamic** object types **without losing type safety**. You just have more flexibility than with standard object types, and sometimes you need that.

> **Note:** an object type can have **known** properties next to an index type, but their types must fit it: `id: number;` works, `name: string;` doesn't: `error TS2411: Property 'name' of type 'string' is not assignable to 'string' index type 'number | boolean'.`

> **Note:** TypeScript can't know **which** properties exist: reading `store.whatever` gives `number | boolean`, even though it's `undefined` when the code runs. With **`noUncheckedIndexedAccess`** ([Section 3](TS_S03.md#8-an-example-tsconfigjson); also on in tsc 7's `tsc --init` file), it's `number | boolean | undefined`, so you check it before using it.

---

## 9. Revisiting the `Record` Type

With `DataStore`, you essentially built your own, a bit less flexible, version of the **`Record`** type from the essentials section ([Section 2](TS_S02.md#flexible-objects-with-record)). `Record` tells TypeScript that a variable, constant or function argument stores an **object**. It's a so-called **generic type** (more about that later in the course): a type that uses **other types** to work correctly, to fully describe the overall type. You tell `Record` which type the **keys** of the object have, and which type the **values** of those keys have. That's just what `DataStore` does too:

```ts
let store: Record<string, number | boolean> = {};   // essentially the same as DataStore
```

This allows objects with keys that can be treated as **strings**, with **numbers or booleans** stored as values for those keys: exactly what `DataStore` defines. So instead of defining your own `DataStore` type (which you can of course also do, and it's great to know how `Record` works internally), you could use `Record`. It's totally up to you: define your own type, use the `Record` type, or mix and match these features.

> **Note:** `Record` is the more flexible one: it's generic, so you pick the key and value types every time you use it, and the key type can even be a union of **literal types**. Then the object needs **exactly** these keys:
> ```ts
> type Role = 'admin' | 'guest';
> const permissions: Record<Role, string[]> = { admin: ['ban'] };   // ❌ guest is missing
> ```
> ```
> error TS2741: Property 'guest' is missing in type '{ admin: string[]; }' but required in type 'Record<Role, string[]>'.
> ```
> An index type can't do that: `[prop: 'admin' | 'guest']: …` → `error TS1337: An index signature parameter type cannot be a literal type or generic type. Consider using a mapped object type instead.`

---

## 10. Constant Types with `as const`

Back to **arrays**, which are also objects in JavaScript in the end. Say you have a `roles` array that contains a couple of user roles:

```ts
let roles = ['admin', 'guest', 'editor'];   // string[]
```

- You initialize a variable with this array, so TypeScript **infers** that the type of `roles` is `string[]`: an array full of strings, because that's what you assign. In many scenarios, that's exactly the behavior you want.
- But in certain situations, you want TypeScript to be a bit **stricter** and not infer such a **broad** type. `string[]` means you can add as many strings as you want to the array, any strings of your choice.

To force TypeScript to infer a more **narrow** type, add **`as const`** after the value you assign:

```ts
let roles = ['admin', 'guest', 'editor'] as const;
// roles.push('max');         // ❌
const firstRole = roles[0];   // type: 'admin'
```

- `as const` is a **TypeScript** feature, not a JavaScript feature (officially called a **const assertion**). It tells TypeScript: when inferring the type for this variable, be **as narrow as possible**. Don't infer a broad type like `string[]`, but try to be more **specific**.
- As a result, `roles` is inferred to be a **readonly** array with `'admin'`, `'guest'` and `'editor'` as the allowed values: `readonly ["admin", "guest", "editor"]` (a readonly **tuple**: a fixed length, with a literal type in each position).
- So you **can't push** some other string into it, which would've worked without `as const`. It's a **readonly** array: it must not be edited.
  ```
  error TS2339: Property 'push' does not exist on type 'readonly ["admin", "guest", "editor"]'.
  ```
  (Changing an element fails too: `roles[0] = 'guest';` → `error TS2540: Cannot assign to '0' because it is a read-only property.`)
- If you extract the first role, TypeScript knows it's not **any** string, but the string **`'admin'`**, because of `as const`.

An important feature for when you want to use TypeScript's **type inference**, but don't want a broad, pretty generic type: a **super narrow** type instead.

> **Note:** `const` alone isn't the same: `const roles = ['admin', 'guest', 'editor'];` is still a `string[]`. `const` only stops you from **reassigning the variable**; the array itself can still be changed. `as const` makes the **type** narrow and readonly. It works on objects too: `const config = { mode: 'dark' } as const;` has the type `{ readonly mode: 'dark' }`.

> **Note:** like all TypeScript types, `readonly` is only checked by TypeScript. The compiled JavaScript is `let roles = ['admin', 'guest', 'editor'];`, a normal array.

---

## 11. The `satisfies` Keyword

Another more advanced TypeScript feature: the **`satisfies`** keyword. It's relatively new (TypeScript **4.9**, late 2022): not super new, but it hasn't been around forever. And it can be a bit tricky to wrap your head around.

### With a type assignment (the colon)

A constant `dataEntries` (a variable doesn't matter) stores an object with various key-value pairs, so it gets the `Record` utility type provided by TypeScript: `string` property names, `number` values. And it gets an initial value, an object with a couple of keys:

```ts
const dataEntries: Record<string, number> = {
  entry1: 0.51,
  entry2: -1.23,
};

dataEntries.entry1;   // ✅
dataEntries.entry2;   // ✅
dataEntries.entry3;   // ✅ no error, even though entry3 doesn't exist
```

- Further down in the code, you can interact with `dataEntries`: access `entry1` or `entry2` with the dot notation, but **also** `entry3`, which does not exist here.
- TypeScript knows that `dataEntries` is an object with **any** keys and values, as long as the keys can be interpreted as strings and the values are numbers. So `entry3` is a **valid property name** from TypeScript's perspective: it doesn't check whether the property actually exists.

Sure, you could **remove** the type assignment and let TypeScript **infer** a more specific object type: then `entry3` is an error. But say you **need** to set a type, and don't want to rely on type inference. In this simple demo the initial value is hard-coded, but you might be building a **third-party library**, where you expose parts of your code to other developers who use it, and you don't know in advance which **concrete values** they'll use in their code. In other words: you want to write **type-safe** code where you don't actually know the exact value yet. That's why you might want to set a type.

At the same time, you want **as good type inference as possible**, and as **narrow** a type as possible, even though you set a relatively **wide** type definition. That's where `satisfies` can help.

### With `satisfies`

Remove the type assignment, and after the value, add **`satisfies`** and the type definition:

```ts
const dataEntries = {
  entry1: 0.51,
  entry2: -1.23,
} satisfies Record<string, number>;

dataEntries.entry2;   // ✅
dataEntries.entry3;   // ❌
```

```
error TS2551: Property 'entry3' does not exist on type '{ entry1: number; entry2: number; }'. Did you mean 'entry1'?
```

`satisfies` also tells TypeScript that `dataEntries` holds a `Record` with string property names and number values. But unlike with the colon notation, TypeScript takes a look at the **value** you assign, in two steps:

1. It uses the type after `satisfies` to **check** whether the value **fits** that type: whether it's a valid value, given the type it should satisfy. E.g. `entry2: 'oops'` → `error TS2322: Type 'string' is not assignable to type 'number'.`
2. If that's the case (as it is here), it **infers** a **more specific** type from the concrete value, and **that's** the type of `dataEntries`. Not `Record<string, number>`, which allows access to any properties of any names, but this concrete object with two properties named `entry1` and `entry2` that hold numbers.

The type that can be inferred from the value you assign **beats** the broader, more flexible type after `satisfies`: the value just has to **satisfy** that type. If the value is more specific, the more specific type is used for `dataEntries`. That's why `entry3` can't be accessed anymore, but `entry2`, for example, can.

| | `: Record<string, number>` | `satisfies Record<string, number>` | no type |
|---|---|---|---|
| The value is checked against the type | ✅ | ✅ | ❌ (`entry2: 'oops'` is accepted) |
| The type of `dataEntries` | `Record<string, number>` | `{ entry1: number; entry2: number }` | `{ entry1: number; entry2: number }` |
| `dataEntries.entry3` | ✅ allowed (a `number`, but `undefined` when the code runs) | ❌ TS2551 | ❌ TS2551 |

> **Note:** with **`noUncheckedIndexedAccess`** ([§8](#8-index-types)), the difference also shows for properties that **do** exist: with the colon, `dataEntries.entry1` is `number | undefined` (TypeScript doesn't know that `entry1` is there); with `satisfies`, it's a `number`.

`satisfies` is removed in the compiled JavaScript: only `const dataEntries = { entry1: 0.51, entry2: -1.23 };` is left.

### When to use it

Definitely an advanced feature, and to be honest, one you'll very likely **not use a lot**. In the instructor's experience, it's most useful when working on **libraries**: when writing code that's meant to be used by other people, where you want to **enforce some rules**, but provide the **best possible TypeScript support** for the actual values other developers then provide in their code. Still, it's an important keyword to understand and be aware of: when you want to enforce a certain type, maybe don't know the concrete value at the time you write your code, and want the best possible type inference based on the value that's actually received, `satisfies` can be very useful.

A concrete example: the **React Router** library (it helps load different elements onto the page based on the URL path; you don't need to know React or React Router for this). Its documentation recommends `satisfies` when defining the **routes**, the URL paths your application supports (in `app/routes.ts`):

```ts
import {
  type RouteConfig,
  route,
} from "@react-router/dev/routes";

export default [
  route("some/path", "./some/file.tsx"),
  // pattern ^           ^ module file
] satisfies RouteConfig;
```

- You define an array of routes, created with the help of a `route` helper function provided by the library. The library **enforces** a certain `RouteConfig` structure: the array should be full of such route objects.
- They determined that `satisfies` is the best way to enforce this type: because you use `satisfies` instead of a colon, TypeScript picks up **your actual routes**. Further down the road in the project, you get better type support: e.g. when you want to navigate to a certain route, TypeScript can know which concrete routes you defined.

Again a use case where you want **type safety combined with flexibility**.

---

## 12. Cheat Sheet

| Type guard | Example | Use it for | Kept in JavaScript? |
|---|---|---|---|
| `typeof` | `typeof val === 'string'` | primitive types (`string`, `number`, `boolean`, …) | ✅ JavaScript |
| `in` | `'path' in source` | object types with different properties | ✅ JavaScript |
| Discriminated union | `source.type === 'file'` | object types with a shared property that has a different literal type in each type | ✅ the property & the check |
| `instanceof` | `entity instanceof User` | objects created from **classes** (not `type`/`interface`: TS2693) | ✅ JavaScript |
| Type predicate | `isFile(source)`, returns `source is FileSource` | any of these checks, outsourced into a reusable function (inferred since TS 5.5) | ✅ the function, ❌ the predicate |

| Feature | Syntax | Meaning | Kept in JavaScript? |
|---|---|---|---|
| Intersection type | `FileData & Status` | a value must fit **all** the types: an object type with all their properties | ❌ |
| Function overloads | signatures without a body above one implementation | a return type for each way of calling the function | ❌ only the implementation |
| Index type | `{ [prop: string]: number \| boolean }` | any number of properties with any names, one value type | ❌ |
| `Record` | `Record<string, number \| boolean>` | the same, as a generic type (keys can be literal types too) | ❌ |
| `as const` | `['admin', 'guest'] as const` | infer the narrowest type: readonly, literal types | ❌ |
| `satisfies` | `{ … } satisfies Record<string, number>` | check the value against the type, keep the type inferred from the value | ❌ |

```ts
// INTERSECTION TYPES: combine types with & → the value needs the properties of ALL of them
type FileData = { path: string; content: string };
type DatabaseData = { connectionUrl: string; credentials: string };
type Status = { isOpen: boolean; errorMessage?: string };   // the SHARED information, outsourced

type AccessedFileData = FileData & Status;                 // path, content, isOpen, errorMessage?
type AccessedDatabaseData = DatabaseData & Status;
// interfaces: interface AccessedFileData extends FileData, Status {}
// with unions, & keeps what they have in common: (string | number) & (number | boolean) → number
```

```ts
// TYPE GUARDS: which type of the UNION is it? → the right code runs + TypeScript NARROWS the type
type FileSource = { type: 'file'; path: string };          // DISCRIMINATED UNION: a shared property
type DBSource = { type: 'db'; connectionUrl: string };     //   with a different literal type in each type
type Source = FileSource | DBSource;

function loadData(source: Source) {
  // source.path;                  // ❌ TS2339 (not on DBSource)
  if ('path' in source) {          // IN: does the property exist? (no typeof 'object' check needed)
    source.path;                   // FileSource
    return;                        // no return → connectionUrl below is ❌ TS2339
  }
  source.connectionUrl;            // must be a DBSource
}

function loadData2(source: Source) {
  if (source.type === 'file') {    // compare the shared property ('files' → ❌ TS2367 no overlap)
    source.path;
    return;
  }
  source.connectionUrl;
}

// OUTSOURCED into a function: inferred return type `source is FileSource` = a TYPE PREDICATE
function isFile(source: Source) {  // before TS 5.5 (or with `: boolean`): only boolean → no narrowing
  return source.type === 'file';   // write it yourself: isFile(source: Source): source is FileSource
}

function loadData3(source: Source) {
  if (isFile(source)) {
    source.path;                   // FileSource
    return;
  }
  source.connectionUrl;            // DBSource
}

// CLASSES: INSTANCEOF (JavaScript; only classes: a type or interface → ❌ TS2693)
class User { join() {} }
class Admin { scan() {} }

function init(entity: User | Admin) {
  if (entity instanceof User) {
    entity.join();
    return;
  }
  entity.scan();                   // must be an Admin
}
```

```ts
// FUNCTION OVERLOADS: several signatures without a body, then ONE implementation
function getLength(val: any[]): number;      // called with an array → number
function getLength(val: string): string;     // called with a string → string
function getLength(val: string | any[]) {    // must fit every overload (TS2394); hidden from callers
  if (typeof val === 'string') {
    return `${val.split(' ').length} words`;
  }
  return val.length;
}

getLength('does this work?').length;         // ✅ a string (without overloads: string | number → TS2339)
// getLength(5);                             // ❌ TS2769 No overload matches this call.
```

```ts
// INDEX TYPES: any number of properties, any names, one VALUE type
type DataStore = {
  [prop: string]: number | boolean;          // [placeholder: KEY type]: VALUE type
};
let store: DataStore = {};
store.id = 5;                                // ✅ (on a normal object type: TS2339)
store.isOpen = false;
// store.name = 'Max';                       // ❌ TS2322 not number | boolean
let store2: Record<string, number | boolean> = {};   // RECORD: the same, as a generic type

// AS CONST: infer the NARROWEST type (readonly, literal types)
let roles = ['admin', 'guest', 'editor'] as const;   // readonly ['admin', 'guest', 'editor']
// roles.push('max');                        // ❌ TS2339 (without as const: string[], push works)
const firstRole = roles[0];                  // 'admin' (not string)

// SATISFIES: CHECK the value against a type, but KEEP the type inferred from the value
const dataEntries = {
  entry1: 0.51,
  entry2: -1.23,
} satisfies Record<string, number>;          // type: { entry1: number; entry2: number }
// dataEntries.entry3;                       // ❌ TS2551 (with `: Record<string, number>`: allowed)
```

**Summary:** **intersection types** (`&`) combine several types into one: a value must fit all of them, so shared information (`Status`) can live in its own type and be combined with every type that needs it (interfaces do the same with `extends`). **Type guards** find out which type of a union you have, so the right code runs and TypeScript **narrows** the type: check for a property with **`in`**, compare a shared literal property (**discriminated unions**), use **`instanceof`** for class instances, or **outsource** the check into a function, whose **type predicate** (`source is FileSource`) TypeScript infers since 5.5. **Function overloads** add signatures above one implementation, so each way of calling the function gets its own return type. **Index types** (`[prop: string]: …`) and **`Record`** allow any number of properties with a fixed value type, **`as const`** infers the narrowest, readonly type, and **`satisfies`** checks a value against a type while keeping the more specific type inferred from the value. All of these are removed when compiling; only the JavaScript checks (`typeof`, `in`, `instanceof`, `===`) stay.
