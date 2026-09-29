# TS Section 02 — TypeScript Basics & Basic Types (Quick Revision)


**The section:** the core TypeScript features you need in **every** TypeScript project. How to **assign** types (`: type`) and when TypeScript **infers** them. The built-in types (`string`, `number`, `boolean`, `any`, `null`, `undefined`, `void`, `never`, `unknown`). How to build bigger types from them: **union types**, **arrays**, **tuples**, **object types**, `Record`, **enums**, **literal types**, **type aliases** and **function types**. And the tools for values that may be `null`: **type narrowing**, `!`, `?.`, `as`, optional `?` values and `??`.

---

## Table of Contents

1. [Setup: Running the Code with Node.js](#1-setup-running-the-code-with-nodejs)
2. [Type Assignment & Built-in Types](#2-type-assignment--built-in-types)
3. [Type Inference](#3-type-inference)
4. [Types for Function Parameters](#4-types-for-function-parameters)
5. [Flexible Types: `any` & Union Types](#5-flexible-types-any--union-types)
6. [Array Types & Tuples](#6-array-types--tuples)
7. [Object Types & Record](#7-object-types--record)
8. [Choices: Enums & Literal Types](#8-choices-enums--literal-types)
9. [Type Aliases (Custom Types)](#9-type-aliases-custom-types)
10. [Functions: Return Types, `void`, `never` & Function Types](#10-functions-return-types-void-never--function-types)
11. [`null`, `undefined` & Type Narrowing](#11-null-undefined--type-narrowing)
12. [Type Casting with `as`](#12-type-casting-with-as)
13. [The `unknown` Type](#13-the-unknown-type)
14. [Optional Parameters & Properties](#14-optional-parameters--properties)
15. [Nullish Coalescing](#15-nullish-coalescing)
16. [Cheat Sheet](#16-cheat-sheet)

---

## 1. Setup: Running the Code with Node.js

In this section we **don't build a website**. Building a UI and styling it has nothing to do with TypeScript. Instead:

1. write TypeScript code in simple `.ts` files,
2. compile them with `tsc`,
3. run the compiled `.js` file with **Node.js**.

What you learn here is the same no matter if you later use TypeScript with **Node.js**, **Bun** or in a **website**. The core features and syntax are always the same.

**Node.js** is a runtime that lets you run JavaScript code **right on your system** (with the `node` command) instead of needing a website. Install it from `nodejs.org` (all operating systems). When the instructor runs `node app.js`, that's Node.js executing the code.

```bash
tsc basics.ts      # → basics.js
node basics.js     # run the compiled JavaScript
```

- **Convention:** name files that contain TypeScript code `.ts`.
- A `.ts` file can contain plain JavaScript (`console.log('Hello world');`). It is still **treated as TypeScript**, and compiling it gives a `.js` file with exactly the same code (there was nothing TypeScript-specific in it).
- Instead of Node.js you could also load the `.js` file in an HTML file. Here we keep it simple.

> **Warning!** A `.ts` file with no `import`/`export` is a plain **script**, and all scripts share **one global scope**. Each file compiles fine alone, but compiled together (`tsc *.ts`) two files that use the same name clash. The section's files do this: `add` is in `basics.ts` and `functions.ts`, `type User` is in `choices.ts`, `functions.ts` and `optional.ts`, `let user` is in `arrays-objects.ts` and `functions.ts`:
> ```
> error TS2393: Duplicate function implementation.
> error TS2300: Duplicate identifier 'User'.
> error TS2451: Cannot redeclare block-scoped variable 'user'.
> ```
> So compile these files **one at a time** (`tsc basics.ts`).

---

## 2. Type Assignment & Built-in Types

### A variable without a type

```ts
let userName;
// ... some code (a more complex app) ...
userName = 'Max';
```

This works: no error in the IDE, no error when compiling. But it **doesn't take advantage of TypeScript**. VS Code shows **three dots** under `userName`. Hover over them and you get a hint: the variable **implicitly has an `any` type** (`any` is explained in [§5](#5-flexible-types-any--union-types)).

The problem: we didn't set an **explicit type**. If you have an **uninitialized variable**, you typically **do want to set a type**.

### Type assignment (type annotation)

Add a **colon** after the variable name, then the **name of the type** of value that may be stored there:

```ts
let userName: string;   // ← `: string` is TypeScript-only, NOT standard JavaScript
userName = 'Max';       // ✅
```

This `: type` feature is called a **type assignment** or a **type annotation**.

```ts
let userName: number;
userName = 'Max';   // ❌ Type 'string' is not assignable to type 'number'.
```

That's one of TypeScript's most powerful features: you can set types explicitly for **parameters** (Section 1) and for **variables**.

### Built-in types

`string`, `number` and `boolean` ship with TypeScript. More built-in types come later in this section.

| Type | Values |
|---|---|
| `string` | `'Max'`, `"hi"`, `` `text` `` |
| `number` | `38`, `-1`, `2.5` |
| `boolean` | `true` or `false` |

> **Warning!** Write the types **all lowercase**: `string`, not `String`. `String` gives no error, but the lowercase version is the correct one. `String` is the type of a *wrapper object*: `let s2: string = s;` with `s: String` gives `'string' is a primitive, but 'String' is a wrapper object. Prefer using 'string' when possible.`

When you compile, the type annotation is **removed** from the `.js` file, because it's a TypeScript-only feature:

```js
let userName;        // tsc 7 keeps `let` (the course video shows `var`,
userName = 'Max';    // from an older compiler default)
```

### Vanilla JavaScript has types, too!

**Value types are not TypeScript-specific.** JavaScript also knows that different values are of different types. The instructor's `vanilla-js-types.js`:

```js
let userName = 'Max';
console.log(typeof userName);   // 'string'
```

```bash
node vanilla-js-types.js   # → string
```

`typeof` is a **standard JavaScript operator** (that's why it works in a `.js` file). It looks at the value in a variable and **returns the type of that value** (as a string).

| JavaScript has | TypeScript adds |
|---|---|
| value types (`string`, `number`, …) | **explicit type assignments** (`: string`) |
| `typeof` to check a type **at runtime** | **enforcing** types |
| | type errors **while you write the code** |

---

## 3. Type Inference

```ts
let userAge = 38;     // no three dots here
userAge = '34';       // ❌ Type 'string' is not assignable to type 'number'.
```

There are no three dots under `userAge`, because TypeScript can **infer** (work out) the type **from the initial value**. Hover over `userAge` → `let userAge: number`.

- For `let userName;` TypeScript **can't** infer anything: from that single line, how would it know which type of value should be stored there?
- For `let userAge = 38;` TypeScript looks at the initial value and uses **its type as the type of the variable**.
- `'34'` looks like a number, but it's a **string** (it's wrapped in quotes).

You *could* still set the type yourself. The colon + type always goes **right after the variable name**:

```ts
let userAge: number = 38;   // works, but not necessary
```

> **Good practice:**
> - **No initial value** → set the type **explicitly** (`let userName: string;`).
> - **Initial value** → **rely on type inference**. Don't add unnecessary explicit types, unless you have a strong reason to **overwrite** the inferred type.

---

## 4. Types for Function Parameters

Functions are the other very common place for types. Set the type right after the parameter name, again with a colon:

```ts
function add(a: number, b = 5) {
  return a + b;
}

add(10);        // ✅ b is optional because it has a default value
add('10');      // ❌ Argument of type 'string' is not assignable to parameter of type 'number'.
add(10, 6);     // ✅ overrides the default value
add(10, '6');   // ❌ Argument of type 'string' is not assignable to parameter of type 'number'.
```

- `a: number` → explicit type assignment.
- `b = 5` → a **default value**. That's a **standard JavaScript** feature. What's TypeScript-specific is that it **infers** `b: number` from that default value.
- Because `b` has a default value, you can call `add` with **one** argument. But every argument you pass must be a number.

Types can also be used with classes and objects (later in the course), but **variables and functions** are the most common places.

---

## 5. Flexible Types: `any` & Union Types

Until now every variable had exactly **one** type. Sometimes you need more flexibility.

```ts
let age = 36;   // inferred: number
age = '37';     // ❌ Type 'string' is not assignable to type 'number'.
```

### The `any` type

If the inferred type is **not the type you want**, add an explicit type, even though TypeScript could infer one:

```ts
let age: any = 36;
age = '37';     // ✅
age = false;    // ✅
age = {};       // ✅
age = [];       // ✅ any really accepts ANY kind of value
```

`any` does what the name says: **it accepts any kind of value**. That **defeats the purpose of TypeScript**: the idea was to define which kinds of values may be used where, and with `any` you allow everything. You're **back to vanilla JavaScript**.

> **Good practice:** use `any` only as a **last resort**, if you really can't (or don't want to) be more specific.

### Union types

The better alternative: list **exactly** the types you accept, separated by the **pipe symbol** `|`:

```ts
let age: string | number = 36;   // ✅ number

age = '37';     // ✅ string
age = false;    // ❌ Type 'boolean' is not assignable to type 'string | number'.
age = {};       // ❌ Type '{}' is not assignable to type 'string | number'.
age = [];       // ❌ Type 'never[]' is not assignable to type 'string | number'.
                //    (ignore the "never" part for now)
```

You can add as many types as you need: `string | number | boolean`.

> **Good practice:** if you want only one kind of value, **be as specific as possible** (one type). If you need more flexibility, **union types** are the perfect solution, not `any`.

---

## 6. Array Types & Tuples

### Arrays (inferred)

```ts
let hobbies = ['Sports', 'Cooking'];
hobbies.push(10);   // ❌ Argument of type 'number' is not assignable to parameter of type 'string'.
```

TypeScript infers that `hobbies` is an **array of strings**: `string[]` = **type of the values inside** + `[]`.

An array type is a **combination of two types**: the main value is an **array**, and it's an array **of strings**. TypeScript understands this combination, so it won't let you push a number into it.

### Arrays (explicit)

With no initial value, set the type yourself:

```ts
let users: string[];               // an array full of strings

let users: (string | number)[];    // an array of strings OR numbers (usernames or IDs)

users = [1, 'Max'];      // ✅
users = [5, 1];          // ✅
users = ['Max', 'Anna']; // ✅
```

> **Warning!** The **parentheses** matter. `string | number[]` means "a string **OR** an array of numbers":
> ```ts
> let wrong: string | number[] = ['a'];
> // ❌ Type 'string[]' is not assignable to type 'string | number[]'.
> ```

Array types are just **enhancements of the standard types**: you say that you have an **array**, and you say **what's inside** it.

### Alternative syntax: `Array<...>` (a first look at generic types)

```ts
let users: Array<string | number>;   // same as (string | number)[] (no parentheses needed)
```

- `Array` followed by **angle brackets** `< >` is a **generic type**. More about generics later in the course (a cool but more advanced feature).
- A generic type is a **combination of multiple types**, which is exactly what an array type is.
- `(string | number)[]` is the more intuitive way, but you'll see `Array<...>` in some projects, so know that **both describe the same array type**.

### Tuples

`possibleResults` should store an array with **exactly two** values, like `[1, -1]`.

```ts
let possibleResults: number[];
possibleResults = [1, -1];       // ✅
possibleResults = [5, 10, 12];   // ✅ also allowed, but not what we want
```

You might think: "why would anyone do that? I control this code." But in a **bigger team**, not every colleague knows which structure should go into this variable. So be more clear:

```ts
let possibleResults: [number, number];   // ← a TUPLE: the types go INSIDE the []

possibleResults = [1, -1];       // ✅
possibleResults = [5, 10, 12];   // ❌ Type '[number, number, number]' is not assignable to type '[number, number]'.
                                 //      Source has 3 element(s) but target allows only 2.
```

**Tuple** = an array with a **fixed length** and **clearly defined types** for each position. The types can be different:

```ts
let pair: [number, string] = [1, 2];   // ❌ Type 'number' is not assignable to type 'string'.
```

Any numbers are still allowed in `[number, number]`, but at most two, and they must be numbers. That's already an improvement. [Literal types](#literal-types) make it even more precise (only `1` or `-1`).

> **Good practice:** use tuples for **fixed-length arrays** where you know which type each position has.

---

## 7. Object Types & Record

### Inferred object types

```ts
let user = { name: 'Max', age: 38 };
```

Hover over `user` and you see the **inferred object type** (a type, not a value):

```ts
let user: {
    name: string;
    age: number;
}
```

### Explicit object types

```ts
let user: {
  name: string;
  age: number | string;          // union types work in here too
  hobbies: string[];             // a nested array
  role: {                        // a nested object
    description: string;
    id: number;
  };
} = {
  name: 'Max',
  age: 38,
  hobbies: ['Sports', 'Cooking'],
  role: {
    description: 'admin',
    id: 5,
  },
};
```

This **looks** like an object value, but it's on the **left side of `=`**, after the **colon** after the variable name. So it's **not a value, it's an object type definition**. It's almost like writing an object in code, just with **types** instead of values.

You can use **any types you already know** inside it: unions, arrays, nested objects… You can write quite complex type definitions this way.

If the value doesn't match, you get an error. With the type above and only `{ name: 'Max', age: 38 }`:

```
error TS2739: Type '{ name: string; age: number; }' is missing the following properties
from type '{ name: string; age: string | number; hobbies: string[]; role: { description: string; id: number; }; }': hobbies, role
```

- `hobbies` and `role` are **required** (every property in the type is).
- The IDE gives you **autocompletion** based on the type (it knows a `hobbies` property is expected).
- TypeScript checks **all the way down**, even the most deeply nested properties: `hobbies: ['Sports', 10]` → error, because `hobbies` must be an array of strings.

### Tricky: the `{}` type means "must not be null"

```ts
let val: {} = 'some text';   // ✅ works!?
```

When used as a **type**, `{}` does **not** mean "empty object". It means **any value that is not `null` or `undefined`**:

```ts
val = null;        // ❌ Type 'null' is not assignable to type '{}'.
val = undefined;   // ❌ Type 'undefined' is not assignable to type '{}'.
val = false;       // ✅
val = 0;           // ✅
val = '';          // ✅
val = { a: 1 };    // ✅
```

As a **value** it's an empty object, as usual. That's the JavaScript world, nothing to do with TypeScript:

```ts
const someObj = {};   // a value → an empty object
```

So this syntax isn't really related to object types. It's here because it **looks** like one.

### Flexible objects with `Record`

You want `data` to hold an object, but **you don't know yet which keys** (property names) it will have. `{}` doesn't work: it also accepts strings, numbers, …

```ts
let data: Record<string, number | string>;
//               ^^^^^^  ^^^^^^^^^^^^^^^
//             key type  type of the values stored under those keys

data = {};                                       // ✅ empty object
data = { entry1: 1, entry2: 'some string' };     // ✅
data = 'text';          // ❌ Type 'string' is not assignable to type 'Record<string, string | number>'.
data = { entry1: true };// ❌ Type 'boolean' is not assignable to type 'string | number'.
```

- `Record` is **built into** TypeScript. It forces the value to be an **object**, but a **flexible** one: "an object full of records" (entries, key-value pairs).
- `Record` is a **generic type** (recognized by the **angle brackets**): a type that works together with other types and needs **extra type information** to work.
- **Valid key types in JavaScript:** `string` (`{ name: 'Max' }`: the key `name` is a string, you could even write `'name'` with quotes), `number` (`{ 0: 30 }`), and `symbol` (ignore it here).

> **Good practice:** use `Record<KeyType, ValueType>` for objects where you **don't know the key-value pairs in advance**, or where you **add/remove them dynamically**.

> **Related:** `let data: object;` (lowercase `object`) accepts any **non-primitive** value: `{ name: 'Max' }` ✅ and `[1]` ✅, but `'x'` ❌ `Type 'string' is not assignable to type 'object'.` Unlike `Record`, it says nothing about the keys and values.

---

## 8. Choices: Enums & Literal Types

Sometimes a variable should only accept a **fixed set of values** (choices). Example: a user role could be admin, editor, reader, guest…

```ts
let userRole = 0;   // 0 = admin, 1 = guest, ...
```

Two problems:

1. `userRole` accepts **any** number, not just the ones you mean.
2. `0` doesn't tell a reader anything. Without the comment it's unclear what `0` means and which values are allowed.

### Enums

`enum` is a **TypeScript-only** feature (not part of vanilla JavaScript):

```ts
enum Role {
  Admin,
  Editor,
  Guest,
}
```

- `enum` keyword + any name you choose + `{ }` with the options, separated by commas.
- One line (`enum Role { Admin, Editor, Guest }`) also works, but multiple lines are more readable.
- Think of an enum as a **type that only allows certain options**, a custom type you created.

Use it as a **type**, and to **grab one of the allowed values** (`Role.` + IDE suggestions):

```ts
let userRole: Role = Role.Admin;
// ... the user gets locked out ...
userRole = Role.Guest;

userRole = 0;         // ✅ (why? see below)
userRole = 5;         // ❌ Type '5' is not assignable to type 'Role'.
userRole = 'admin';   // ❌ Type '"admin"' is not assignable to type 'Role'.
```

**What it compiles to:** enums don't exist in JavaScript, so TypeScript builds a **workaround**, an object:

```js
var Role;
(function (Role) {
    Role[Role["Admin"] = 0] = "Admin";
    Role[Role["Editor"] = 1] = "Editor";
    Role[Role["Guest"] = 2] = "Guest";
})(Role || (Role = {}));
let userRole = Role.Admin;
```

Under the hood each option is a **number**: the first gets `0`, the second `1`, the third `2`… So `Role.Admin` is just `0` and `Role.Guest` is `2`. That's why `userRole = 0` is allowed. (The object also maps back: `Role[0]` is `'Admin'`.)

**Changing the numbers:** give the first option a value and counting starts there:

```ts
enum Role { Admin = 1, Editor, Guest }   // Admin = 1, Editor = 2, Guest = 3

let r: Role = 0;   // ❌ Type '0' is not assignable to type 'Role'. (no option maps to 0 anymore)
```

**String values:** allowed, but then you must give **every** option a string. TypeScript can count up numbers, but it can't guess what comes after a string:

```ts
enum Role { Admin = 'ADMIN', Editor, Guest = 'GUEST' }
//                           ^^^^^^ ❌ Enum member must have initializer.
```

### Literal types

The alternative to enums, **arguably more popular**. Some code bases use enums, some developers avoid them. It comes down to **personal preference**.

A **literal type** = a **very specific value used as a type**:

```ts
let userRole: 'admin' = 'admin';
userRole = 'guest';   // ❌ Type '"guest"' is not assignable to type '"admin"'.
```

`'admin'` looks like a string value, and it **would be** on the right side of `=`. But after the colon (on a variable, a parameter, anywhere) it's a **type**: the only allowed value is this exact string.

One allowed value gives no flexibility. It gets useful **combined with a union type**:

```ts
let userRole: 'admin' | 'editor' | 'guest' = 'admin';
// ...
userRole = 'guest';   // ✅ + the IDE autocompletes the options
userRole = 'Guest';   // ❌ Type '"Guest"' is not assignable to type ... Did you mean '"guest"'?
```

A very elegant way to define **options** for a variable or parameter. Enums and literal types solve many of the same problems.

**Not just strings, numbers too.** Now the tuple from [§6](#tuples) can accept only `1` or `-1`:

```ts
let possibleResults: [1 | -1, 1 | -1];

possibleResults = [1, -1];   // ✅
possibleResults = [5, -1];   // ❌ Type '5' is not assignable to type '-1 | 1'.
```

> **Good practice:** literal types are usually used **with union types**, so you don't enforce one value but give the developer **multiple options**.

> **Warning!** A value written in a type is a literal type. `age: 30;` in an object type allows **only the number `30`**. For "any number", write `age: number;`.

---

## 9. Type Aliases (Custom Types)

Unions of literal types can get **long**, which is a problem when you need the **same type in several places**:

```ts
let userRole: 'admin' | 'editor' | 'guest' = 'admin';

function access(role: 'admin' | 'editor' | 'guest') {   // copy-pasted
  // ...
}
```

If you change an option or add a fourth one (`'reader'`), you must change **every copy**. It's easy to forget one (subtle bugs), and it's unnecessary work.

### The `type` keyword

```ts
type Role = 'admin' | 'editor' | 'guest' | 'reader';

let userRole: Role = 'admin';

function access(role: Role) {
  // ...
}
```

- `type` is a **TypeScript keyword** (not JavaScript), like `enum`.
- It creates a **type alias**, a **custom type**: a **type definition stored under your own name**.
- Even though it's on the **right side of `=`**, it's still a type definition, because of the `type` keyword.
- **Define it once, reuse it everywhere.** Especially useful for union types.
- You *could* also do `type MyNumber = number;`, but that doesn't make much sense.

### Object type aliases

Object types can also get quite complex, so store them under a name too:

```ts
type User = {
  name: string;
  age: number;
  role: Role;              // a type alias can use another type alias
  permissions: string[];
};
```

Now use `User` everywhere you need this object type. You'll use this feature **a lot**.

---

## 10. Functions: Return Types, `void`, `never` & Function Types

### Parameter types (reminder)

You should set types on parameters **unless** they have a default value to infer from. Otherwise they are of type `any`, which is rarely what you want. (With tsc 7 and no config it's even an error: `Parameter 'msg' implicitly has an 'any' type.`)

### Return value types

The type after the **parameter list** (after `)`, before `{`) is the **return value type**:

```ts
function add(a: number, b: number): number {
//                                ^^^^^^^^ return value type
  return a + b;
}
```

```ts
function add(a: number, b: number): string {
  return a + b;   // ❌ Type 'number' is not assignable to type 'string'.
}
```

For many functions you **don't need it**: TypeScript sees what you return and **infers** it. Hover over the function to see its complete inferred type (parameters + return type):

```ts
function add(a: number, b: number): number
```

You'll still see it in some projects, and sometimes you **do** need it (the `never` example below). In most cases you can leave it out.

### The `void` type

```ts
function log(message: string) {
  console.log(message);
}
// hover → function log(message: string): void
```

The function has **no `return` statement**, so its return type is **`void`** = "this function returns **nothing**" (maybe you know it from other languages). It's inferred, so you usually don't write it.

`void` is only used for **function return values**. You don't use it as the type of a variable or parameter. `let bad: void = 5;` → `Type 'number' is not assignable to type 'void'.`

### The `never` type

A utility function that logs an error message and then throws:

```ts
function logAndThrow(errorMessage: string): never {
  console.log(errorMessage);
  throw new Error(errorMessage);   // `new Error()` is plain JavaScript
}
```

- TypeScript **infers `void`** here (still true in tsc 7). You can **override** it with `never`, which is more specific.
- `never` = this function **never completes**. It doesn't return anything because it **never returns**: it throws an error, which may crash your program if nobody catches it.
- `log` **finishes**, then returns nothing → `void`. `logAndThrow` **never finishes** → `never`.

Setting `never` makes sure you never accidentally use the function where a value is expected:

```ts
const result = logAndThrow('Oops');   // result is inferred as `never`
result.length;   // ❌ Property 'length' does not exist on type 'never'.
```

The difference is a bit "philosophical" and often doesn't matter. But you'll see `never` in other projects, and now you know what it means.

> **Note:** an **arrow function** that only throws, `const f = (m: string) => { throw new Error(m); };`, is inferred as `never` right away. Only the `function` declaration gets `void`.

### Function types

In JavaScript **functions are values**: you can store them in variables and pass them to other functions (callbacks, a common pattern):

```ts
function performJob(cb) {
  // ... do something (e.g. send an HTTP request) ...
  cb();   // when done, call the callback to trigger the next process
}
```

How do we type `cb`?

- The built-in **`Function`** type says "this is a function" (so calling `cb()` is OK), but it's **not very specific**.
- Better: define the **exact function type**:

```ts
function performJob(cb: (msg: string) => void) {
//                      ^^^^^^^^^^^^^^^^^^^^^ a FUNCTION TYPE
  // ...
  cb('Job done!');   // must be called with one string now
}
```

| Part | Meaning |
|---|---|
| `(msg: string)` | left of the arrow: the **parameters** the function must accept |
| `=>` | the arrow |
| `void` | right of the arrow: the **return type** of the function |

It **looks like an arrow function**, but it's **not**. We're after a colon, where we'd write `number` or `string`, so we're in the **type** world. Compare with a real arrow function (a **value**, regular JavaScript syntax):

```ts
const logMsg = (msg: string) => {
  console.log(msg);
};
```

Both `log` and `logMsg` fit that function type (one `string` parameter, return nothing):

```ts
performJob(log);      // ✅
performJob(logMsg);   // ✅
```

- The **parameter names don't have to match** (`message`, `msg` or `m`). TypeScript doesn't care about the name. Still, pick a **descriptive** name, to help developers who use `performJob` understand what the callback gets.
- What matters is that the function you pass can take that **one parameter of type `string`**.

> **Note:** a function with **fewer** parameters is also accepted, `performJob(() => {})` ✅, because it can simply ignore the argument. A function that **needs more** parameters is rejected:
> ```
> performJob((a: number, b: number) => a + b);
> ❌ Argument of type '(a: number, b: number) => number' is not assignable to parameter of type '(msg: string) => void'.
>      Target signature provides too few arguments. Expected 2 or more, but got 1.
> ```

### Function types for methods

Function types also describe **methods** in object types:

```ts
type User = {
  name: string;
  age: number;
  greet: () => string;   // a property that holds a FUNCTION (no parameters, returns a string)
};

let user: User = {
  name: 'Max',
  age: 39,
  greet() {                        // method syntax (a function VALUE)
    console.log('Hello there!');
    return this.name;              // must return a string
  },
};

user.greet();
```

- The method could also take parameters (`greet: (msg: string) => void`) or return anything else: an object, another function…
- You can write `greet` with **method syntax** (above) or as an **arrow function**. If you need `this`, use method syntax (arrow functions have no own `this`).
- If `greet` returns nothing: `❌ Type '() => void' is not assignable to type '() => string'.`

---

## 11. `null`, `undefined` & Type Narrowing

### The `null` and `undefined` types

```ts
let a: null;
a = null;   // ✅ and nothing else
```

Alone this isn't helpful. **In a union type** it is: the variable holds some other value, but **might also hold `null`**. Useful when you want to **clear/reset** a variable:

```ts
let a: null | string;
a = 'Hi!';
// ...
a = null;        // ✅ clear it

let b: string = 'Hi!';
b = null;        // ❌ Type 'null' is not assignable to type 'string'.
```

`undefined` is a **different** type:

```ts
let a: null | string;
a = undefined;   // ❌ Type 'undefined' is not assignable to type 'string | null'.

let c: string | undefined;   // now undefined works, but null doesn't
```

`null` and `undefined` are **regular JavaScript values** (and they're different in JavaScript). TypeScript just gives you **types** for them.

### Inferred `null`: the form example

`index.html` has a form with an `<input type="text" id="user-name">`, a button, and `<script src="form.js" defer></script>`. We write `form.ts` and compile it to `form.js`.

```ts
const inputEl = document.getElementById('user-name');
console.log(inputEl.value);
// ❌ 'inputEl' is possibly 'null'.
// ❌ Property 'value' does not exist on type 'HTMLElement'.   ← see §12
```

Hover over `inputEl`: its inferred type is **`HTMLElement | null`** (`HTMLElement` is a type that ships with TypeScript).

That makes sense: `getElementById` reaches out to the DOM and fetches an element. If **no element has that id**, it doesn't throw an error, it **returns `null`**. So TypeScript infers a union type, and you must deal with the `null` case.

### Type narrowing with `if`

```ts
const inputEl = document.getElementById('user-name');

if (!inputEl) {                          // null is falsy
  throw new Error('Element not found!');
}

// here inputEl is `HTMLElement` (no longer null)
```

TypeScript understands your **whole code**: after this `if`, `inputEl` **can't be `null`** (otherwise we'd never get past the check). It **narrowed** the type from `HTMLElement | null` down to `HTMLElement`. That's **type narrowing**. More advanced narrowing comes later in the course.

### The `!` operator: "this is not null"

If you **know for sure** the element exists, the `if` check can be redundant and annoying (e.g. when quickly prototyping). Add `!` **after the code that could produce `null`**:

```ts
const inputEl = document.getElementById('user-name')!;   // inferred: HTMLElement
```

- `!` here is a **TypeScript feature**. It tells TypeScript that this code **won't yield `null`** in this case.
- You can also put it where you **use** the value (`inputEl!.value`). Both work, but it's typically used where you **get** the value.

> **Warning!** `!` is **dangerous**. You silence TypeScript (you disable parts of it). If you're wrong and it **is** `null`, TypeScript doesn't complain, but you get a **runtime error** when you access a property on `null`.

### The `?.` operator (optional chaining)

Put `?` where you **use** the possibly-`null` value:

```ts
console.log(inputEl?.value);
```

- This is **standard JavaScript** now (it used to be TypeScript-only).
- It's an **inline check**: only if `inputEl` is **not `null`** (or `undefined`) does it go on and access `.value`. Otherwise it stops and gives `undefined`. No runtime error.
- A quick, elegant way to get rid of the `if`. **Downside:** there's **no fallback code** for the `null` case. With the `if` you could throw an error or do anything else.

When compiled, the `!` is removed (TypeScript-only), but `?.` stays (it's JavaScript).

---

## 12. Type Casting with `as`

After the `null` fix, one error is left:

```
❌ Property 'value' does not exist on type 'HTMLElement'.
```

`getElementById` only knows it returns **some** HTML element (or `null`), not **which kind**. `value` exists on **input** elements, but not on a paragraph or many other elements. `HTMLElement` is the **most generic** type for all HTML elements, so element-specific properties aren't in it.

We know it's an **input** element, but we have to tell TypeScript. That's **type casting** (also called a **type assertion**): convincing TypeScript that something inferred as one type is **actually another type**.

```ts
const inputEl = document.getElementById('user-name') as HTMLInputElement;
console.log(inputEl.value);   // ✅
```

- `as` is a **TypeScript-specific** operator here. After `as` you write the type.
- `HTMLInputElement` is built into TypeScript. Type `HTML` and open autocompletion: TypeScript ships **many built-in HTML types**, so you don't have to define them yourself.
- `as HTMLInputElement` overwrites **both** types (`HTMLElement` **and** `null`), so the `null` case is gone too.

If you're **not sure** the element exists, keep `null` in a union type and use `?.`:

```ts
const inputEl = document.getElementById('user-name') as HTMLInputElement | null;

// if (!inputEl) {
//   throw new Error('Element not found!');
// }

console.log(inputEl?.value);
```

> **Warning!** Like `!`, be careful. Every time you overwrite the inferred type, **you take responsibility** that the value really has that type. If it turns out to be some other HTML element, TypeScript won't complain, but you can get **runtime errors** or nasty bugs. Still, it's a **commonly used and very important** feature.

> **Note:** `as` doesn't change the value at runtime: it's **removed** when compiling. It also won't accept a completely unrelated type: `5 as string` → `❌ Conversion of type 'number' to type 'string' may be a mistake because neither type sufficiently overlaps with the other.`

---

## 13. The `unknown` Type

A `process` function gets a value from a database, a backend/API, a file… You **don't know in advance** what it will look like.

- A **union type** of all possible types would be a good solution, but you might not even know the possible types.
- **`any`** would work, but then anything is allowed with no restrictions.
- **`unknown`** is a bit like `any`… but it isn't.

```ts
function process(val: any) {
  val.log();   // no error: any allows anything → runtime error if val has no log method
}

function process(val: unknown) {
  val.log();   // ❌ 'val' is of type 'unknown'.
}
```

**`unknown` forces you to add checks** before you use the value:

```ts
function process(val: unknown) {
  if (
    typeof val === 'object' &&       // typeof: a JavaScript operator (runtime check)
    !!val &&                         // truthy → not null (typeof null is also 'object')
    'log' in val &&                  // `in`: standard JavaScript
    typeof val.log === 'function'
  ) {
    val.log();   // ✅ safe
  }
}
```

- Everything in this `if` is **standard JavaScript**. It's a complex check, and you could check in other ways. The point: `unknown` **makes you** check.
- This code can't crash: `val.log()` only runs if `val` is an object, is not `null`, has a `log` property, and that property is a function. With `any`, none of this is required, so you can get a runtime error.
- This is **type narrowing** again: TypeScript looks at the code to narrow `val` down to "an object with a `log` method" inside the `if`.

> **Good practice:** use `unknown` (not `any`) when you **don't know** which kind of value you'll get, e.g. very generic code or **library code** where you don't know how it will be used. More advanced, but commonly used.

---

## 14. Optional Parameters & Properties

### Optional parameters

```ts
function generateError(msg?: string) {
  throw new Error(msg);
}

generateError();                      // ✅ no argument
generateError('An error occurred!');  // ✅
generateError(5);                     // ❌ Argument of type 'number' is not assignable to parameter of type 'string'.
```

Add a **`?` right after the parameter name**, before the colon and the type. It **may** be passed, but doesn't have to be. If you pass it, it must have the right type. (Inside the function, `msg` is `string | undefined`.)

### Optional properties

Same `?` in object types:

```ts
type User = {
  name: string;
  age: number;
  role?: 'admin' | 'guest';   // may be there, doesn't have to be
};

let u: User = { name: 'Max', age: 38 };   // ✅ no role
```

Many programs need to work with values that **might not exist**. This is how you define them in TypeScript.

---

## 15. Nullish Coalescing

`??` (the **nullish coalescing** operator, "double question mark") is **not TypeScript-specific**: modern JavaScript supports it. It's often overlooked, so it's covered here.

The example: `input` is user input. It can be:

| `input` | Meaning | Did the user provide input? |
|---|---|---|
| `null` | the user did not submit data at all | no → `didProvideInput` should be `false` |
| `''` | the user submitted an empty field | **yes** (it's just empty) |
| `'Max'` | a string with characters | yes |

### The problem with `||`

```ts
let input = '';
const didProvideInput = input || false;   // → false ❌ (we wanted '')
```

The JavaScript trick `a || fallback` checks if the left side is **falsy** (not just `false`). Falsy = `false`, `null`, `undefined`, `0`, `''`. An empty string is falsy, so `||` uses the right side → `false`.

What TypeScript sees:

- `let input = null;` (hardcoded) → `didProvideInput` has the type **`false`**. TypeScript knows it always gives `false`.
- `let input = '';` → type **`string | false`**. TypeScript can't look into the string, but **we** know the value will be `false`.

### The fix: `??`

```ts
let input = '';
const didProvideInput = input ?? false;   // → '' ✅   (type: string)
```

`??` **only checks for `null` or `undefined`**, not for falsy values:

- left side is `null` / `undefined` → use the **right side** (the fallback),
- anything else (even `''`, `0`, `false`) → **keep the left side**.

You can prove it in the **browser developer tools** (it's plain JavaScript):

```js
let input = '';
console.log(input ?? false);   // ''     (an empty string, the value was kept)
console.log(input || false);   // false
```

(The `undefined` the console prints after that is something else: the result of the statement, not the output of `console.log`.)

| Operator | Uses the fallback when the left side is… |
|---|---|
| `a \|\| b` | **falsy**: `false`, `null`, `undefined`, `0`, `''` |
| `a ?? b` | **`null` or `undefined` only** |

---

## 16. Cheat Sheet

```ts
// TYPE ASSIGNMENT (annotation): colon + type, right after the name. TypeScript-only, removed on compile
let userName: string;              // no initial value → set the type
let userAge = 38;                  // initial value → INFERRED: number (don't add the type)
userAge = '34';                    // ❌ Type 'string' is not assignable to type 'number'.
// built-in: string, number, boolean (always lowercase, not String)
// JS already has types (typeof userName → 'string'); TS adds explicit types + errors while coding

// PARAMETERS
function add(a: number, b = 5) { return a + b; }   // b inferred number (default value = JS)
add(10); add(10, 6);               // ✅   add('10') ❌

// FLEXIBLE TYPES
let x: any;                        // anything goes → back to vanilla JS, last resort only
let age: string | number = 36;     // UNION type: only these types

// ARRAYS & TUPLES
let hobbies = ['Sports', 'Cooking'];       // string[]
let users: (string | number)[];            // parentheses! (string | number[] = string OR number[])
let users2: Array<string | number>;        // same, generic syntax
let pair: [number, number];                // TUPLE: fixed length, fixed type per position

// OBJECTS
let user: { name: string; age: number; hobbies: string[]; role: { id: number } };
let val: {} = 'text';                      // {} = any value except null/undefined (NOT "empty object")
let data: Record<string, number | string>; // an object with unknown keys: Record<KeyType, ValueType>

// CHOICES
enum Role { Admin, Editor, Guest }         // TS-only; compiles to an object: Admin=0, Editor=1, Guest=2
let r: Role = Role.Admin;                  // 0 also allowed; { Admin = 1, ... } starts at 1
let role: 'admin' | 'editor' | 'guest';    // LITERAL types + union (more popular than enums)
let results: [1 | -1, 1 | -1];             // literal types work with numbers too

// TYPE ALIASES: define once, reuse everywhere (the `type` keyword is TS-only)
type RoleT = 'admin' | 'editor' | 'guest' | 'reader';
type User = { name: string; age: number; role: RoleT; permissions: string[] };

// FUNCTIONS
function add2(a: number, b: number): number { return a + b; }  // return type (usually inferred)
function log(message: string) { console.log(message); }       // returns nothing → void
function fail(msg: string): never { throw new Error(msg); }    // never completes → never (inferred: void)
function performJob(cb: (msg: string) => void) { cb('Job done!'); }  // FUNCTION TYPE
type Greeter = { greet: () => string };                        // method in an object type
// let v: void → ❌ void is only for return types

// NULL & UNDEFINED
let a: string | null;              // can be cleared with null
let b: string | undefined;         // undefined ≠ null
const el = document.getElementById('user-name');               // HTMLElement | null
if (!el) { throw new Error('Element not found!'); }            // NARROWING → HTMLElement after this
const el2 = document.getElementById('user-name')!;             // ! = "not null" (TS-only, dangerous)
el?.textContent;                                               // ?. = only if not null/undefined (JS)
const inp = document.getElementById('user-name') as HTMLInputElement | null;  // CASTING (TS-only)
inp?.value;                                                    // ✅ value exists on HTMLInputElement

// UNKNOWN: like any, but you must check before using it
function process(v: unknown) {
  if (typeof v === 'object' && !!v && 'log' in v && typeof v.log === 'function') { v.log(); }
}

// OPTIONAL: ? right after the name, before the colon
function generateError(msg?: string) { throw new Error(msg); }  // msg: string | undefined
type U = { name: string; role?: 'admin' | 'guest' };

// ?? only falls back on null/undefined, || falls back on ANY falsy value (false, null, undefined, 0, '')
'' ?? false;   // ''
'' || false;   // false
```

```bash
tsc basics.ts && node basics.js     # compile, then run the JS with Node.js
```

**Summary:** set a type with `: type` when a variable has no initial value, and let TypeScript **infer** it when it does. Build precise types with unions (`|`), arrays (`string[]` / `Array<>`), tuples, object types, `Record`, literal types and `type` aliases, and prefer them over `any`. Type functions with parameter, return (`void`, `never`) and function types. Handle possible `null` values with an `if` check (narrowing), `?.`, or carefully with `!` and `as`. Use `unknown` for values you can't predict, `?` for optional values, and `??` when only `null`/`undefined` should trigger a fallback.
