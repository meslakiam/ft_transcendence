// Exercise 03.01 — Strict Mode: Wallet app with silent bugs
// Read exercise.md first. Open index.html, then the console (F12).

let balance = 100;
let isPremium = false;
let totalFees = 0;
const deposit = 50;
const PREMIUM_LIMIT = 120;
const NORMAL_FEE = 5;
const PREMIUM_FEE = 2;

// TODO Task 1 — this code has 2 typos, but no error
balance = balance + deposit;
if (balance >= PREMIUM_LIMIT) isPremuim = true;

let fee = NORMAL_FEE;
if (isPremium) fee = PREMIUM_FEE;
balance = balance - fee;
totalFee = totalFees + fee;

console.log(`Balance: ${balance} DH`);
console.log(`Premium: ${isPremium}`);
console.log(`Fees paid: ${totalFees} DH`);

// TODO Task 2

// TODO Task 3 — the errors you got:
// 1.
// 2.

// TODO Task 4

// TODO Task 5
