'use strict';

console.log(movements);
console.log(accounts);
let toFind;
//164. The find Method
/*
toFind = 3000;
console.log(movements);
let result = movements.find((m) => m === toFind);
if (result === undefined) {
    console.log(`number ${toFind} is not find`)
} else {
    console.log(`Number ${toFind} found`)
}
result = 10;
console.log(movements);

console.log(accounts);

const acc = accounts.find(a => a.owner === "Jessica Davis");
console.log(acc);
*/

//167. The findIndex Method
/*
toFind = "Sarah Smith";
const index = accounts.findIndex(acc => acc.owner === toFind);
let result;
if (index !== -1) {
    result = accounts.splice(index, 1);
}
console.log(`index: ${index}, result: `);
console.log(result);
console.log(`, accounts: `);
console.log(accounts);
*/

// 168. The New findLast and findLastIndex Methods
/*
const lastWithdrew = movements.findLast(m => m < 0);
console.log(lastWithdrew);
*/

// 169. some and every
/*
toFind  = 200;
const includes = movements.includes(toFind);
console.log(`does movements include ${toFind}: ${includes}`);

toFind = 1000;
const anyDeposit = movements.some(m => m > toFind);
console.log(`is there any movements bigger then ${toFind}: ${anyDeposit}`);

function whatMoveWeHave(moves, name) {
    if (moves.every(m => m > 0)) {
        console.log(`${name} have just deposit`)
    }else if (moves.every(m => m < 0)) {
        console.log(`${name} have just withdrew`)
    } else {
        console.log(`${name} have withdrew and deposit`)
    }
}
whatMoveWeHave(movements, "movements");
whatMoveWeHave(account4.movements, "account4");

const depositFunc = m => m > 0;
console.log(movements.filter(depositFunc));
console.log(movements.some(depositFunc));
console.log(movements.every(depositFunc));
*/

//170. flat and flatMap
/*
const arr = [[1,2,3], [4,5,6], 7,8,9];
console.log(arr);
console.log(arr.flat());


const arr2 = [[[1,2],3], [4,[5,6]], 7,8,9];
console.log(arr2);
console.log(arr2.flat(2));

//flat
const accountMovements =  accounts
    .map(a => a.movements)
    .flat()
    .reduce((acc, m) => acc += m);
console.log(accountMovements);


//flat map
const accountMovements2 =  accounts
    .flatMap(a => a.movements)
    .reduce((acc, m) => acc += m);
console.log(accountMovements);
*/

// 172. Sorting Arrays
/*
const owners = ['Jonas', 'Zach', 'Adam', 'Martha'];

console.log("Original arr before sort");
console.log(owners)
console.log("Sort arr return");

console.log(owners.sort());

console.log("Original arr before sort");
console.log(owners)

// sort is sort a string and 
// if we pass an array of numbers 
// it will convert them to srting then compere them
// then we will found that 20 is begger then 100
// so we need to pass a cmp function to solve this problem

console.log(movements.sort((a, b) => a > b));
*/

// 175. Non-Destructive Alternatives: toReversed, toSorted, toSpliced, with
const revMovs = movements.toReversed();
console.log(revMovs);

const spliced = movements.toSpliced(1);
console.log(spliced);


const newMovs = movements.with(1, 2012);
console.log(newMovs);

console.log(movements);