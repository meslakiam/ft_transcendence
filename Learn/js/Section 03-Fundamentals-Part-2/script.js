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
    }
};

console.log(Obj.CalcAge());
console.log(Obj["CalcAge"]());
