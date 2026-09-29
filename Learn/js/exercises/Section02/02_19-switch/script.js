// Exercise 02.19 — switch Statement: Coffee vending machine
// Read exercise.md first. Open index.html, then the console (F12).

// TODO Task 1

// TODO Task 2

// TODO Task 3 — predict first, then fix with `break` only
// getSugarText(0) →
// getSugarText(1) →
// getSugarText(2) →
// getSugarText(3) →
// getSugarText(5) →
function getSugarText(level) {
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

// TODO Task 4

// TODO Task 5
