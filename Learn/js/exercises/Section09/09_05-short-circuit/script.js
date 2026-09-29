'use strict';
// Exercise 09.05 — Short Circuiting (&& and ||): Music app defaults & guards
// Read exercise.md first. Open index.html, then the console (F12).

const users = [
  { name: 'Sara', volume: 80 },
  { name: 'Omar' }, // never set a volume
  { name: 'Lina', volume: 0 }, // muted on purpose
];

const profiles = [
  { nickname: 'nadz', fullName: 'Nadia Berrada' },
  { nickname: '', fullName: 'Karim Tazi' },
  {},
];

const members = [
  { name: 'Sara', premium: true },
  { name: 'Omar', premium: false },
];

// TODO Task 1 — predict, then check (comments first)
// 0 || 'Guest'                        →
// 'Nadia' || 'Guest'                  →
// '' || null                          →
// undefined || 0 || '' || 'Hi' || 42  →
// 7 && 'ok'                           →
// 0 && 'ok'                           →
// 'a' && 42 && null && 'b'            →
// true && 'last'                      →

// TODO Task 2 — defaults with ||

// TODO Task 3 — a chain of fallbacks

// TODO Task 4 — && as a guard

// TODO Task 5 — the && trap in a UI
