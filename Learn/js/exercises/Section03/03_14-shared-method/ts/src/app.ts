// Exercise 03.14 TS — Challenge #3 (objects + this), typed: Which car uses less fuel?
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// Test drives:
// model  | km  | liters
// Clio   | 640 | 32
// Tucson | 500 | 38
// Prius  | 800 | 32
// Logan  | 400 | 20

// TODO Task 1
// The function with no type for `this`: the errors →
// calcConsumption() called alone (with `this: Car`) →
// In the JS part, when did you find this problem? And here?

// TODO Task 2
// tucson with only its data →
// One function, 3 results: how?

// TODO Task 3
// car1.consumption.toFixed(1) →
// Which case does TypeScript make you handle, that the JS part never checked?

// TODO Task 4
// this.consumption * km →
// tripFuel called before calcConsumption: JS part →          here →
