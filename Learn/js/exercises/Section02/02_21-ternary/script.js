// Exercise 02.21 — Ternary Operator: Streaming app movie list
// Read exercise.md first. Open index.html, then the console (F12).

const viewerAge = 14;

const movies = [
  { title: 'Inception', year: 2010, rating: 8.8, minAge: 13, isHD: true, isFavorite: true },
  { title: 'Coco', year: 2017, rating: 8.4, minAge: 0, isHD: true, isFavorite: false },
  { title: 'Joker', year: 2019, rating: 8.4, minAge: 16, isHD: false, isFavorite: false },
  { title: 'Up', year: 2009, rating: 8.3, minAge: 0, isHD: false, isFavorite: true },
];

// TODO Task 1 — replace each block with one line
const movie = movies[0];

// block 1
let quality;
if (movie.isHD) {
  quality = 'HD';
} else {
  quality = 'SD';
}

// block 2
let ageLabel;
if (movie.minAge === 0) {
  ageLabel = 'All ages';
} else {
  ageLabel = `${movie.minAge}+`;
}

// block 3
let action;
if (viewerAge >= movie.minAge) {
  action = 'Play ▶';
} else {
  action = 'Locked 🔒';
}

console.log(quality, ageLabel, action);

// block 4
viewerAge >= 18 ? console.log('Adult account') : console.log('Teen account');

// TODO Task 2

// TODO Task 3

// TODO Task 4

// TODO Task 5
