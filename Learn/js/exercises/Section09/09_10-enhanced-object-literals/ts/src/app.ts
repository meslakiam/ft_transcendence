// Exercise 09.10 TS — Shortcuts and the Types They Get: FitZone timetable, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 1–4 — the Course, Day, Hours, HoursKey and Gym types go here

const days = ['mon', 'tue', 'wed', 'thu', 'fri', 'sat', 'sun'];

const title = 'Yoga';
const coach = 'Salma';
const spots = 12;

// TODO Task 1 — property shorthand
// { title, trainer, spots } (a renamed variable) →

// TODO Task 2 — computed property names
// Hover over hours (days is a string[]) →
// hours.tue.open: does it compile? What happens when it runs?
// Hover over hours with `as const` on days, 2 keys only →          hours.tue →
// Hover over hours with the -special key too: why is [x: string] back?
// hours.tue.open with your explicit type →

// TODO Task 3 — an object inside an object, with shorthand

// TODO Task 4 — method shorthand
// Hover over this inside openOn →
// gym.openOn('tues') →

// TODO Task 5 — a factory that uses all 3
// Hover over createCourse: what does it return? Why an index type?
