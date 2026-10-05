// Exercise 02.03 TS — From .ts to <script>: Bus 42 stop screen, with modules
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html with Live Server.

type Minutes = number;

const lineNumber = 42;
const stopName = 'Central Station';
const minutesToNext: Minutes = 7;
const minutesBetween: Minutes = 15;

console.log(`🚌 Line ${lineNumber} — ${stopName}`);
console.log(`Next bus in ${minutesToNext} min`);
console.log(`The one after in ${minutesToNext + minutesBetween} min`);

// TODO Task 1 — the error when index.html loads src/app.ts:
// Why can't the browser run src/app.ts?

// TODO Task 2 — the 2 errors:
// tsc, without the `minutesBetween` import →
// browser, `import` in a classic <script defer> →
// Network tab: which .js files does the browser download, in which order?

// TODO Task 3 — the extension trap:
// What tsc said:
// What the browser said (console + Network tab):
// Why didn't tsc catch it?

// TODO Task 4
// Why does TypeScript still say "possibly null", even though a module script runs after the HTML is parsed?
