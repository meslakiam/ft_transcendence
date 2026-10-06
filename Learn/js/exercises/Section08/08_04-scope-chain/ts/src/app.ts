// Exercise 08.04 TS — Scopes the Compiler Knows: Scope chain explorer, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const shopName = 'Souk Online';

function openShop(day: string) {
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
// Hover over the 2 `staff`: outer →          inner →          does TypeScript warn about the shadowing?

// TODO Task 2 — the table (comments)

// TODO Task 3 — one-way street
// opensAt at the global level →
// lateStart after the if →
// JS part vs here: when did you get these errors?

// TODO Task 4 — siblings
// staff inside closeShop →
// return staff with `: number` →
// With `: string[]`: what does tsc say about the `Staff count:` lines? What do they print? Why?

// TODO Task 5 — written, not called
// printOpening reading opensAt →
// Did tsc need to run the code to find it? What does it read instead?
