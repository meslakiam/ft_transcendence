'use strict';
// Exercise 14.15 — Challenge #3 (polymorphism): the smart kettle
// Read exercise.md first. Open index.html, then the console (F12).

// The kettle from 14.08
const Kettle = function (brand, temp) {
  this.brand = brand;
  this.temp = temp;
};
Kettle.prototype.printTemp = function () {
  console.log(`${this.brand} kettle at ${this.temp}°C${this.temp === 100 ? ' — boiling! 🫖' : ''}`);
};
Kettle.prototype.heat = function () {
  this.temp = Math.min(this.temp + 15, 100);
  this.printTemp();
};
Kettle.prototype.cool = function () {
  this.temp -= 5;
  this.printTemp();
};

// TODO Task 1

// TODO Task 2

// TODO Task 3

// TODO Task 4

// TODO Task 5
