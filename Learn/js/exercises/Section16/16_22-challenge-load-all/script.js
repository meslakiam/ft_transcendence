'use strict';
// Exercise 16.22 — Challenge #3: loadNPause and loadAll
// Read exercise.md first. Open index.html with Live Server, and the console (F12).

const imgContainer = document.querySelector('.images');

// From 16.15
const wait = function (seconds) {
  return new Promise(function (resolve) {
    setTimeout(resolve, seconds * 1000);
  });
};

// From 16.16
const createImage = function (imgPath) {
  return new Promise(function (resolve, reject) {
    const img = document.createElement('img');
    img.src = imgPath;

    img.addEventListener('load', function () {
      imgContainer.append(img);
      resolve(img);
    });

    img.addEventListener('error', function () {
      reject(new Error(`Image not found: ${imgPath}`));
    });
  });
};

// TODO PART 1 — loadNPause

// TODO PART 2 — loadAll
