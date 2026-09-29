# TS Section 04 — TypeScript Essentials: Demo Project (Quick Revision)


**The section:** until now the features were explored with **small snippets**. Here some of the most important ones are used together in a **first basic demo project**: an **investment calculator** that runs in the **terminal** (compiled with `tsc`, run with **Node.js**), with the input values **hard-coded** in the code. It uses **object type aliases** for the input and output data (one object parameter instead of four), an **array of a custom type**, a **union return type** (`InvestmentResult[] | string`) so the function can return an error message instead of throwing, a **typed empty array**, and a **`typeof` type guard** that narrows the union before the results are printed.

---

## Table of Contents

1. [The Project: An Investment Calculator](#1-the-project-an-investment-calculator)
2. [Project Setup](#2-project-setup)
3. [The Input Type: `InvestmentData`](#3-the-input-type-investmentdata)
4. [The Output Types: `InvestmentResult` & `CalculationResult`](#4-the-output-types-investmentresult--calculationresult)
5. [The Calculation Logic](#5-the-calculation-logic)
6. [Printing the Results: Type Guards](#6-printing-the-results-type-guards)
7. [Compiling & Running the Calculator](#7-compiling--running-the-calculator)
8. [The Complete `calculator.ts`](#8-the-complete-calculatorts)
9. [Cheat Sheet](#9-cheat-sheet)

---

## 1. The Project: An Investment Calculator

Until now you learned the essential TypeScript features with **basic, simple snippets**. In this section they're used in a **first demo project**. Not all of them (it's hard to put every feature into one project and keep it basic and simple), but some of the most important ones.

The project is an **investment calculator**:

- it runs in the **terminal only** (no website);
- the input values are **hard-coded** in the code for the moment. It could also be interactive and let users enter values; more interactive demo projects come later in the course;
- it calculates what an investment is worth at the **end of every year**.

**Running the code:** the instructor runs the compiled code with **Node.js** (`node calculator.js`), to save the hassle of building a demo website that loads and executes it. Node.js runs JavaScript right on your system; install it from `https://nodejs.org/en` (all operating systems).

### The plan

| Function | Gets | Does |
|---|---|---|
| `calculateInvestment(data)` | the **investment data** | returns an **array of investment results**, one entry per year |
| `printResults(results)` | the array produced by `calculateInvestment` | outputs the results, across multiple lines so they're easy to read |

The investment data describes the **investment strategy**:

| Input | Meaning |
|---|---|
| initial amount | how much you invest at the start |
| annual contribution | how much **extra** money goes into the investment **every year** |
| expected return | the expected return rate **per year** |
| duration | how many years you keep the investment (and contribute to it) |

Every result entry describes **one year**: the total amount invested and what it's worth at the end of that year. The first entry is year 1, the second is year 2, and so on. It could be structured in any way; here it's an array of objects.

Then call `calculateInvestment` with some data, get the results back, and pass them to `printResults`. That's the entire app.

The instructor suggests building it **on your own first**: come up with the logic that derives the results and, most importantly, with the **type definitions and type annotations** wherever they're needed.

---

## 2. Project Setup

Start in a brand-new, empty project folder:

```bash
tsc --init     # → tsconfig.json
```

- With a `tsconfig.json` you run `tsc` to compile **all the files in the project folder**, without targeting files one by one. For this basic project it doesn't matter much, but it's the setup from Section 3.
- In `tsconfig.json`, set **`"target": "ES2022"`** (you can pick any target you want) and keep the other default settings.
- Most important: **`"strict": true`**, so **strict type checking** is enabled.
- The code goes into **`calculator.ts`** (`.ts`, because it's TypeScript code).

The options the instructor's `tsconfig.json` turns on (the rest of the full `tsc --init` file is commented out):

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

> **Note:** tsc 7's `tsc --init` creates a short file with `"target": "esnext"` and `"strict": true`, and it also turns on `sourceMap`, `declaration` and `declarationMap`. So `tsc` writes **four** files next to `calculator.ts`:
>
> | File | What it is |
> |---|---|
> | `calculator.js` | the compiled code: the file you run |
> | `calculator.js.map` | its source map (for debugging) |
> | `calculator.d.ts` | a **type declaration file**: the types of what the file exports, for other code that uses it (libraries ship these) |
> | `calculator.d.ts.map` | the map for the `.d.ts` file |
>
> An app like this one doesn't need declaration files: remove `declaration` and `declarationMap` from the config and they aren't created. The same config also has `"moduleDetection": "force"`, which treats every file as a **module** (its names don't clash with other files). That's why `calculator.js` gets an extra line, `Object.defineProperty(exports, "__esModule", { value: true });`, and `calculator.d.ts` only contains `export {};` (the file exports nothing).

---

## 3. The Input Type: `InvestmentData`

`calculateInvestment` needs four pieces of information. You **could** accept **four parameters**:

```ts
function calculateInvestment(initialAmount: number, annualContribution: number, expectedReturn: number, duration: number) {
  // ...
}
```

But:

- you end up with a relatively **long parameter list**;
- when calling the function, you must pass the arguments **in the right order**.

So instead: **one parameter**, an **object** that **groups** all this information together. Describe its shape with a **type alias** (a custom type):

```ts
type InvestmentData = {
  initialAmount: number;
  annualContribution: number;
  expectedReturn: number;
  duration: number;
};

function calculateInvestment(data: InvestmentData) {
  // ...
}
```

- The name `InvestmentData` is totally up to you.
- This does **not** create an object **value**. It creates an object **type**: we're on the right side of `=` **after the `type` keyword**, so we're in the TypeScript world, defining a type, not a value.
- All fields are `number`: the app calculates investment amounts, and that naturally means working with numbers. (Other projects may need `string` or `boolean`.)
- `data: InvestmentData` is a type annotation on the parameter.

You could also define the object type **inline**, right after the colon:

```ts
function calculateInvestment(data: {
  initialAmount: number;
  annualContribution: number;
  expectedReturn: number;
  duration: number;
}) {
  // ...
}
```

That's perfectly valid, nothing is wrong with it. But:

- the function is **harder to read**;
- if you ever need the type **somewhere else**, you must **copy and paste** it.

> **Good practice:** when a function needs several related values, accept **one object parameter** instead of a long parameter list, and store its type in a **type alias**.

---

## 4. The Output Types: `InvestmentResult` & `CalculationResult`

`calculateInvestment` returns an **array of result objects**, one per year. First, define the shape of **one** entry:

```ts
type InvestmentResult = {
  year: string;                // 'Year 1', 'Year 2', ...
  totalAmount: number;         // the total at the end of that year
  totalContributions: number;  // all contributions up to the end of that year (this year's included)
  totalInterestEarned: number; // all interest earned up to the end of that year
};
```

- An **object**, because all the data that belongs to one year should be **grouped together**.
- `year` is a `string` here (`'Year 1'`). A `number` (`1`, `2`, …) would work too.

The function returns an **array** of these objects, so `InvestmentResult[]` goes after the parameter list as the **return type**:

```ts
function calculateInvestment(data: InvestmentData): InvestmentResult[] {
  // nothing returned yet
}
```

```
error TS2355: A function whose declared type is neither 'undefined', 'void', nor 'any' must return a value.
```

The error is expected: the function doesn't return this kind of value yet.

### A union return type

If **invalid investment data** is passed in (for example a duration of `0`), the function should **return an error message** (a string) **instead of throwing an error**. So it returns **either** an array of results **or** a string: a **union type**. To save some space, store it under its own alias:

```ts
type CalculationResult = InvestmentResult[] | string;

function calculateInvestment(data: InvestmentData): CalculationResult {
  // ...
}
```

The error stays until the function returns something ([§5](#5-the-calculation-logic)). The alias pays off again in `printResults` ([§6](#6-printing-the-results-type-guards)).

---

## 5. The Calculation Logic

There are different ways of performing this calculation. This is one possible solution, meant to be straightforward to understand.

### Step 1: destructure the input

```ts
const { initialAmount, annualContribution, expectedReturn, duration } = data;
```

JavaScript's **object destructuring** syntax pulls the four values out of the `data` object, so you can easily work with them inside the function. TypeScript knows they're all numbers (from `InvestmentData`).

### Step 2: validate the input

Don't continue with invalid inputs. Return an **error message string**, one of the two kinds of return values `CalculationResult` accepts:

```ts
if (initialAmount < 0) {
  return 'Initial investment amount must be at least zero.';
}

if (duration <= 0) {
  return 'No valid amount of years provided.';
}

if (expectedReturn < 0) {
  return 'Expected return must be at least zero.';
}
```

| Check | Why |
|---|---|
| `initialAmount < 0` | `0` is fine (there might still be annual contributions). Below 0 would mean calculating **liabilities** |
| `duration <= 0` | if you're not saving for **at least one year**, there's nothing to calculate |
| `expectedReturn < 0` | `0` is fine (it only adds up the annual contributions). Below 0 (e.g. **deflation**) isn't calculated here |

With only these checks, TypeScript still complains: when all the checks pass, the function reaches its end **without returning** anything.

```
error TS2366: Function lacks ending return statement and return type does not include 'undefined'.
```

> **Note:** `annualContribution` isn't checked. `0` is fine (no yearly contributions), but a negative value is accepted too.

### Step 3: set up local variables

```ts
let total = initialAmount;       // the total amount invested, grows year by year
let totalContributions = 0;      // the initial amount does NOT count as a contribution
let totalInterestEarned = 0;     // no year processed yet → no interest yet

const annualResults: InvestmentResult[] = [];
```

- `total` starts with the initial amount: at the start, that's all you've invested.
- `annualResults` is a `const` because it never gets a **new** value. You can still `push` into it: that's how JavaScript works (`const` only blocks re-assigning; the array itself can change).
- It starts **empty**, so the type says what goes in: an array full of `InvestmentResult` objects (`InvestmentResult[]`, not `InvestmentResult`). Every `push` is checked right away:

```
error TS2741: Property 'totalContributions' is missing in type '{ year: string; totalAmount: number; totalInterestEarned: number; }' but required in type 'InvestmentResult'.
```

> **Note:** without the type, `const annualResults = [];` compiles too: TypeScript builds the array's type from what you push. But a wrong object is then only reported at `return annualResults` (not at the `push`), with a longer message.

### Step 4: the loop (one iteration per year)

```ts
for (let i = 0; i < duration; i++) {
  total = total * (1 + expectedReturn);                              // 1. this year's return
  totalInterestEarned = total - totalContributions - initialAmount;  // 2. all interest so far
  totalContributions = totalContributions + annualContribution;      // 3. this year's contribution...
  total = total + annualContribution;                                // 4. ...added to the total

  annualResults.push({
    year: `Year ${i + 1}`,
    totalAmount: total,
    totalInterestEarned,
    totalContributions
  });
}

return annualResults;
```

A standard JavaScript `for` loop: the helper variable `i` starts at `0`, the loop runs as long as `i` is smaller than `duration` (the number of years), and `i` goes up by 1 after every iteration.

1. **The return first:** `total * (1 + expectedReturn)`. The contribution is added **after** the return is calculated, because it's assumed to be made at the **very end of every year**.
   - `expectedReturn` must be a **decimal**: `0.08` = 8%, so `total * 1.08`. If you get `8` for 8%, divide it by 100 first.
2. **Interest earned so far:** the new total (with this year's interest) minus the contributions up to this point minus the initial amount.
3. **Contributions:** add this year's `annualContribution`.
4. **Total:** add this year's contribution to the total too.

> **Warning!** Step 2 uses `=`, not `+=`. The formula already gives the interest of **all** the years so far; `+=` would add the earlier years again.

Example with `initialAmount: 5000`, `annualContribution: 500`, `expectedReturn: 0.08`:

| Year | 1. return | 2. interest so far | 3. contributions | 4. total at year end |
|---|---|---|---|---|
| 1 | 5000 × 1.08 = 5400 | 5400 − 0 − 5000 = 400 | 500 | 5900 |
| 2 | 5900 × 1.08 = 6372 | 6372 − 500 − 5000 = 872 | 1000 | 6872 |

Then, still inside the loop, **push** the year's data into `annualResults`. The new value must be an object with the shape of `InvestmentResult`:

- `year` is a string built with a **template literal** (backticks instead of single quotes). `${i + 1}` injects a value into the string, so year 1 is `'Year 1'`, year 2 is `'Year 2'`, and so on.
- `totalAmount: total` stores the value updated in steps 1 and 4.
- `totalInterestEarned` alone is short for `totalInterestEarned: totalInterestEarned`. When the **key and the variable have the same name**, you can leave out the colon and the value. That's a **JavaScript** shortcut, not TypeScript. Same for `totalContributions`.

Then the loop continues with the next iteration, so with the next year.

After the loop, `return annualResults;`. The error is gone: the function returns either a **string** (the error cases) or an **array of `InvestmentResult` objects** (at the end), exactly what `CalculationResult` allows.

---

## 6. Printing the Results: Type Guards

`printResults` gets the **same kind of value** that `calculateInvestment` produces, so **reuse** the `CalculationResult` type. That makes the alias even more useful: no copy-pasting the definition.

```ts
function printResults(results: CalculationResult) {
  if (typeof results === 'string') {
    console.log(results);
    return;
  }

  for (const yearEndResult of results) {
    console.log(yearEndResult.year);
    console.log(`Total: ${yearEndResult.totalAmount.toFixed(0)}`);
    console.log(`Total Contributions: ${yearEndResult.totalContributions.toFixed(0)}`);
    console.log(`Total Interest Earned: ${yearEndResult.totalInterestEarned.toFixed(0)}`);
    console.log('----------------------');
  }
}
```

### The type guard

`if (typeof results === 'string')` is a **type guard**:

- `typeof` is a **standard JavaScript operator**: it looks into a value and determines its **type at runtime**, so you can run code depending on which type of value you're dealing with.
- If it's a string (an error message): output it, then **`return`**, so no other code after it runs.
- If the code gets **past** this check, it's **not** a string, so it must be an **array of investment results**. TypeScript understands this and **narrows** `results` to `InvestmentResult[]`.

The `return` matters. Without it, `results` could still be a string after the `if` (a string can be looped over too, character by character):

```
error TS2339: Property 'year' does not exist on type 'string | InvestmentResult'.
  Property 'year' does not exist on type 'string'.
```

### The output

- A **`for...of`** loop goes through all the year-end results stored in the array.
- For every year: the `year` identifier (`Year 1`, `Year 2`, …), then template literals for the three totals.
- **`toFixed(0)`** is a JavaScript **number** method. You can use it without problems because TypeScript knows `totalAmount` is a `number` (from `InvestmentResult`). `0` = no digits after the decimal point: it **rounds** (`7921.76` → `'7922'`) and returns a **string**.
- A line of dashes separates the years from each other.

`printResults` returns nothing, so its inferred return type is `void`.

---

## 7. Compiling & Running the Calculator

Now use the two functions. `calculateInvestment` needs a value of type `InvestmentData`, so an object with that shape:

```ts
const investmentData: InvestmentData = {
  initialAmount: 5000,
  annualContribution: 500,
  expectedReturn: 0.08,   // 8% per year
  duration: 10            // years
};

const results = calculateInvestment(investmentData);   // inferred: CalculationResult

printResults(results);
```

The **explicit type** on `investmentData` isn't required: without it, TypeScript would **infer** the type. But with it, TypeScript **forces you to pass the right values** into this object: you get an error **as long as** the data doesn't match.

```
error TS2741: Property 'duration' is missing in type '{ initialAmount: number; annualContribution: number; expectedReturn: number; }' but required in type 'InvestmentData'.
error TS2561: Object literal may only specify known properties, but 'initalAmount' does not exist in type 'InvestmentData'. Did you mean to write 'initialAmount'?
```

### Compile & run

```bash
tsc                   # tsconfig.json is in the project → no need to target the file
node calculator.js    # run the compiled JavaScript with Node.js
```

`tsc` creates `calculator.js`. It contains pretty much **the same code**, just **without the type annotations** (and without the `type` aliases). That's the one important difference:

```js
"use strict";
function calculateInvestment(data) {
    const { initialAmount, annualContribution, expectedReturn, duration } = data;
    // ...
    const annualResults = [];
    // ...
}
function printResults(results) {
    // ...
}
const investmentData = {
    initialAmount: 5000,
    // ...
};
```

(`"use strict";` at the top turns on JavaScript's strict mode.)

The output is **per-year data**:

```
Year 1
Total: 5900
Total Contributions: 500
Total Interest Earned: 400
----------------------
Year 2
Total: 6872
Total Contributions: 1000
Total Interest Earned: 872
----------------------
...
Year 10
Total: 18038
Total Contributions: 5000
Total Interest Earned: 8038
----------------------
```

The last entry is the end result after the **10-year** time horizon: invest **$5,000** at the start plus **$500 per year** (**$10,000** overall), and at the end of year 10 the total is about **$18,000**.

You can rerun it with different numbers, adjust it any way you want, or add more features to it.

---

## 8. The Complete `calculator.ts`

The instructor's `code/04-essentials-demo/calculator.ts`:

```ts
// data:
// initial amount
// annual contribution
// expected return
// duration

type InvestmentData = {
  initialAmount: number;
  annualContribution: number;
  expectedReturn: number;
  duration: number;
};

type InvestmentResult = {
  year: string;
  totalAmount: number;
  totalContributions: number;
  totalInterestEarned: number;
};

type CalculationResult = InvestmentResult[] | string;

function calculateInvestment(data: InvestmentData): CalculationResult {
  const { initialAmount, annualContribution, expectedReturn, duration } = data;

  if (initialAmount < 0) {
    return 'Initial investment amount must be at least zero.';
  }

  if (duration <= 0) {
    return 'No valid amount of years provided.';
  }

  if (expectedReturn < 0) {
    return 'Expected return must be at least zero.';
  }

  let total = initialAmount;
  let totalContributions = 0;
  let totalInterestEarned = 0;

  const annualResults: InvestmentResult[] = [];

  for (let i = 0; i < duration; i++) {
    total = total * (1 + expectedReturn);
    totalInterestEarned = total - totalContributions - initialAmount;
    totalContributions = totalContributions + annualContribution;
    total = total + annualContribution;

    annualResults.push({
      year: `Year ${i + 1}`,
      totalAmount: total,
      totalInterestEarned,
      totalContributions
    });
  }

  return annualResults;
}

function printResults(results: CalculationResult) {
  if (typeof results === 'string') {
    console.log(results);
    return;
  }

  for (const yearEndResult of results) {
    console.log(yearEndResult.year);
    console.log(`Total: ${yearEndResult.totalAmount.toFixed(0)}`);
    console.log(`Total Contributions: ${yearEndResult.totalContributions.toFixed(0)}`);
    console.log(`Total Interest Earned: ${yearEndResult.totalInterestEarned.toFixed(0)}`);
    console.log('----------------------');
  }
}

const investmentData: InvestmentData = {
  initialAmount: 5000,
  annualContribution: 500,
  expectedReturn: 0.08,
  duration: 10
};

const results = calculateInvestment(investmentData);

printResults(results);
```

---

## 9. Cheat Sheet

```ts
// INPUT: many related values → ONE object parameter, typed with an alias
type InvestmentData = {
  initialAmount: number;
  annualContribution: number;
  expectedReturn: number;      // a decimal: 0.08 = 8%
  duration: number;            // years
};
// (inline `data: { ... }` works too, but is harder to read and must be copied to reuse)

// OUTPUT: one object per year, an ARRAY of them, OR an error message (UNION return type)
type InvestmentResult = { year: string; totalAmount: number; totalContributions: number; totalInterestEarned: number };
type CalculationResult = InvestmentResult[] | string;   // return the error text instead of throwing

function calculateInvestment(data: InvestmentData): CalculationResult {
  const { initialAmount, annualContribution, expectedReturn, duration } = data;   // destructuring (JS)
  if (duration <= 0) { return 'No valid amount of years provided.'; }            // string ✅
  const annualResults: InvestmentResult[] = [];    // empty array → set its type → every push is checked
  // for loop: annualResults.push({ year: `Year ${i + 1}`, totalAmount: total, totalInterestEarned, totalContributions });
  //                                     template literal (JS)                  shorthand properties (JS)
  return annualResults;                            // InvestmentResult[] ✅
}
// with a declared return type:
//   nothing returned          → TS2355 ... must return a value.
//   a path without a return   → TS2366 Function lacks ending return statement ...

// TYPE GUARD: typeof (JS, runtime) + return → TypeScript NARROWS the union
function printResults(results: CalculationResult) {       // reuse the alias
  if (typeof results === 'string') {
    console.log(results);
    return;                                               // without it: still string | InvestmentResult[]
  }
  for (const yearEndResult of results) {                  // here: InvestmentResult[]
    console.log(`Total: ${yearEndResult.totalAmount.toFixed(0)}`);   // rounds, returns a string
  }
}                                                         // inferred return type: void

// EXPLICIT TYPE on an object value → errors while you write it (missing / misspelled properties)
const investmentData: InvestmentData = { initialAmount: 5000, annualContribution: 500, expectedReturn: 0.08, duration: 10 };
const results = calculateInvestment(investmentData);     // inferred: CalculationResult
printResults(results);
```

```bash
tsc --init            # once: create tsconfig.json (target ES2022, keep "strict": true)
tsc                   # compile the project (no file name needed)
node calculator.js    # run the compiled JavaScript with Node.js
```

**Summary:** the demo project puts the essentials together: an object **type alias** for the input (one object parameter instead of a long parameter list), an object type for one yearly result and an **array** of it, and a **union return type** (`InvestmentResult[] | string`) so the function can return an error message instead of throwing. Inside, a **typed empty array** gets every `push` checked, and in `printResults` a **`typeof` type guard** with `return` **narrows** the union to the array. An explicit type on the input object catches missing or misspelled properties, and with a `tsconfig.json` (`strict: true`) the project compiles with `tsc` and runs with `node calculator.js`.
