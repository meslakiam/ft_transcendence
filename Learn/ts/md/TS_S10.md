# TS Section 10 — Deriving Types From Types (Quick Revision)


**The section:** TypeScript can **build new types from things you already have**: from **values**, and from **other types**. Instead of writing a type by hand (and copying it, and forgetting to update one of the copies), you **derive** it. **`typeof`** gets the type of a **value** (`typeof settings`); **`keyof`** gets the **property names** of an object type, as a union of string literal types (`keyof User` → `'name' | 'age'`); **indexed access types** get the type of **one property** (`AppUser['permissions']`) or of the **elements of an array** (`Perms[number]`); **mapped types** build a new object type from the keys of another one (`{ [Key in keyof T]: number }`), and can add or remove `?` and `readonly`; **template literal types** build new string literal types (`` `${ReadPermissions}-${WritePermissions}` ``); **conditional types** pick a type with a condition that looks like a ternary expression (`T extends any[] ? T[number] : never`); and **`infer`** extracts a type inside such a condition (like the return type of a function type). These are advanced, rather niche features, needed mostly for **libraries** and **utility types**. TypeScript already ships many **built-in utility types** (`ReturnType`, `Partial`, …), built with exactly these features.

---

## Table of Contents

1. [About This Section & the Project Setup](#1-about-this-section--the-project-setup)
2. [Using `typeof`](#2-using-typeof)
3. [`typeof` & a More Useful Example](#3-typeof--a-more-useful-example)
4. [Another Great Use-Case for `typeof`: Function Types](#4-another-great-use-case-for-typeof-function-types)
5. [Extracting Keys with `keyof`](#5-extracting-keys-with-keyof)
6. [`keyof` & a More Useful Example](#6-keyof--a-more-useful-example)
7. [Understanding Indexed Access Types](#7-understanding-indexed-access-types)
8. [Accessing Array Elements with Indexed Access Types](#8-accessing-array-elements-with-indexed-access-types)
9. [Introducing Mapped Types](#9-introducing-mapped-types)
10. [Readonly Types & Optional Mapping](#10-readonly-types--optional-mapping)
11. [Exploring Template Literal Types](#11-exploring-template-literal-types)
12. [Introducing Conditional Types](#12-introducing-conditional-types)
13. [Conditional Types: Another Example](#13-conditional-types-another-example)
14. [Making Sense of the `infer` Keyword](#14-making-sense-of-the-infer-keyword)
15. [Built-in Utility Types](#15-built-in-utility-types)
16. [Cheat Sheet](#16-cheat-sheet)

---

## 1. About This Section & the Project Setup

With generic types covered ([Section 8](TS_S08.md)), it's time to dive even deeper into TypeScript: into more advanced types that you **derive from other types**. That might sound confusing, but it makes more sense step by step. The section explores TypeScript features that let you build more **complex**, **versatile** and **powerful** types by **manipulating**, **deriving** and **combining** types, plus some crucial **built-in** TypeScript features that help with all of that:

- **`typeof`**: types from **values** ([§2](#2-using-typeof)–[§4](#4-another-great-use-case-for-typeof-function-types)),
- **`keyof`**: the **keys** of an object type ([§5](#5-extracting-keys-with-keyof)–[§6](#6-keyof--a-more-useful-example)),
- **indexed access types**: the type of a **property**, or of the **elements** of an array ([§7](#7-understanding-indexed-access-types)–[§8](#8-accessing-array-elements-with-indexed-access-types)),
- **mapped types**: one object type converted into another one ([§9](#9-introducing-mapped-types)–[§10](#10-readonly-types--optional-mapping)),
- **template literal types** ([§11](#11-exploring-template-literal-types)),
- **conditional types** ([§12](#12-introducing-conditional-types)–[§13](#13-conditional-types-another-example)) and the **`infer`** keyword ([§14](#14-making-sense-of-the-infer-keyword)),
- TypeScript's **built-in utility types** ([§15](#15-built-in-utility-types)).

Like all the features in this section, you won't need them all the time, or in every project. But they can come in handy in certain situations.

### The project setup

A brand-new project with a basic `tsconfig.json`: the same options as in [Section 6](TS_S06.md#the-project-setup) and [Section 8](TS_S08.md#the-project-setup) (the standard `tsc --init` file with `target` set to `es2022` and `strict` on). In the course repo, the finished code is in `code/10-deriving-types/`; this section has no attached files. One file per topic (the names don't matter):

| File | Used in | Content |
|---|---|---|
| `typeof.ts` | [§2](#2-using-typeof)–[§3](#3-typeof--a-more-useful-example) | `typeof` on a variable and on an object |
| — | [§4](#4-another-great-use-case-for-typeof-function-types) | a text lecture: `typeof` on functions (its code isn't in the repo) |
| `keyof.ts` | [§5](#5-extracting-keys-with-keyof)–[§6](#6-keyof--a-more-useful-example) | `keyof`, the `getProp` function |
| `indexed-access-types.ts` | [§7](#7-understanding-indexed-access-types)–[§8](#8-accessing-array-elements-with-indexed-access-types) | indexed access types |
| `mapped-types.ts` | [§9](#9-introducing-mapped-types)–[§10](#10-readonly-types--optional-mapping) | mapped types, `?` & `readonly` |
| `template-literal-types.ts` | [§11](#11-exploring-template-literal-types) | template literal types |
| `conditional.ts` | [§12](#12-introducing-conditional-types)–[§13](#13-conditional-types-another-example) | conditional types, the `getFullname` function |
| `infer.ts` | [§14](#14-making-sense-of-the-infer-keyword)–[§15](#15-built-in-utility-types) | `infer`, `ReturnType` |

`tsc` compiles all of them, and each `.js` file lands next to its `.ts` file (there's no `outDir`). Most of the code in this section is **types only**, so most of it disappears in the compiled JavaScript ([§8](#whats-left-in-the-compiled-javascript)).

> **Note:** these files have no `import`/`export`, so they're **scripts** that share **one global scope** ([Section 2](TS_S02.md#1-setup-running-the-code-with-nodejs)). The same top-level name in two files clashes: with `let userName` in `typeof.ts`, a `const userName` in another file → `error TS2451: Cannot redeclare block-scoped variable 'userName'.` That's why [§11](#11-exploring-template-literal-types) uses the name `mainUserName`.

---

## 2. Using `typeof`

`typeof` already came up earlier in the course ([Section 2](TS_S02.md#vanilla-javascript-has-types-too)): JavaScript itself, without TypeScript, also **knows types**. It just doesn't enforce them as strictly as TypeScript does.

```ts
let userName = 'Max';

console.log(typeof userName);
```

That's all just JavaScript, there's no TypeScript in this code. **`typeof`** is an operator **built into JavaScript**: it gives you the type of something, stored in a **string**, while the code **runs** (at runtime). Compile this file and run the new `typeof.js` file, and you see `string` in the console, because the type of `userName` is string.

```bash
tsc
node typeof.js   # → string
```

### TypeScript's `typeof`

Here's the new part: **TypeScript also has a `typeof` operator**, just like JavaScript. Which operator is used simply depends on **where** you use it, and it automatically is the right one. You don't need to control that:

- in a JavaScript **expression** (like inside `console.log(…)`, or in the type guards from [Section 2](TS_S02.md#13-the-unknown-type) and [Section 4](TS_S04.md#6-printing-the-results-type-guards)) → **JavaScript's** `typeof`: a string, at runtime.
- in a place where you **define a type** → **TypeScript's** `typeof`.

For example, a custom type, a **type alias**. After the equal sign of the `type` keyword, you're in TypeScript world, building a type. It's named `UserName`, with an uppercase `U`, to keep it apart from the `userName` variable:

```ts
type UserName = typeof userName;   // string
```

What does this operator do? Kind of the same as JavaScript's `typeof`: it gives you the type of the thing that comes **after** it, here the value stored in `userName`. But not as a string value: as a TypeScript **type**, which you can use like any other type.

Of course, you could just write `string` here, since you know what `userName` holds (and then you'd essentially be renaming the built-in `string` type to `UserName`). This simple example only introduces the feature: `typeof` gets useful when you **don't know** the type of a value in advance, or don't want to write it yourself ([§3](#3-typeof--a-more-useful-example)).

In the compiled `typeof.js`, `console.log(typeof userName);` is still there (it's JavaScript), while the `type UserName = typeof userName;` line is gone, like all types.

### `const` vs `let`

With a **`const`** (as in the lecture), `UserName` isn't `string`:

```ts
const userName = 'Max';
type UserName = typeof userName;   // 'Max'
```

A constant can never be assigned any other string than `'Max'`, and TypeScript understands that, which is why `UserName` holds the `'Max'` **string literal type** ([Section 2](TS_S02.md#literal-types)). With a variable (`let`, as in the finished code), `userName` could be assigned other values, so `UserName` is `string`.

| Declaration | `typeof userName` (in a type) |
|---|---|
| `const userName = 'Max';` | `'Max'` (a literal type) |
| `let userName = 'Max';` | `string` |

> **Note:** types and values have **separate** names, so even `type userName = typeof userName;` compiles: there's no real name clash. The uppercase name just makes it easy to tell the type and the variable apart, and it's the usual convention for types.

> **Note:** in a type, `typeof` must be followed by the **name** of a value (a variable, a constant, a function, or a property path like `typeof settings.players`), not by any other expression: `type Hello = typeof 'hello';` → `error TS1003: Identifier expected.` For the type a function **returns**, there's `ReturnType` ([§15](#15-built-in-utility-types)).

---

## 3. `typeof` & a More Useful Example

For `userName`, you could have just written `string`. `typeof` gets more useful with a more **complex** value, like a `settings` object. This is not a type, it's a JavaScript **object** (a value):

```ts
const settings = {
  difficulty: 'easy',
  minLevel: 10,
  didStart: false,
  players: ['John', 'Jane'],
};
```

Say you want the **type** that describes this object, so that you can use it on function parameters somewhere else in your code. You could write it by hand, as you learned it ([Section 2](TS_S02.md#object-type-aliases)), making sure you get all the keys right, without a typo:

```ts
type Settings = {
  difficulty: string;
  minLevel: number;
  didStart: boolean;
  players: string[];
};

function loadData(s: Settings) {
  // ...
}

loadData(settings);
```

But manually typing an object type based on a value you **already have** is a bit annoying, and also **error-prone**: it's easy to introduce a typo, which might then cause problems further down, somewhere else in your code. Instead, use TypeScript's `typeof` operator, and "pass" the `settings` constant to it:

```ts
type Settings = typeof settings;
```

TypeScript **derives** the type for you. Hover over `Settings`:

```ts
type Settings = {
    difficulty: string;
    minLevel: number;
    didStart: boolean;
    players: string[];
}
```

An object type with a `difficulty` property that holds a string, and so on: all the key-type pairs of the object.

### `typeof` in the parameter list

You don't even have to create a custom `Settings` type. `typeof` doesn't have to be used together with the `type` keyword: you can use it **anywhere a type is expected**, for example directly in the parameter list:

```ts
function loadData(s: typeof settings) {
  // ...
}

loadData(settings);
```

Just make sure the **parameter** doesn't have the **same name** as the value:

```ts
function loadData(settings: typeof settings) {}   // ❌
```

```
error TS2502: 'settings' is referenced directly or indirectly in its own type annotation.
```

Inside the parameter list, `settings` is the parameter itself, so its type would depend on itself.

> **Good practice:** if you already **have a value**, derive its type with `typeof`. If you don't have a value yet, define the type yourself.

> **Note:** even though `settings` is a `const`, its properties get **broad** types (`difficulty: string`, not `'easy'`): only the variable is constant, its properties can still be changed. With **`as const`** ([Section 7](TS_S07.md#10-constant-types-with-as-const)), `typeof` gives the narrow, readonly types:
> ```ts
> const settings = { difficulty: 'easy', minLevel: 10, didStart: false, players: ['John', 'Jane'] } as const;
> // typeof settings:
> // { readonly difficulty: 'easy'; readonly minLevel: 10; readonly didStart: false; readonly players: readonly ['John', 'Jane'] }
> ```

---

## 4. Another Great Use-Case for `typeof`: Function Types

(A text lecture.) `typeof` is also very useful for quickly getting the type of a (potentially complex) **function**.

Two functions: `sum` adds two numbers, `subtract` subtracts two numbers. A third function, `performMathAction`, receives a `cb` parameter, which should point at **either** `sum` or `subtract`: you could call `performMathAction(sum)` or `performMathAction(subtract)`. The idea is that `performMathAction` calls `sum` or `subtract` internally (and passes values to them). This scenario is a bit made up, but having a function that needs to **interact with other functions** is absolutely not: you'll often do that in your JavaScript/TypeScript code.

To define `performMathAction` properly, you must declare the type of `cb`. You could write a function type ([Section 2](TS_S02.md#function-types)):

```ts
function performMathAction(cb: (a: number, b: number) => number) {
  // some code...
}
```

But since `sum` and `subtract` are already defined somewhere else in your code, you can simply **derive** the function types with `typeof`:

```ts
function sum(a: number, b: number) {
  return a + b;
}

function subtract(a: number, b: number) {
  return a - b;
}

type SumFn = typeof sum;             // (a: number, b: number) => number
type SubtractFn = typeof subtract;   // (a: number, b: number) => number

function performMathAction(cb: SumFn | SubtractFn) {
  // some code...
}

performMathAction(sum);
performMathAction(subtract);
```

`typeof sum` is the **whole function type**: the parameters and the (inferred) return type. If the function changes, the derived type changes with it.

> **Note:** here both functions have the **same** type, so `SumFn | SubtractFn` is the same as `SumFn`. The union matters for functions whose types differ.

---

## 5. Extracting Keys with `keyof`

So `typeof` derives TypeScript **types** from **values**, so that you can work with them in TypeScript land. TypeScript also has a **`keyof`** operator. Imagine a type `User`: not a value, but an **object type**, with a `name` of type string and an `age` of type number:

```ts
type User = { name: string; age: number };
```

Now you want a second type that holds **all property names** supported by `User`, as **string literal types**. That's what `keyof` does:

```ts
type UserKeys = keyof User;   // 'name' | 'age'

let validKey: UserKeys;

validKey = 'name';    // ✅
validKey = 'age';     // ✅
validKey = 'email';   // ❌
```

```
error TS2322: Type '"email"' is not assignable to type 'keyof User'.
```

- Unlike `typeof`, `keyof` does **not** exist in vanilla JavaScript: it exists **exclusively** in TypeScript.
- Also unlike `typeof`, it's followed by a **type**, not by a value you want to infer a type from.
- `UserKeys` is a **union type** of all the keys defined in the object type: `'name' | 'age'`. So `validKey` accepts `'name'` or `'age'`, as the **autocompletion** also understands. (Hovering shows `keyof User`, not the expanded union.)

| | `typeof` (in a type) | `keyof` |
|---|---|---|
| Followed by | a **value** (a variable, constant, function) | a **type** (an object type) |
| Gives | the **type** of that value | the **property names** of that type, as a union of string literal types |
| In JavaScript too? | yes: in an expression, it's JavaScript's operator (a string at runtime) | no, TypeScript only |
| Example | `typeof settings` | `keyof User` → `'name' \| 'age'` |

> **Note:** `keyof` needs a **type**. For the keys of an object **value**, combine the two: `keyof typeof user` → `'name' | 'age'`. Without `typeof`: `keyof user` → `error TS2749: 'user' refers to a value, but is being used as a type here. Did you mean 'typeof user'?`

---

## 6. `keyof` & a More Useful Example

Where is `keyof` useful? For example, in a **utility function** called `getProp`: a function that expects two parameters, an **object** and a **key**, and extracts the value stored under that key (no types yet):

```ts
function getProp(obj, key) {
  const val = obj[key];

  if (val === undefined || val === null) {
    throw new Error('Accessing undefined or null value.');
  }

  return val;
}
```

- `obj[key]` is regular JavaScript syntax for **dynamically** extracting a value from an object, based on some key. Not TypeScript.
- Without the `if` check, `getProp` would return `undefined` or `null` whenever that's the value it finds. With it, it **throws an error** instead. Then other parts of the application can use `getProp` knowing that it **never** returns `undefined` or `null`, which might help you write better code there. A utility function like this could be part of a library, a framework or your application.

How should these parameters be typed? Turn `getProp` into a **generic function** ([Section 8](TS_S08.md#5-generic-functions--inference)), so that it can be used with **any** object, without defining what these objects look like when defining the function:

- a `T` placeholder for `obj`, with the constraint **`T extends object`** ([Section 8](TS_S08.md#7-generics--constraints)): you want some object, not a number or a string.
- for `key`, only keys that **exist** in the object from the first parameter should be allowed. That's where `keyof` helps: a **second placeholder** (`U`, or `K`, the name doesn't matter) that **extends `keyof T`**, the list of keys of whatever object type `T` is.

```ts
function getProp<T extends object, U extends keyof T>(obj: T, key: U) {
  const val = obj[key];

  if (val === undefined || val === null) {
    throw new Error('Accessing undefined or null value.');
  }

  return val;
}
```

This looks pretty complex, but it isn't that difficult: two type placeholders, used for the first and the second parameter, so that the two parameters have **different types**. The value for `obj` must be **some object**. The value for `key` must have a type that extends the list of keys of the `obj` value: it must be **one of its keys**.

```ts
const user = { name: 'Max', age: 35 };
const val = getProp(user, 'age');   // number
```

- As the second argument, you have to pass a string that is one of the two keys of `user` (the autocompletion suggests `'age'` and `'name'`), and `val` is a **number**. You get all this **inference** due to how `getProp` is written. (Hover over `getProp` in the call: `T` is `{ name: string; age: number; }`, `U` is `"age"`, and it returns `number`.)
- A key that doesn't exist: `getProp(user, 'email')` → `error TS2345: Argument of type '"email"' is not assignable to parameter of type '"name" | "age"'.`

And `getProp` works with **any** object, not just with user objects of this shape:

```ts
const data = { id: 1, isStored: false, values: [1, -5, 10] };
const isStored = getProp(data, 'isStored');   // boolean
```

That's where `keyof` is pretty useful: it **links the two placeholders together**. The type inserted for the second placeholder, `U`, must be one of the keys of the value received for the first placeholder, `T`.

> **Note:** with `key: string` instead, TypeScript can't know that the string is a key of `obj`: `obj[key]` → `error TS7053: Element implicitly has an 'any' type because expression of type 'string' can't be used to index type '{}'.`

> **Note:** hover over `getProp` where it's defined to see the inferred return type: **`T[U] & {}`**. `T[U]` is an **indexed access type** ([§7](#7-understanding-indexed-access-types)): the type stored under the key `U` in `T`. The `& {}` removes `null` and `undefined` (as a type, [`{}`](TS_S02.md#tricky-the--type-means-must-not-be-null) means any value except those two): TypeScript understands the `if` check. So for a property of type `string | null`, `getProp` returns a `string`.

---

## 7. Understanding Indexed Access Types

`typeof` and `keyof` are both pretty useful. Another pretty useful TypeScript feature is **indexed access types**, which again sounds pretty complex, but thankfully isn't. A custom type, `AppUser`, with a `name`, an `age`, and a list of `permissions`: an **array of objects**, where every object has an `id`, a `title` and a `description`, all strings:

```ts
type AppUser = {
  name: string;
  age: number;
  permissions: {
    id: string;
    title: string;
    description: string;
  }[];
};
```

(That's how you write an array of objects in TypeScript: the object type, followed by `[]`.)

> **Note:** instead of defining the type like this, you could also **derive** it from a concrete JavaScript value, with `typeof` ([§3](#3-typeof--a-more-useful-example)):
> ```ts
> const appUser = {
>   name: 'Max',
>   age: 35,
>   permissions: [{ id: 'p1', title: 'Admin', description: 'Admin access' }],
> };
>
> type AppUser = typeof appUser;   // the same object type, inferred from the value
> ```
> It simply depends on what you have in your application: if you have a value, you can derive the type; if you don't have a value yet, define the type yourself.

Now you want a new type, `Perms` (permissions), that holds this **object array type**. You could copy and paste it. But copying and pasting is always annoying, and if you ever change the type in one place, you also have to change it in the other, which developers typically want to avoid.

That's where **indexed access types** come in handy. To extract **part of an object type** into a separate type, refer to the object type, add **square brackets** after it, and put the name of the property that stores the type you want between them:

```ts
type Perms = AppUser['permissions'];
```

```ts
type Perms = {
    id: string;
    title: string;
    description: string;
}[]
```

- This is **not** JavaScript code: you're not accessing a value stored under a `permissions` key. You're in TypeScript world, interacting with the `AppUser` **type**, and extracting the **type** that's set up for its `permissions` key.
- So `Perms` holds the object array type: a convenient way of storing a **sub-type** (a part of an object type) under a separate type alias. If `AppUser` changes, `Perms` changes with it.
- You can use this feature anywhere types are defined, not only with the `type` keyword: for example, for the types of function parameters.

> **Note:** types use **square brackets**, never a dot: `AppUser.permissions` → `error TS2713: Cannot access 'AppUser.permissions' because 'AppUser' is a type, but not a namespace. Did you mean to retrieve the type of the property 'permissions' in 'AppUser' with 'AppUser["permissions"]'?` A key that doesn't exist is an error too: `AppUser['email']` → `error TS2339: Property 'email' does not exist on type 'AppUser'.`

> **Note:** between the brackets goes a **type**, so a union of keys works and gives a union of types: `AppUser['name' | 'age']` → `string | number`, and `AppUser[keyof AppUser]` → the types of **all** properties.

---

## 8. Accessing Array Elements with Indexed Access Types

There's a very useful variation of indexed access types. Using them with a **property name** (`permissions`, `age`, `name`, …) is very common, but you can also use them on **arrays**, to extract the type of the **elements** stored in the array.

`Perms` describes an array of permission objects. What if you want a `Perm` type that describes **one** permission: the object type, without the square brackets, so to say? Again, you could copy and paste it, but for the reasons from [§7](#7-understanding-indexed-access-types), don't. Instead, use the array type `Perms` with square brackets, and put **`number`**, the **type**, between them:

```ts
type Perm = Perms[number];
```

```ts
type Perm = {
    id: string;
    title: string;
    description: string;
}
```

This special syntax tells TypeScript that you want the type of the elements stored at the different **indexes** of the array type you're accessing (indexes are numbers, hence `number`). So `Perm` holds just the object type, without the `[]`.

It works on **any** array type, not only on this nested object array type. A very simple one, an array of strings:

```ts
type Names = string[];
type Name = Names[number];   // string
```

You already know it's `string`, but `Names[number]` lets TypeScript look into the array type, at the type of the values that will be stored in it, and give you just that value type.

| Indexed access type | Gives | Example |
|---|---|---|
| `Type['property']` | the type of **one property** of an object type | `AppUser['permissions']` → the object array type |
| `ArrayType[number]` | the type of the **elements** of an array type | `Perms[number]` → the object type; `Names[number]` → `string` |
| both, chained | the element type of an array property, in one step | `AppUser['permissions'][number]` (the same as `Perm`) |

> **Note:** `noUncheckedIndexedAccess` ([Section 3](TS_S03.md#8-an-example-tsconfigjson); on in tsc 7's `tsc --init` file) doesn't change these types: `Perms[number]` is the object type, without `undefined`. The option only adds `undefined` when you **read a value** by index: `perms[0]` is `Perm | undefined`.

### What's left in the compiled JavaScript

All of this is TypeScript land, not runtime JavaScript code: you're just defining a bunch of types. Compile `indexed-access-types.ts`, and the `.js` file is essentially **empty**. In the finished code, the `appUser` value from the note in [§7](#7-understanding-indexed-access-types) is commented out, so only `"use strict";` and that comment are left:

```js
"use strict";
// const appUser = {
//   name: 'Max',
//   age: 35,
//   permissions: [{ id: 'p1', title: 'Admin', description: 'Admin access' }],
// };
```

---

## 9. Introducing Mapped Types

Another feature for deriving types: **mapped types**. The idea: a relatively simple and straightforward way of **converting one object type into another** kind of object type.

A type called `Operations`, which defines an object type with two **methods**: `add` and `subtract`, which both take two parameters `a` and `b` of type number and return a number:

```ts
type Operations = {
  add: (a: number, b: number) => number;
  subtract: (a: number, b: number) => number;
};
```

To be very clear: this is an object **type**, not an object value. `add` and `subtract` are two properties that store **functions** as values, hence they're methods. Their types are regular **function types** ([Section 2](TS_S02.md#function-types)): the parameter list with the types of the parameters, then the return value type.

A variable that uses this type must add both methods, taking two parameters of type number and returning a number:

```ts
let mathOperations: Operations = {
  add(a: number, b: number) {
    return a + b;
  },
  subtract(a: number, b: number) {
    return a - b;
  },
};
```

Nothing new so far. Now you want an additional type, `Results`, with a **similar shape**: `add` and `subtract`, but storing just the **results** of these operations (a number for both), not the methods:

```ts
type Results = {
  add: number;
  subtract: number;
};

let mathResults: Results = {
  add: mathOperations.add(5, 1),
  subtract: mathOperations.subtract(5, 2),
};
```

Again nothing new, but `Results` is clearly **related** to `Operations`: it has the **same property names**, and it stores the results of calling these methods. For a simple type like this one, defining it by hand is no problem. For a more complex object that's closely related to another one, it can get annoying. That's exactly where **mapped types** help.

### Defining a mapped type

Instead of defining `Results` manually, turn it into a **generic type** with a `T` placeholder, and add **dynamic properties** to the object type, based on the property names of some other object type:

```ts
type Results<T> = {
  [Key in keyof T]: number;
};
```

- Inside the object type, between square brackets: **another placeholder** (`Key`, or `K`, the name doesn't matter), one that's **not** defined between the angle brackets.
- **`keyof T`** ([§5](#5-extracting-keys-with-keyof)) gets all the keys (property names) of the concrete type used for `T`, assuming that it will be an object type.
- The **`in`** operator, offered by TypeScript in this place, **goes through all those keys** and maps them to keys in this object type: whatever object type comes in, its keys are added to this one.
- After the closing bracket: the type of the **values** stored for **all** those keys. Any type of your choice: `number`, a union like `number | string`, whatever you need. Here `number`, since `Results` should simply store a number for every operation defined in some other object.

That's a **mapped type**: it takes **all the properties of some other object type** and adds them, with a clearly defined value type, to this object type. To use it, pass the object type to base it on between the angle brackets:

```ts
let mathResults: Results<Operations> = {
  add: mathOperations.add(5, 1),
  subtract: mathOperations.subtract(5, 2),
};
```

TypeScript understands that `mathResults` is an object with all the keys of `Operations`, `add` and `subtract`, but the value stored for both keys is a **number**, because that's what `Results` defines. So `Results<Operations>` is `{ add: number; subtract: number }`. Leave out a key, and you get an error:

```
error TS2741: Property 'subtract' is missing in type '{ add: number; }' but required in type 'Results<Operations>'.
```

Very useful whenever you want to base one **object type** on another object type.

| | Index type ([Section 7](TS_S07.md#8-index-types)) | Mapped type |
|---|---|---|
| Syntax | `[key: string]: number` | `[Key in keyof T]: number` |
| Between the brackets | a placeholder, a **colon** and the **type** of the keys | a placeholder, **`in`** and a **union** of keys |
| Which keys | **any** keys (any names, any number of them) | **exactly** the keys in that union |

> **Note:** after `in`, any union of keys works, and a mapped type doesn't have to be generic: `{ [Role in 'admin' | 'guest']: string[] }` is `{ admin: string[]; guest: string[] }`. That's what `error TS1337` suggested in [Section 7](TS_S07.md#9-revisiting-the-record-type) ("Consider using a mapped object type instead"), and it's how the built-in **`Record`** type is defined ([§15](#15-built-in-utility-types)).

---

## 10. Readonly Types & Optional Mapping

Mapped types can do more than map some properties to a value type. They also allow you to:

- make properties **optional**, even if they're not optional in the original type you're mapping from, or the other way around;
- make properties **readonly**, or remove the readonly flag.

### Making properties optional: `?`

So far, all the properties of the incoming type are mapped into the new object type as they are. Since neither `add` nor `subtract` is optional in `Operations`, they're not optional in `Results<Operations>` either: omitting `subtract` gives the TS2741 error from [§9](#9-introducing-mapped-types).

You might want to **enforce** that all operations are **defined** (in `Operations`), but not force the developer who uses `Results` to also **perform** all of them: storing just the result of adding numbers might be fine. Add a **question mark** after the closing bracket:

```ts
type Results<T> = {
  [Key in keyof T]?: number;
};

let mathResults: Results<Operations> = {
  add: mathOperations.add(5, 1),   // ✅ subtract may be omitted
};
```

All the properties you map into this object type are now **optional**: `Results<Operations>` is `{ add?: number | undefined; subtract?: number | undefined }` (with `exactOptionalPropertyTypes`, on in tsc 7's `tsc --init` file: `add?: number`).

### Removing the optional flag: `-?`

The opposite works too. Say `add` and `subtract` are **optional** methods in `Operations`:

```ts
type Operations = {
  add?: (a: number, b: number) => number;
  subtract?: (a: number, b: number) => number;
};
```

- Calling `mathOperations.add(5, 1)` is now an error, because you're calling a method that potentially doesn't exist: `error TS2722: Cannot invoke an object which is possibly 'undefined'.` You'd have to handle that (the lecture ignores it for this example).
- A mapped type maps the properties **with all their configuration**: with `[Key in keyof T]: number` (no `?`), `add` and `subtract` are optional in `Results<Operations>` too, so defining neither of them in `mathResults` is fine.

To **remove** that optionality, add **`-?`** (minus question mark):

```ts
type Results<T> = {
  [Key in keyof T]-?: number;
};

let mathResults: Results<Operations> = {};   // ❌
```

```
error TS2739: Type '{}' is missing the following properties from type 'Results<Operations>': add, subtract
```

This definitely looks weird, but it's TypeScript's syntax for **removing the optional flag** when working with mapped types. Only after adding `add` and `subtract` to `mathResults` is the error gone. (The lecture then goes back to required methods in `Operations`, mapped to optional properties with `?` in `Results`.)

### Making properties readonly: `readonly`

The methods in `Operations` aren't readonly, so you could overwrite the value stored in `add` or `subtract` (assign a new function). To make the **results** readonly, so that they can't be changed once they've been set, add **`readonly`** in front of the property mapping:

```ts
type Results<T> = {
  readonly [Key in keyof T]?: number;
};

mathResults.add = 10;   // ❌
```

```
error TS2540: Cannot assign to 'add' because it is a read-only property.
```

Remove `readonly` from the mapped type, and the error goes away: it really makes a difference.

> **Note:** you can always add `readonly` to a property or method when defining an object type, so it can't be overwritten once it's defined ([Section 6](TS_S06.md#5-readonly) shows it in classes): that's not exclusive to mapped types. What **is** specific to mapped types: mapping properties that **weren't** readonly **to be** readonly.

### Removing the readonly flag: `-readonly`

Now say `add` and `subtract` are already **readonly** in `Operations`:

```ts
type Operations = {
  readonly add: (a: number, b: number) => number;
  readonly subtract: (a: number, b: number) => number;
};
```

When you map properties, you always take their **flags** too: they're readonly in the original type, so they're readonly in `Results<Operations>` as well, and `mathResults.add = 10;` fails with TS2540. To remove the flag, add **`-readonly`**, just as with the question mark:

```ts
type Results<T> = {
  -readonly [Key in keyof T]?: number;
};

mathResults.add = 10;   // ✅
```

Again, it might look weird, but it's TypeScript's way of saying that the readonly flag should be removed for these mapped properties. They're readonly in the original type, the flag is removed in the mapped object type, and as a result `add` can be overwritten.

| In the mapped type | Optional (`?`) | Readonly |
|---|---|---|
| `[Key in keyof T]: …` | kept from `T` | kept from `T` |
| `[Key in keyof T]?: …` | **all** optional | kept from `T` |
| `[Key in keyof T]-?: …` | **none** (all required) | kept from `T` |
| `readonly [Key in keyof T]: …` | kept from `T` | **all** readonly |
| `-readonly [Key in keyof T]: …` | kept from `T` | **none** |

(`+?` and `+readonly` also exist: they're the same as `?` and `readonly`.)

> **Warning!** The finished `code/10-deriving-types/mapped-types.ts` has `readonly` methods in `Operations` but no `-readonly` in `Results`, so its last line, `mathResults.add = 10;`, doesn't compile: `error TS2540: Cannot assign to 'add' because it is a read-only property.` Add `-readonly` (as in the lecture) to fix it.

---

## 11. Exploring Template Literal Types

Another very interesting kind of type, and type manipulation: **template literal types**. Before diving into them, a look at **template literals** (template literal **values**) in vanilla JavaScript, a feature that exists totally independent of TypeScript:

```ts
const mainUserName = 'Max';

const greeting = `Hi there, ${mainUserName}.`;
```

- Instead of concatenating strings (`'Hi there, ' + mainUserName`), you can create a **template literal**: replace the quotes with **backticks** (a special character on your keyboard, not single quotes).
- You still create a string, but one where you can use the **`${}`** syntax (dollar sign, curly braces) to **inject a value** into the string. Any expression works: `${1 + 1}`, or simply `${mainUserName}`. The result is a new string that contains the value of the constant.
- That's just JavaScript, nothing to do with TypeScript.

(The constant is named `mainUserName` because `typeof.ts` already uses `userName`: see the note in [§1](#the-project-setup).)

TypeScript offers a **type**, not a value, that works in a very similar way.

### All combinations of string literal types

Say you have some **literal types** ([Section 2](TS_S02.md#literal-types)): read permissions, `'no-read'` or `'read'` (a union type of two string literal types), and write permissions, `'no-write'` or `'write'`:

```ts
type ReadPermissions = 'no-read' | 'read';
type WritePermissions = 'no-write' | 'write';
```

Now you want a new type, `FilePermissions`, that contains **all possible combinations**. Not another union of the types above, but **new** string literal types that **combine** these text values: `'no-read-write'` (a user can't read a file, but can write to it), `'read-no-write'`, `'no-read-no-write'` and `'read-write'`. You could write them by hand, or use the **template literal type** feature:

```ts
type FilePermissions = `${ReadPermissions}-${WritePermissions}`;
```

- **Backticks** again, but you're not defining a JavaScript value: you're on the right side of the equal sign after the `type` keyword, so you're defining a **type**.
- The same `${}` syntax as in JavaScript **injects some other type** into this string type. Here `ReadPermissions`, then a dash (or an underscore, it's up to you), then `WritePermissions`.
- This makes TypeScript create a **new string literal type**. And since **union types** are injected, it creates **multiple** new string literal types: one for every combination.

It might not look like it, but it's a valid type definition. Hover over `FilePermissions`:

```ts
type FilePermissions = "no-read-no-write" | "no-read-write" | "read-no-write" | "read-write"
```

`FilePermissions` is one big **union type** of string literal types, created by the template literal type feature. Any other string is rejected: `let fp: FilePermissions = 'write-read';` → `error TS2322: Type '"write-read"' is not assignable to type '"no-read-no-write" | "no-read-write" | "read-no-write" | "read-write"'.`

> **Note:** inside `${}` in a type, you inject **types**, not values: `` type Greeting = `Hi there, ${mainUserName}`; `` → `error TS2749: 'mainUserName' refers to a value, but is being used as a type here. Did you mean 'typeof mainUserName'?`

### Event names from property names

Another situation where template literal types are useful: an object type `DataFile`, with some `data` (a string) and some `permissions` (of type `FilePermissions`):

```ts
type DataFile = {
  data: string;
  permissions: FilePermissions;
};
```

You want a new type, `DataFileEvents`, with a bunch of **methods** whose names are **related to these property names**. First, a little **helper type** with the event names (to keep things simple): a template literal type that injects the property names of `DataFile` with `keyof DataFile` ([§5](#5-extracting-keys-with-keyof)), and combines them with the word `Changed`:

```ts
type DataFileEventNames = `${keyof DataFile}Changed`;
```

```ts
type DataFileEventNames = "dataChanged" | "permissionsChanged"
```

A union type of two string literal types, created with the template literal type feature. It's a union because there are **multiple keys**, so multiple string literals are created, just as for `FilePermissions`.

Now use it in a **mapped type** ([§9](#9-introducing-mapped-types)): not a generic one this time, but a very **specific** mapped type, which is also possible. `in` goes through all the values of this union and adds them as **key names**, with a new value type of your choice. Here **functions**, so that event handler functions can be defined in values based on this type:

```ts
type DataFileEvents = {
  [Key in DataFileEventNames]: () => void;
};
```

```ts
type DataFileEvents = {
    dataChanged: () => void;
    permissionsChanged: () => void;
}
```

`DataFileEvents` is an object type with two properties that store **functions** as values, and the property names were created with the template literal type feature. Another pretty advanced feature that you won't need all the time, and that can be tricky to wrap your head around at first, but which can be pretty useful.

> **Note:** TypeScript has built-in types that change the **case** of string literal types: `Uppercase`, `Lowercase`, `Capitalize` and `Uncapitalize` ([§15](#15-built-in-utility-types)). For example, `` `on${Capitalize<keyof DataFile>}` `` → `'onData' | 'onPermissions'`.

> **Note:** in a **generic** version, `` `${keyof T}Changed` `` is an error, because keys can also be **symbols**, which can't be put into a string: `error TS2322: Type 'keyof T' is not assignable to type 'string | number | bigint | boolean | null | undefined'.` Keep only the string keys with an intersection: `` [Key in `${string & keyof T}Changed`] ``.

---

## 12. Introducing Conditional Types

Yet another feature that helps with deriving types from other types: **conditional types**. They're particularly useful for building **utility types** (helper types).

Say that in different places of your application, you deal with **array types**: arrays of numbers, strings, objects, it doesn't matter. You want a helper type that makes it easy to extract the type of the **elements** in an array (not the array type as a whole). For a string array type (the built-in `string[]` type stored under a custom name), you already know how ([§8](#8-accessing-array-elements-with-indexed-access-types)):

```ts
type StringArray = string[];
type ElementType = StringArray[number];   // string
```

That's not the conditional type feature yet. Now make it a **generic** utility type that you can use on **all kinds of arrays**:

```ts
type ElementType<T> = T[number];   // ❌
```

```
error TS2536: Type 'number' cannot be used to index type 'T'.
```

This fails because TypeScript doesn't know whether `T` will really be an **array**. You could convince it with a **constraint** ([Section 8](TS_S08.md#7-generics--constraints)): `T` will always extend **`any[]`**, an array full of anything (you don't care about the actual type of the values, just that it's some array):

```ts
type ElementType<T extends any[]> = T[number];

type Example1 = ElementType<StringArray>;   // string
```

Now `ElementType` can be used on **any array type**, to extract the type of the values stored in it. But one potential problem in more complex applications: you **can't** use it on anything that's **not** an array:

```ts
let text = 1;

type Example2 = ElementType<typeof text>;   // ❌
```

```
error TS2344: Type 'number' does not satisfy the constraint 'any[]'.
```

(The same for a string: with `let text = 'hello';`, it's `Type 'string' does not satisfy the constraint 'any[]'.`) That makes sense, and it's not necessarily a problem: a utility type that only works on arrays isn't bad. But you can build an even more generic helper type with a **conditional type**.

### The conditional type: `T extends … ? … : …`

```ts
type GetElementType<T> = T extends any[] ? T[number] : never;

type Example1 = GetElementType<StringArray>;   // string
type Example2 = GetElementType<typeof text>;   // never
```

- Again generic (`GetElementType`, to make clear it's a utility type), but **without** the constraint, so it accepts any type.
- On the right side of the equal sign: a syntax that looks like a **ternary expression** (`condition ? a : b`). But you're in TypeScript world, defining a type: it's a TypeScript feature that just uses a syntax that looks like JavaScript's ternary expressions.
- **`T extends any[]`** is the **condition**: is the concrete type used for `T` some array? It's **not** a constraint (it's not between the angle brackets): it's the syntax for writing a condition in TypeScript. `extends` checks whether `T` **fits** `any[]`.
- After the **`?`**: the type `GetElementType` "returns" if the condition is met. Here `T[number]`: that works now, because in this branch TypeScript knows that `T` is an array.
- After the **`:`**: the **else** case, just like in a ternary expression: the type if the condition is **not** met. Anything of your choice: `T` (the unchanged type), or `never`, to make clear that this isn't a type you should work with. Here `never`.

So `Example1` is `string`, and `Example2` is `never`. With `: T` in the else case, `Example2` would be `number`: the original type is kept. It depends on how your utility type should work.

| `T extends …` | Between the `<>` | After the `=` (with `?` and `:`) |
|---|---|---|
| Name | a **constraint** ([Section 8](TS_S08.md#7-generics--constraints)) | a **condition** (a conditional type) |
| A type that doesn't fit | an **error** (TS2344) | the **else** type |

Why would you want a feature like this? These are advanced, and to be honest **niche** features, which you might not need in very many projects, especially when building **applications** with TypeScript. But when building **libraries** or **frameworks**, you sometimes need features like this, to work with the different kinds of values your library must deal with when other developers use it. That's one of the primary reasons these features exist (and why good examples that are easy to grasp are hard to find). In short: a conditional type is a **ternary expression in TypeScript land**, a type that's a **different type** depending on whether a condition is met or not.

> **Note:** for a **union** type, the condition is checked for **each member** on its own, and the results are combined: `GetElementType<string[] | number>` → `string` (`string | never`), and `GetElementType<string[] | number[]>` → `string | number`. Built-in types like `Exclude` rely on this ([§15](#15-built-in-utility-types)).

---

## 13. Conditional Types: Another Example

Another example: a function `getFullname`, which expects a `person`: some object, but you don't care about its concrete type, any object will do. So it's a **generic function**, where `T extends object`:

```ts
function getFullname<T extends object>(person: T) {
  if (
    'firstName' in person &&
    'lastName' in person &&
    person.firstName &&
    person.lastName
  ) {
    return `${person.firstName} ${person.lastName}`;
  }

  throw new Error('No first name and / or last name found.');
}
```

- Inside, check whether `person` has a `firstName` property and a `lastName` property (the **`in`** operator, [Section 7](TS_S07.md#3-more-on-type-guards-the-in-operator)), and that they don't hold `null` or `undefined` (they must be **truthy**). That's how you do this in JavaScript.
- If so, return a string: a JavaScript **template literal** (the value feature from [§11](#11-exploring-template-literal-types), not the template literal type), with the first name, a blank, and the last name.
- If not (no first name or no last name, or one of them is falsy): **throw** an error.

TypeScript infers that `getFullname` returns a **`string`**. That's not entirely correct: if the check fails, it throws an error, so it returns **nothing**; it returns `never`, so to say ([Section 2](TS_S02.md#the-never-type)). That's another scenario where a conditional type helps, even though you're not building a utility type here: a conditional type used for the **return value type** of a function in your application.

### A conditional return type

The condition: does `T` extend an object that has `firstName` and `lastName` properties? Outsource that object type into a separate type, so the line doesn't get too long:

```ts
type FullnamePerson = { firstName: string; lastName: string };

function getFullname<T extends object>(person: T): T extends FullnamePerson ? string : never {
  // ... the same code
}
```

If `T` extends `FullnamePerson`, the function returns a `string`; otherwise it returns `never`. That makes clear that this function yields a string, or never anything, depending on whether the object it gets is a full-name person (has a first and a last name) or not. But the `return` statement gets an error, even though it makes sense:

```
error TS2322: Type '`${string} ${string}`' is not assignable to type 'T extends FullnamePerson ? string : never'.
```

(`` `${string} ${string}` `` is the template literal type TypeScript infers for the returned string: some string, a blank, some string.) Inside the function, `T` is still a placeholder, so TypeScript can't evaluate the condition: it doesn't know which branch applies, so it can't tell whether a string fits. (The `in` checks narrow `person`, not `T`.)

To fix this, outsource the conditional type into another type, `FullnameOrNothing`, which must be a **generic** type, since it uses `T`. Use it as the return type, passing the function's `T` to it, and use **type casting** ([Section 2](TS_S02.md#12-type-casting-with-as)) in the `return` statement:

```ts
type FullnamePerson = { firstName: string; lastName: string };
type FullnameOrNothing<T> = T extends FullnamePerson ? string : never;

function getFullname<T extends object>(person: T): FullnameOrNothing<T> {
  if (
    'firstName' in person &&
    'lastName' in person &&
    person.firstName &&
    person.lastName
  ) {
    return `${person.firstName} ${person.lastName}` as FullnameOrNothing<T>;
  }

  throw new Error('No first name and / or last name found.');
}
```

The error goes away, and the conditional type decides the result for every call:

```ts
const name1 = getFullname({});                                              // never
const name2 = getFullname({ firstName: 'Max', lastName: 'Schwarzmüller' }); // string
```

- An empty object has no `firstName` and no `lastName`: `name1` is **`never`**.
- With a `firstName` but no `lastName` (`getFullname({ firstName: 'Max' })`), it's still `never`.
- Add a `lastName` as well, and the result is suddenly a **`string`** instead of `never`.

A very generic and flexible, yet at the same time **type-safe** way of building functions like this.

> **Note:** it's the **`as`** cast that removes the error: with `FullnameOrNothing<T>` as the return type but without the cast, it's the same error (`` Type '`${string} ${string}`' is not assignable to type 'FullnameOrNothing<T>'. ``). The separate generic type keeps the signature short and avoids writing the condition twice.

> **Note:** `never` matches what happens when the code runs: `getFullname({})` throws, so `name1` never gets a value. And TypeScript doesn't let you use it like a string: `name1.toUpperCase()` → `error TS2339: Property 'toUpperCase' does not exist on type 'never'.`

---

## 14. Making Sense of the `infer` Keyword

You've learned a lot of pretty advanced features that help you derive types from other types. They're relatively niche, and chances are high that you won't need all of them (or maybe none of them) in most of your projects, but they can come in handy from time to time. One more important keyword that's useful in certain situations: **`infer`**. It can be a bit tricky to understand at first, so step by step.

A function `add` takes two parameters, `a` and `b`, both of type number, and returns their sum, so its return type is `number`:

```ts
function add(a: number, b: number) {
  return a + b;
}

type AddFn = typeof add;   // (a: number, b: number) => number
```

With `typeof` ([§4](#4-another-great-use-case-for-typeof-function-types)), `AddFn` holds the **entire** function type information: that it's a function, that it takes two parameters of type number, and that it yields a number. That can sometimes be useful. But what if you want just the **return value type**? You can get it with a utility type that uses the `infer` keyword, which must be used together with **conditional types** ([§12](#12-introducing-conditional-types)):

```ts
type ReturnValueType<T> = T extends (...args: any[]) => infer RV ? RV : never;

type AddFnReturnValueType = ReturnValueType<AddFn>;   // number
```

- `ReturnValueType` (a generic name, so it works for any function) must be a **generic** type: it works together with some other type information, here the **function type** whose return value type you want.
- First, check whether the type you got **really is a function type**, with a generic way of describing a function: **`(...args: any[]) => …`**, a function with **any amount of parameters** of **any type**. The `...` might look weird, but it's inspired by JavaScript's **rest parameters** ([Section 5](TS_S05.md#6-rest-parameters)), which group all the parameters a function receives into one single array. TypeScript picks it up here to say that you don't care how many parameters the function type has, or what their types are.
- After the arrow comes the **return value type** of the function type passed for `T`. You don't care what it is, or to be precise: that's exactly the information you're trying to extract. So you write **`infer`**, followed by any name of your choice: `R` for return value, `RV`, whatever you want.
- Like in any conditional type: a `?` and the type returned if the condition is met (the type passed for `T` is some function). Here, return **`RV`**, the return value type of that function. Thanks to `infer`, you can do that.
- And the else case, after the `:`: `T` again (the type that was passed in), or `never`, to indicate that no return value type could be extracted from the type provided for `T`.

So `ReturnValueType<AddFn>` gets the **entire** function type as the type for the `T` placeholder, and the result is **`number`**: the return value type of this function type.

| Part | Meaning |
|---|---|
| `T extends (...args: any[]) => …` | is `T` a function type (with any parameters)? |
| `infer RV` | "whatever type is in this place, call it `RV`" |
| `? RV` | yes: the result is that type |
| `: never` | no: `never` (or `T`) |

Put differently: you use `infer` in a conditional type, in the **check** (the condition), to extract some extra, **nested** type information from the type you're checking against. Then you use the name you assigned on the right side of the `?`: return it, change it, whatever you want. That's how you build utility types like `ReturnValueType`.

> **Note:** `infer` only works in the condition of a conditional type: `type Value = infer V;` → `error TS1338: 'infer' declarations are only permitted in the 'extends' clause of a conditional type.`

> **Note:** why `...args: any[]`? A function that **needs** parameters doesn't fit a function type without them: with `T extends () => infer RV ? RV : never`, the result for `AddFn` is `never`.

> **Note:** `infer` works in other places too, for example for the element type of an array (like `T[number]` in [§12](#12-introducing-conditional-types)): `type ElementOf<T> = T extends (infer E)[] ? E : never;` → `ElementOf<string[]>` is `string`.

---

## 15. Built-in Utility Types

Those were a lot of advanced features that help with deriving types from other types. Throughout this section, you often built **utility (helper) types**, like `ReturnValueType`: mainly to use them in different places of your application code, to extract type information from other types, which you then use in yet other places to annotate your values, variables, parameters, and so on.

This is such a **common requirement** that the TypeScript team already built a bunch of **utility types into TypeScript**. Under the hood, they use exactly the features of this section: conditional types, mapped types, the `infer` keyword, and so on. The official documentation lists them all (the page is linked in the lecture): `https://www.typescriptlang.org/docs/handbook/utility-types.html`.

For example, there's a **`ReturnType`** utility type, which works like `ReturnValueType`. What you wrote yourself, the TypeScript team wrote for you, so you can use the built-in `ReturnType` instead of building a custom type:

```ts
type AddFnReturnValueType = ReturnType<AddFn>;   // number
```

This one isn't built by you: it's provided by TypeScript, and it yields `number`, just like the custom type. (Knowing how to build it yourself is still useful information for your next projects.) Pass the function's **type**, not the function: `ReturnType<add>` → `error TS2749: 'add' refers to a value, but is being used as a type here. Did you mean 'typeof add'?`, so write `ReturnType<typeof add>`.

Another example: **`Partial`** makes all properties of an object type **optional**. You learned how to do that yourself, with a mapped type and a question mark ([§10](#10-readonly-types--optional-mapping)), but you don't have to build it on your own.

> **Good practice:** if you need a certain kind of utility or helper type, check the official documentation first: maybe it's already built into TypeScript. Going through the built-in utility types, understanding what they do and which ones exist, is definitely a good idea, so you can use them in your future projects.

### How they're built

Ctrl+click a utility type in VS Code to see its definition in TypeScript's `lib` files ([Section 3](TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)). Some of them, from `lib.es5.d.ts`:

```ts
type Partial<T> = {
    [P in keyof T]?: T[P];
};

type Required<T> = {
    [P in keyof T]-?: T[P];
};

type Readonly<T> = {
    readonly [P in keyof T]: T[P];
};

type Pick<T, K extends keyof T> = {
    [P in K]: T[P];
};

type Record<K extends keyof any, T> = {
    [P in K]: T;
};

type Exclude<T, U> = T extends U ? never : T;
type Extract<T, U> = T extends U ? T : never;
type Omit<T, K extends keyof any> = Pick<T, Exclude<keyof T, K>>;
type NonNullable<T> = T & {};
type Parameters<T extends (...args: any) => any> = T extends (...args: infer P) => any ? P : never;
type ReturnType<T extends (...args: any) => any> = T extends (...args: any) => infer R ? R : any;
```

- The mapped types use **`T[P]`**, an indexed access type ([§7](#7-understanding-indexed-access-types)), as the value type: each property **keeps its own type** (in `Results`, every value is a `number`).
- `keyof any` is `string | number | symbol`: any type of key.
- `Exclude` relies on the union behavior from [§12](#12-introducing-conditional-types): in `Exclude<'a' | 'b' | 'c', 'a'>`, `'a'` becomes `never`, and `'b'` and `'c'` are kept.
- `NonNullable<T>` is `T & {}`, so `getProp`'s return type in [§6](#6-keyof--a-more-useful-example), `T[U] & {}`, is `NonNullable<T[U]>`.
- `ReturnType` has a **constraint**, so a type that isn't a function is an **error**, instead of `never` like with `ReturnValueType`: `ReturnType<string>` → `error TS2344: Type 'string' does not satisfy the constraint '(...args: any) => any'.`

### The most common ones

With `type User = { name: string; age?: number; readonly id: string };` and the `add` function from [§14](#14-making-sense-of-the-infer-keyword):

| Utility type | What it does | Example → result |
|---|---|---|
| `Partial<T>` | all properties **optional** | `Partial<User>` → `{ name?: string; age?: number; readonly id?: string }` |
| `Required<T>` | all properties **required** | `Required<User>` → `{ name: string; age: number; readonly id: string }` |
| `Readonly<T>` | all properties **readonly** | `Readonly<User>` → `{ readonly name: string; readonly age?: number; readonly id: string }` |
| `Record<K, T>` | an object type with the keys `K` and values of type `T` | `Record<'admin' \| 'guest', string[]>` → `{ admin: string[]; guest: string[] }` |
| `Pick<T, K>` | **only** the properties `K` | `Pick<User, 'name' \| 'id'>` → `{ name: string; readonly id: string }` |
| `Omit<T, K>` | all properties **except** `K` | `Omit<User, 'id'>` → `{ name: string; age?: number }` |
| `Exclude<T, U>` | the members of the union `T` that **don't** fit `U` | `Exclude<'a' \| 'b' \| 'c', 'a'>` → `'b' \| 'c'` |
| `Extract<T, U>` | the members of the union `T` that **fit** `U` | `Extract<'a' \| 'b' \| 'c', 'a' \| 'z'>` → `'a'` |
| `NonNullable<T>` | removes `null` and `undefined` | `NonNullable<string \| null \| undefined>` → `string` |
| `Parameters<F>` | the parameter types of a function type, as a **tuple** | `Parameters<typeof add>` → `[a: number, b: number]` |
| `ReturnType<F>` | the **return type** of a function type | `ReturnType<typeof add>` → `number` |
| `Awaited<T>` | the type a **promise** resolves to | `Awaited<Promise<string>>` → `string` |
| `Uppercase<S>`, `Lowercase<S>`, `Capitalize<S>`, `Uncapitalize<S>` | change the **case** of string literal types | `Capitalize<'data'>` → `'Data'` |

The documentation also lists `ConstructorParameters`, `InstanceType`, `NoInfer`, `ThisParameterType`, `OmitThisParameter` and `ThisType`.

---

## 16. Cheat Sheet

| Feature | Syntax | Gives | Example |
|---|---|---|---|
| `typeof` (in a type) | `typeof value` | the type of a **value** | `typeof settings` → `{ difficulty: string; … }` |
| `keyof` | `keyof Type` | the **property names** of an object type, as a union | `keyof User` → `'name' \| 'age'` |
| Indexed access type | `Type['key']` | the type of **one property** | `AppUser['permissions']` |
| … on an array type | `ArrayType[number]` | the type of the **elements** | `Perms[number]`; `Names[number]` → `string` |
| Mapped type | `{ [Key in Keys]: Type }` | a new object type with **these keys** | `{ [Key in keyof T]: number }` |
| Template literal type | `` `${TypeA}-${TypeB}` `` | new string literal types: **all combinations** | `` `${keyof DataFile}Changed` `` → `'dataChanged' \| 'permissionsChanged'` |
| Conditional type | `T extends U ? X : Y` | `X` if `T` fits `U`, else `Y` | `T extends any[] ? T[number] : never` |
| `infer` | `infer Name`, in the condition | the type in that place, under a name | `T extends (...args: any[]) => infer RV ? RV : never` |
| Built-in utility types | `ReturnType<F>`, `Partial<T>`, … | ready-made helpers, built with these features | `ReturnType<typeof add>` → `number` |

```ts
// typeof IN A TYPE: the type of a VALUE (in an expression, it's JavaScript's typeof → a string at runtime)
let userName = 'Max';
type UserName = typeof userName;           // string (const userName = 'Max' → 'Max')

const settings = { difficulty: 'easy', minLevel: 10, didStart: false, players: ['John', 'Jane'] };
type Settings = typeof settings;           // { difficulty: string; minLevel: number; didStart: boolean; players: string[] }
function loadData(s: typeof settings) {}   // anywhere a type goes (parameter named settings → ❌ TS2502)

function sum(a: number, b: number) {
  return a + b;
}
type SumFn = typeof sum;                   // (a: number, b: number) => number
```

```ts
// keyof: the KEYS of an object TYPE, as a union of string literal types (TypeScript only)
type User = { name: string; age: number };
type UserKeys = keyof User;                // 'name' | 'age' (hover: keyof User)
// keyof user → ❌ TS2749 (a value) → keyof typeof user

function getProp<T extends object, U extends keyof T>(obj: T, key: U) {   // returns T[U] & {}
  const val = obj[key];
  if (val === undefined || val === null) {
    throw new Error('Accessing undefined or null value.');
  }
  return val;
}
const age = getProp({ name: 'Max', age: 35 }, 'age');   // number ('email' → ❌ TS2345)
```

```ts
// INDEXED ACCESS TYPES: square brackets on a TYPE (a dot → ❌ TS2713)
type AppUser = {
  name: string;
  age: number;
  permissions: { id: string; title: string; description: string }[];
};
type Perms = AppUser['permissions'];   // { id: string; title: string; description: string }[]
type Perm = Perms[number];             // { id: string; title: string; description: string }
type Names = string[];
type Name = Names[number];             // string
// AppUser['name' | 'age'] → string | number    AppUser[keyof AppUser] → the types of all properties
```

```ts
// MAPPED TYPES: the keys of another object type, with a new value type
type Operations = {
  add: (a: number, b: number) => number;
  subtract: (a: number, b: number) => number;
};
type Results<T> = {
  [Key in keyof T]?: number;   // ? → all optional         -? → all required
};                             // readonly [Key in …] → all readonly    -readonly [Key in …] → none
let mathResults: Results<Operations> = { add: 6 };   // the keys of Operations: add, subtract
// no modifier → ? and readonly are KEPT from T
// any union after in: { [Role in 'admin' | 'guest']: string[] } (= Record<'admin' | 'guest', string[]>)
```

```ts
// TEMPLATE LITERAL TYPES: backticks in a TYPE, ${} injects TYPES
type ReadPermissions = 'no-read' | 'read';
type WritePermissions = 'no-write' | 'write';
type FilePermissions = `${ReadPermissions}-${WritePermissions}`;
// 'no-read-no-write' | 'no-read-write' | 'read-no-write' | 'read-write' (all combinations)

type DataFile = { data: string; permissions: FilePermissions };
type DataFileEventNames = `${keyof DataFile}Changed`;   // 'dataChanged' | 'permissionsChanged'
type DataFileEvents = {
  [Key in DataFileEventNames]: () => void;              // a specific (non-generic) mapped type
};
// generic: `${string & keyof T}Changed` (`${keyof T}` → ❌ TS2322: keys can be symbols)
```

```ts
// CONDITIONAL TYPES: a ternary expression for types
type GetElementType<T> = T extends any[] ? T[number] : never;
type Example1 = GetElementType<string[]>;   // string
type Example2 = GetElementType<number>;     // never (constraint <T extends any[]> instead → ❌ TS2344)
// a union is checked per member: GetElementType<string[] | number> → string

type FullnamePerson = { firstName: string; lastName: string };
type FullnameOrNothing<T> = T extends FullnamePerson ? string : never;
function getFullname<T extends object>(person: T): FullnameOrNothing<T> {
  if ('firstName' in person && 'lastName' in person && person.firstName && person.lastName) {
    return `${person.firstName} ${person.lastName}` as FullnameOrNothing<T>;   // without as → ❌ TS2322
  }
  throw new Error('No first name and / or last name found.');
}
const name1 = getFullname({});                                              // never
const name2 = getFullname({ firstName: 'Max', lastName: 'Schwarzmüller' }); // string
```

```ts
// infer: name a type INSIDE the condition, use it after the ?
function add(a: number, b: number) {
  return a + b;
}
type AddFn = typeof add;
type ReturnValueType<T> = T extends (...args: any[]) => infer RV ? RV : never;
type AddFnReturnValueType = ReturnValueType<AddFn>;   // number

// BUILT-IN UTILITY TYPES: the same features, ready-made (check the docs before building your own)
type AddResult = ReturnType<typeof add>;   // number (ReturnType<string> → ❌ TS2344)
// Partial<T> = { [P in keyof T]?: T[P] }    Required (-?)    Readonly    Pick    Omit    Record
// Exclude    Extract    NonNullable    Parameters    Awaited    Uppercase/Lowercase/Capitalize/Uncapitalize
```

**Summary:** **deriving types** means building new types from what you already have, so you don't copy type definitions (and forget to update a copy). **`typeof`** in a type gets the type of a **value** (a `const` string gives a literal type), handy for complex objects and for functions you already defined; **`keyof`** gets the **keys** of an object type as a union of string literal types, and can link two generic placeholders together (`U extends keyof T`); **indexed access types** get the type of a property (`AppUser['permissions']`) or of the elements of an array (`Perms[number]`); **mapped types** (`[Key in keyof T]`) convert one object type into another, and add (`?`, `readonly`) or remove (`-?`, `-readonly`) modifiers; **template literal types** create new string literal types (all combinations of the injected unions); **conditional types** (`T extends U ? X : Y`) are ternary expressions for types; and **`infer`** extracts a type inside such a condition. These are niche features, mostly for libraries and utility types, and TypeScript's **built-in utility types** (`ReturnType`, `Partial`, `Pick`, `Omit`, …) are built with exactly these features: check the docs before building your own.
