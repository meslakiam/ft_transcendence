'use strict';

//139. functions returning functions
/*
function greet(greeting) {
    return function(name) {
        console.log(`${greeting} ${name}`);
    }
}

const greetingHey = greet("hey");
greetingHey("alae");
greetingHey("jonas");


const arrowGreet = (greeting) => (name) => console.log(`${greeting} ${name}`);
arrowGreet("Hello")("alae");
*/

//140. The call and apply methods
const lufthansa = {
    airline: 'lufthansa',
    iataCode: 'LH',
    bookings: [],
    book(flightNum, name) {
        console.log(`${name} booked a seat on ${this.airline} flight ${this.iataCode}${flightNum}`);
        this.bookings.push({flight: `${this.iataCode}${flightNum}`, name});
    }
};


lufthansa.book(239, "alae");
lufthansa.book(123, "imrane");
console.log(lufthansa.bookings);

const eurowings = {
    airline: "Eurrowings",
    iataCode: "EW",
    bookings: [],
    book: lufthansa.book
}

eurowings.book(123, "alae");
console.log(eurowings.bookings);