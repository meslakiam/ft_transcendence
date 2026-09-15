'use strict';

//135. Default Parameters
/*
const bookings = [];

function createBooking(flightNum, numPassengers = 1, price = 199 * numPassengers) {
    const booking = {
        flightNum,
        numPassengers,
        price
    }
    console.log(booking);
    bookings.push(booking);
}

createBooking('LH123');
createBooking('LH123', 2, 800);
createBooking('LH123', 2);
createBooking('LH123', 5);
createBooking('LH123', undefined, 100);
*/

//136. How Passing Arguments Works: Value vs. Reference
/*
const flight = 'LH234';
const person1 = {
    name: 'alae',
    passport: 123456789
};

function checkIn(flightNum, passenger) {
    flightNum = "LH999"
    passenger.name = "Mr. " + passenger.name;

    if (passenger.passport === 123456789) {
        // alert()
        console.log("Checked in");
    } else {
        console.log("Wrong passport!");
    }
}

checkIn(flight, person1);
console.log(flight);
console.log(person1);


function newPassport(person) {
    person.passport = Math.trunc(Math.random() * 10000);
    console.log(person)
}


newPassport(person1); //shallow copy
// newPassport({...person1}); //deep copy
console.log(person1);
checkIn(flight, person1);
//JS have no pass by refrence 
//All we pass are values 
//Object are refrence types they value is the memoire address of the obejct on the heap 
//We pass this value witch is a memoire address of the obejct on the heap
//This feals like pass args by refrence
*/

// 137. First-Class and Higher-Order Functions
/*
function test() {
    console.log('hello');
}
console.log(typeof test);
*/


// 138. Functions Accepting Callback Functions
/*
const oneWord = function(str) {
    return str.replace(/ /g, '').toLowerCase();
}
console.log(oneWord("hello world!!"));

function upperFirstWord(str) {
    const [first, ...others] = str.split(' ');
    return [first.toUpperCase(), ...others].join(' ');
}
console.log(upperFirstWord("Hello world!"));


//Higher-order function
function transformer(str, fn) {
    console.log(`Original string: ${str}`);
    console.log(`Transformed string: ${fn(str)}`);
    
    console.log(`Transformed by: ${fn.name}`);
}

transformer("JavaScript is not the best!", upperFirstWord);

let i = 0;
function hi() {
    console.log(`Hello, World! ${++i}`);
};

document.body.addEventListener('click', hi);
*/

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
/*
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

const book = lufthansa.book;

//does not work because we don't have an object and result this to be undefine
// book(123, "aa")

book.call(lufthansa, 123, "aa")
console.log(lufthansa.bookings);

book.call(eurowings, 123, "aa")
console.log(eurowings.bookings);

const swiss = {
    airline: "Swiss Air Lines",
    iataCode: "LX",
    bookings: [],
    book: lufthansa.book
}

lufthansa.book.call(swiss, 134, "alae azzaoui");
console.log(lufthansa.bookings);
console.log(swiss.bookings);


//apply method
const flightData = [123, "someone else"];
book.apply(swiss, flightData);

//a better way to do the same thing as apply
book.call(swiss, ...flightData);
*/


// 141. The bind Method
/*
const lufthansa = {
    airline: 'lufthansa',
    iataCode: 'LH',
    bookings: [],
    book(flightNum, name) {
        console.log(`${name} booked a seat on ${this.airline} flight ${this.iataCode}${flightNum}`);
        this.bookings.push({flight: `${this.iataCode}${flightNum}`, name});
    }
};

const eurowings = {
    airline: "Eurrowings",
    iataCode: "EW",
    bookings: []
}

const swiss = {
    airline: "Swiss Air Lines",
    iataCode: "LX",
    bookings: [],
    book: lufthansa.book
}

const book = lufthansa.book;

//start with simple bind where we bind a function varilabe to an object
const bookEW = book.bind(eurowings);
bookEW(12, "alae azzaoui");

const bookLX = book.bind(swiss);
bookLX(32, "someone else");

const bookLH = book.bind(lufthansa);
bookLH(32, "someone else");

//binding with an already define args
//this is someting we can't do it with default values in the functions
//this is a pattren named a partial application
const bookEW23 = book.bind(eurowings, 23);
bookEW23("alae");

//with event listener
lufthansa.planes = 300;
lufthansa.buyPlan = function() {
    console.log(this);

    this.planes++;
    console.log(this.planes)
}

//this no work becuase the buyPlan function take the this of the an element it call it no of ower object
const buyButtonElem = document.querySelector(".buy")
buyButtonElem.addEventListener("click", lufthansa.buyPlan); 

//the problem fix using buid
const buy = lufthansa.buyPlan.bind(lufthansa);
buyButtonElem.removeEventListener("click", lufthansa.buyPlan);
buyButtonElem.addEventListener("click", buy); 

//partial application
const addTax = (rate, value) => value + value * rate;
console.log(addTax(0.1, 200));

const addTVA = addTax.bind(null, 0.2);
console.log(addTVA(100));


function creatAddTVAFunction(rate) {
    return function(value) {
        return value + value * rate;
    }
}

const addTVA2 = creatAddTVAFunction(0.2);
console.log(addTVA2(100));
*/


// 144. Closures
/*
function secureBooking() {
    let passangerCounte = 0;

    return function () {
        passangerCounte++;
        console.log(`${passangerCounte} passanger`);
    }
}

const booker = secureBooking();
const booker2 = secureBooking();

booker();
booker();
booker();

booker2();

console.dir(booker);
*/

// 145. More Closure Examples
//example 1
let f;

function g() {
    const n = 23;
    f = function() {
        console.log(n * 2);
    }
}

function h() {
    const n2 = 777;
    f = function() {
        console.log(n2 * 2);
    }
}

g(); f();

h(); f();

//Example 2
const boardPassangers = function(n, wait) {
    const perGroup = n / 3;
    
    setTimeout(function() {
        console.log(`we are now bording all ${n} passangers`);
        console.log(`There are 3 groups, each with ${perGroup} passanger`);
    }, wait * 1000);

    console.log(`Will start bording in ${wait} seconds`);
}

boardPassangers(180, 3);
