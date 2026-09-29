// Exercise 02.13 — Type Conversion & Coercion: Grocery order form
// Read exercise.md first. Open index.html, then the console (F12).

// TODO Task 1 — write your prediction (value and type) BEFORE you run the code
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
// 11. Number('')       →
// 12. Number('  7 ')   →
// 13. String(3.0)      →
// 14. typeof NaN       →

// TODO Task 2 — the values come from inputs, so they are strings
const qtyText = '3';
const priceText = '12.5';
const shippingText = '10';

const total = qtyText * priceText + shippingText;
console.log(`Total: ${total} DH`);

// TODO Task 3 — trace the value and the type after each line
let items = '2'; // from an input
items = items + 1; // the user clicks "+"
items = items - 1; // the user clicks "−"
items = items + '0'; // a bug somewhere adds a '0'
items = items / 2; // split in 2 bags

// TODO Task 4
