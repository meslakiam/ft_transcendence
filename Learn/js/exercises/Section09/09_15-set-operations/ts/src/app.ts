// Exercise 09.15 TS — lib: the New Set Operations: Job skills matcher, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html (recent Chrome) and the console (F12).

const jobSkills = new Set(['javascript', 'html', 'css', 'git', 'react']); // what the job needs
const candidate = new Set(['javascript', 'css', 'python', 'git', 'sql']); // what Nadia knows
const juniorSkills = new Set(['html', 'css']); // a junior profile

// TODO Task 1 — a generic helper to print a Set
// list(new Set([2026, 2027])) with a Set<string> parameter →

// TODO Task 2 — matching and missing, and the lib option
// jobSkills.intersection(candidate) with "lib": ["es2022", "dom"] →
// Which value did the message suggest?
// Does the new lib add any code to dist/app.js? Will the page work in an old browser?
// Does the order of the 2 Sets matter for difference?

// TODO Task 3 — all, and only in one
// Hover over jobSkills.union(new Set([2026])) →

// TODO Task 4 — the match score

// TODO Task 5 — yes / no questions
// Hover over isSubsetOf: what does it return?
// jobSkills.isSubsetOf(['html']) →          what would the JS part have done?
