// Exercise 02.13 TS — No Silent Coercion: Grocery order form, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — predict ✅ (compiles) or ❌ (error) BEFORE you run tsc, then write the code of each error
// 1.  '5' + 2          →
// 2.  '5' - 2          →
// 3.  '5' * '2'        →
// 4.  '10' / '4'       →
// 5.  '5' + 2 + 1      →
// 6.  5 + 2 + '1'      →
// 7.  '9' > '10'       →
// 8.  '9' > 10         →
// 9.  Number('12.5')   →
// 10. Number('12,5')   →
// The rule:

// TODO Task 2 — the values come from inputs, so they are strings
const qtyText = '3';
const priceText = '12.5';
const shippingText = '10';
// const total = qtyText * priceText + shippingText;
// console.log(`Total: ${total} DH`);
// The errors, before the fix:
// The error when `shipping` is still a string:

// TODO Task 3 — remove the // of the 5 lines, run tsc, write the errors, then fix the script
// let items = '2'; // from an input
// items = items + 1; // the user clicks "+"
// items = items - 1; // the user clicks "−"
// items = items + '0'; // a bug somewhere adds a '0'
// items = items / 2; // split in 2 bags
// The errors:
// Which line is the real bug, and how did TypeScript find it after your fix?

// TODO Task 4 — the error when you use the result of parseAmount without a check:
