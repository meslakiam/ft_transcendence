/*
let js = "Hello, I am learning js";
// if (js !== "Hello, I am learning js") alert("JavaScript is FUN!");

// console.log(40 + 8 + 23 - 10);
console.log("alae");
console.log(26);

let firstName = "azzaoui";
console.log(firstName);

let myFirstJob = "topographer";
let myCurrentJob = "developer";

console.log(myFirstJob);
console.log(myCurrentJob);
*/

/*
let javascriptFun = true;
console.log(javascriptFun);

console.log(typeof true);
console.log (typeof javascriptFun);
console.log(typeof 23);
console.log(typeof "alae");

javascriptIsFun = "yes!";
console.log(javascriptIsFun);

let test;
console.log(test);
console.log(typeof test);
*/

/*
let age = 30;
age = 31;

const birthYear = 1996;
// birthYear = 1994;

var job = "topographer";
job = "developer";
logger();
logger2();
logger3();
function logger() {
    if (true) 
    {
        let firstName1 = "Alae1";
        console.log("let: My name is " + firstName1);
    }
    // console.log("let: My name is " + firstName); \\ this is an error
}

function logger2() {
    if (true) 
    {
        var firstName2 = "Alae2";
        console.log("var: My name is " + firstName2);
    }
    console.log("var: My name is " + firstName2);
}
// console.log("var: My name is " + firstName); //this is an error

function logger3() {
    if (true) 
    {
        firstName3 = "Alae3";
        console.log("varName: My name is " + firstName3);
    }
    console.log("varName: My name is " + firstName3);
}
console.log("varName: My name is " + firstName3);
*/

/*
const now = 2026;
const ageAlae = now - 1996;
const ageAleeeddine = now - 1994;
console.log(ageAlae, ageAleeeddine);


console.log(ageAlae * 2, ageAleeeddine / 10, 2 ** 5);


const firstName = "azzaoui";
const lastName = "alae";
console.log(firstName + " " + lastName);


let x = 10 + 10;
x += 5;
x++;
x--;
console.log(x);


console.log(ageAlae > ageAleeeddine);
console.log(ageAlae < ageAleeeddine);

*/

/*
const now = 2026;
const ageAlae = now - 1996;
const ageAleeeddine = now - 1994;

console.log(now - 1996 > now - 1994);

let x, y;
x = y = 25 - 10 -5;
console.log(x, y);

const averageAge = (ageAlae + ageAleeeddine) / 2;
console.log(averageAge);
*/

/*
const firstName = "alae";
const job = "developer";
const birthYear = 1994;
const curretYear = 2026;

const info = "I'm " + firstName + ", a " + 
(curretYear - birthYear) + " years old " + job + "!";

console.log(info);

const aBetterInfo = 
`I'm ${firstName}, a ${curretYear - birthYear} years old ${job}!`;
console.log(aBetterInfo);

console.log(`Just a regular string...`);

console.log(`string with \n\
multiple \n\
lines`);
*/

/*
const age = 15;

if (age >= 18)
{
    console.log("You are old enough to drive 🚗");
}
else 
{
    console.log(`You are too young to drive. Wait another ${18 - age} years :)`);
}

const birthYear = 1994;
let century;
if (birthYear <= 2000)
{
    century = 20;
}
else
{
    century = 21;
}
console.log(century);
*/

/*
const inputYear = '1994';
console.log(inputYear + 18);
console.log(Number(inputYear) + 18);

console.log(Number("alae"));
console.log(typeof NaN);

console.log(String(23), 23);
*/

/*
// type coercion
console.log("I am " + 30 + " years old");
console.log(`I am ${30} years old`);
console.log("23" - "10" - 3);
console.log("23" + "10" + 3);
console.log("23" / "2");

let n = "1" + 1;
n = n - 1;
console.log(n);
*/

/*
// console.log(Boolean(0));
// console.log(Boolean(undefined));
// console.log(Boolean("alae"));
// console.log(Boolean({}));
// console.log(Boolean(""));

const money = 2;
if (money){
    console.log("Don't spend it all");
}
else {
    console.log("You should get a job!");
}

let height = 0;

if (height != undefined) {
    console.log("YAY! Height is defined");
} else {
    console.log("Height is UNDEFINED");
}
*/

/*
let age = prompt("How old are you?");
if (age === 18)
    console.log("You just became an adult :D (strict)");
else if (Number(age) < 18)
    console.log(`You are too young (strict)`);
else if (Number(age) > 18)
    console.log("You are an adult (strict)");

if (age == 18)
    console.log("You are 18! (loose)");
else if (Number(age) < 18)
    console.log(`You are too young (loose)`);
else if (Number(age) > 18)
    console.log("You are an adult (loose)");
*/
/*
const hasDriversLicense = true; // A
const hasGoodVision = true; // B

console.log(hasDriversLicense && hasGoodVision);
console.log(hasDriversLicense || hasGoodVision);
console.log(!hasDriversLicense);
*/

// if (hasDriversLicense && hasGoodVision) {
//     console.log("Sarah is able to drive!");
// } else {
//     console.log("Someone else should drive...");
// }

/*
const isTired = true; // C
console.log(hasDriversLicense && hasGoodVision && !isTired);

if (hasDriversLicense && hasGoodVision && !isTired) {
    console.log("Sarah is able to drive!");
} else {
    console.log("Someone else should drive...");
}
    */


/*
const day = "wednesday";

switch(day) {
    case "monday":
        console.log("It's Monday!");
        break;
    case "tuesday":
        console.log("It's Tuesday!");
        break;
    default:
        console.log("It's not Monday or Tuesday.");
}

console.log("------------");
if (day === "monday") {
    console.log("It's Monday!");
} else if (day === "tuesday") {
    console.log("It's Tuesday!");
} else if (day === "wednesday" || day === "thursday") {
    console.log("It's Wednesday or Thursday!");
} else {
    console.log("It's not a valid day.");
}
*/

/*
3 + 5 // this is an expression
1994 // this is also an expression
true && false && !false // this is also an expression

// this is a statement
if (23 > 10) {
    // "const str = "23 is bigger";" is a statement
    // "23 is bigger" is an expression
    const str = "23 is bigger"; 
}
*/

