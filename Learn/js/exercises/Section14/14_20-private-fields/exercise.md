# 14.20 — Encapsulation: private class fields and methods

> **Main topic:** class fields (ES2022): **public fields** (written in the class body, end up on each instance), **private fields** `#x` (must be declared in the body, truly unreachable from outside: using them outside is a **SyntaxError**), **private methods** `#method()`, and the **static** versions; fields have no `this`, no `const` / `let`, and end with `;` — [JS_S14.md §20](../../../md/JS_S14.md#20-encapsulation-private-class-fields-and-methods)
> **Also uses:** classes and statics (S14 §9, §11), spread (S09 §3), `some` (S11 §19)
> **Time:** ~35 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

The Atlas Pay wallet with **real** privacy: the movements, the PIN and the credit check are locked inside the class. Outside code can only use the public API, and the class counts how many wallets were opened.

## Revise first (10 min)

- [S14 §20 Encapsulation: Private Class Fields and Methods](../../../md/JS_S14.md#20-encapsulation-private-class-fields-and-methods): the 4 kinds + statics, and the 4 bullet points.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — Public fields

In the class body: `bank = 'Atlas Pay';`.

### Task 2 — Private fields

`#movements` (an empty array) and `#pin` (declared with no value, set in the constructor). The constructor also sets `owner` and `currency`, and logs the welcome line.

### Task 3 — Public methods (the API)

`getMovements()` (returns a copy), `deposit`, `withdraw`, and `checkPin(pin)` that returns `true` / `false`, **without** ever giving the PIN out.

### Task 4 — A private method

`#approveCredit(val)` (same rule as 14.18), used by the public `requestCredit(val)`.

### Task 5 — A static field and a static method

`static count = 0;` goes up by 1 in the constructor. `static howMany()` returns `Wallets opened: 2`.

Create Salma's (MAD, 4321) and Omar's (EUR, 1111) wallets. For Salma: deposit 500, withdraw 120, ask for 2000 then 50000:

```
Thanks for opening a wallet, Salma
Thanks for opening a wallet, Omar
Credit of 2000 approved ✅
Credit of 50000 refused ❌
Salma · Atlas Pay · movements: 500, -120, 2000
PIN 1111 correct: false · PIN 4321 correct: true
Wallets opened: 2
bank is on the instance: true · on the prototype: false
salma.movements: undefined · salma.approveCredit: undefined
```

Log `salma` too: Chrome shows `#movements` and `#pin` in the console. Can your **code** read them?

### Task 6 — Try to break in (console)

In the console (not in the script: a SyntaxError stops the whole file), try each and write the error in a comment:

1. `salma.#movements`
2. `salma.#approveCredit(1)`
3. Inside the class, remove the line that declares `#pin` and reload: what happens to `this.#pin = pin`?

## Rules

- No `_` properties: real private fields only.
- The PIN never leaves the class.

## Expected result

```
Thanks for opening a wallet, Salma
Thanks for opening a wallet, Omar
Credit of 2000 approved ✅
Credit of 50000 refused ❌
Salma · Atlas Pay · movements: 500, -120, 2000
PIN 1111 correct: false · PIN 4321 correct: true
Wallets opened: 2
bank is on the instance: true · on the prototype: false
salma.movements: undefined · salma.approveCredit: undefined
```

## Done when

- [ ] Task 1: a public field
- [ ] Task 2: 2 private fields, one set in the constructor
- [ ] Task 3: a public API, `checkPin` without leaking the PIN
- [ ] Task 4: a private method behind a public one
- [ ] Task 5: a static field and method
- [ ] Task 6: 3 errors read

## Bonus (optional)

Add a private **static** field `static #fee = 2;` and a public method `transfer(val, toWallet)` that withdraws `val + fee` from this wallet and deposits `val` in the other one. Can one wallet call `deposit` on another? Can it read the other wallet's `#movements` from inside the class? (Try it.)

## Hints

<details><summary>Task 2</summary>

A private field must be **declared** in the class body before a method can assign it: `#pin;` with no value is enough.

</details>

<details><summary>Task 5</summary>

Inside the constructor, the static field is reached through the class name (`Wallet.count`). Inside a static method, `this` is the class.

</details>
