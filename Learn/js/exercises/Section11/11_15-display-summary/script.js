'use strict';
// Exercise 11.15 — Bankist step (calcDisplaySummary): Seller dashboard
// Read exercise.md first. Open index.html, then the console (F12).

const seller1 = {
  shop: 'Atlas Crafts',
  feeRate: 5, // % the platform takes on each sale
  transactions: [450, 1200, -300, 90, 2500, -120, 60], // sales > 0, refunds < 0 (DH)
};

const seller2 = {
  shop: 'Sahara Spices',
  feeRate: 8,
  transactions: [120, 80, 45, -45, 300, 95],
};

const labelShop = document.querySelector('.shop-name');
const labelNet = document.querySelector('.net');
const labelIn = document.querySelector('.sum-in');
const labelOut = document.querySelector('.sum-out');
const labelFees = document.querySelector('.sum-fees');

// TODO Task 1 — sales

// TODO Task 2 — refunds

// TODO Task 3 — platform fees

// TODO Task 4 — net earnings and updateUI

// TODO Task 5 — switch sellers
