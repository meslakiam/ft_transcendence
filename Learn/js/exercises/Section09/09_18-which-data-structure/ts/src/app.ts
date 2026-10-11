// Exercise 09.18 TS — The Right Structure, and Its Type: Chat app data, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const text = 'tea or coffee tea please more tea or water'; // the words of today's messages
const json = '{"id":7,"name":"Nadia","tags":["js","css","js"]}'; // from the server

// TODO Task 1 — choose: the structure, and its TypeScript type (comments)
// 1. the messages of a conversation, in order          →
// 2. the users who are online right now                 →
// 3. a user's settings, with a toggleTheme() method     →
// 4. unread counts, keyed by the conversation object    →
// 5. how many times each word was used                  →
// 6. a list of banned words, checked on every message   →
// 7. data that arrives from the server as JSON          →
// 8. the emoji reactions on a message (1 per user)      →

// TODO Task 2 — online users

// TODO Task 3 — settings with a method
// toggleTheme switching to 'drak' →

// TODO Task 4 — unread counts by conversation
// unread.set(convFamily, unread.get(convFamily) + 1) →
// Why couldn't a plain object do this job?

// TODO Task 5 — word frequency

// TODO Task 6 — banned words
// Why a Set and not an array?

// TODO Task 7 — JSON from the server
// Hover over JSON.parse(json) →
// raw.nmae.toUpperCase(): does it compile? What happens when it runs?
// data.name with data: unknown →
