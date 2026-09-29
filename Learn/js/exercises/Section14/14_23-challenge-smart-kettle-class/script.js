'use strict';
// Exercise 14.23 — Challenge #4 (ES6 class, private field, chaining): the smart kettle class
// Read exercise.md first. Open index.html, then the console (F12).

// The kettle class from 14.13
class KettleCl {
  constructor(brand, temp) {
    this.brand = brand;
    this.temp = temp;
  }

  printTemp() {
    console.log(`${this.brand} kettle at ${this.temp}°C${this.temp === 100 ? ' — boiling! 🫖' : ''}`);
  }

  heat() {
    this.temp = Math.min(this.temp + 15, 100);
    this.printTemp();
  }

  cool() {
    this.temp -= 5;
    this.printTemp();
  }

  get tempF() {
    return this.temp * 1.8 + 32;
  }

  set tempF(f) {
    this.temp = (f - 32) / 1.8;
  }
}

// TODO Task 1

// TODO Task 2

// TODO Task 3

// TODO Task 4
