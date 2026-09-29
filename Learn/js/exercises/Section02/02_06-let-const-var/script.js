// Exercise 02.06 — let, const, var: Marina parking lot
// Read exercise.md first. Open index.html, then the console (F12).

// TODO Task 1

// TODO Task 2 — the errors you got:
// 1. capacity = 60;      → type / message / lines printed:
// 2. const closingHour;  → type / message / lines printed:
// Why is the number of lines different?

// TODO Task 3

// TODO Task 4

// TODO Task 5 — old script from 2014: rewrite it with const and let
var parkingFee = 2;
var hoursParked = 3;
var totalToPay = parkingFee * hoursParked;
var loyaltyDiscount = 0;
if (hoursParked > 2) {
  var loyaltyDiscount = 1;
}
totalToPay = totalToPay - loyaltyDiscount;
var receipt = 'Pay ' + totalToPay + ' DH';
console.log(receipt);
