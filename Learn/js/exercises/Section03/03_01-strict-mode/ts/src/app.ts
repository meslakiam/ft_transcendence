// Exercise 03.01 TS — The Compiler Finds the Silent Bugs: Wallet app, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

let balance = 100;
let isPremium = false;
let totalFees = 0;
const deposit = 50;
const PREMIUM_LIMIT = 120;
const NORMAL_FEE = 5;
const PREMIUM_FEE = 2;

// TODO Task 1 — remove the // in front of the 2 lines with the typos of the JS part
balance = balance + deposit;
// if (balance >= PREMIUM_LIMIT) isPremuim = true;

let fee = NORMAL_FEE;
if (isPremium) fee = PREMIUM_FEE;
balance = balance - fee;
// totalFee = totalFees + fee;

console.log(`Balance: ${balance} DH`);
console.log(`Premium: ${isPremium}`);
console.log(`Fees paid: ${totalFees} DH`);

// TODO Task 1 — the errors tsc gave you:
// 1. file(line,col) · code · message:
// 2. file(line,col) · code · message:
// Is there a dist/ folder after this run? Why?
// JS part vs here: when did you find the typos, and how many at a time?

// TODO Task 2 — answers:
// The tsconfig.json option that writes "use strict" at the top of dist/app.js:
// Your 'use strict' after `let balance`: where is it in dist/app.js? Does it matter?
// Why don't you need to write 'use strict' in this .ts file?

// TODO Task 3 — the reserved words
// The errors (how many, code, message):
// The 2 words TypeScript uses as its own keywords, and what each one does:

// TODO Task 4 — answers:
// Hover: isPremium →            NORMAL_FEE →            fee →
// Why is NORMAL_FEE not just `number`, but fee is?
// isPremium = 'yes' →
// deposit = 10 →

// TODO Task 5
// What does `!` promise? What happens on the page with the typo '.balanse'?
