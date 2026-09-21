# JS Section 02 — Fundamentals Part 1 (Quick Revision)

> Sources: my `Section 02` code, instructor's `01-Fundamentals-Part-1/final/script.js`, `section-02-summary.pdf`, `theory-lectures-v2.3.pdf`.

---

## Table of Contents

1. [Hello World & the Console](#1-hello-world--the-console)
2. [What is JavaScript?](#2-what-is-javascript)
3. [Linking a JS File](#3-linking-a-js-file)
4. [Values & Variables](#4-values--variables)
5. [Data Types](#5-data-types)
6. [let, const, var](#6-let-const-var)
7. [Basic Operators](#7-basic-operators)
8. [Operator Precedence](#8-operator-precedence)
9. [Challenge #1 — BMI](#9-challenge-1--bmi)
10. [Strings & Template Literals](#10-strings--template-literals)
11. [if / else](#11-if--else)
12. [Challenge #2 — BMI message](#12-challenge-2--bmi-message)
13. [Type Conversion & Coercion](#13-type-conversion--coercion)
14. [Truthy & Falsy Values](#14-truthy--falsy-values)
15. [Equality: == vs ===](#15-equality--vs-)
16. [Boolean Logic (theory)](#16-boolean-logic-theory)
17. [Logical Operators](#17-logical-operators)
18. [Challenge #3 — Gymnastics teams](#18-challenge-3--gymnastics-teams)
19. [switch Statement](#19-switch-statement)
20. [Statements vs Expressions](#20-statements-vs-expressions)
21. [Ternary Operator](#21-ternary-operator)
22. [Challenge #4 — Tip calculator](#22-challenge-4--tip-calculator)
23. [JS Releases: ES5, ES6+, ESNext](#23-js-releases-es5-es6-esnext)
24. [Cheat Sheet](#24-cheat-sheet)

---

## 1. Hello World & the Console

The browser console is for testing code and finding errors (not for real apps).

Open it in Chrome:
- `Ctrl + Alt + J` (Windows/Linux) / `Cmd + Option + J` (Mac)
- Right-click → Inspect → Console tab

```js
alert('Hello World!');

const javascript = 'amazing';
if (javascript === 'amazing') alert("Let's learn JavaScript!");

40 + 8 + 23 - 10; // 61  (console evaluates and shows result directly)

const totalHours = 40 + 8 + 23 - 10;
totalHours; // 61
```

---

## 2. What is JavaScript?

**JavaScript is a high-level, object-oriented, multi-paradigm programming language.**

| Term | Meaning |
|---|---|
| Programming language | Instructs the computer to do things |
| High-level | No need to manage memory etc. — abstractions make it easier |
| Object-oriented | Based on objects for storing most kinds of data |
| Multi-paradigm | Can use different styles (imperative, declarative, ...) |

**Role in web development:**
- HTML = **content** (nouns) → `<p></p>` "paragraph"
- CSS = **presentation** (adjectives) → `p {color: red}` "paragraph text is red"
- JS = **programming language** (verbs) → `p.hide()` "hide the paragraph"

**Where JS runs:**
- Browser (front-end) via JS engine: **V8** (Chrome), **SpiderMonkey** (Firefox)
- Server (back-end) via **Node.js** → full-stack with only JS
- Also native mobile / desktop apps (React Native, Electron, ...)

**History (short):** created 1995 by Brendan Eich at Netscape → Mocha → LiveScript → JavaScript (marketing, not related to Java). ES5 (2009), ES6/ES2015 (2015, biggest update), yearly releases after.

---

## 3. Linking a JS File

Two options:

**a) Inline script (small tests only):**
```html
<script>
  const javascript = 'amazing';
  console.log(40 + 8 + 23 - 10);
</script>
```

**b) External file (the right way — separates content from logic):**
```html
<!-- index.html -->
<script src="script.js"></script>
```
```js
// script.js
const javascript = 'amazing';
if (javascript === 'amazing') alert("Let's learn JavaScript!");
console.log(40 + 8 + 23 - 10);
```

> In a file you **must** use `console.log()` to see results — nothing is shown automatically like in the console.

---

## 4. Values & Variables

- **Value** = smallest unit of information (a piece of data).
- **Variable** = a named box that stores a value so we can reuse it.

```js
console.log('Jonas');   // string value
console.log(23);        // number value
console.log(23 + 7);    // expression → new value 30

let firstName = 'Jonas';
console.log(firstName); // reuse many times
```

**Naming rules:**
- Use **camelCase**: `myFirstJob`
- Allowed chars: letters, numbers, `_`, `$`
- Cannot **start with a number**
- Cannot use **reserved keywords** (`new`, `function`, `let`, ...)
- Constants that never change: `PI` (upper case)
- Don't start with upper case (`Person` is reserved by convention for classes)
- Be **descriptive**: `myCurrentJob` ✅, `job2` ❌

```js
// valid
let _age = 26;
let $name = 'Jonas';
let jonas_matilda = 'JM';
let PI = 3.1415;

// invalid
// let 3years = 3;          // starts with number
// let jonas&matilda = 'JM'; // & not allowed
// let new = 27;             // reserved keyword
```

---

## 5. Data Types

Every value is either an **object** or a **primitive**.

**The 7 primitive types:**

| # | Type | Used for | Example |
|---|---|---|---|
| 1 | `Number` | integers and decimals (always floating point) | `23`, `4.6` |
| 2 | `String` | text | `'Jonas'` |
| 3 | `Boolean` | decisions | `true` / `false` |
| 4 | `Undefined` | variable declared but no value yet ("empty") | `let x;` |
| 5 | `Null` | also "empty value", set on purpose | `null` |
| 6 | `Symbol` (ES2015) | unique, unchangeable value | — |
| 7 | `BigInt` (ES2020) | integers bigger than Number can hold | `123n` |

**Dynamic typing:** we don't declare types. The **value** has a type, **not the variable**. A variable can hold a number now and a string later.

```js
let javascriptIsFun = true;
console.log(typeof javascriptIsFun); // "boolean"
console.log(typeof 23);              // "number"
console.log(typeof 'Jonas');         // "string"

javascriptIsFun = 'YES!';            // type changed
console.log(typeof javascriptIsFun); // "string"

let year;
console.log(year);        // undefined
console.log(typeof year); // "undefined"  (value AND type are undefined)

year = 1991;
console.log(typeof year); // "number"

console.log(typeof null); // "object"  ← BUG in JS, kept for legacy reasons. Should be "null".
```

> Comments: `// single line` and `/* multi line */`

---

## 6. let, const, var

| Keyword | Reassign? | Must init? | Scope | Use |
|---|---|---|---|---|
| `let` | ✅ yes | no | block | when value will change |
| `const` | ❌ no | ✅ yes | block | **default choice** |
| `var` | ✅ yes | no | function | old way — **avoid** |

```js
let age = 30;
age = 31;               // ok (mutate / reassign)

const birthYear = 1991;
// birthYear = 1990;   // TypeError: Assignment to constant variable
// const job;          // SyntaxError: Missing initializer

var job = 'programmer';
job = 'teacher';        // works like let, but function-scoped

lastName = 'Schmedtmann'; // NO keyword → creates a property on the global object. NEVER do this.
```

**Best practice:** use `const` by default, `let` only when you know the value changes. Fewer mutations = fewer bugs. Never use `var`.

**Scope difference (my own test):**
```js
function logger() {
  if (true) {
    let a = 'let';
    console.log(a);      // ok
  }
  // console.log(a);     // ReferenceError → let is BLOCK scoped
}

function logger2() {
  if (true) {
    var b = 'var';
  }
  console.log(b);        // works → var is FUNCTION scoped
}
// console.log(b);       // ReferenceError → outside the function

function logger3() {
  if (true) {
    c = 'no keyword';    // becomes global
  }
  console.log(c);        // works
}
console.log(c);          // works even outside → it's GLOBAL (bad!)
```

---

## 7. Basic Operators

An operator transforms or combines values.

**Math operators:** `+  -  *  /  **`
```js
const now = 2037;
const ageJonas = now - 1991;  // 46
const ageSarah = now - 2018;  // 19
console.log(ageJonas, ageSarah);

console.log(ageJonas * 2);    // 92
console.log(ageJonas / 10);   // 4.6
console.log(2 ** 3);          // 8  → 2 * 2 * 2 (exponent)

// + also concatenates strings
const firstName = 'Jonas';
const lastName = 'Schmedtmann';
console.log(firstName + ' ' + lastName); // "Jonas Schmedtmann"
```

**Assignment operators:** `=  +=  -=  *=  /=  ++  --`
```js
let x = 10 + 5; // 15
x += 10;        // x = x + 10 → 25
x *= 4;         // x = x * 4  → 100
x++;            // x = x + 1  → 101
x--;            // x = x - 1  → 100
console.log(x); // 100
```

**Comparison operators:** `>  <  >=  <=` → produce a **boolean**
```js
console.log(ageJonas > ageSarah);   // true
console.log(ageSarah >= 18);        // true
const isFullAge = ageSarah >= 18;   // store the boolean
console.log(now - 1991 > now - 2018); // math first, then comparison → true
```

---

## 8. Operator Precedence

Operators run in a fixed order (like math). Full table: MDN "Operator precedence".

**Simplified order (high → low):**
1. `( )` grouping
2. `++` `--`
3. `**`
4. `*` `/` `%`
5. `+` `-`
6. `<` `>` `<=` `>=`
7. `==` `===` `!=` `!==`
8. `&&`
9. `||`
10. `? :` ternary
11. `=` `+=` ... assignment (**right-to-left**)

```js
console.log(now - 1991 > now - 2018); // math (-) before comparison (>) → true

console.log(25 - 10 - 5);   // same precedence → left-to-right → (25-10)-5 = 10

let x, y;
x = y = 25 - 10 - 5;        // assignment is right-to-left → y = 10, then x = 10
console.log(x, y);          // 10 10

const averageAge = (ageJonas + ageSarah) / 2; // ( ) forces + first
console.log(averageAge);    // 32.5
```

---

## 9. Challenge #1 — BMI

> BMI = mass / height² = mass / (height * height). Store mass & height of Mark and John, compute both BMIs, and a boolean `markHigherBMI`.
> Test 1: Mark 78 kg / 1.69 m, John 92 kg / 1.95 m. Test 2: Mark 95 kg / 1.88 m, John 85 kg / 1.76 m.

```js
const massMark = 78;
const heightMark = 1.69;
const massJohn = 92;
const heightJohn = 1.95;

const BMIMark = massMark / heightMark ** 2;          // version 1
const BMIJohn = massJohn / (heightJohn * heightJohn); // version 2
const markHigherBMI = BMIMark > BMIJohn;

console.log(BMIMark, BMIJohn, markHigherBMI); // 27.3 24.2 true
```

---

## 10. Strings & Template Literals

Template literals (ES6) use **backticks** and `${expression}` for any expression inside.

```js
const firstName = 'Jonas';
const job = 'teacher';
const birthYear = 1991;
const year = 2037;

// old way: concatenation (hard to read)
const jonas = "I'm " + firstName + ', a ' + (year - birthYear) + ' year old ' + job + '!';

// new way: template literal
const jonasNew = `I'm ${firstName}, a ${year - birthYear} year old ${job}!`;
console.log(jonasNew); // I'm Jonas, a 46 year old teacher!

console.log(`Just a regular string...`); // backticks for all strings is fine

// multi-line
console.log(`String
multiple
lines`);

// old way multi-line (avoid)
console.log('String with \n\
multiple \n\
lines');
```

---

## 11. if / else

Control structure: run different code based on a condition.

```js
if (condition) {
  // runs when condition is TRUE
} else {
  // runs when FALSE (else is optional)
}
```

```js
const age = 15;

if (age >= 18) {
  console.log('Sarah can start driving license 🚗');
} else {
  const yearsLeft = 18 - age;
  console.log(`Sarah is too young. Wait another ${yearsLeft} years :)`);
}

// declare outside, assign inside (so the variable is usable after the block)
const birthYear = 2012;
let century;
if (birthYear <= 2000) {
  century = 20;
} else {
  century = 21;
}
console.log(century); // 21
```

---

## 12. Challenge #2 — BMI message

> Improve Challenge #1: print who has the higher BMI using a template literal with the values.

```js
const massMark = 78, heightMark = 1.69;
const massJohn = 92, heightJohn = 1.95;

const BMIMark = massMark / heightMark ** 2;
const BMIJohn = massJohn / (heightJohn * heightJohn);

if (BMIMark > BMIJohn) {
  console.log(`Mark's BMI (${BMIMark.toFixed(1)}) is higher than John's (${BMIJohn.toFixed(1)})!`);
} else {
  console.log(`John's BMI (${BMIJohn.toFixed(1)}) is higher than Mark's (${BMIMark.toFixed(1)})!`);
}
// Mark's BMI (27.3) is higher than John's (24.2)!
```

> `.toFixed(n)` rounds a number to `n` decimals and returns a **string**.

---

## 13. Type Conversion & Coercion

- **Conversion** = we do it manually (explicit): `Number()`, `String()`, `Boolean()`
- **Coercion** = JS does it automatically (implicit) behind the scenes

```js
// CONVERSION
const inputYear = '1991';
console.log(inputYear + 18);          // "199118"  (string + number → string)
console.log(Number(inputYear) + 18);  // 2009

console.log(Number('Jonas'));         // NaN  → "Not a Number" (invalid number)
console.log(typeof NaN);              // "number"  (yes, really)

console.log(String(23), 23);          // "23" 23   (one string, one number)
// Boolean() → see next section
```

```js
// COERCION
console.log('I am ' + 23 + ' years old'); // "I am 23 years old"  → + converts number to STRING
console.log('23' - '10' - 3);             // 10                   → - converts strings to NUMBER
console.log('23' * '2');                  // 46
console.log('23' / '2');                  // 11.5
console.log('23' > '18');                 // true
console.log('23' > '180');                // true
console.log('23' + '10' + 3);             // "23103"

let n = '1' + 1; // "11" (string)
n = n - 1;       // 10   (number)
console.log(n);  // 10
```

**Rules to remember:**
- `+` with a string → everything becomes a **string**
- `-`, `*`, `/`, `<`, `>` → strings become **numbers**
- `Number('abc')` → `NaN`

---

## 14. Truthy & Falsy Values

Values that become `false` when converted to boolean. **Only 5 falsy values:**

```
0    ''    undefined    null    NaN
```

Everything else is **truthy** (including `'0'`, `' '`, `[]`, `{}`, `-1`).

```js
console.log(Boolean(0));         // false
console.log(Boolean(undefined)); // false
console.log(Boolean(''));        // false
console.log(Boolean('Jonas'));   // true
console.log(Boolean({}));        // true (empty object is truthy)
```

Conversion to boolean happens implicitly in **conditions** and with **logical operators**:

```js
const money = 0;
if (money) {
  console.log("Don't spend it all ;)");
} else {
  console.log('You should get a job!'); // runs → 0 is falsy
}

let height = 0;
if (height) {
  console.log('YAY! Height is defined');
} else {
  console.log('Height is UNDEFINED'); // runs → BUG: 0 is a valid height but it is falsy
}
// safer: if (height !== undefined) ...
```

---

## 15. Equality: == vs ===

| Operator | Name | Coercion | `'18' ? 18` |
|---|---|---|---|
| `===` | strict equality | ❌ no | `false` |
| `==` | loose equality | ✅ yes | `true` |
| `!==` | strict inequality | ❌ no | `true` |
| `!=` | loose inequality | ✅ yes | `false` |

```js
const age = '18';
if (age === 18) console.log('adult (strict)'); // not printed → string vs number
if (age == 18)  console.log('adult (loose)');  // printed → '18' coerced to 18
```

`prompt()` always returns a **string** → convert before comparing:

```js
const favourite = Number(prompt("What's your favourite number?"));
console.log(typeof favourite); // "number"

if (favourite === 23) {
  console.log('Cool! 23 is an amazing number!');
} else if (favourite === 7) {
  console.log('7 is also a cool number');
} else if (favourite === 9) {
  console.log('9 is also a cool number');
} else {
  console.log('Number is not 23 or 7 or 9');
}

if (favourite !== 23) console.log('Why not 23?');
```

**Rule:** always use `===` and `!==`. Convert types manually when needed. Avoid `==` — it causes hard-to-find bugs.

---

## 16. Boolean Logic (theory)

| Operator | Name | True when... |
|---|---|---|
| `A && B` | AND | **all** operands are true |
| `A \|\| B` | OR | **at least one** operand is true |
| `!A` | NOT | inverts the value |

**Truth tables:**

| A | B | A AND B | A OR B |
|---|---|---|---|
| true | true | **true** | **true** |
| true | false | false | **true** |
| false | true | false | **true** |
| false | false | false | false |

**Worked example** (`age = 16`):
- A: age ≥ 20 → `false`
- B: age < 30 → `true`

| Expression | Result |
|---|---|
| `!A` | true |
| `A && B` | false |
| `A \|\| B` | true |
| `!A && B` | true |
| `A \|\| !B` | false |

---

## 17. Logical Operators

```js
const hasDriversLicense = true; // A
const hasGoodVision = true;     // B
const isTired = false;          // C

console.log(hasDriversLicense && hasGoodVision); // true
console.log(hasDriversLicense || hasGoodVision); // true
console.log(!hasDriversLicense);                 // false

// combine as many as needed
console.log(hasDriversLicense && hasGoodVision && isTired);  // false
console.log(hasDriversLicense && hasGoodVision && !isTired); // true

if (hasDriversLicense && hasGoodVision && !isTired) {
  console.log('Sarah is able to drive!');
} else {
  console.log('Someone else should drive...');
}
```

---

## 18. Challenge #3 — Gymnastics teams

> Dolphins vs Koalas, 3 scores each. Highest average wins. Handle draw.
> BONUS 1: a team wins only if average ≥ 100. BONUS 2: draw also needs both ≥ 100, else no one wins.
> Data: Dolphins 96,108,89 / Koalas 88,91,110. Bonus1: D 97,112,101 / K 109,95,123. Bonus2: D 97,112,101 / K 109,95,106.

```js
const scoreDolphins = (97 + 112 + 101) / 3;
const scoreKoalas = (109 + 95 + 106) / 3;
console.log(scoreDolphins, scoreKoalas);

if (scoreDolphins > scoreKoalas && scoreDolphins >= 100) {
  console.log('Dolphins win the trophy 🏆');
} else if (scoreKoalas > scoreDolphins && scoreKoalas >= 100) {
  console.log('Koalas win the trophy 🏆');
} else if (scoreDolphins === scoreKoalas && scoreDolphins >= 100 && scoreKoalas >= 100) {
  console.log('Both win the trophy!');
} else {
  console.log('No one wins the trophy 😭');
}
```

---

## 19. switch Statement

Compare **one value** against **many options**. Uses **strict equality** (`===`). Without `break` execution "falls through" to the next case.

```js
const day = 'friday';

switch (day) {
  case 'monday': // day === 'monday'
    console.log('Plan course structure');
    console.log('Go to coding meetup');
    break;
  case 'tuesday':
    console.log('Prepare theory videos');
    break;
  case 'wednesday':
  case 'thursday': // same code for both (fall-through on purpose)
    console.log('Write code examples');
    break;
  case 'friday':
    console.log('Record videos');
    break;
  case 'saturday':
  case 'sunday':
    console.log('Enjoy the weekend :D');
    break;
  default: // like else
    console.log('Not a valid day!');
}
```

Same thing with if/else:
```js
if (day === 'monday') {
  console.log('Plan course structure');
  console.log('Go to coding meetup');
} else if (day === 'tuesday') {
  console.log('Prepare theory videos');
} else if (day === 'wednesday' || day === 'thursday') {
  console.log('Write code examples');
} else if (day === 'friday') {
  console.log('Record videos');
} else if (day === 'saturday' || day === 'sunday') {
  console.log('Enjoy the weekend :D');
} else {
  console.log('Not a valid day!');
}
```

---

## 20. Statements vs Expressions

- **Expression** → a piece of code that **produces a value**
- **Statement** → a bigger piece of code that **does something** but produces no value (ends with `;` usually)

```js
// expressions
3 + 4
1991
true && false && !false

// statement (contains expressions inside)
if (23 > 10) {
  const str = '23 is bigger'; // the declaration is a statement, '23 is bigger' is an expression
}
```

**Why it matters:** template literals only accept **expressions**:
```js
const me = 'Jonas';
console.log(`I'm ${2037 - 1991} years old ${me}`); // ✅ expression
// console.log(`${if (age > 18) {...}}`);          // ❌ statement → error
```

---

## 21. Ternary Operator

Short `if/else` that is an **expression** (produces a value). Syntax: `condition ? valueIfTrue : valueIfFalse`

```js
const age = 23;

// as a statement
age >= 18 ? console.log('I like to drink fruits jus') : console.log('I like to drink water 💧');

// as a value (most useful)
const drink = age >= 18 ? 'fruits jus' : 'water 💧';
console.log(drink); // fruits jus

// same with if/else (longer)
let drink2;
if (age >= 18) {
  drink2 = 'fruits jus';
} else {
  drink2 = 'water 💧';
}

// inside a template literal (only possible because it's an expression)
console.log(`I like to drink ${age >= 18 ? 'fruits jus' : 'water 💧'}`);
```

Use it for quick one-line decisions. For multi-line logic keep `if/else`.

---

## 22. Challenge #4 — Tip calculator

> Tip 15% if bill is between 50 and 300, else 20%. No if/else allowed. Print bill, tip and total.
> Test: 275, 40, 430.

```js
const bill = 275;
const tip = bill >= 50 && bill <= 300 ? bill * 0.15 : bill * 0.2;
console.log(`The bill was ${bill}, the tip was ${tip}, and the total value ${bill + tip}`);
// The bill was 275, the tip was 41.25, and the total value 316.25
```

---

## 23. JS Releases: ES5, ES6+, ESNext

**Timeline:**

| Year | Event |
|---|---|
| 1995 | Brendan Eich creates JS in 10 days (Mocha) |
| 1996 | Mocha → LiveScript → JavaScript (to attract Java devs; no relation to Java). Microsoft copies it as JScript |
| 1997 | ECMA releases **ES1** — first official standard. **ECMAScript** = the standard, **JavaScript** = the language in practice |
| 2009 | **ES5** — many new features |
| 2015 | **ES6 / ES2015** — biggest update ever (let/const, arrow functions, template literals, classes, destructuring, ...) |
| 2016 → ∞ | Annual releases: ES2016, ES2017, ... fewer features per update |

**Backwards compatibility — "Don't break the web":**
- Old features are **never removed** → 1997 code still runs in a 2020 engine
- Not new versions, just incremental updates
- **Not forwards compatible**: old browsers don't understand new code

**How to use modern JS today:**
- Development → just use latest Chrome
- Production → use **Babel** to **transpile** + **polyfill** (convert to ES5 for all browsers)

| Version | Support |
|---|---|
| ES5 | Fully supported everywhere (even IE9 from 2011) |
| ES6 → ES2020 | All modern browsers, none in old ones; use in production with transpiling |
| ESNext (ES2021+) | Future features at Stage 4 of proposals; some usable with transpiling |

**Why still learn old JS (ES5)?**
1. Better understanding of how JS actually works
2. Many tutorials/code online are still ES5
3. Old codebases at work are ES5

---

## 24. Cheat Sheet

```js
// declare
const x = 1;     // default, no reassign
let y = 2;       // will change
// var → avoid,  no keyword → never

// types
typeof 23        // "number"
typeof 'a'       // "string"
typeof true      // "boolean"
typeof undefined // "undefined"
typeof null      // "object"  (bug)
typeof NaN       // "number"

// convert
Number('23')     // 23
Number('abc')    // NaN
String(23)       // "23"
Boolean(0)       // false

// falsy (only 5): 0  ''  undefined  null  NaN

// coercion
'1' + 1          // "11"   (+ → string)
'5' - 1          // 4      (- * / → number)

// compare
===  !==         // strict → USE THESE
==   !=          // loose  → avoid

// logic
&&  ||  !

// strings
`I'm ${name}, ${2037 - 1991} years old`

// decisions
if (c) {} else if (c2) {} else {}
switch (v) { case 'a': ...; break; default: ... }
const r = c ? 'yes' : 'no';

// precedence: ( ) > ** > * / > + - > < > > === > && > || > ? : > =  (assignment right-to-left)
```
