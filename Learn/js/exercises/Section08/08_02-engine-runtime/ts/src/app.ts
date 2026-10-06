// Exercise 08.02 TS — Which Runtime Do the Types Describe?: Engine vs runtime, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then run it in 2 places:
// the browser console (open index.html) and the terminal (node dist/app.js).

console.log('Line 1 runs');

// TODO Task 1 — remove the // of ONE line at a time, run tsc, write the error, put the // back
// const broken = ;
// null.toString();
// const broken = ; →
// null.toString(); →
// Which one would the engine find while parsing, and which one while running? And tsc?

// TODO Task 2
const names = ['console', 'Math', 'JSON', 'Promise', 'setTimeout', 'fetch', 'document', 'window', 'alert', 'localStorage', 'process'];
// With "lib": ["es2022"]: the names TypeScript still knows →
// With "lib": ["es2022", "dom"]: the names it knows →          the one it doesn't →
// Name | Browser | Node | TypeScript knows it from
// console |  |  |
// …

// TODO Task 3
// Hover over the value setTimeout returns →
// Its typeof in the browser →          in Node →          what does that tell you about "dom"?

// TODO Task 4
// Is dist/app.js faster or slower than the same code in a .js file? Why?
