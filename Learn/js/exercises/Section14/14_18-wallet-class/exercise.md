# 14.18 — Another class example: the Atlas Pay wallet

> **Main topic:** a realistic class (like the Bankist `Account`): a constructor that sets properties from parameters **and** others that don't come from parameters (an empty `movements` array), and can run any code; public methods that form the API; `withdraw` reusing `deposit` (abstraction); an internal helper; and the problem: nothing stops outside code from touching the data directly — [JS_S14.md §18](../../../md/JS_S14.md#18-another-class-example-account)
> **Also uses:** classes (S14 §9), `some` / `reduce` (S11 §19, §11)
> **Time:** ~25 min · **Run:** open `index.html` in Chrome → console (or `node script.js`)

## Goal

A mobile wallet app, **Atlas Pay**: open a wallet, deposit, withdraw, and ask for credit. Everything works through methods... but you'll see that anyone can still reach inside and break it. The next 2 exercises fix that.

## Revise first (10 min)

- [S14 §18 Another Class Example: Account](../../../md/JS_S14.md#18-another-class-example-account): the class, and the 3 problems at the end.

## Starting point

- `script.js`: only `// TODO Task N` markers.
- `index.html` / `style.css`: a simple page.

## Tasks

### Task 1 — The constructor

`Wallet(owner, currency, pin)`: set the 3 properties, plus `movements` as an empty array, and log a welcome:

```
Thanks for opening a wallet, Salma
```

### Task 2 — `deposit` and `withdraw`

`deposit(val)` adds a movement. `withdraw(val)` **reuses** `deposit` (with a negative value). Add `getBalance()` too.

### Task 3 — A credit, with an internal check

`approveCredit(val)`: `true` if one movement is at least 10 % of the credit asked. `requestCredit(val)`: if approved, deposit it and log `Credit of 2000 approved ✅`, else `Credit of 50000 refused ❌`.

### Task 4 — Use the public interface

Create Salma's wallet (MAD, PIN 4321), deposit 500, withdraw 120, ask for 2000 then for 50000:

```
Thanks for opening a wallet, Salma
Credit of 2000 approved ✅
Credit of 50000 refused ❌
Movements: 500, -120, 2000 · balance: 2380 MAD
```

Which principle is `withdraw(120)` an example of? (What doesn't the caller need to think about?)

### Task 5 — The problem

Now act like buggy (or evil) outside code:

```
Anyone can push: balance is now 101380 MAD
Anyone can read the PIN: 4321
Anyone can call the internal check: true
```

(Push 99000 straight into `movements`; read `pin`; call `approveCredit(3000)` from outside.) In a comment: which of these should be impossible, and why?

## Rules

- Only `deposit` ever pushes into `movements` (Tasks 1–4).
- Task 5 is on purpose: the "bad" code that the next exercises will block.

## Expected result

```
Thanks for opening a wallet, Salma
Credit of 2000 approved ✅
Credit of 50000 refused ❌
Movements: 500, -120, 2000 · balance: 2380 MAD
Anyone can push: balance is now 101380 MAD
Anyone can read the PIN: 4321
Anyone can call the internal check: true
```

## Done when

- [ ] Task 1: a constructor with a property not from a parameter
- [ ] Task 2: `withdraw` reuses `deposit`
- [ ] Task 3: an internal check used by a public method
- [ ] Task 4: used through the API, abstraction named
- [ ] Task 5: 3 problems shown and explained

## Bonus (optional)

The lesson's "my version" makes `withdraw(100)` and `withdraw(-100)` do the same thing. Make yours accept both without ever **adding** money by mistake.

## Hints

<details><summary>Task 3</summary>

`some` on `movements`: is there a movement `>= val * 0.1`?

</details>
