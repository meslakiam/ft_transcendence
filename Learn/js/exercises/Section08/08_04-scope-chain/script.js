'use strict';
// Exercise 08.04 — Scope & the Scope Chain: Scope chain explorer
// Read exercise.md first. Open index.html, then the console (F12).

const shopName = 'Souk Online';

function openShop(day) {
  const staff = ['Amina', 'Karim', 'Yassine'];
  let opensAt = 9;

  if (day === 'Friday') {
    const lateStart = 14;
    let staff = ['Amina'];
    opensAt = lateStart;
    console.log(`Friday team: ${staff.join(', ')}`);
  }

  function printSign() {
    const sign = `${shopName} opens at ${opensAt}:00 (${day})`;
    console.log(sign);
  }

  printSign();
  return staff.length;
}

function closeShop() {
  console.log(`${shopName} closes now`);
}

console.log(`Staff count: ${openShop('Monday')}`);
console.log(`Staff count: ${openShop('Friday')}`);
closeShop();

// TODO Task 1 — the scopes (comments)

// TODO Task 2 — the table (comments)

// TODO Task 3 — one-way street

// TODO Task 4 — siblings

// TODO Task 5 — written, not called
