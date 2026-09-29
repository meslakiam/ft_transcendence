'use strict';

const person1 = {
    firstname: 'alae',
    lastname: 'azzaoui',
    age: 32,
    team: ["youness", "ilyas"]
};

const person2 = person1;

person1.firstname = 'oussama';

//shallow copy
const person3 = { ...person1 };

person2.team.push("mohammed");



const personClone = structuredClone(person3);

personClone.team.push("imane");

console.log("Befor: ", person1);
console.log("after: ", person2);
console.log("personClone: ", personClone);

