// Exercise 02.19 TS — Unions in a switch: Coffee vending machine, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the 3 errors:
// no `case 'C1'`        →
// a `case 'a1'`         →
// getDrink('Z9')        →

// TODO Task 2 — the 2 errors:
// getSize('2')          →
// getSize(Number('2'))  →

// TODO Task 3 — the errors once noFallthroughCasesInSwitch is on:
function getSugarText(level: number): string {
  let text = '';
  switch (level) {
    case 0:
      text += '[no sugar]';
    case 1:
      text += '[a little sugar]';
      break;
    case 2:
      text += '[sweet]';
    case 3:
      text += '[very sweet]';
    default:
      text += '[unknown level]';
  }
  return text;
}

// TODO Task 4 — the error for getDrink(key.dataset.code):
