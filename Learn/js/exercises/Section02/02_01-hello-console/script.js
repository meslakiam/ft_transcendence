// Exercise 02.01 — Hello World & the Console: Café Luna order
// Read exercise.md first. Open index.html, then open the console (F12).

// TODO Task 1 — type these in the console, then write what it showed:
// 3.5 + 2 + 4.25               → return the value 9.75, because we are in console it show return value directly in js files we should you console.log(...) 
// const total = 3.5 + 2 + 4.25 → this a statement so it return undefine and set total varible to the value on the right side and it is 9.75
// total                        → we just set to 9.75
// 20 - total                   → 20 - 9.75 is 10.25
// alert('Order ready!')        → show an alert on the browser, and show undefined after click ok, this is something should not use in real apps, very annoying
// Why does `const total = …` show that, but `total` shows a number? <-- a varible defination return undefine
//
// After a reload, `total` in the console gives: total is not define, 
// Why?
//that because we reload the page all vars we create in console are gone, and we have no total in the ower files

// TODO Task 2
const lattePrice = 3.50;
const croissantPrice = 2.00;
const juicePrice = 4.25;
const total = lattePrice + croissantPrice + juicePrice;
console.log(total);
console.log(lattePrice, croissantPrice, juicePrice);

// TODO Task 3
const cafeName = "Café Luna";
const orderNumber = 12;

console.log(`☕ ${cafeName} — Order #${orderNumber}`);
console.log(`Latte: ${lattePrice}`);
console.log(`Croissant: ${croissantPrice}`);
console.log(`Orange juice: ${juicePrice}`);
console.log(`Total: ${total}`);

// TODO Task 4
const cafeStatus = "open";
// const cafeStatus = "closed";

if(cafeStatus === "open") {
    alert(`Welcome to ${cafeName}! Your order #${orderNumber} is ready ☕`);
} else {
    console.error(`Sorry, ${cafeName} is closed.`);
}

// TODO Task 5 — remove the // at the start of the next line, then reload.
console.log(`Change from 20: ${20 - total}`);
//error type: ReferenceError
//message: totl is not defined
//line: at script.js:45:37