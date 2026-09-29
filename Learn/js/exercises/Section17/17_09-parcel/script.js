// Exercise 17.09 — Bundling with Parcel and npm scripts
// Read exercise.md first. Run it with Parcel (not Live Server).

const btnAdd = document.querySelector('.btn-add');
const countValue = document.querySelector('.count__value');
const message = document.querySelector('.message');

// The cart lives in this module
const cart = [];

btnAdd.addEventListener('click', function () {
  cart.push({ product: 'Mint tea', quantity: 1 });
  countValue.textContent = cart.length;
});

// TODO Task 3 — import a package by its name

// TODO Task 4 — the default-import trap

// TODO Task 5 — hot module replacement
