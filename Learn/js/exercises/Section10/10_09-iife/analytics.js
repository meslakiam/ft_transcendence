// analytics.js — a small tracking snippet, loaded before the app.
// Task 2: wrap everything below in an IIFE, without changing what it does.

const sessionId = 'S-4821';
let visits = 0;

function trackPage(page) {
  visits++;
  console.log(`[analytics] ${sessionId} viewed ${page} (${visits})`);
}

trackPage('home');
