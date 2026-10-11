// Exercise 10.12 TS — Challenge #2, Typed: Photo wall, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1 — the IIFE and the title color
// title.style.colour = 'crimson' →          what would the JS part have done?
// Hover over title inside the click handler: why isn't it possibly null?

// TODO Task 2 — a private page click counter

// TODO Task 3 — one private counter per post
// likesEl.textContent = likes →
// Why does a click on a like button also count as a page click?

// TODO Task 4 — nothing leaked
// typeof clicks after the IIFE →          what did the JS part log?

// TODO Task 5 — explain it (comments)
// 1. How can the body handler still use clicks and the title?
// 2. Where do the 3 likes variables live? How does each button find its own?
// 3. The closure in DevTools → Event Listeners → [[Scopes]]:
