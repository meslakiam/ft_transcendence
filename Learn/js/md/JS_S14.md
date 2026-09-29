# JS Section 14 — Object-Oriented Programming (OOP) With JavaScript (Quick Revision)

> Sources: my `Section-14-Object-Oriented-Programming-OOP-With-JavaScript/script.js`, instructor's `14-OOP/final/script.js`, `theory-lectures-v2.3.pdf`.

**The section:** no project this time — pure theory on how objects and "classes" really work in JavaScript. Three ways of doing the same thing (**constructor functions**, **ES6 classes**, **`Object.create`**), inheritance between "classes" with each of them, and finally **encapsulation** with private class fields and **method chaining**.

---

## Table of Contents

1. [What is OOP?](#1-what-is-oop)
2. [The 4 Fundamental OOP Principles](#2-the-4-fundamental-oop-principles)
3. [OOP in JavaScript: Prototypes](#3-oop-in-javascript-prototypes)
4. [Constructor Functions and the `new` Operator](#4-constructor-functions-and-the-new-operator)
5. [Prototypes](#5-prototypes)
6. [Prototypal Inheritance and the Prototype Chain](#6-prototypal-inheritance-and-the-prototype-chain)
7. [Prototypal Inheritance on Built-In Objects](#7-prototypal-inheritance-on-built-in-objects)
8. [Challenge #1 — Car (constructor function)](#8-challenge-1--car-constructor-function)
9. [ES6 Classes](#9-es6-classes)
10. [Setters and Getters](#10-setters-and-getters)
11. [Static Methods](#11-static-methods)
12. [Object.create](#12-objectcreate)
13. [Challenge #2 — Car (ES6 class, getters & setters)](#13-challenge-2--car-es6-class-getters--setters)
14. [Inheritance Between "Classes": Constructor Functions](#14-inheritance-between-classes-constructor-functions)
15. [Challenge #3 — EV (polymorphism)](#15-challenge-3--ev-polymorphism)
16. [Inheritance Between "Classes": ES6 Classes](#16-inheritance-between-classes-es6-classes)
17. [Inheritance Between "Classes": Object.create](#17-inheritance-between-classes-objectcreate)
18. [Another Class Example: Account](#18-another-class-example-account)
19. [Encapsulation: Protected Properties](#19-encapsulation-protected-properties)
20. [Encapsulation: Private Class Fields and Methods](#20-encapsulation-private-class-fields-and-methods)
21. [Chaining Methods](#21-chaining-methods)
22. [ES6 Classes Summary](#22-es6-classes-summary)
23. [Challenge #4 — EV (ES6 class, private field, chaining)](#23-challenge-4--ev-es6-class-private-field-chaining)
24. [Cheat Sheet](#24-cheat-sheet)

---

## 1. What is OOP?

**Object-oriented programming** is a programming *paradigm* (a style of writing and organizing code) based on the concept of **objects**.

- We use objects to **model** real-world or abstract features — a user, a todo item, an HTML component, a data structure.
- Objects pack **data** (properties) and the matching **behaviour** (methods) into one **self-contained** block.
- Objects are the **building blocks** of an application and **interact** with one another.
- Interactions happen through a **public interface (API)**: the methods that code *outside* the object is allowed to call.
- Goal: **organize** code so it's more flexible and easier to maintain — avoid "spaghetti code".

**Classes & instances (traditional OOP):** a *class* is a blueprint; an *instance* is a real object created from it (a real house built from an abstract plan). Creating an instance from a class = **instantiation**.

⚠️ That's the *conceptual* model only. JavaScript does **not** have real classes — it works differently (§3), but the vocabulary and the principles still apply.

---

## 2. The 4 Fundamental OOP Principles

"How do we actually design classes? How do we model real-world data into classes?" — four principles guide it:

| Principle | Meaning | In this section |
|---|---|---|
| **Abstraction** | Ignore or hide details that don't matter, so we get an *overview* of the thing we're implementing instead of messing with low-level details | `withdraw(100)` — the caller doesn't care that a negative number gets pushed |
| **Encapsulation** | Keep properties and methods **private** inside the class so they're not accessible from outside. Expose some methods as the **public interface (API)** | `#movements`, `#pin`, `#approveLoan()` (§20) |
| **Inheritance** | Make all properties and methods of a class available to a **child** class → a hierarchy. Reuses common logic and models real-world relationships | `Student extends Person` (§14–17) |
| **Polymorphism** | A child class can **overwrite** a method it inherited from its parent | `StudentCl.calcAge()` replaces `PersonCl.calcAge()` (§16) |

**Why encapsulation matters:** it prevents external code from *accidentally* manipulating internal state, and lets us change the internal implementation without the risk of breaking external code.

---

## 3. OOP in JavaScript: Prototypes

| "Classical" OOP (Java, C++, C#) | OOP in JavaScript |
|---|---|
| Objects are **instantiated** from a class (blueprint) | Objects are **linked** to a **prototype** object |
| Behaviour (methods) is **copied** from the class into every instance | The prototype **contains** the methods; every object linked to it can **access** them |
| | Behaviour is **delegated** to the linked prototype → **prototypal inheritance / delegation** |

Example: `Array.prototype` is the prototype of every array we create → every array has access to `.map()`, even though `map` is not stored on the array itself.

**3 ways of implementing prototypal inheritance in JS:**

1. **Constructor functions** — create objects from a function. This is how the built-ins (`Array`, `Map`, `Set`…) are implemented.
2. **ES6 classes** — modern alternative syntax. **Syntactic sugar**: behind the scenes they work *exactly* like constructor functions. They do **not** behave like classical classes.
3. **`Object.create()`** — the easiest and most direct way to link an object to a prototype object.

> The 4 pillars (abstraction, encapsulation, inheritance, polymorphism) are still valid, whichever technique we use.

---

## 4. Constructor Functions and the `new` Operator

A constructor function is a **normal function** that is called with `new`. Convention: the name starts with a **capital letter**. Arrow functions can't be constructors (no own `this`).

```js
const Person = function (firstName, birthYear) {
  // instance properties → set on the new object
  this.firstName = firstName;
  this.birthYear = birthYear;

  // ❌ NEVER create methods inside a constructor:
  //    every instance would carry its own copy of the function → terrible for performance
  // this.calcAge = function () { ... };
};

const jonas = new Person('Jonas', 1991);   // Person { firstName: 'Jonas', birthYear: 1991 }
const matilda = new Person('Matilda', 2017);

jonas instanceof Person;   // true
```

**What `new` does — 4 steps:**

```
1. A new empty object {} is created
2. The function is called, with  this = {}
3. {} is linked to the constructor's prototype property  →  {}.__proto__ = Person.prototype
4. The function automatically returns {}                    (no return statement needed)
```

**"Static" method on the constructor** — attached to the function object itself, **not** inherited by the instances:
```js
Person.hey = function () {
  console.log('Hey there 👋');
  console.log(this);   // → the Person constructor function itself
};
Person.hey();   // ✅
jonas.hey();    // ❌ TypeError: jonas.hey is not a function — it's not on Person.prototype
```

> My script names the property `birthDay` but stores a year — it's `birthYear` here for clarity. My `calcAge` uses `new Date().getFullYear()` instead of the instructor's hardcoded `2037`; the notes keep my version.

---

## 5. Prototypes

Every function automatically gets a **`prototype`** property (an object). Every object created with `new Person()` gets access to everything on `Person.prototype`.

```js
Person.prototype.calcAge = function () {
  return new Date().getFullYear() - this.birthYear;   // this → the object the method is called on
};

jonas.calcAge();     // ✅ works — jonas doesn't HAVE calcAge, it reaches it through the prototype
matilda.calcAge();   // only ONE copy of calcAge exists, on Person.prototype

jonas.__proto__;                        // Person.prototype
jonas.__proto__ === Person.prototype;   // true
Person.prototype.isPrototypeOf(jonas);  // true
Person.prototype.isPrototypeOf(Person); // false ⚠️
```

⚠️ **`Person.prototype` is NOT the prototype of `Person`.** It is the prototype of all objects *created by* `Person`. A better name would have been `prototypeOfLinkedObjects`.

```
 Constructor function  ──.prototype───▶  Prototype object
      [Person()]       ◀──.constructor── [Person.prototype]   { calcAge: fn }
                                                ▲
                                                │ .__proto__
                                          Object [jonas]      { firstName, birthYear }
```

**Properties on the prototype** behave like methods — shared, not own:
```js
Person.prototype.species = 'Homo Sapiens';
jonas.species;     // 'Homo Sapiens'  (via the chain)
matilda.species;   // 'Homo Sapiens'

jonas.hasOwnProperty('firstName');  // true
jonas.hasOwnProperty('species');    // false — it lives on the prototype

// assigning the same name on the object SHADOWS the prototype, it does NOT change it
jonas.species = 'hey';
jonas.species;     // 'hey'           (own property now)
matilda.species;   // 'Homo Sapiens'  (still read from the prototype)
```

---

## 6. Prototypal Inheritance and the Prototype Chain

When we access a property or method, JS looks on the object first; if it's not there, on the object's prototype; then on *that* prototype's prototype… until it hits `null`. This series of links is the **prototype chain** — the same idea as the **scope chain**, but for objects.

```
   null
    ▲  .__proto__
 Object.prototype     { hasOwnProperty, toString, ... }   ← top of the chain. Created by the built-in
    ▲  .__proto__                                            Object() constructor: {} === new Object()
 Person.prototype     { calcAge, species }
    ▲  .__proto__
 jonas                { firstName, birthYear }
```

```js
jonas.__proto__;                       // Person.prototype
jonas.__proto__.__proto__;             // Object.prototype
jonas.__proto__.__proto__.__proto__;   // null

jonas.hasOwnProperty('firstName');     // not on jonas, not on Person.prototype → found on Object.prototype

console.dir(Person.prototype.constructor);   // → Person  (points back to the function)
```

`Object.prototype` is itself an object → every object has a prototype, and the chain always ends at `Object.prototype` → `null`.

> `__proto__` is a legacy accessor kept for compatibility. The standard way is `Object.getPrototypeOf(jonas)` / `Object.setPrototypeOf(obj, proto)`. Fine for exploring in the console.

---

## 7. Prototypal Inheritance on Built-In Objects

Every built-in works exactly the same way — arrays, functions, DOM elements are all objects linked through prototypes.

```js
const arr = [3, 6, 6, 5, 6, 9, 9];     // literal === new Array(...)
arr.__proto__;                          // Array.prototype → map, filter, push, ...
arr.__proto__ === Array.prototype;      // true
arr.__proto__.__proto__;                // Object.prototype

// extending a built-in prototype — every array now has .unique()
Array.prototype.unique = function () {
  return [...new Set(this)];
};
arr.unique();   // [3, 6, 5, 9]
```

⚠️ Extending built-in prototypes is a **bad idea** in real code: a future JS version could add a method with the same name but different behaviour, and on a team a name clash is guaranteed. Fine for learning.

**DOM elements** — the inheritance chain from Section 13, seen from the object side:
```js
const h1 = document.querySelector('h1');
h1.__proto__;             // HTMLHeadingElement.prototype
h1.__proto__.__proto__;   // HTMLElement.prototype
// → Element.prototype → Node.prototype → EventTarget.prototype → Object.prototype → null
```

**Functions are objects too** — that's why they have methods:
```js
console.dir(x => x + 1);   // __proto__: Function.prototype → apply, bind, call, ...
```

---

## 8. Challenge #1 — Car (constructor function)

```js
const Car = function (make, speed) {
  this.make = make;
  this.speed = speed;
};

Car.prototype.accelerate = function () {
  this.speed += 10;
  console.log(`${this.make} is going at ${this.speed} km/h`);
};

Car.prototype.brake = function () {
  this.speed -= 5;
  console.log(`${this.make} is going at ${this.speed} km/h`);
};

const bmw = new Car('BMW', 120);
const mercedes = new Car('Mercedes', 95);

bmw.accelerate();        // BMW is going at 130 km/h
bmw.accelerate();        // BMW is going at 140 km/h
bmw.brake();             // BMW is going at 135 km/h
mercedes.accelerate();   // Mercedes is going at 105 km/h
```

> **My version** gives `speed = 0` as a default parameter and moves the `console.log` into a shared `Car.prototype.printSpeed()` that both `accelerate` and `brake` call — one place to change the message.

---

## 9. ES6 Classes

Same mechanism as constructor functions, nicer syntax. A class is a special kind of **function** — it has a `prototype` property, and `new` does the same 4 steps.

```js
// class expression
// const PersonCl = class {};

// class declaration
class PersonCl {
  constructor(fullName, birthYear) {   // called automatically by new
    this.fullName = fullName;
    this.birthYear = birthYear;
  }

  // instance methods → added to PersonCl.prototype, NOT to each object
  calcAge() {
    return new Date().getFullYear() - this.birthYear;
  }

  greet() {
    console.log(`Hey ${this.fullName}`);
  }
}   // ⚠️ no commas between methods (this is not an object literal)

const jessica = new PersonCl('Jessica Davis', 1996);
jessica.calcAge();
jessica.__proto__ === PersonCl.prototype;   // true

// proof it's just a constructor function under the hood — this works exactly the same:
PersonCl.prototype.greet = function () {
  console.log(`Hey ${this.fullName}`);
};
```

**3 things to remember:**
1. Classes are **NOT hoisted** — even class *declarations* (unlike function declarations). Declare first, use after.
2. Classes are **first-class citizens** — pass them into functions, return them from functions.
3. The class body is always executed in **strict mode**.

```js
// 2. first-class citizen — my version: a factory that receives a class as an argument
function createAnObjectOfYourClass(yourClass, ...args) {
  return new yourClass(...args);
}
const p3 = createAnObjectOfYourClass(PersonCl, 'Alae Azzaoui', 1996);
```

---

## 10. Setters and Getters

Every object can have **accessor properties** (getters/setters) next to its normal **data properties**. They look like properties from the outside but run a function.

```js
const account = {
  owner: 'Jonas',
  movements: [200, 530, 120, 300],

  get latest() {
    return this.movements.slice(-1).pop();   // or this.movements.at(-1)
  },

  set latest(mov) {                          // a setter takes EXACTLY one parameter
    this.movements.push(mov);
  },
};

account.latest;        // 300 — no parentheses, read like a property
account.latest = 50;   // runs the setter → movements: [200, 530, 120, 300, 50]
```

**In classes** — the same syntax, great for **data validation**:
```js
class PersonCl {
  constructor(fullName, birthYear) {
    this.fullName = fullName;   // ← this line TRIGGERS the setter below
    this.birthYear = birthYear;
  }

  get age() {                    // a computed property
    return new Date().getFullYear() - this.birthYear;
  }

  // setter for a name that the constructor also sets → validation on creation
  set fullName(name) {
    if (name.includes(' ')) this._fullName = name;   // _ → store under a DIFFERENT name
    else alert(`${name} is not a full name!`);
  }

  get fullName() {               // so jessica.fullName still works
    return this._fullName;
  }
}

jessica.age;        // 30 — getter, no ()
jessica.fullName;   // 'Jessica Davis' — read through the getter, stored as _fullName
jessica;            // PersonCl { _fullName: 'Jessica Davis', birthYear: 1996 }
```

⚠️ **Why `_fullName`:** `this.fullName = name` *inside* the setter would call the setter again → infinite recursion (`Maximum call stack size exceeded`). So the setter stores under `_fullName`, and a getter with the original name reads it back. A getter/setter pair with the same name is the pattern.

> In my version the setter does nothing when the name has no space, so `_fullName` silently stays `undefined`. The instructor alerts. Either way, make invalid input *visible* — silent failure is the worst option.

---

## 11. Static Methods

Methods on the **constructor / class itself**, not on the prototype → not inherited by instances. Used as helpers and "namespaces".

```js
// built-in examples
Array.from(document.querySelectorAll('h1'));   // ✅ on the Array constructor
[1, 2, 3].from();                              // ❌ TypeError — not on Array.prototype
Number.parseFloat('12.5px');                   // ✅ on Number, not on numbers

// constructor function
Person.hey = function () {
  console.log(this);   // → Person
};

// ES6 class → static keyword
class PersonCl {
  static hey() {
    console.log('Hey there 👋');
    console.log(this);   // → the class PersonCl
  }
}
PersonCl.hey();   // ✅
jessica.hey();    // ❌ TypeError
```

Inside a static method `this` is the **class**, so it can access other static members but **not** instance properties.

---

## 12. Object.create

The third way: no constructor function, no `prototype` property, no `new`. We build the prototype object **by hand** and link objects to it **explicitly**.

```js
const PersonProto = {
  calcAge() {
    return new Date().getFullYear() - this.birthYear;
  },

  // NOT a constructor — just a normal method by convention (any name would do)
  init(firstName, birthYear) {
    this.firstName = firstName;
    this.birthYear = birthYear;
  },
};

const steven = Object.create(PersonProto);   // {} whose __proto__ is PersonProto
steven.firstName = 'Steven';                 // manual — works, but ugly
steven.birthYear = 2002;
steven.calcAge();
steven.__proto__ === PersonProto;            // true

const sarah = Object.create(PersonProto);
sarah.init('Sarah', 1979);                   // ✅ regular method call → this = sarah
sarah.calcAge();
```

```
   null  ◀──  Object.prototype  ◀──  PersonProto { calcAge, init }  ◀──  sarah { firstName, birthYear }
                                     ↑ a plain object — there is no Person() function anywhere
```

The chain has the same shape as with constructor functions, only the way the link is created differs: `new` sets it automatically (step 3); `Object.create` sets it directly. Least used of the three in practice, but the basis for §17.

---

## 13. Challenge #2 — Car (ES6 class, getters & setters)

Re-create Challenge #1 as an ES6 class, plus a `speedUS` getter/setter (mi/h ↔ km/h, factor 1.6).

```js
class CarCl {
  constructor(make, speed) {
    this.make = make;
    this.speed = speed;
  }

  accelerate() {
    this.speed += 10;
    console.log(`${this.make} is going at ${this.speed} km/h`);
  }

  brake() {
    this.speed -= 5;
    console.log(`${this.make} is going at ${this.speed} km/h`);
  }

  get speedUS() {
    return this.speed / 1.6;           // read: convert km/h → mi/h on the fly
  }

  set speedUS(speed) {
    this.speed = speed * 1.6;          // write: convert mi/h → km/h before storing
  }
}

const ford = new CarCl('Ford', 120);
ford.speedUS;        // 75
ford.accelerate();   // Ford is going at 130 km/h
ford.accelerate();   // Ford is going at 140 km/h
ford.brake();        // Ford is going at 135 km/h
ford.speedUS = 50;   // setter → speed = 80
ford;                // CarCl { make: 'Ford', speed: 80 }
```

`speedUS` is never stored — the getter computes it from `speed`, and the setter writes back to `speed`. That's the typical getter/setter use: one source of truth, several views on it.

> Not in my `script.js` yet.

---

## 14. Inheritance Between "Classes": Constructor Functions

Goal: a `Student` "class" that inherits from `Person`. A student is a *more specific type* of person → ideal child class. We need **two** things: reuse the parent constructor, and link the two prototypes.

```js
const Person = function (firstName, birthYear) {
  this.firstName = firstName;
  this.birthYear = birthYear;
};
Person.prototype.calcAge = function () {
  return new Date().getFullYear() - this.birthYear;
};

const Student = function (firstName, birthYear, course) {
  // ❌ Person(firstName, birthYear) → a regular call: this = undefined in strict mode
  Person.call(this, firstName, birthYear);   // ✅ run the parent constructor with OUR this
  this.course = course;
};

// 🔗 link the prototypes — MUST come BEFORE adding methods to Student.prototype
//    (Object.create returns a NEW empty object, which REPLACES the old Student.prototype)
Student.prototype = Object.create(Person.prototype);

Student.prototype.introduce = function () {
  console.log(`My name is ${this.firstName} and I study ${this.course}`);
};

// repair the constructor pointer — the fresh object has none, so it resolved to Person
Student.prototype.constructor = Student;

const mike = new Student('Mike', 2020, 'Computer Science');
mike.introduce();
mike.calcAge();   // ✅ not on mike, not on Student.prototype → found on Person.prototype

mike.__proto__;              // Student.prototype
mike.__proto__.__proto__;    // Person.prototype
mike instanceof Student;     // true
mike instanceof Person;      // true  — instanceof walks the whole chain
mike instanceof Object;      // true
```

```
 null ◀─ Object.prototype ◀─ Person.prototype ◀─ Student.prototype ◀─ mike
                             { calcAge }         { introduce }        { firstName, birthYear, course }
                                        ↑ created manually with Object.create(Person.prototype)
```

**Why `Object.create(Person.prototype)` and not…**
- ❌ `Student.prototype = Person.prototype` — makes them the **same object**. Nothing is inherited, and `Student.prototype.introduce = ...` would give *every Person* an `introduce` method. (The slide's 👎 BAD diagram.)
- ❌ `Student.prototype = new Person()` — would run the constructor with `undefined` args and leave junk `firstName`/`birthYear` properties on the prototype.

⚠️ **Bug in my version:** `Student.prototype.constractor = Student;` — a typo. It creates a useless `constractor` property, and `p7.constructor` still resolves to **`Person`** through the chain. Spell it `constructor`.

> **Extra in my version** (not a bug): `Student.__proto__ = Person;` links the constructor *function itself* to `Person`, so **static** methods are inherited too — `Student.hey()` works. That's exactly what ES6 `extends` does behind the scenes (§16). The cleaner way to write it is `Object.setPrototypeOf(Student, Person)`. Two separate links, don't mix them up:
> ```js
> Student.prototype.__proto__ === Person.prototype;   // instances inherit  → Object.create
> Student.__proto__           === Person;             // statics inherit    → setPrototypeOf / extends
> ```

---

## 15. Challenge #3 — EV (polymorphism)

An `EV` (electric car) inherits from `Car` (§8) and gets a `charge` property, a `chargeBattery(chargeTo)` method, and its **own** `accelerate` (+20 km/h, −1 % charge).

```js
const EV = function (make, speed, charge) {
  Car.call(this, make, speed);
  this.charge = charge;
};

EV.prototype = Object.create(Car.prototype);   // link — before adding methods

EV.prototype.chargeBattery = function (chargeTo) {
  this.charge = chargeTo;
};

// POLYMORPHISM — same name as Car.prototype.accelerate → found FIRST in the chain
EV.prototype.accelerate = function () {
  this.speed += 20;
  this.charge--;
  console.log(`${this.make} is going at ${this.speed} km/h, with a charge of ${this.charge}%`);
};

const tesla = new EV('Tesla', 120, 23);
tesla.chargeBattery(90);
tesla.brake();        // Tesla is going at 115 km/h                        ← from Car.prototype
tesla.accelerate();   // Tesla is going at 135 km/h, with a charge of 89%  ← EV's own version
```

The lookup stops at the first match: `tesla` → `EV.prototype` (has `accelerate` ✅). `Car.prototype.accelerate` is never reached — the child **overrides** the parent.

> Not in my `script.js` yet.

---

## 16. Inheritance Between "Classes": ES6 Classes

Two keywords do everything §14 did by hand: **`extends`** (links the prototypes) and **`super()`** (calls the parent constructor).

```js
class StudentCl extends PersonCl {          // extends → Student.prototype linked to PersonCl.prototype
  constructor(fullName, birthYear, course) {
    super(fullName, birthYear);   // ✅ parent constructor. ALWAYS FIRST — it's what creates `this`
    this.course = course;         // only after super() can we touch this
  }

  introduce() {
    console.log(`My name is ${this.fullName} and I study ${this.course}`);
  }

  // POLYMORPHISM — shadows PersonCl.prototype.calcAge
  calcAge() {
    return `I'm ${super.calcAge()} years old, but as a student I feel more like ${super.calcAge() + 10}`;
  }
}

const martha = new StudentCl('Martha Jones', 2012, 'Computer Science');
martha.introduce();
martha.calcAge();   // the StudentCl version
martha.greet();     // inherited from PersonCl
```

- If the child needs **no extra parameters**, omit the constructor entirely — JS generates one that calls `super(...args)` for you.
- **`super.method()`** calls the parent's version from inside an override — **my version** does this in `calcAge`; the instructor recomputes the age instead. Reusing the parent avoids duplicating its logic.
- `extends` also links the **classes themselves**: `StudentCl.__proto__ === PersonCl`, so `StudentCl.hey()` works (static inheritance).

```
 null ◀─ Object.prototype ◀─ PersonCl.prototype ◀─ StudentCl.prototype ◀─ martha      (instances)
 null ◀─ Object.prototype ◀─ Function.prototype ◀─ PersonCl ◀─ StudentCl               (the classes)
```

> ES6 class inheritance still runs on prototypes — it just hides the plumbing. Some people avoid classes because they "hide how JS works"; that's fine to know, but classes are less error-prone than §14 and perfectly good to use.

---

## 17. Inheritance Between "Classes": Object.create

The purest form: **objects linked to objects**. The "child prototype" is simply an object whose prototype is the parent prototype.

```js
const PersonProto = {
  calcAge() {
    return new Date().getFullYear() - this.birthYear;
  },
  init(firstName, birthYear) {
    this.firstName = firstName;
    this.birthYear = birthYear;
  },
};

const StudentProto = Object.create(PersonProto);   // StudentProto inherits from PersonProto

StudentProto.init = function (firstName, birthYear, course) {
  PersonProto.init.call(this, firstName, birthYear);   // reuse the parent init
  this.course = course;
};

StudentProto.introduce = function () {
  console.log(`My name is ${this.firstName} and I study ${this.course}`);
};

const jay = Object.create(StudentProto);
jay.init('Jay', 2010, 'Computer Science');
jay.introduce();
jay.calcAge();   // jay → StudentProto → PersonProto ✅
```

```
 null ◀─ Object.prototype ◀─ PersonProto ◀─ StudentProto ◀─ jay
                             { calcAge, init }   { init, introduce }   { firstName, birthYear, course }
```

No constructor functions, no `prototype` properties, no `new` — the simplest mental model of what's really going on in the other two techniques.

> The instructor's video had a bug here: `this.fullName` inside `introduce` — `PersonProto.init` sets `firstName`, so it must be `this.firstName`.

---

## 18. Another Class Example: Account

A more realistic class — the Bankist account. Also the setup for the encapsulation problem.

```js
class Account {
  constructor(owner, currency, pin) {
    this.owner = owner;
    this.currency = currency;
    this.pin = pin;
    this.movements = [];               // not every property has to come from a parameter
    this.locale = navigator.language;

    console.log(`Thanks for opening an account, ${owner}`);   // a constructor can run any code
  }

  // Public interface (API)
  deposit(val) {
    this.movements.push(val);
  }

  withdraw(val) {
    this.deposit(-val);   // reuse a method → ABSTRACTION: the caller never thinks about the sign
  }

  approveLoan(val) {      // internal helper — should NOT be callable from outside
    return true;
  }

  requestLoan(val) {
    if (this.approveLoan(val)) {
      this.deposit(val);
      console.log(`Loan approved`);
    }
  }
}

const acc1 = new Account('Jonas', 'EUR', 1111);
acc1.deposit(250);
acc1.withdraw(140);
acc1.requestLoan(1000);

// ⚠️ the problems the next two sections solve:
acc1.movements.push(250);   // anyone can bypass the API and corrupt the data
acc1.pin;                   // 1111 — readable from anywhere
acc1.approveLoan(1000);     // internal logic exposed
```

Rule of thumb: interact with an object **only through its public methods**, never by touching its properties directly. But nothing *enforces* that yet.

> **My version** normalizes the sign inside `deposit`/`withdraw` (`if (mov > 0) mov *= -1;`), so `withdraw(100)` and `withdraw(-100)` both store `-100`. The instructor's `withdraw` just calls `deposit(-val)` — shorter, and only one method ever pushes into `movements`.

---

## 19. Encapsulation: Protected Properties

Two reasons to encapsulate: (1) stop outside code from *accidentally* changing internal state; (2) expose a small API so the internals can change without breaking anyone.

For years JS had no real privacy, so the convention is a **`_` prefix**: "protected" — not enforced, but it tells other developers *don't touch this*.

```js
class Account {
  constructor(owner, currency, pin) {
    this.owner = owner;
    this.currency = currency;
    this._pin = pin;          // _ = protected: please don't access from outside
    this._movements = [];
  }

  getMovements() {            // the public way to READ the data (but not to write it)
    return this._movements;
  }
}

acc1._movements;   // still works ⚠️ — a convention, not a rule
```

---

## 20. Encapsulation: Private Class Fields and Methods

**Class fields** (ES2022) give real privacy. There are 8 kinds: **public fields**, **private fields**, **public methods**, **private methods**, and a **static** version of each.

```js
class Account {
  // 1) PUBLIC FIELDS → same as this.x = ... in the constructor:
  //    each instance gets its own copy 
  //    methods go on the prototype instead
  locale = navigator.language;
  bank = 'Bankist';

  // 2) PRIVATE FIELDS → # prefix. MUST be declared here. Truly inaccessible from outside
  #movements = [];
  #pin;                          // declared without a value → set in the constructor

  constructor(owner, currency, pin) {
    this.owner = owner;
    this.currency = currency;
    this.#pin = pin;             // ✅ only possible because #pin is declared above
    console.log(`Thanks for opening an account, ${owner}`);
  }

  // 3) PUBLIC METHODS → the public interface (API)
  getMovements() {
    return this.#movements;
  }

  deposit(val) {
    this.#movements.push(val);
    return this;                 // → chaining (§21)
  }

  withdraw(val) {
    this.deposit(-val);
    return this;
  }

  requestLoan(val) {
    if (this.#approveLoan(val)) {
      this.deposit(val);
      console.log(`Loan approved`);
    }
    return this;
  }

  // 4) PRIVATE METHODS → # prefix, only callable from inside the class
  #approveLoan(val) {
    return true;
  }

  // STATIC versions — on the class only, never on instances
  static helper() {
    console.log('Helper');
  }
  static #test() {}
}

const acc1 = new Account('Jonas', 'EUR', 1111);
acc1.deposit(300);
acc1.getMovements();    // [300] — read through the API

acc1.#movements;        // ❌ SyntaxError: Private field '#movements' must be declared in an enclosing class
acc1.#approveLoan(1);   // ❌ SyntaxError
Account.#test();        // ❌ SyntaxError
Account.helper();       // ✅
```

- Fields are written **without `this`, without `const`/`let`**, and end with `;`. Inside methods they're always accessed as `this.#field`.
- Accessing `#x` from outside is a **SyntaxError**, not `undefined` — privacy is enforced by the language, not by convention.
- Public fields behave exactly like properties assigned in the constructor — just declared up front and independent of parameters.
- `console.log(acc1)` still *shows* `#movements` and `#pin` in dev-tools, but the code cannot reach them.

> The slides warn that private methods "might not yet work in your browser" — that was 2020. All major browsers have supported private fields **and** methods since 2021–2022, so `#` is safe today; `_` is only a fallback for old browsers.

> My class names the field `local` — the instructor's `locale` is the correct term (`navigator.language` returns a locale string like `'en-US'`), and it's what Section 12's `Intl` APIs call it too.

---

## 21. Chaining Methods

To chain calls like `arr.filter().map().reduce()` (Section 11), every "action" method must **return the object itself**:

```js
deposit(val) {
  this.#movements.push(val);
  return this;                 // ← the current object, so the next call has something to call on
}

const movements = acc1
  .deposit(300)
  .withdraw(100)
  .withdraw(50)
  .requestLoan(25000)
  .withdraw(4000)
  .getMovements();   // [300, -100, -50, 25000, -4000] — the LAST call returns data, ending the chain
```

Only methods that would otherwise return nothing (`undefined`) get `return this`. Getters like `getMovements()` return their value and are therefore always **last** in the chain.

---

## 22. ES6 Classes Summary

The slide's annotated example — every feature of the section in one class:

```js
class Student extends Person {               // child class; extends → inheritance, sets the prototype automatically
  university = 'University of Lisbon';       // public field   (on every created object)
  #studyHours = 0;                           // private field  (NOT accessible outside the class)
  #course;                                   // private field, no initial value
  static numSubjects = 10;                   // static public field (only on the class)

  constructor(fullName, birthYear, startYear, course) {   // called by new. Mandatory in a regular class,
    super(fullName, birthYear);              //   may be omitted in a child class. super() BEFORE this
    this.startYear = startYear;              // instance property
    this.#course = course;                   // (re)defining a private field
  }

  introduce() {                              // public method
    console.log(`I study ${this.#course} at ${this.university}`);
  }

  study(h) {
    this.#makeCoffee();                      // referencing a private method
    this.#studyHours += h;                   //   and a private field
  }

  #makeCoffee() {                            // private method
    return 'Here is a coffee for you ☕';
  }

  get testScore() {                          // getter
    return this._testScore;
  }

  set testScore(score) {                     // setter — _ to store under another name, plus the getter above
    this._testScore = score <= 20 ? score : 0;
  }

  static printCurriculum() {                 // static method — only on the class, no access to instance props
    console.log(`There are ${this.numSubjects} subjects`);   // this = Student → static fields are reachable
  }
}

const student = new Student('Jonas', 2020, 2037, 'Medicine');   // creating an object with new
```

- Classes are just **syntactic sugar** over constructor functions.
- Classes are **not hoisted**.
- Classes are **first-class citizens**.
- The class body is always executed in **strict mode**.

---

## 23. Challenge #4 — EV (ES6 class, private field, chaining)

Re-create Challenge #3 with ES6 classes: `EVCl` extends `CarCl` (§13), `charge` is **private**, and `accelerate`, `chargeBattery` and `brake` are **chainable**.

```js
class CarCl {
  constructor(make, speed) {
    this.make = make;
    this.speed = speed;
  }

  accelerate() {
    this.speed += 10;
    console.log(`${this.make} is going at ${this.speed} km/h`);
  }

  brake() {
    this.speed -= 5;
    console.log(`${this.make} is going at ${this.speed} km/h`);
    return this;                   // ← updated in the parent so the child can chain it
  }

  get speedUS() {
    return this.speed / 1.6;
  }

  set speedUS(speed) {
    this.speed = speed * 1.6;
  }
}

class EVCl extends CarCl {
  #charge;                         // private → must be declared before the constructor assigns it

  constructor(make, speed, charge) {
    super(make, speed);
    this.#charge = charge;
  }

  chargeBattery(chargeTo) {
    this.#charge = chargeTo;
    return this;
  }

  accelerate() {                   // override (polymorphism)
    this.speed += 20;
    this.#charge--;
    console.log(`${this.make} is going at ${this.speed} km/h, with a charge of ${this.#charge}%`);
    return this;
  }
}

const rivian = new EVCl('Rivian', 120, 23);
rivian.#charge;   // ❌ SyntaxError

rivian
  .accelerate()        // Rivian is going at 140 km/h, with a charge of 22%
  .accelerate()        // Rivian is going at 160 km/h, with a charge of 21%
  .accelerate()        // Rivian is going at 180 km/h, with a charge of 20%
  .brake()             // Rivian is going at 175 km/h                    ← CarCl.brake, returns this
  .chargeBattery(50)
  .accelerate();       // Rivian is going at 195 km/h, with a charge of 49%

rivian.speedUS;   // 121.875 — getter inherited from CarCl
```

> Not in my `script.js` yet.

---

## 24. Cheat Sheet

```js
// CONSTRUCTOR FUNCTION
const Person = function (name, year) { this.name = name; this.year = year; };
Person.prototype.calcAge = function () { ... };   // methods go on the prototype, NEVER inside the constructor
Person.hey = function () { ... };                 // "static" — on the function object, not inherited
const jonas = new Person('Jonas', 1991);
// new → 1. {} created  2. this = {}  3. {}.__proto__ = Person.prototype  4. {} returned

// PROTOTYPES & THE CHAIN
jonas.__proto__ === Person.prototype              // modern: Object.getPrototypeOf(jonas)
Person.prototype.isPrototypeOf(jonas)             // true   (NOT Person.prototype.isPrototypeOf(Person))
Person.prototype.constructor === Person           // back-link
jonas.hasOwnProperty('name')                      // own vs inherited
jonas instanceof Person                           // walks the whole chain
// jonas → Person.prototype → Object.prototype → null
// arr   → Array.prototype  → Object.prototype → null
// h1    → HTMLHeadingElement.prototype → HTMLElement → Element → Node → EventTarget → Object.prototype → null

// ES6 CLASS
class PersonCl {
  field = 'public';                    // public field  → on each instance
  #secret = 1;                         // private field → must be declared; # from outside = SyntaxError
  static count = 0;                    // static field  → on the class only
  constructor(fullName, year) { this.fullName = fullName; this.year = year; }
  calcAge() { ... }                    // → PersonCl.prototype (no commas between methods)
  #privateMethod() { ... }             // only callable inside the class
  get age() { ... }                    // jessica.age   — no parentheses
  set fullName(n) { this._fullName = n; }  get fullName() { return this._fullName; }   // pair + _ name
  static hey() { ... }                 // PersonCl.hey() ✅   jessica.hey() ❌
}
// NOT hoisted · first-class citizens · body always in strict mode · syntactic sugar over constructor fns

// GETTERS / SETTERS — on any object literal too
const o = { get latest() { ... }, set latest(v) { ... } };
o.latest;   o.latest = 50;

// Object.create
const PersonProto = { calcAge() { ... }, init(name, year) { this.name = name; this.year = year; } };
const steven = Object.create(PersonProto);   // {} with __proto__ = PersonProto — no new, no .prototype
steven.init('Steven', 2002);                 // "init" is just a convention, not a constructor

// INHERITANCE — constructor functions
const Student = function (name, year, course) { Person.call(this, name, year); this.course = course; };
Student.prototype = Object.create(Person.prototype);   // ✅ BEFORE adding methods   ❌ = Person.prototype
Student.prototype.introduce = function () { ... };
Student.prototype.constructor = Student;               // repair the pointer
Object.setPrototypeOf(Student, Person);                // optional: inherit statics too (= Student.__proto__)

// INHERITANCE — ES6 classes
class StudentCl extends PersonCl {
  constructor(fullName, year, course) { super(fullName, year); this.course = course; }   // super() FIRST
  calcAge() { return super.calcAge() + 10; }   // override = polymorphism; super.x() = the parent's version
}
// no new params → omit the constructor · StudentCl.__proto__ === PersonCl (statics inherited)

// INHERITANCE — Object.create
const StudentProto = Object.create(PersonProto);
StudentProto.init = function (name, year, course) { PersonProto.init.call(this, name, year); this.course = course; };
const jay = Object.create(StudentProto);   // jay → StudentProto → PersonProto → Object.prototype → null

// ENCAPSULATION
this._pin                                  // convention only ("protected") — still accessible
this.#pin                                  // real privacy (ES2022): fields, methods, and static versions
getMovements() { return this.#movements; } // expose READS through the API, never the raw property

// CHAINING
deposit(v) { ...; return this; }
acc.deposit(300).withdraw(100).requestLoan(1000).getMovements();   // data-returning call goes LAST
```
