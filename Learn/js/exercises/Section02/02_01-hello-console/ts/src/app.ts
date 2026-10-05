// Exercise 02.01 TS — Your first TypeScript file: Café Luna order
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

console.log('☕ TypeScript is running');

// TODO Task 1 — answers:
// The line tsc added at the top of dist/app.js:
// The file index.html loads, and why it can't load src/app.ts: index load dist/app.js because the browser can't read typescript directly, and it should be compiled to js first

// TODO Task 2 — what VS Code shows when you hover:
// cafeName →
// total    →
// Why is cafeName not just `string`?

// TODO Task 3 — the error tsc gave you:
// file(line,col):
// code:
// message:
// Did dist/app.js change? Why?
// In the JS part, when did you find this bug? And here?

// TODO Task 4 — the 2 errors:
// formatPrice(paidText) →
// paidText - total      →

// TODO Task 5 — the 2 errors:
// welcome('Open')  →
// 'opne' in the if →
// What does plain JavaScript do in these 2 cases?


const cafeName = "Café Luna";
const orderNumber = 12;
const latterPrice = 3.5;
const corissantPrice = 2;
const juicePrice = 4.25;
const total = orderNumber + latterPrice + corissantPrice + juicePrice;