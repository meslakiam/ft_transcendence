# TS Section 05 — Next-generation JavaScript & TypeScript (Quick Revision)


**The section:** an **optional** section, more about **JavaScript** than TypeScript: the modern (**ES6** and newer, "next-gen") syntax the rest of the course builds on. **`let`** and **`const`** (**block scope** instead of `var`), **arrow functions** and their short forms, **default parameters**, the **spread operator** for arrays and objects, **rest parameters**, and **array & object destructuring**. Along the way you see how TypeScript works with this syntax: it reports mistakes **while you write** the code, some of the syntax needs a **type in the right place** (a function type for a short arrow function, `number[]` or a tuple for a rest parameter), and it can **compile modern syntax down to older JavaScript** (`target`), so the code also runs in old browsers.

---

## Table of Contents

1. [About This Section & the Starting Project](#1-about-this-section--the-starting-project)
2. [`let` & `const`](#2-let--const)
3. [Arrow Functions](#3-arrow-functions)
4. [Default Function Parameters](#4-default-function-parameters)
5. [The Spread Operator](#5-the-spread-operator)
6. [Rest Parameters](#6-rest-parameters)
7. [Array & Object Destructuring](#7-array--object-destructuring)
8. [How the Code Gets Compiled (ES6 vs ES5)](#8-how-the-code-gets-compiled-es6-vs-es5)
9. [Cheat Sheet](#9-cheat-sheet)

---

## 1. About This Section & the Starting Project

This section is **optional**: skip it, or only watch the lectures that sound interesting. It's **not so much about TypeScript**, but about **modern JavaScript** syntax: `let`, `const`, arrow functions, rest parameters, the spread operator, … so that everyone has the **same knowledge base** for the rest of the course. Some of this syntax was already used in earlier sections; if it wasn't clear there, this section is for you.

- **"Next-gen JavaScript"** = **ES6 (ES2015) or more recent**. "Modern" is a flexible term: this syntax has been around for years and **all modern browsers** support it. (The lectures were recorded years ago, but the syntax hasn't changed.)
- Sometimes you develop for a platform or browser that **doesn't** support all these features. That mostly means **Internet Explorer**: not many people still target it, but some internal systems or specific applications might need to.
- **TypeScript helps there:** it can convert modern JavaScript code to **older JavaScript** code that runs in older browsers too ([§8](#8-how-the-code-gets-compiled-es6-vs-es5)).

The **ECMAScript 6 compatibility table** (`https://compat-table.github.io/compat-table/es6/`) gives a good overview of these features: which **browsers** support them, and whether **TypeScript** can compile them.

### The starting project

The starting project is attached to the section (course repo: `attachments/05-modernjs/starting-project/`; the finished code is in `code/05-modernjs/`):

```
starting-project/
├── src/
│   └── app.ts          ← the code goes here
├── index.html          ← loads dist/app.js
├── package.json        ← lite-server
└── tsconfig.json
```

- **`npm install`** installs the dependencies (you can ignore the warnings). The one dependency is **`lite-server`**, a basic server that serves `index.html` (`npm start`). The page itself isn't really used in this section: the output is checked in the browser's **console** (developer tools).
- Compile with **`tsc`**, or run **`tsc -w`** (watch mode) to recompile `dist/app.js` every time `app.ts` changes. VS Code shows the errors in the `.ts` file anyway, so you could also not compile at all.

The `tsconfig.json` is pretty standard. The options it turns on:

```jsonc
{
  "compilerOptions": {
    "target": "es6",
    "module": "commonjs",
    "lib": ["dom", "es6", "dom.iterable", "scripthost"],
    "sourceMap": true,
    "outDir": "./dist",
    "rootDir": "./src",
    "removeComments": true,
    "noEmitOnError": true,
    "strict": true,
    "noUnusedLocals": true,
    "noUnusedParameters": true,
    "noImplicitReturns": true,
    "esModuleInterop": true
  },
  "exclude": ["node_modules"]   // the default anyway
}
```

- The important parts: `target` is **at least `es6`**, the first JavaScript version with this section's syntax (`let`/`const`, arrow functions, destructuring, …), and **`strict`** is `true`.
- Most options are explained in Section 3. New here:

| Option | What it does |
|---|---|
| `noImplicitReturns` | if a function returns a value on one path, **every** path must return one (`error TS7030: Not all code paths return a value.`) |
| `"scripthost"` in `lib` | types for the old **Windows Script Host**; browser code doesn't need them |
| `exclude` (top level) | folders and files that `tsc` skips when it collects the files to compile (`node_modules` is skipped by default) |

---

## 2. `let` & `const`

One of the most important and most used additions of next-gen JavaScript: **`let`** and **`const`** define **variables** and **constants**.

### `const`: the value can't be changed

```ts
const userName = 'Max';
userName = 'Maximilian';   // ❌ even though it's the correct type
```

```
error TS2588: Cannot assign to 'userName' because it is a constant.
```

This error comes from **TypeScript**, while you **write** the code. In vanilla JavaScript you'd only get an error from the **browser** when the code **runs** (`TypeError: Assignment to constant variable.`). That's the idea behind TypeScript: you can fix the code **earlier**, before testing it in the console.

### `let`: the value can be changed

```ts
let age = 30;
age = 29;   // ✅
```

`let` is similar to **`var`**. `var` still exists, because JavaScript doesn't suddenly take features away (older scripts would break), but **you shouldn't use `var` anymore**. `const` clearly adds something new (constants). So why a new keyword `let`, instead of sticking to `var`? Because of the **scope**: where the variable is available.

### `var`: only global & function scope

- A variable defined **outside** of functions is **global**: available everywhere in your script.
- A variable defined **inside** a function is only available **in that function**.

```ts
function add(a: number, b: number) {
  var result;
  result = a + b;
  return result;
}

console.log(result);   // ❌ error TS2304: Cannot find name 'result'.
```

(The function could be shorter; it's written like this to show what `var` does.)

Define `result` **outside** the function, and everything works: it's global now. You can also use it **inside** the function, because code can always access variables of a **higher** scope (a function can use its own variables and the global ones).

```ts
var result;

function add(a: number, b: number) {
  result = a + b;
  return result;
}

console.log(result);   // ✅
```

In these two cases `let` behaves the same: inside a function it's only available there, outside of functions it's available everywhere.

### The difference: block scope

With `var`, an `if` statement does **not** create a scope:

```ts
if (age > 20) {
  var isOld = true;
}

console.log(isOld);
```

- **TypeScript** complains, because it's not good code (if the condition is false, `isOld` never gets a value):
  ```
  error TS2454: Variable 'isOld' is used before being assigned.
  ```
- But technically it **works in JavaScript**: paste the code into the browser's console and it prints `true`. `isOld` is registered **globally**, not just inside the `if`: with `var`, JavaScript knows **no other scopes** than functions and global.

`let` and `const` introduced **block scope**: a variable or constant is available in the **block** where you define it, and in any **lower** (nested) blocks.

```ts
if (age > 20) {
  let isOld = true;
}

console.log(isOld);   // ❌ error TS2304: Cannot find name 'isOld'.
                      //    browser: ReferenceError: isOld is not defined
```

A **block** is a snippet surrounded by **curly braces**: an `if` statement, a `for` loop, a function, or even just curly braces on their own:

```ts
{
  let insideBlock = true;   // only available inside these braces
}
```

| | `var` | `let` | `const` |
|---|---|---|---|
| Can get a new value | ✅ | ✅ | ❌ |
| Scope | function or global | block | block |
| Used after the `if` block it's declared in | works in JavaScript (TypeScript: TS2454) | ❌ not defined | ❌ not defined |

> **Good practice:** don't use `var` anymore. `let` and `const` are better, not just because of constants: block scope **forces you to write cleaner code**.

---

## 3. Arrow Functions

Another major feature added with **ES6**. The function is written as an **expression**, stored in a variable or constant: the **parameter list**, an **arrow** `=>` (an equal sign and a greater-than sign), then the **function body**. No `function` keyword.

```ts
const add = function (a: number, b: number) {   // a function expression with the function keyword
  return a + b;
};
```

```ts
const add = (a: number, b: number) => {          // the same function as an arrow function
  return a + b;
};

console.log(add(2, 5));   // 7
```

- It's a bit **shorter**: no `function` keyword.
- It has a couple of nice **variations** that make it even more useful.

### Variation 1: one expression → no curly braces, no `return`

```ts
const add = (a: number, b: number) => a + b;
```

- If the body is **one expression**, you can omit the curly braces **and** the `return` statement.
- The result of that one expression is **returned automatically**: there's always an **implicit `return`** in front of it.
- Only with **one** expression: with two or more in the body, you need a real, normal function body with curly braces.

### Variation 2: one parameter → no parentheses

```ts
const printOutput = (output: string | number) => console.log(output);

printOutput(add(5, 2));   // 7
```

(Because of the implicit `return`, `printOutput` returns what `console.log` returns. Not a problem: that value isn't used.)

With only **one** parameter, you can even omit the **parentheses** around it. But then there's **no place for its type**:

```ts
const printOutput = output => console.log(output);
```

```
error TS7006: Parameter 'output' implicitly has an 'any' type.
```

That's valid **vanilla JavaScript**, but not in TypeScript (with `strict`), because the type is missing. (Writing the type without the parentheses, `output: string | number => …`, is a syntax error.)

It works if the type information is in a **different place**: a **function type** on the constant, which tells TypeScript what will be stored in it:

```ts
const printOutput: (a: number | string) => void = output => console.log(output);
```

TypeScript now knows that `output` is `number | string` (the parameter name in the type, `a`, doesn't have to match). Here it doesn't save much, since you write the function type yourself.

### Where it saves a lot: callbacks

```ts
const button = document.querySelector('button');

if (button) {
  button.addEventListener('click', event => console.log(event));
}
```

- `querySelector` returns `null` if there's no button in the DOM, so wrap the code in an **`if` check**. Without it:
  ```
  error TS18047: 'button' is possibly 'null'.
  ```
- The function passed to `addEventListener` is an **anonymous** arrow function: really not a lot of code.
- **No function type** is needed anywhere: TypeScript knows what `addEventListener` passes to the function, so it **infers** `event`, even the **correct event object** for the event you listen to: `'click'` → `PointerEvent` (a special kind of `MouseEvent`), `'keydown'` → `KeyboardEvent`.

Arrow functions were already used in the course; this makes clear what they are and what you can do with them.

---

## 4. Default Function Parameters

Modern JavaScript lets you assign **default arguments** to function parameters: add an **equal sign** after the parameter, then the **default value**. The value has to **match the type**.

```ts
const add = (a: number, b: number = 1) => a + b;

printOutput(add(5));   // 6 → 5 + the default b (1)
```

- Now you can call `add` with **only one** argument. TypeScript doesn't complain: it detects the default, which is then taken for `b`.
- A default of the wrong type is an error: `b: number = 'one'` → `error TS2322: Type 'string' is not assignable to type 'number'.`

> **Note:** TypeScript **infers** the type from the default value, so `(a: number, b = 1) => a + b` works too. A parameter with a default is **optional**: the type of `add` is `(a: number, b?: number) => number`.

### Defaults must be last

```ts
const add = (a: number = 1, b: number) => a + b;

add(5);   // ❌
```

```
error TS2554: Expected 2 arguments, but got 1.
```

Default arguments are **not skipped** when you call a function. The arguments are passed to the parameters **in the same order**: the one argument, `5`, goes to the **first** parameter, `a`. `b` has no default, so it's **not optional**, and no second argument was provided.

JavaScript (not only TypeScript) doesn't look at your function definition and **guess** that you want to skip the default parameter and give your value to the other one. It simply sticks to the **order**. (Plain JavaScript runs `add(5)` as `5 + undefined` → `NaN`.)

> **Good practice:** set defaults **from the right**: the parameters **without** defaults come first, then the parameters **with** defaults.

> **Note:** a default that isn't last is only used if you pass **`undefined`** for it on purpose: `add(undefined, 5)` → `6`. TypeScript allows it, because this `add` has the type `(a: number | undefined, b: number) => number`. `null` doesn't use the default.

---

## 5. The Spread Operator

Next-gen JavaScript also added useful features for **arrays and objects**: how to get the data that's stored in them.

```ts
const hobbies = ['Sports', 'Cooking'];

console.log(hobbies[0]);   // 'Sports': an element by index (basic JavaScript)
```

What if you need **all** the values of an array? Say `activeHobbies` holds `'Hiking'`, and you want to add `'Sports'` and `'Cooking'`:

```ts
const activeHobbies = ['Hiking'];

activeHobbies.push(hobbies);   // ❌
```

```
error TS2345: Argument of type 'string[]' is not assignable to parameter of type 'string'.
```

- This would add `hobbies` as a **new, nested array** inside the array. TypeScript detects it: adding a **string array** to an **array of strings** is not okay.
- `push` takes **single values**, even an **unlimited amount** of them, to add several items at once. This works, but it's cumbersome:

```ts
activeHobbies.push(hobbies[0], hobbies[1]);
```

> **Pushing into a constant?** Arrays are **objects**, and objects are **reference values**: the constant stores the array's **address** in memory. `push` changes the array in memory, **not** the address. (Look up primitive vs reference values if that's new to you.)

### Spreading an array

```ts
activeHobbies.push(...hobbies);   // ✅ activeHobbies: ['Hiking', 'Sports', 'Cooking']
```

- The **spread operator** is **three dots**, followed by the array (or object) you want to spread. It looks strange, but it's a valid **vanilla JavaScript** operator (modern JavaScript) that TypeScript supports.
- It **pulls out all the elements** of the array and adds them as a **list of individual values** (not an array) **in the place where you use it**: here, the list of arguments passed to `push`.
- You can also use it when you **create a new array**: spread an existing array into it:

```ts
const activeHobbies = ['Hiking', ...hobbies];   // ['Hiking', 'Sports', 'Cooking']
```

Whenever you need a **comma-separated list of values**, spread an array to get one.

### Spreading an object

The spread operator exists on **objects** too.

```ts
const person = {
  name: 'Max',
  age: 30
};

const copiedPerson = person;   // ⚠️ NOT a copy
```

This copies the **pointer** to the `person` object in memory into `copiedPerson`: both constants point at the **same** object. To create a **real copy**:

```ts
const copiedPerson = { ...person };   // ✅ a new object
```

- For objects, the pulled-out elements are **key-value pairs** (not single values like in an array). They can be used wherever key-value pairs are needed, typically in a **new object**.
- The new, otherwise empty object gets all of `person`'s key-value pairs: a copy of the **object**, not just of the pointer that points to it. TypeScript gives it the same type, `{ name: string; age: number; }`.

> **Warning!** The copy is **shallow**: only the top level is copied. If `person` had a nested object or array (e.g. a `hobbies` array), both objects would still share that **same** nested array.

---

## 6. Rest Parameters

Kind of related to the spread operator. The goal: an `add` function that isn't restricted to two values, but adds **as many values** as you pass in:

```ts
add(5, 10, 2, 3.7);   // 4 values, but 10 or any other number should work too
```

With an `add` function that accepts no parameters, TypeScript complains, and correctly so:

```
error TS2554: Expected 0 arguments, but got 4.
```

You could accept **four** parameters with the correct types, but then calling it with **five** fails. It should be flexible.

### Three dots in the parameter list

In the place where you **accept** a list of values (the parameter list), **not** where you pass it, you can also use the three dots, followed by any name of your choice:

```ts
const add = (...numbers: number[]) => {
  return numbers.reduce((curResult, curValue) => {
    return curResult + curValue;
  }, 0);
};

const addedNumbers = add(5, 10, 2, 3.7);
console.log(addedNumbers);   // 20.7
```

- A **rest parameter** **merges** all incoming arguments (the comma-separated list of values) into an **array**: `numbers`.
- Without a type, that's an array full of **`any`** values. Be explicit: **`number[]`**. (With `strict`, the missing type is an error: `error TS7019: Rest parameter 'numbers' implicitly has an 'any[]' type.`)
- So `add` holds a function that takes a **list of numbers** (not an array of numbers), which is merged into an array **inside** the function, and returns a number: `(...numbers: number[]) => number`.

To add the numbers up, you could use a `result` variable and a `for` loop (`numbers` is an array), or the array method **`reduce`**:

- `reduce` takes a **function** and a **starting value** (here `0`).
- It calls the function for **every element** of the array. The function gets two arguments: the **current result** (in the first run: the starting value) and the **current value** (each value of the array, once).
- What the function returns (`curResult + curValue`) becomes the new current result. In the end `reduce` returns the final result, a `number`.

Built-in methods like **`push`** work exactly this way. Hover over `push` in VS Code:

```ts
(method) Array<string>.push(...items: string[]): number
```

`push` doesn't take an **array** of strings. With a rest parameter, it takes a **comma-separated list of strings**, which is merged into an array and handled inside `push`. (The `number` it returns is the new length of the array.)

### A rest parameter with a tuple

If you accept multiple arguments but **know how many** (not an unlimited list), use a **tuple** type:

```ts
const add = (...numbers: [number, number, number]) => {
  return numbers.reduce((curResult, curValue) => {
    return curResult + curValue;
  }, 0);
};

add(5, 10, 2);        // ✅
add(5, 10, 2, 3.7);   // ❌ error TS2554: Expected 3 arguments, but got 4.
```

- Now it's clear that the function wants **three** arguments, each a number. TypeScript reads it as three parameters: `(numbers_0: number, numbers_1: number, numbers_2: number) => number`.
- You could also add three **standalone parameters**. This syntax might be a bit shorter or easier to set up; it depends on your application and your requirements.
- The course goes back to `number[]`, because this function can handle **any** number of arguments.

### Spread vs rest

| | Spread `...` | Rest `...` |
|---|---|---|
| Used where you… | **use** values: a function call, a new array or object | **accept** values: a parameter list (and destructuring, [§7](#7-array--object-destructuring)) |
| What it does | pulls an array **apart** into single values (an object into key-value pairs) | **merges** single values into **one array** |
| Example | `activeHobbies.push(...hobbies)` | `(...numbers: number[]) => …` |

---

## 7. Array & Object Destructuring

Another important syntax that you'll see a lot in modern JavaScript and TypeScript projects.

### Array destructuring

To store the two hobbies in constants:

```ts
const hobby1 = hobbies[0];   // index 0 = the first element
const hobby2 = hobbies[1];
```

Two lines of code, and the more elements you want, the more lines it takes. **Array destructuring** makes it shorter:

```ts
const [hobby1, hobby2, ...remainingHobbies] = hobbies;
```

- **Square brackets on the left** side of the equal sign (an unusual place), the array you want to destructure on the right.
- **Destructure** = pull elements **out of** the array and store them in **constants** (`const`) or **variables** (`let` works too).
- It goes through `hobbies`: the **first** element is stored in `hobby1`, the **second** in `hobby2`.
- With the **rest** syntax, `...remainingHobbies`, all the **remaining** elements you didn't pull out are merged into a **new array** (here `[]`: `hobbies` only has two).
- TypeScript infers the types: `hobby1` and `hobby2` are `string`, `remainingHobbies` is `string[]`.

Destructuring does **not change** the original array: the values are only **copied** into the new constants or variables, not removed.

```ts
console.log(hobbies, hobby1, hobby2);   // hobbies is still ['Sports', 'Cooking'], then 'Sports', 'Cooking'
```

### Object destructuring

To store the `firstName` and `age` of `person` in standalone constants (or variables, with `let`):

```ts
const person = {
  firstName: 'Max',
  age: 30
};

const { firstName, age } = person;
```

- **Curly braces on the left** side of the equal sign, the object (or the variable pointing at it) on the right.
- This is **not an object type**: there's **no colon** after a constant name. It's just a special syntax.
- Between the curly braces you refer to **property names** of the object: the values for these keys are pulled out of `person` and stored in constants **of the same name**.

| Array destructuring | Object destructuring |
|---|---|
| `[ ]` on the left | `{ }` on the left |
| pulled out **by position** (an array is an ordered list) | pulled out **by key name** (the order in objects is not always guaranteed) |
| the names are up to you | the names must be **property names** of the object |

The names aren't arbitrary, and TypeScript checks them:

```ts
const { lastName } = person;   // ❌
```

```
error TS2339: Property 'lastName' does not exist on type '{ firstName: string; age: number; }'.
```

### Name clashes

In the lecture, `person` first has a `name` key (`{ name: 'Max', age: 30 }`), and `const { name, age } = person;` fails:

```
error TS2451: Cannot redeclare block-scoped variable 'name'.
error TS2451: Cannot redeclare block-scoped variable 'age'.
```

- `age`: there's already an `age` variable at the top of the file (`let age = 30;`).
- `name`: turns out to be a **globally available** variable that exists anyway (the browser's `window.name`, which TypeScript's DOM types declare).

The workaround: use a different key name, **`firstName`**.

> **Note:** the global `name` only clashes in a **script**, a file without `import`/`export`, where your top-level names share **one global scope**. In a **module** (a file with `import` or `export`), they're local to the file.

### Renaming with a colon

To store a value under a **different name**, add a **colon** after the property name, then the new name:

```ts
const { firstName: userName, age } = person;

console.log(userName, age, person);   // Max 30 { firstName: 'Max', age: 30 }
console.log(firstName);               // ❌ error TS2304: Cannot find name 'firstName'.
```

- Again, this is **not a type assignment**! It's **JavaScript** syntax (nothing to do with TypeScript) that **renames** (aliases) a property you pull out of `person`.
- The value of `firstName` is stored in a constant called `userName`, so there's **no** `firstName` constant. `age` isn't renamed.
- Just like with the array, the `person` object itself doesn't change: the values are only copied out of it.

> **Warning!** Since the colon renames, you can't put a type there: `const { firstName: string } = person;` creates a constant **named `string`**. A type goes **after the whole pattern**: `const { firstName, age }: { firstName: string; age: number } = person;`

---

## 8. How the Code Gets Compiled (ES6 vs ES5)

Modern JavaScript has more features (**classes**, for example, get their own section), but this isn't a JavaScript course. These features are shown because **TypeScript helps you use them in a way that still runs in older browsers**. Never forget: **your code gets compiled**.

The active code of the finished `app.ts` (`code/05-modernjs/src/app.ts`; the code of the earlier lectures is commented out above it):

```ts
const hobbies = ['Sports', 'Cooking'];
const activeHobbies = ['Hiking'];

activeHobbies.push(...hobbies);

const person = {
  firstName: 'Max',
  age: 30
};

const copiedPerson = { ...person };

const add = (...numbers: number[]) => {
  return numbers.reduce((curResult, curValue) => {
    return curResult + curValue;
  }, 0);
};

const addedNumbers = add(5, 10, 2, 3.7);
console.log(addedNumbers);

const [hobby1, hobby2, ...remainingHobbies] = hobbies;

console.log(hobbies, hobby1, hobby2);

const { firstName: userName, age } = person;

console.log(userName, age, person);
```

> **Note:** `noUnusedLocals` is on, yet `copiedPerson` and `remainingHobbies` (never read) give no error. In a script (no `import`/`export`), top-level constants are **globals**, and `noUnusedLocals` only reports **locals**: inside functions, or at the top level of a module.

### `"target": "es6"`

`dist/app.js` still has `const`, arrow functions, the spread operator, rest parameters and destructuring: all these features are supported in ES6. Only the types (and, because of `removeComments`, the comments) are gone:

```js
"use strict";
const hobbies = ['Sports', 'Cooking'];
const activeHobbies = ['Hiking'];
activeHobbies.push(...hobbies);
const person = {
    firstName: 'Max',
    age: 30
};
const copiedPerson = Object.assign({}, person);
const add = (...numbers) => {
    return numbers.reduce((curResult, curValue) => {
        return curResult + curValue;
    }, 0);
};
const addedNumbers = add(5, 10, 2, 3.7);
console.log(addedNumbers);
const [hobby1, hobby2, ...remainingHobbies] = hobbies;
console.log(hobbies, hobby1, hobby2);
const { firstName: userName, age } = person;
console.log(userName, age, person);
//# sourceMappingURL=app.js.map
```

> **Note:** one line **is** rewritten: `{ ...person }` → `Object.assign({}, person)`. The spread operator for **objects** only came in **ES2018**. Array spread, rest parameters, destructuring, arrow functions, default parameters, `let` and `const` are all ES6 (ES2015).

### `"target": "es5"`

Set the target to `es5`, and **comment out `lib`**, so the **correct libraries for the ES5 target** are used (that happens by default):

```jsonc
"target": "es5",
// "lib": ["dom", "es6", "dom.iterable", "scripthost"],
```

The generated code looks **quite different**. It's **way longer**: it uses `var`, and TypeScript had to find **workarounds** for syntax that ES5 JavaScript doesn't support (the destructuring syntax is gone, for example):

```js
"use strict";
var __assign = (this && this.__assign) || function () {
    __assign = Object.assign || function(t) {
        for (var s, i = 1, n = arguments.length; i < n; i++) {
            s = arguments[i];
            for (var p in s) if (Object.prototype.hasOwnProperty.call(s, p))
                t[p] = s[p];
        }
        return t;
    };
    return __assign.apply(this, arguments);
};
var hobbies = ['Sports', 'Cooking'];
var activeHobbies = ['Hiking'];
activeHobbies.push.apply(activeHobbies, hobbies);
var person = {
    firstName: 'Max',
    age: 30
};
var copiedPerson = __assign({}, person);
var add = function () {
    var numbers = [];
    for (var _i = 0; _i < arguments.length; _i++) {
        numbers[_i] = arguments[_i];
    }
    return numbers.reduce(function (curResult, curValue) {
        return curResult + curValue;
    }, 0);
};
var addedNumbers = add(5, 10, 2, 3.7);
console.log(addedNumbers);
var hobby1 = hobbies[0], hobby2 = hobbies[1], remainingHobbies = hobbies.slice(2);
console.log(hobbies, hobby1, hobby2);
var userName = person.firstName, age = person.age;
console.log(userName, age, person);
//# sourceMappingURL=app.js.map
```

| Modern syntax | In the ES5 output |
|---|---|
| `const` | `var` |
| arrow functions | `function` |
| `activeHobbies.push(...hobbies)` | `activeHobbies.push.apply(activeHobbies, hobbies)` |
| `{ ...person }` | `__assign({}, person)`: a helper added at the top of the file (it uses `Object.assign` if the browser has it, otherwise it copies the properties in a loop) |
| `(...numbers)` | a loop that copies `arguments` (all the arguments of the call) into a `numbers` array |
| `[hobby1, hobby2, ...remainingHobbies] = hobbies` | `hobbies[0]`, `hobbies[1]`, `hobbies.slice(2)` |
| `{ firstName: userName, age } = person` | `person.firstName`, `person.age` |

> **Note:** TypeScript rewrites **syntax**; it doesn't add **built-in functions** that an old browser is missing. That's why `lib` should match the target. With the default ES5 libraries, an ES6 array method is an error:
> ```
> error TS2550: Property 'find' does not exist on type 'string[]'. Do you need to change your target library? Try changing the 'lib' compiler option to 'es2015' or later.
> ```
> With `"lib": ["es6", …]` the same code compiles, and then fails in a browser that only supports ES5.

> **Note:** tsc 7 removed the `es5` target:
> ```
> error TS5108: Option 'target=ES5' has been removed. Please remove it from your configuration.
> ```
> Its oldest target is `es6` (ES2015), so the output always keeps `let`/`const`, arrow functions and destructuring. The starting project's `"target": "es6"` works as it is. The ES5 output above comes from TypeScript 5.9 (`npx -p typescript@5 tsc`).

So TypeScript compiles your code not only from **TypeScript-only features to regular JavaScript**, but also from **modern JavaScript to older JavaScript**, if you tell it to (`target`).

---

## 9. Cheat Sheet

```ts
// LET & CONST (ES6): BLOCK scope = the { } they're declared in (+ nested blocks)
const userName = 'Max';     // can't get a new value → TS2588 Cannot assign to 'userName' because it is a constant.
let age = 30;               // can get a new value
age = 29;
if (age > 20) {
  let isOld = true;         // only exists inside these { }
}
// console.log(isOld);      // ❌ TS2304 Cannot find name 'isOld'.   browser: ReferenceError
// var: only FUNCTION & GLOBAL scope → a var in an if block is global (TypeScript: TS2454). Don't use var.

// ARROW FUNCTIONS: (parameters) => body
const add = (a: number, b: number) => a + b;        // ONE expression → no { }, implicit return
const printOutput: (a: number | string) => void =   // the type in another place (a function type)...
  output => console.log(output);                    // ...→ ONE parameter without ( )
// const print = output => console.log(output);     // ❌ TS7006 Parameter 'output' implicitly has an 'any' type.
const button = document.querySelector('button');
if (button) {                                       // without the check: TS18047 'button' is possibly 'null'.
  button.addEventListener('click', event => console.log(event));   // event inferred: PointerEvent
}

// DEFAULT PARAMETERS: always LAST (arguments go to the parameters IN ORDER)
const addWithDefault = (a: number, b: number = 1) => a + b;   // addWithDefault(5) → 6; type: (a: number, b?: number) => number
// (a: number = 1, b: number) => a + b   → called with 5: ❌ TS2554 Expected 2 arguments, but got 1.
```

```ts
const hobbies = ['Sports', 'Cooking'];
const person = { firstName: 'Max', age: 30 };

// SPREAD (where you USE values): array → single values, object → key-value pairs
const activeHobbies = ['Hiking'];
activeHobbies.push(...hobbies);                 // = push('Sports', 'Cooking')   (push(hobbies) → TS2345)
const allHobbies = ['Hiking', ...hobbies];      // spread into a new array
const copiedPerson = { ...person };             // a NEW object (shallow copy); `= person` only copies the pointer

// REST PARAMETERS (where you ACCEPT values): single values → ONE array
const add = (...numbers: number[]) => {         // no type → TS7019 (implicit any[])
  return numbers.reduce((curResult, curValue) => curResult + curValue, 0);   // 0 = the starting value
};
add(5, 10, 2, 3.7);                             // 20.7
// (...numbers: [number, number, number])       // a TUPLE: exactly 3 numbers → add(5, 10, 2, 3.7): TS2554

// DESTRUCTURING (left side of =; copies the values, the original doesn't change)
const [hobby1, hobby2, ...remainingHobbies] = hobbies;   // by POSITION; rest → a new array
const { firstName: userName, age } = person;             // by KEY NAME; `:` RENAMES (not a type!)
// const { firstName, age }: { firstName: string; age: number } = person;   // a type goes AFTER the pattern
```

```jsonc
{
  "compilerOptions": {
    "target": "es6"      // keeps let/const, arrow functions, spread, rest, destructuring
                         //   ({ ...obj } → Object.assign({}, obj): object spread is ES2018)
    // "target": "es5",  // var + workarounds for old browsers (tsc 7: removed, TS5108 → TypeScript 5)
    // "lib": [...]      // not set → the default libraries for the target
  }
}
```

**Summary:** next-gen JavaScript (ES6 and newer) gives you **`let`** and **`const`** (block scope; don't use `var`), **arrow functions** (no `{ }` and `return` for one expression, no `( )` for one parameter when a function type gives it its type; great for callbacks), **default parameters** (always last), the **spread operator** (pull an array apart into single values, copy an object's key-value pairs into a new object), **rest parameters** (merge any number of arguments into a typed array, or a tuple for a fixed number), and **destructuring** (pull values out of arrays by position and out of objects by key name; `:` renames). TypeScript checks all of it while you write the code, and with `target` it compiles modern syntax down to older JavaScript (ES5: `var` and workarounds), so the code also runs in old browsers.
