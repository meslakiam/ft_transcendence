'use strict';

console.log(this);

function calcAge (birthDay) {
    const age = new Date().getFullYear() - birthDay;
    console.log(this);
    return age;
}

const calcAgeArrow = (birthDay) => {
    const age = new Date().getFullYear() - birthDay;
    console.log(this);
    return age;
}

console.log(calcAge(1994));
console.log(calcAgeArrow(1994));



const person = {
    year: 1994,
    calcAge() {
        console.log(this);
        return new Date().getFullYear() - this.year;
    }
}

const someOneElse = {
    year: 2000
}

console.log(person.calcAge());

someOneElse.calcAge = person.calcAge;

console.log(someOneElse.calcAge());


const f = person.calcAge;

f();