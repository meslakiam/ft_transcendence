// Exercise 09.04 TS — Typed Rest: Race results & safe user data, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

// TODO Task 4 — the Role and User types go here

const podium = ['Hind', 'Karim', 'Sara', 'Omar', 'Lina']; // finish order of a 10 km race

const user = {
  id: 7,
  username: 'nadia_b',
  password: 's3cr3t!',
  email: 'nadia@example.ma',
  role: 'admin',
};

// TODO Task 1 — rest in array destructuring
// Hover over others →

// TODO Task 2 — skipped elements
// Where did Karim go?

// TODO Task 3 — rest must be last
// const [...all, last] = podium →          when did the JS part find it?

// TODO Task 4 — remove the password, typed
// Hover over publicUser →
// publicUser.password →
// sendToAnalytics(user): does it compile? What does it log? Why?
// sendToAnalytics({ ...an object literal with a password }) →

// TODO Task 5 — rest parameters
// ...amounts without a type →
// sumExpenses('120') →
// In sumExpenses(...week), which ... is spread and which is rest?

// TODO Task 6 — a fixed parameter + rest
// (...details, type) →
// logEvent('login', 'nadia_b') →

// TODO Task 7 — spread or rest? (paste the snippet below this line)
// The line that doesn't compile, and why →
// 1.
// 2.
// 3.
// 4.
// 5.
// 6.
