// Exercise 17.04 — slow.js: a module that takes its time

const wait = seconds => new Promise(resolve => setTimeout(resolve, seconds * 1000));

// TODO Task 4 — a top-level await that blocks
