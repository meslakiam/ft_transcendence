'use strict';

//186. Creating Dates
/*
const now = new Date();
console.log(now);
console.log(new Date(account1.movementsDates[0]))

now.setMonth = 12;
console.log(now);
console.log(now.getFullYear());
console.log(now.getMonth());
console.log(now.getDate());
console.log(now.toISOString());
*/
const secToMs = s => s * 1000;
const minToMs = m => m * 60 * 1000;
const hourToMs = h => h * 60 * 60 * 1000;
const dayToMs = d => d * 24 * 60 * 60 * 1000;


// 189. Operations With Dates
/*
let now = new Date();
now = new Date(now.getTime() + dayToMs(4));
console.log(now.toISOString());
const calcPasstDays = (date1, date2) => Math.round(Math.abs(date1 - date2)) / dayToMs(1);

console.log(calcPasstDays(new Date("2026-09-16"), new Date("2026-09-06")))
*/

// 191. Internationalizing Numbers (Intl)
/*
const num = 1234124;

const options = {
    style: 'currency',
    unit: 'mile-per-hour',
    currency: 'EUR'
}
console.log(new Intl.NumberFormat('en-US', options).format(num));
*/

// 192. Timers: setTimeout and setInterval

const ingredients = ['olives', 'spinach'];
const myTimer = setTimeout((...ings) => console.log(`Oredr pizza with ${ings.join(', ')}, here is you pizza`), secToMs(1), ...ingredients);

if (ingredients.includes("spinach")) {
    clearTimeout(myTimer);
}

setInterval(() => {
    const now = new Date();
    console.log(`${now.getHours()}:${now.getMinutes()}:${now.getSeconds()}`);
}, 1000);