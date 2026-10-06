// Exercise 08.08 TS — Typing `this`: The `this` detective, typed
// Read exercise.md first. Run `tsc` in the ts/ folder, then open index.html and the console (F12).

const playlist = {
  name: 'Road trip',
  songs: 12,
  // TODO Task 3: add the methods here
};

// TODO Task 1 — predictions (comments): the JS part's table + "what TypeScript says"

// TODO Task 2 — global, simple call, arrow
// Hover over `this` at the top level →
// showThis with no `this` type →
// The arrow arrowThis →          what is TypeScript telling you about `this`?

// TODO Task 3 — method
// Hover over playlist.owner() →

// TODO Task 4 — this is decided at call time
// podcast.describe = playlist.describe →
// describe() taken out, without a `this` type: what did tsc say? What did the console say?
// describe() taken out, with `this: Show` →

// TODO Task 5 — event listeners
// Hover over `this` in the regular handler →
// `this` in the arrow handler →
