// Exercise 09.16 TS — Map<K, V>: Marina Parking, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 3 and 5 — the GarageSettings and Car types go here

const carA = { plate: '12345-A-6', model: 'Clio' };
const carB = { plate: '98765-B-1', model: 'Duster' };

// TODO Task 1 — build the garage Map with a chain
// Hover over garage →
// garage.get('nmae').toUpperCase() → does it compile? What happens when it runs?

// TODO Task 2 — typed, but mixed
// The 12h line of the JS part's Task 3 →
// Why?

// TODO Task 3 — one Map per kind of key
// Hover over floorNames and messages →
// floorNames.get('1') →          what did the JS part log?

// TODO Task 4 — has, delete, size
// Hover over floorNames.get(1) inside if (floorNames.has(1)) →          why?

// TODO Task 5 — objects as keys (Map vs object)
// spots.get({ ...carA }): does it compile? What does it give?
// obj[carA] = 'A-12' →

// TODO Task 6 — DOM elements as keys
// info.textContent = spotInfo.get(button) →
