'use strict';

/*
let hasDriversLicense = false;
const passTest = true;

//test strict mode
if (passTest) {
    // hasDriverLicense = true;
    hasDriversLicense = true;
}
if (hasDriversLicense) {
    console.log('I can drive :D');
}

// const interface = 'Audio';
// const private = 534;
*/

/*
function logger() {
    console.log("my name is alae");
}

for (let i = 0; i < 3; i++) {
    logger();
}
*/

/*
function fruitProcessor(apples, oranges) {
    return `Juice with ${apples} apples and ${oranges} oranges.`;
}

let juice = fruitProcessor(5, 6);
console.log(juice);
*/

/*
//function declaration
function calcAge1(birthYear) {
    return 2026 - birthYear;
}

console.log(`Age is ${calcAge1(1994)}`);
*/

/*
//function expression
const calcAge2 = function (birthYear) {
    return 2026 - birthYear;
}
console.log(`Age is ${calcAge2(1994)}`);
*/

/*
//arrow function
const calcAge3 = birthYear => 2026 - birthYear;
console.log(`Age is ${calcAge3(1994)}`);
*/


/*
const yearsUntilRetirement = (birthYear, retirementAge, firstname) => {
    const age = 2026 - birthYear;
    const yearsLeft = retirementAge - age;
    return `${firstname} retires in ${yearsLeft} years`;
};

console.log(yearsUntilRetirement(1994, 45, "Alae"));
*/

/*
const cutFruitPieces = function (fruit) {
    return fruit * 4;
};

const fruitProcessor = function (apples, oranges) {
    const applePieces = cutFruitPieces(apples);
    const orangePieces = cutFruitPieces(oranges);
    
    return `Juice with ${applePieces} pieces of apple and ${orangePieces} pieces of orange.`;
}

console.log(fruitProcessor(2, 3));
*/

/*
const calcAge = function (birthYear) {
    return 2026 - birthYear;
};

const yearsUntilRetirement = 
function (birthYear, retirementAge, firstname) {
    const age = calcAge(birthYear);
    const yearsLeft = retirementAge - age;

    if (yearsLeft > 0) {
        return `${firstname} retires in ${yearsLeft} years`;
    } else {
        return `${firstname} has already retired`;
    }
};

console.log(yearsUntilRetirement(1994, 45, "Alae"));
*/

/*
const frinds = ['Michael', 'Steven', 'Peter'];
console.log(frinds);

const years = new Array(1991, 1984, 2008, 2020);
console.log(years);

console.log(frinds[0]);
console.log(frinds[2]);

console.log(frinds.length);
console.log(frinds[frinds.length - 1]);

frinds[2] = 'Jay';
console.log(frinds);

const firstName = 'Alae';
const alae = [firstName, '???', 2026 - 1994, 'student', frinds];
console.log(alae);

// Exercise
const calcAge = function (birthYear) {
    return 2026 - birthYear;
};

const years1 = [1990, 1967, 2002, 2010, 2018];

const myList = [];
for (let i = 0; i < years1.length; i++) {
    myList.push(calcAge(years1[i]));
}
console.log(myList);
*/
/*
function print(arr, message) {
    console.log(message);
    console.log(arr);
}

const frinds = ['Michael', 'Steven', 'Peter'];
print(frinds, `Before adding elements: `);

//add elements
const len = frinds.push('Jay1'); //add to the end
print(frinds, `\nAfter adding elements: `);
console.log(`Length of the array: ${len}`);

frinds.unshift('John2'); //add to the beginning
print(frinds, `\nAfter adding elements: `);

frinds.pop(); //remove from the end
const popped = frinds.pop();
print(frinds, `\nAfter removing elements: `);
console.log(`Popped element: ${popped}`);


frinds.shift(); //remove from the beginning
print(frinds, `\nAfter removing elements: `);

console.log(frinds.indexOf('Steven'));
console.log(frinds.indexOf('Bob'));

frinds.push(23);
print(frinds, `\nAfter adding elements: `);https://www.udemy.com/course/the-complete-javascript-course/
console.log(frinds.includes('Steven'));
console.log(frinds.includes('Bob'));
console.log(frinds.includes(23));
console.log(frinds.includes('23'));
*/

//video 44
/*
const Obj = {
    firstname: 'Alae',
    lastname: 'Azzaoui',
    birdDate: 1994,
    job: 'developer',
    friends: ['Michael', 'Peter', 'Steven'],
    CalcAge() {
        return new Date().getFullYear() - this.birdDate;
    }
};

console.log(Obj.CalcAge());

console.log(Obj.firstname);
const input = prompt("choose obejct member: ");
if (Obj[input] !== undefined) {
    console.log(`the value of ${input} is: ${Obj[input]}`);
} else {
    console.log(`undefined input: ${input}`);
}

const challenge = `${Obj.firstname} has ${Obj.friends.length} friends, and best friend is called ${Obj.friends[0]}`
console.log(challenge);
*/


// video 45
/*
const Obj = {
    firstname: 'Alae',
    lastname: 'Azzaoui',
    birdDate: 1994,
    job: 'developer',
    friends: ['Michael', 'Peter', 'Steven'],
    CalcAge: function () {
        if (this.age === undefined) {
            this.age = new Date().getFullYear() - this.birdDate;
        }
        return this.age;
    },
    hasDriverLicense: true,
    getSummary() {
        return `${this.firstname} is ${this.CalcAge()}-year old ${this.job}, and he have ${this.hasDriverLicense ? "a" : "no"} driver license.`;
    }
};

console.log(Obj.CalcAge());
console.log(Obj["CalcAge"]());

console.log(Obj.age);

console.log(Obj.getSummary());
*/

/*
// challenge 3
const mark = {
    fullName: "Mark Miller",
    mass: 78,
    height: 1.69,
    calcBMI: function () {
        if (this.bmi === undefined) {
            this.bmi = this.mass / (this.height * this.height);
        }
        return this.bmi;
    }
}

const john = {
    fullName: "John Smith",
    mass: 92,
    height: 1.95,
    calcBMI: function () {
        if (this.bmi === undefined) {
            this.bmi = this.mass / (this.height * this.height);
        }
        return this.bmi;
    }
}

if (mark.calcBMI() > john.calcBMI()) {
    console.log(`${mark.fullName}'s BMI (${mark.bmi}) is higher than ${john.fullName}'s (${john.bmi})!`);
} else if (mark.bmi < john.bmi) {
    console.log(`${john.fullName}'s BMI (${john.bmi}) is higher than ${mark.fullName}'s (${mark.bmi})!`);
} else {
    console.log(`${john.fullName}'s BMI (${john.bmi}) is the same ${mark.fullName}'s (${mark.bmi})!`);
}
*/

/*
// video 47
for (let rep = 1; rep <= 10; rep++) {
    console.log(`Lifting weights repetition ${rep}`);
}
*/
/*
//video 48
const arr = [
    'Alae',
    'Azzaoui',
    2037 - 1991,
    'developer',
    ['Michael', 'Peter', 'Steven'],
    true
];

const types = [];

for(let i = 0; i < arr.length; i++) {
    console.log(arr[i], ` | type: ${typeof arr[i]}`);

    types.push(typeof arr[i]);
}

console.log(types);

const years = [1991, 2007, 1969, 2020];
const ages = [];

for (let i = 0; i < years.length; i++) {
    ages.push(2037 - years[i]);
}
console.log(ages);

console.log("--- ONLY STRINGS ---");
for(let i = 0; i < arr.length; i++) {
    if (typeof arr[i] !== 'string') continue;

    console.log(arr[i], ` | type: ${typeof arr[i]}`);
}


console.log("--- BREAK WITH NUMBER ---");
for(let i = 0; i < arr.length; i++) {
    if (typeof arr[i] === 'number') break;

    console.log(arr[i], ` | type: ${typeof arr[i]}`);
}
*/

/*
// video 49
const arr = [
    'Alae',
    'Azzaoui',
    2037 - 1991,
    'developer',
    ['Michael', 'Peter', 'Steven']
];

for (let i = arr.length - 1; i >= 0; i--) {
    console.log(arr[i]);
}

for (let i = 1; i <= 3; i++) {
    console.log(`${i != 1 ? '\n' : ''}--- starting exercise ${i} ---`);
    for (let j = 1; j <= 5; j++) {
        console.log(`Lifting weights repetition ${j}`);
    }
}
*/

/*
//video 50
let rep = 1;
while(rep <= 10) {
    console.log(`Lifting weights repetition ${rep}`);
    rep++;
}

console.log();

let dice = Math.trunc(Math.random() * 7);
let count = 1;
while(dice !== 6) {
    console.log(`loop: ${count}, number is: ${dice}`);
    dice = Math.trunc(Math.random() * 7);
    count++;
}
    */



// challenge 4
/*
const calcTip = function (bill) {
  return bill >= 50 && bill <= 300 ? bill * 0.15 : bill * 0.2;
}

// Write your code below. Good luck! 🙂

const bills = [22, 295, 176, 440, 37, 105, 10, 1100, 86, 52];
const tips = [];
const totals = [];

for (let i = 0; i < bills.length; i++) {
    tips.push(calcTip(bills[i]) );
    totals.push(tips[i] + bills[i]);
}

console.log(bills)
console.log(tips)
console.log("--------------------------------")
console.log(totals)

function calcAverage(arr) {
    let sum = 0;
    for (let i = 0; i < arr.length; i++) {
        sum += arr[i];
    }
    return sum / arr.length;
}
console.log(`the average of bills is: ${calcAverage(bills)}`);
*/


const bills = [22, 295, 176, 440, 37, 105, 10, 1100, 86, 52];
console.log(calcAverage(bills));


function calcAverage(arr) {
    let sum = 0;
    for (let i = 0; i < arr.length; i++) {
        sum += arr[i];
    }
    return sum / arr.length;
}
