# TS Section 09 — Classes & Generics: Demo Project (Quick Revision)


**The section:** a **demo project** that uses **classes** ([Section 6](TS_S06.md)) and **generics** ([Section 8](TS_S08.md)) together: a **linked list**, a data structure that stores values in **nodes**, where every node links to the **next** node. Two **generic classes** do the work: **`ListNode<T>`** (one node: a `value` of type `T` and an optional link to the `next` node) and **`LinkedList<T>`** (the list: its first node, the **`root`**, its last node, the **`tail`**, and the number of nodes, **`length`**, all `private`). The concrete type is set where a list is **created** (`new LinkedList<number>()`), so one class works for lists of numbers, strings or anything else, and every list only accepts its own type. The list gets an **`add`** method (fast, thanks to the `tail`), **`getNumberOfElements`**, **`print`**, **`insertAt`** and **`removeAt`**. On the TypeScript side, most of the work is **narrowing**: making sure a node really exists (`!this.root || !this.tail`, `while (current)`, `&& current.next`) before it's used.

---

## Table of Contents

1. [About This Section & the Project Setup](#1-about-this-section--the-project-setup)
2. [What Is a Linked List?](#2-what-is-a-linked-list)
3. [Creating the List & Node Classes](#3-creating-the-list--node-classes)
4. [Making the Classes Generic](#4-making-the-classes-generic)
5. [Adding an `add` Method](#5-adding-an-add-method)
6. [Adding Items More Efficiently: the `tail`](#6-adding-items-more-efficiently-the-tail)
7. [Accessing the Data, Compiling & Running the Code](#7-accessing-the-data-compiling--running-the-code)
8. [Finishing the Linked List: `insertAt` & `removeAt`](#8-finishing-the-linked-list-insertat--removeat)
9. [The Complete `linked-list.ts`](#9-the-complete-linked-listts)
10. [Cheat Sheet](#10-cheat-sheet)

---

## 1. About This Section & the Project Setup

Time to practice: a **demo project** where **classes** and **generics** work together. The slides call it "Advanced TypeScript - Demo Project": **building a linked list data structure**, to **work with classes & generics**. The section covers:

- what a **linked list** is ([§2](#2-what-is-a-linked-list)),
- a **list** class and a **node** class ([§3](#3-creating-the-list--node-classes)), turned into **generic** classes ([§4](#4-making-the-classes-generic)),
- **adding** values ([§5](#5-adding-an-add-method)), and doing it **efficiently** ([§6](#6-adding-items-more-efficiently-the-tail)),
- **reading** the data, **compiling** and **running** the code ([§7](#7-accessing-the-data-compiling--running-the-code)),
- **inserting** and **removing** values at a position ([§8](#8-finishing-the-linked-list-insertat--removeat)).

### The project setup

One file, **`linked-list.ts`**, next to a `tsconfig.json` with the same options as in [Section 6](TS_S06.md#the-project-setup) and [Section 8](TS_S08.md#the-project-setup): the standard `tsc --init` file with `target` set to `es2022` and `strict` on. In the course repo, the finished code is in `code/09-classes-generics-practice/`, and the same `linked-list.ts` is in `attachments/09-classes-generics-practice/`.

`tsc` compiles it into `linked-list.js`, next to the `.ts` file, and `node linked-list.js` runs it ([§7](#7-accessing-the-data-compiling--running-the-code)).

---

## 2. What Is a Linked List?

A **linked list** is a **data structure that stores connected values**. (A data structure is a way of storing and organizing data. An **array** is one you already use all the time. JavaScript has no built-in linked list, so you build one yourself, with classes.)

- Every value is stored in a **node**: a small object that holds the **value**, plus a **link** to the **next** node.
- **Every node links to the node next to it, but to no other node in the overall list.** The last node links to nothing.
- The list itself only has to remember its **first** node (called the **root** in this project; often also called the **head**). Every other node is reached from there, by following the `next` links one after the other.

The example from the slides: three nodes, with three strings.

```
          ┌────────────┐     ┌────────────┐     ┌─────────────────┐
root ───► │ 'Hi there' │  ┌─►│ 'Hi again' │  ┌─►│ 'Nobody here'   │
          │ next ──────┼──┘  │ next ──────┼──┘  │ next: undefined │
          └────────────┘     └────────────┘     └─────────────────┘
              Node 1             Node 2               Node 3
```

Compared with an array:

| | Array | Linked list |
|---|---|---|
| Where the values are | in **numbered positions** (indexes) | in **nodes**, each one linking to the next |
| Get the value at position `n` | directly: `arr[n]` | walk from the first node, `n` steps |
| Insert or remove a value in the middle | all the values after it **move** by one position | only the **links** around it change (after walking there) |

> **Note:** this is a **singly** linked list: every node only knows its **next** node. In a **doubly** linked list, every node also links to its **previous** node (`prev`), and in a **circular** linked list, the last node links back to the first one.

---

## 3. Creating the List & Node Classes

Two classes, one for each part of the picture:

| Class | Represents | Stores |
|---|---|---|
| `ListNode` | **one** node (one box) | its `value`, and the `next` node |
| `LinkedList` | the **whole** list | its first node, the `root` |

To see the structure first, here they are for one fixed type of value, numbers:

```ts
class ListNode {
  next?: ListNode;

  constructor(public value: number) {}
}

class LinkedList {
  private root?: ListNode;
}
```

- **`constructor(public value: number) {}`** is the **constructor shortcut** ([Section 6](TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript)): `public` in front of the parameter creates a `value` property and stores the received value in it. So every node gets its value when it's created: `new ListNode(10)`.
- **`next?: ListNode;`** is the **link**. Its type is the class itself: a node points to another node. It's **optional** (`?`, [Section 2](TS_S02.md#optional-properties)): a new node has no next node yet, and the **last** node never has one. So its type is `ListNode | undefined`.
- Without the `?`, `next` would be **uninitialized** (`strictPropertyInitialization`, [Section 6](TS_S06.md#different-values-accept-them-in-the-constructor)):
  ```
  error TS2564: Property 'next' has no initializer and is not definitely assigned in the constructor.
  ```
- **`private root?: ListNode;`** is the first node. Optional too: a **new list is empty**, so there's no first node yet. And **`private`** ([Section 6](TS_S06.md#private-only-inside-the-class)): code outside the class can't touch the nodes directly. It has to use the list's **methods** (coming next), which keep the links correct.

> **Note:** why `ListNode` and not simply `Node`? A file without `import`/`export` is a **script**: its names share **one global scope** ([Section 2](TS_S02.md#1-setup-running-the-code-with-nodejs)) with TypeScript's built-in browser types (the `lib` files, [Section 3](TS_S03.md#lib-which-built-in-type-libraries-typescript-knows)), and those already have a `Node` type (a DOM node). So `class Node` → `error TS2300: Duplicate identifier 'Node'.` A name like `ListNode` avoids the clash (so does turning the file into a module with `export {};`).

---

## 4. Making the Classes Generic

With `number` hard-coded, the list can only store numbers. But a linked list is a general-purpose data structure: you want lists of numbers, lists of strings, lists of objects, … all from **one** `LinkedList` class. And every list should still accept only **one** kind of value: a list of numbers shouldn't get a string.

- `any` would allow everything, but the type information would be **lost** ([Section 8](TS_S08.md#5-generic-functions--inference)): every value that comes out of the list would be `any`, and one list could mix numbers and strings.
- That's exactly what **generic classes** are for ([Section 8](TS_S08.md#9-generic-classes--interfaces)): a **placeholder** in angle brackets after the class name, used instead of the fixed type.

```ts
class ListNode<T> {
  next?: ListNode<T>;

  constructor(public value: T) {}
}

class LinkedList<T> {
  private root?: ListNode<T>;
}
```

- **`ListNode<T>`**: a node stores a `value` of **some** type `T`. Its `next` node is a **`ListNode<T>`** too: a node only links to a node with the **same** kind of value.
- **`LinkedList<T>`**: the list gets its own placeholder and **passes it on** to the node type: the `root` of a `LinkedList<T>` is a `ListNode<T>`. So a `LinkedList<number>` holds `ListNode<number>` nodes.
- The two `T`s are different placeholders that happen to share a name (each class has its own). `ListNode<T>` inside `LinkedList` plugs the list's `T` into the node's placeholder.
- A generic class always needs its type argument where it's used as a type, even inside the classes: `next?: ListNode;` → `error TS2314: Generic type 'ListNode<T>' requires 1 type argument(s).`

### Creating a list

```ts
const numberList = new LinkedList<number>();
const nameList = new LinkedList<string>();
```

The concrete type is decided where the list is **created**. Here you **set it yourself**, in angle brackets after the class name: the constructor has no parameters, so there's **no value** TypeScript could infer `T` from.

> **Warning!** Without the angle brackets, TypeScript uses **`unknown`** for the placeholder: `new LinkedList()` is a `LinkedList<unknown>`, and it accepts values of **any** type (`add(10)` and `add('hi')` both compile, [§5](#5-adding-an-add-method)).

---

## 5. Adding an `add` Method

`add` gets a value of the list's type, `T`, and appends it at the **end** of the list. First the value is wrapped in a **new node**. Then there are two cases:

1. The list is **empty** (no `root`): the new node becomes the first node.
2. Otherwise: find the **last** node, and link the new node to it, through its `next` property.

The list only knows its first node, so the last one has to be found by **walking** through the list: start at the `root`, and follow the `next` links until a node has no `next`:

```ts
class LinkedList<T> {
  private root?: ListNode<T>;

  add(value: T) {
    const node = new ListNode(value);
    if (!this.root) {
      this.root = node;
      return;
    }
    let current = this.root;
    while (current.next) {
      current = current.next;
    }
    current.next = node;
  }
}
```

- **`value: T`**: the parameter uses the placeholder, so a `LinkedList<number>` only accepts numbers: `numberList.add('hi')` → `error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.`
- **`new ListNode(value)`**: TypeScript **infers** the node's type from the constructor argument ([Section 8](TS_S08.md#9-generic-classes--interfaces)). `value` is a `T`, so `node` is a `ListNode<T>`. No need to write `new ListNode<T>(value)`.
- **`if (!this.root)`**: the list is empty. The new node becomes the root, and `return` ends the method.
- After the `if`, TypeScript **narrows** `this.root` to `ListNode<T>` ([Section 2](TS_S02.md#type-narrowing-with-if)): with no root, the method would have returned already. So `current` starts as a node.
- **`while (current.next)`**: as long as the current node has a next node, move on to it. Inside the loop, the condition narrows `current.next` to `ListNode<T>`, so it can be stored in `current`. The loop stops at the node **without** a `next`: the last one.
- **`current.next = node`** links the new node to the last node, so the new node is the new last node.

This works, but **every** `add` walks through **all** the nodes. With 3 nodes that's nothing; with 100,000 nodes, adding a single value means walking past all 100,000 of them. The longer the list gets, the slower `add` gets.

---

## 6. Adding Items More Efficiently: the `tail`

The fix: the list also remembers its **last** node, in a second property, the **`tail`**. Then `add` never has to search for the last node: it links the new node to the `tail`, and the new node **becomes** the `tail`.

```ts
class LinkedList<T> {
  private root?: ListNode<T>;
  private tail?: ListNode<T>;

  add(value: T) {
    const node = new ListNode(value);
    if (!this.root || !this.tail) {
      this.root = node;
      this.tail = node;
    } else {
      this.tail.next = node;
      this.tail = node;
    }
  }
}
```

- **`tail`** is optional and private, just like `root`: an empty list has no last node either.
- **Empty list:** the new node is the **first and the last** node at the same time, so it becomes the `root` **and** the `tail`.
- **Otherwise:** `this.tail.next = node` links the new node to the last node, and `this.tail = node` makes it the new last node. Two steps, no matter how long the list is.

```
before:   root ──► [10] ──► [5]
                            tail

add(-3):  root ──► [10] ──► [5] ──► [-3]
                                    tail
```

**Why check both `!this.root || !this.tail`?** You know that `root` and `tail` are always set together, but TypeScript doesn't: it looks at each property on its own. In the `else` branch, `this.tail` must be a node, otherwise `this.tail.next` isn't allowed. With `||`, the `else` branch only runs when **both** exist, so TypeScript narrows both to `ListNode<T>`. With `if (!this.root)` alone, `this.tail` could still be `undefined` there:

```
error TS2532: Object is possibly 'undefined'.
```

---

## 7. Accessing the Data, Compiling & Running the Code

`root` and `tail` are private, so the code that uses the list can't see what's stored in it. Two things are missing: the **number of elements**, and a way to **output** the values.

### Counting the elements: `length`

```ts
class LinkedList<T> {
  private root?: ListNode<T>;
  private tail?: ListNode<T>;
  private length = 0;

  add(value: T) {
    const node = new ListNode(value);
    if (!this.root || !this.tail) {
      this.root = node;
      this.tail = node;
    } else {
      this.tail.next = node;
      this.tail = node;
    }
    this.length++;
  }

  getNumberOfElements() {
    return this.length;
  }
}
```

- **`private length = 0;`**: the list **counts** its nodes as they're added, so it never has to walk through them to count them. The initial value `0` makes the type `number` (inferred).
- **`this.length++`** comes **after** the `if`/`else`, so it runs in **both** cases: the first node counts too. (An early `return` in the `if` branch would skip it.)
- `length` is **private**: code outside the class can only **read** it, through **`getNumberOfElements()`** (inferred return type: `number`), and it can't **change** it: `numberList.length = 100;` → `error TS2341: Property 'length' is private and only accessible within class 'LinkedList<T>'.` Only the list's own methods keep the count up to date.

> **Note:** a **getter** ([Section 6](TS_S06.md#6-getters--setters)) gives read-only access with property syntax (`numberList.length`). It can't have the same name as a property (`error TS2300: Duplicate identifier 'length'.`), so the property that stores the count gets an **underscore**, like for setters: `private _length = 0;` and `get length() { return this._length; }`.

### Printing the values: `print`

```ts
print() {
  let current = this.root;
  while (current) {
    console.log(current.value);
    current = current.next;
  }
}
```

- `current` starts at the `root`. Its type is `ListNode<T> | undefined`: the list may be empty.
- **`while (current)`**: as long as there is a node, output its value and move on to the next node. Inside the loop, TypeScript narrows `current` to `ListNode<T>`, so `current.value` is allowed.
- `current = current.next` works: `next` may be `undefined`, and so may `current`. After the last node, `current` is `undefined`, and the loop ends. For an empty list, it doesn't even start.

That's how you go through a linked list: a **`current`** variable that moves from node to node. `insertAt` and `removeAt` ([§8](#8-finishing-the-linked-list-insertat--removeat)) use it too.

> **Note:** `print` can only log the values. A **`forEach`** method that accepts a **function** lets the code that uses the list decide what happens with every value. The callback's parameter type uses the placeholder ([function types](TS_S02.md#function-types)):
> ```ts
> forEach(callback: (item: T) => void) {
>   let current = this.root;
>   while (current) {
>     callback(current.value);
>     current = current.next;
>   }
> }
> ```
> For a `LinkedList<number>`, `item` is a `number`: `numberList.forEach((item) => console.log(item * 10));`

### Compiling & running

```ts
const numberList = new LinkedList<number>();

numberList.add(10);
numberList.add(5);
numberList.add(-3);

console.log('Length: ' + numberList.getNumberOfElements());
numberList.print();
```

```bash
tsc                     # tsconfig.json is in the folder → no file name needed
node linked-list.js     # run the compiled JavaScript with Node.js
```

```
Length: 3
10
5
-3
```

The compiled `linked-list.js` has the same classes, without any types: no `<T>`, no `?`, no `private`, no type annotations. The constructor shortcut is a `value` class field plus a `this.value = value` assignment ([Section 6](TS_S06.md#3-the-constructor-shortcut--compiling-to-javascript)):

```js
"use strict";
class ListNode {
    value;
    next;
    constructor(value) {
        this.value = value;
    }
}
class LinkedList {
    root;
    tail;
    length = 0;
    add(value) {
        const node = new ListNode(value);
        // ...
    }
    // ...
}
const numberList = new LinkedList();
```

`new LinkedList<number>()` is just `new LinkedList()`: the concrete type only exists in TypeScript. And without `private`, `root`, `tail` and `length` are normal properties in JavaScript.

---

## 8. Finishing the Linked List: `insertAt` & `removeAt`

Two more methods: **insert** a value at a **position**, and **remove** the value at a position. Positions count from `0`, like array indexes: the root is at position `0`.

### `insertAt(value, pos)`

```ts
insertAt(value: T, pos: number) {
  if (pos > -1 && pos < this.length && this.root) {
    let current = this.root;
    let index = 0;
    let previous = current;
    let node = new ListNode(value);

    if (pos === 0) {
      node.next = this.root;
      this.root = node;
    } else {
      while (index++ < pos && current.next) {
        previous = current;
        current = current.next;
      }
      node.next = current;
      previous.next = node;
    }
    this.length++;
    return true;
  } else {
    return false;
  }
}
```

1. **Check the position:** it must be an **existing** position, from `0` to `length - 1`, and the list must have a root (the `this.root` check also narrows it for TypeScript). Otherwise nothing is inserted, and the method returns **`false`**. With `true` at the end, the inferred return type is **`boolean`**: the caller can find out whether it worked.
2. **Position `0`:** there's no node **before** it, so the list's `root` changes instead: the new node links to the old root and becomes the new **root**.
3. **Any other position:** walk there with two helper variables: **`current`** (the node at the current position) and **`previous`** (the node before it). After the loop, `current` is the node at position `pos`, and `previous` is the node before it. The new node goes **between** them: `node.next = current` (the new node links to `current`) and `previous.next = node` (the node before links to the new node).
4. **`this.length++`**: one more node.

```
before:            [10] ────────────► [-3]
insertAt(100, 1):  [10] ──► [100] ──► [-3]
                   previous  node     current
```

**The loop:** `while (index++ < pos && current.next)`

- `index++` gives the **old** value of `index` and then adds 1 (JavaScript's **postfix** increment), so the comparison uses `index` **before** it's increased. With `pos = 1`: `0 < 1` ✅, one step (`previous` = position 0, `current` = position 1); then `1 < 1` ❌, done. In total, the loop moves `pos` steps forward.
- **`&& current.next`** is there for TypeScript (it also stops the loop at the last node). `current` starts as `this.root`, which the `if` check narrowed to `ListNode<T>`, so TypeScript **infers** `ListNode<T>` as the type of `current`, **without** `undefined`. But `current.next` is a `ListNode<T> | undefined`, so without the check:
  ```
  error TS2322: Type 'ListNode<T> | undefined' is not assignable to type 'ListNode<T>'.
    Type 'undefined' is not assignable to type 'ListNode<T>'.
  ```
  With `&& current.next` in the condition, the loop body only runs when `current.next` is a node, so TypeScript narrows it, and the assignment works. (In `print`, `current` starts as `this.root` **without** a check, so its type includes `undefined`, and `current = current.next` is fine.)

> **Note:** `insertAt` only inserts **before** an existing node. It can't add a value at the **end** (`insertAt(value, length)` returns `false`), and it doesn't work on an **empty** list: that's what `add` is for. That's also why `insertAt` never has to change the `tail`.

### `removeAt(pos)`

```ts
removeAt(pos: number) {
  if (pos > -1 && pos < this.length && this.root) {
    let current = this.root;
    let previous: ListNode<T> = current;
    let index = 0;

    if (pos === 0) {
      this.root = current.next;
    } else {
      while (index++ < pos && current.next) {
        previous = current;
        current = current.next;
      }
      previous.next = current.next;
    }
    this.length--;
    return current;
  } else {
    return null;
  }
}
```

- The same position check and the same walk as in `insertAt`. (The type on `previous` is optional: TypeScript infers the same `ListNode<T>`.)
- **Position `0`:** `current` is the root, and the second node becomes the new root. If the list has only one node, `current.next` is `undefined`, so the `root` is `undefined` too: the list is empty.
- **Any other position:** `previous.next = current.next` **skips** `current`: the node before it links to the node after it. No node links to `current`, so it isn't part of the list.
- **`this.length--`**, then the method returns the **removed node**. For an invalid position, it returns `null`. Inferred return type: **`ListNode<T> | null`**.

```
before:       [10] ──► [5] ──► [-3]
              previous current
removeAt(1):  [10] ──────────► [-3]
```

> **Warning!** `removeAt` never changes the **`tail`**. After removing the **last** node, `tail` still points to the removed node, so the next `add` links the new node to that removed node, and the new value is lost (while `length` still goes up):
> ```ts
> const list = new LinkedList<number>();
> list.add(10);
> list.add(5);
> list.add(-3);
> list.removeAt(2);   // removes -3, but tail is still the -3 node
> list.add(7);        // 7 is linked to the removed -3 node
> list.print();       // 10, 5    (getNumberOfElements() says 3)
> ```
> The fix: when the removed node is the `tail`, the node before it becomes the `tail`:
> ```ts
> previous.next = current.next;
> if (current === this.tail) {
>   this.tail = previous;
> }
> ```
> (Removing the **only** node needs nothing extra: the `root` is gone, and `add` treats the list as empty because it checks `!this.root` first.)

> **Note:** with **`exactOptionalPropertyTypes`** (on in the file tsc 7's `tsc --init` creates, [Section 7](TS_S07.md#2-intersection-types)), an optional property may be **missing**, but you can't **assign** `undefined` to it. `removeAt` does that twice, because `current.next` may be `undefined`:
> ```
> error TS2412: Type 'ListNode<T> | undefined' is not assignable to type 'ListNode<T>' with 'exactOptionalPropertyTypes: true'. Consider adding 'undefined' to the type of the target.
> ```
> As the message says, add `undefined` to the types: `next?: ListNode<T> | undefined;` and `private root?: ListNode<T> | undefined;`.

### Using `insertAt` & `removeAt`

```ts
console.log('--- NOW REMOVING INDEX 1 ---');
numberList.removeAt(1);
console.log('Length: ' + numberList.getNumberOfElements());
numberList.print();

console.log('--- NOW INSERTING AT INDEX 1 ---');
numberList.insertAt(100, 1);
console.log('Length: ' + numberList.getNumberOfElements());
numberList.print();
```

After `tsc` and `node linked-list.js` (the first four lines come from the code in [§7](#7-accessing-the-data-compiling--running-the-code)):

```
Length: 3
10
5
-3
--- NOW REMOVING INDEX 1 ---
Length: 2
10
-3
--- NOW INSERTING AT INDEX 1 ---
Length: 3
10
100
-3
```

### The same class for other types

```ts
const nameList = new LinkedList<string>();
```

The same `LinkedList` class, used for strings: `nameList` only accepts strings (`nameList.add(5)` → `error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.`), and everything that comes out of it is a `string`. That's the point of the generic classes: one implementation, any type of value, and full type safety for every list.

---

## 9. The Complete `linked-list.ts`

The instructor's `code/09-classes-generics-practice/linked-list.ts`, plus the `tail` fix from [§8](#removeatpos) (marked with a comment):

```ts
class ListNode<T> {
  next?: ListNode<T>;

  constructor(public value: T) {}
}

class LinkedList<T> {
  private root?: ListNode<T>;
  private tail?: ListNode<T>;
  private length = 0;

  add(value: T) {
    const node = new ListNode(value);
    if (!this.root || !this.tail) {
      this.root = node;
      this.tail = node;
    } else {
      this.tail.next = node;
      this.tail = node;
    }
    this.length++;
  }

  insertAt(value: T, pos: number) {
    if (pos > -1 && pos < this.length && this.root) {
      let current = this.root;
      let index = 0;
      let previous = current;
      let node = new ListNode(value);

      if (pos === 0) {
        node.next = this.root;
        this.root = node;
      } else {
        while (index++ < pos && current.next) {
          previous = current;
          current = current.next;
        }
        node.next = current;
        previous.next = node;
      }
      this.length++;
      return true;
    } else {
      return false;
    }
  }

  removeAt(pos: number) {
    if (pos > -1 && pos < this.length && this.root) {
      let current = this.root;
      let previous: ListNode<T> = current;
      let index = 0;

      if (pos === 0) {
        this.root = current.next;
      } else {
        while (index++ < pos && current.next) {
          previous = current;
          current = current.next;
        }
        previous.next = current.next;
        if (current === this.tail) {   // the tail fix from §8
          this.tail = previous;
        }
      }
      this.length--;
      return current;
    } else {
      return null;
    }
  }

  getNumberOfElements() {
    return this.length;
  }

  print() {
    let current = this.root;
    while (current) {
      console.log(current.value);
      current = current.next;
    }
  }
}

const numberList = new LinkedList<number>();

numberList.add(10);
numberList.add(5);
numberList.add(-3);

console.log('Length: ' + numberList.getNumberOfElements());
numberList.print();

console.log('--- NOW REMOVING INDEX 1 ---');
numberList.removeAt(1);
console.log('Length: ' + numberList.getNumberOfElements());
numberList.print();

console.log('--- NOW INSERTING AT INDEX 1 ---');
numberList.insertAt(100, 1);
console.log('Length: ' + numberList.getNumberOfElements());
numberList.print();

const nameList = new LinkedList<string>();
```

---

## 10. Cheat Sheet

| Term | Meaning |
|---|---|
| Linked list | a data structure that stores **connected values**: every value sits in a **node**, and every node links to the **next** node (and to no other node) |
| Node | one value + the link to the next node (`next`); the last node has no `next` |
| `root` (head) | the **first** node: where every walk through the list starts |
| `tail` | the **last** node: `add` links new nodes to it, without walking through the list |
| Walking the list | a `current` variable that starts at the `root` and moves on with `current = current.next` |

| Method | What it does | Inferred return type |
|---|---|---|
| `add(value: T)` | appends a node at the end, through the `tail` | `void` |
| `getNumberOfElements()` | returns the private `length` | `number` |
| `print()` | walks from the `root` to the end and logs every value | `void` |
| `insertAt(value: T, pos: number)` | inserts before the node at `pos` (`0` to `length - 1`); `false` for any other `pos` | `boolean` |
| `removeAt(pos: number)` | removes the node at `pos` and returns it; `null` for an invalid `pos` | `ListNode<T> \| null` |

| Narrowing | What TypeScript knows | Without it |
|---|---|---|
| `if (!this.root \|\| !this.tail) { … } else { … }` | in `else`: `root` **and** `tail` are nodes | with `!this.root` alone, `this.tail.next` → TS2532 Object is possibly 'undefined' |
| `while (current) { … }` | inside: `current` is a node | `current.value` → TS18048 'current' is possibly 'undefined' |
| `while (index++ < pos && current.next) { current = current.next; }` | inside: `current.next` is a node | `current` is a `ListNode<T>` (from the narrowed `root`) → TS2322 |

```ts
// A NODE: a value + a link to the next node. T = the type of the value
class ListNode<T> {
  next?: ListNode<T>;                  // optional: the last node has none (without ? → TS2564)
  constructor(public value: T) {}      // constructor shortcut → a public value property
}

// THE LIST: passes its T on to the nodes (ListNode without <T> → TS2314)
class LinkedList<T> {
  private root?: ListNode<T>;          // first node (none while the list is empty)
  private tail?: ListNode<T>;          // last node → add without walking
  private length = 0;                  // inferred: number; read through getNumberOfElements()

  add(value: T) {
    const node = new ListNode(value);  // inferred: ListNode<T>
    if (!this.root || !this.tail) {    // check BOTH → both narrowed in else
      this.root = node;                // empty list: the first AND the last node
      this.tail = node;
    } else {
      this.tail.next = node;           // link to the last node...
      this.tail = node;                // ...and it becomes the last node
    }
    this.length++;                     // after if/else → counts in both cases
  }

  print() {
    let current = this.root;           // ListNode<T> | undefined
    while (current) {                  // WALK: narrowed inside the loop
      console.log(current.value);
      current = current.next;          // undefined after the last node → the loop ends
    }
  }
}

const numberList = new LinkedList<number>();   // set T yourself: nothing to infer it from
numberList.add(10);                            // ✅  add('hi') → ❌ TS2345
// new LinkedList() → LinkedList<unknown>: accepts anything
// numberList.length → ❌ TS2341 (private) → getNumberOfElements()
```

```ts
// WALKING TO A POSITION (insertAt & removeAt)
if (pos > -1 && pos < this.length && this.root) {   // an existing position; narrows root
  let current = this.root;                          // ListNode<T>, without undefined
  let previous = current;
  let index = 0;
  while (index++ < pos && current.next) {           // && current.next narrows it (without → TS2322)
    previous = current;
    current = current.next;
  }                                                 // current = node at pos, previous = node before
  // insert: node.next = current; previous.next = node;
  // remove: previous.next = current.next;  + if (current === this.tail) this.tail = previous;
}
// pos 0 (no node before it) → insert: node.next = this.root; this.root = node;   remove: this.root = current.next;
// exactOptionalPropertyTypes: assigning undefined to next? / root? → TS2412 → add | undefined to their types
```

```bash
tsc                     # compile (tsconfig.json in the folder)
node linked-list.js     # run the compiled JavaScript with Node.js
```

**Summary:** the demo project builds a **linked list** (values stored in **nodes**, every node linking to the **next** one) with two **generic classes**: `ListNode<T>` (a `value` through the constructor shortcut, and an optional `next`) and `LinkedList<T>`, which passes its placeholder on to its nodes and keeps a private, optional `root` and `tail`, plus a private `length`. The concrete type is set where a list is created (`new LinkedList<number>()`, since there's nothing to infer it from), so one class works for any type of value, while every list only accepts its own type. `add` appends through the `tail` (no walking), and `print`, `insertAt` and `removeAt` walk the list with a `current` variable. Most of the TypeScript work is **narrowing**: checking `root` **and** `tail`, `while (current)`, and `&& current.next` in the loop condition, so that TypeScript knows a node is there before it's used. Watch out for the `tail` in `removeAt` (removing the last node must move it back) and for `exactOptionalPropertyTypes` (add `| undefined` to properties that get `undefined` assigned).
