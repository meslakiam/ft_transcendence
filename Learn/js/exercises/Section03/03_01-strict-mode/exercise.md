# 03.01 — Strict Mode: Wallet app with silent bugs

> **Main topic:** `'use strict';`: where it goes, the silent bugs it turns into errors, the reserved words — [JS_S03.md §1](../../../md/JS_S03.md#1-strict-mode)
> **Also uses:** `let` / `const` and `if` (S02 §6, §11), `textContent` and `classList` (S07 §2, §8)
> **Time:** ~45 min · **Run:** open `index.html` in Chrome → console + page

## Goal

A small wallet app gives the wrong balance, but the console shows **no error**. You turn on strict mode, let it find the bugs for you, and see what happens when `'use strict';` is in the wrong place. Then you meet the words strict mode keeps for the future. At the end, the fixed wallet shows on the page.

## Revise first (10 min)

- [S03 §1 Strict Mode](../../../md/JS_S03.md#1-strict-mode): the first line of the file, the `hasDriverLicense` typo, and the reserved words.
- [S02 §6 let, const, var](../../../md/JS_S02.md#6-let-const-var): "no keyword → creates a property on the global object".

## Starting point

- `script.js`: the wallet code. It has **2 typos**, and it runs with no error. There is no `'use strict';` yet.
- `index.html`: the wallet card: `.balance`, `.premium-badge` and `.fees`. It loads `script.js` with `defer`.
- `style.css`: finished. The class `.hidden` hides an element.

**What the wallet must do:** add the deposit to the balance. If the balance is at least `PREMIUM_LIMIT`, the user becomes premium. Premium users pay `PREMIUM_FEE`, the others `NORMAL_FEE`. The fee is taken from the balance and added to `totalFees`.

## Tasks

### Task 1 — A bug with no error

Open the page and look at the console. It prints:

```
Balance: 145 DH
Premium: false
Fees paid: 0 DH
```

With the rules above, it **should** print `148`, `true` and `2`. Don't look for the typos yet. Write in a comment why JavaScript didn't show any error.

### Task 2 — Strict mode in the wrong place

1. Add `'use strict';` on the line **right after** `let balance = 100;`. Reload. Still no error! Write in a comment why.
2. Move it to the **first line** of the file (above the comments is fine too, but only comments may come before it). Reload.

### Task 3 — Let strict mode find the bugs

1. The console now shows a red error. Write its **type**, **message** and **line** in a comment, then fix that typo.
2. Reload. A **second** error shows up. Why didn't it show up at the same time as the first one? Write it in a comment, then fix it.
3. Reload. The console prints:

```
Balance: 148 DH
Premium: true
Fees paid: 2 DH
```

### Task 4 — Reserved words

The designer wants 3 new settings. Under `// TODO Task 4`, add these lines **one at a time**, reload, and write the error:

```js
const interface = 'dark';
const private = true;
const package = 'gold';
```

All 3 give the same error. Then rename them to `theme`, `isPrivate` and `plan`, and log:

```
Settings: dark theme · private: true · gold plan
```

Answer in a comment: why does strict mode block these words, when they don't do anything in JavaScript today?

### Task 5 — Show the wallet

- `.balance` gets `148 DH`
- `.fees` gets `Fees paid: 2 DH`
- `.premium-badge` loses the class `.hidden` only when the user is premium

Test it: set `deposit` to `10` and reload. The badge is hidden, the balance is `105 DH` and the fees are `5 DH`. Then set `deposit` back to `50`.

## Rules

- `'use strict';` is the first line of the final file.
- Fix each typo by changing **only** the wrong name. Don't add new variables for them.
- Every value on the page comes from the variables.
- Show or hide the badge only with `classList`.

## Expected result

**Console:**

```
Balance: 148 DH
Premium: true
Fees paid: 2 DH
Settings: dark theme · private: true · gold plan
```

**Page:** `148 DH`, the **PREMIUM** badge, and `Fees paid: 2 DH`. With `deposit` = `10`: `105 DH`, no badge, `Fees paid: 5 DH`.

## Done when

- [ ] Task 1: the "why no error" comment
- [ ] Task 2: the "wrong place" comment, then strict mode on the first line
- [ ] Task 3: both errors written down and fixed, and the "why one at a time" answer
- [ ] Task 4: the reserved-word error written down, the 3 renamed settings, and the "why" answer
- [ ] Task 5: the page shows the wallet, and the badge follows the data
- [ ] Rules: strict mode first, only the typos changed

## Bonus (optional)

Remove `'use strict';` for a moment, and after the bug runs, type `isPremuim` in the console. It shows `true`! Then type `window.isPremuim`. Write where the typo went. Put `'use strict';` back.

## Hints

<details><summary>Task 1</summary>

Without strict mode, giving a value to a name that was never declared doesn't fail: JavaScript quietly creates a new global variable with that name ([S03 §1](../../../md/JS_S03.md#1-strict-mode)).

</details>

<details><summary>Task 2</summary>

`'use strict';` only works as the **first statement** of the file. Anywhere else, it's just a string that does nothing.

</details>

<details><summary>Task 3</summary>

An error stops the script at that line. The lines below it never run, so the second typo is never reached.

</details>

<details><summary>Task 4</summary>

These words may become keywords in a future version of JavaScript. If old code already used them as names, the new version would break it, and "don't break the web" (S02 §23) doesn't allow that.

</details>
