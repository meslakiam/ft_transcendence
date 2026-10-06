// Exercise 07.01 TS — The DOM's Types: Recipe page inspector, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html (double-click, not Live Server) and the console (F12).

// TODO Task 1
// Hover: document →          document.title →          document.querySelector('h2') →
// .textContent on the h2, with no check →

// TODO Task 2
// Hover: querySelector('h1') →          querySelector('ol') →          querySelector('.step-final') →
// querySelectorAll('li') →          querySelectorAll('section') →
// Why can TypeScript know the element type from a tag, but not from a class?

// TODO Task 3
// Hover: document.body.children →
// The current element, before the loop →          its parentElement →
// current.tagName with no null check →
// Which value stops your while loop, and where does TypeScript show it?

// TODO Task 4
// h1.textContent = … with no check →
// `if` or `!`: which one did you use, and what happens with each if the h1 is missing?

// TODO Task 5
// With "lib": ["es2022"]: the errors (codes, names) →
// Which of these names are JavaScript, and which come from the browser?
// node dist/app.js →
