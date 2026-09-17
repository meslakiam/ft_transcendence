'use strict';

/////////////////////////////////////////////////
/////////////////////////////////////////////////
// BANKIST APP

// Data
const account1 = {
  owner: 'Jonas Schmedtmann',
  movements: [200, 450, -400, 3000, -650, -130, 70, 1300],
  interestRate: 1.2, // %
  pin: 1111,
};

const account2 = {
  owner: 'Jessica Davis',
  movements: [5000, 3400, -150, -790, -3210, -1000, 8500, -30],
  interestRate: 1.5,
  pin: 2222,
};

const account3 = {
  owner: 'Steven Thomas Williams',
  movements: [200, -200, 340, -300, -20, 50, 400, -460],
  interestRate: 0.7,
  pin: 3333,
};

const account4 = {
  owner: 'Sarah Smith',
  movements: [430, 1000, 700, 50, 90],
  interestRate: 1,
  pin: 4444,
};

const accounts = [account1, account2, account3, account4];

// Elements
const labelWelcome = document.querySelector('.welcome');
const labelDate = document.querySelector('.date');
const labelBalance = document.querySelector('.balance__value');
const labelSumIn = document.querySelector('.summary__value--in');
const labelSumOut = document.querySelector('.summary__value--out');
const labelSumInterest = document.querySelector('.summary__value--interest');
const labelTimer = document.querySelector('.timer');

const containerApp = document.querySelector('.app');
const containerMovements = document.querySelector('.movements');

const btnLogin = document.querySelector('.login__btn');
const btnTransfer = document.querySelector('.form__btn--transfer');
const btnLoan = document.querySelector('.form__btn--loan');
const btnClose = document.querySelector('.form__btn--close');
const btnSort = document.querySelector('.btn--sort');

const inputLoginUsername = document.querySelector('.login__input--user');
const inputLoginPin = document.querySelector('.login__input--pin');
const inputTransferTo = document.querySelector('.form__input--to');
const inputTransferAmount = document.querySelector('.form__input--amount');
const inputLoanAmount = document.querySelector('.form__input--loan-amount');
const inputCloseUsername = document.querySelector('.form__input--user');
const inputClosePin = document.querySelector('.form__input--pin');

/////////////////////////////////////////////////
/////////////////////////////////////////////////
// LECTURES

const currencies = new Map([
  ['USD', 'United States dollar'],
  ['EUR', 'Euro'],
  ['GBP', 'Pound sterling'],
]);

const movements = [200, 450, -400, 3000, -650, -130, 70, 1300];

/////////////////////////////////////////////////


// 149. Simple Array Methods
/*
let arr = ['a', 'b', 'c', 'd', 'e'];

// slice
console.log(arr.slice(2));
console.log(arr.slice(2, arr.length - 1 ));
console.log(arr.slice(-1));
console.log(arr.slice(1, -1));
console.log(arr.slice()); // this is a copy of the arr
console.log([...arr]);


// splice
// console.log(arr.splice(2));
console.log();
arr.splice(-1);
console.log(arr);


// REVERSE
arr = ['a', 'b' , 'c', 'd', 'e'];
const arr2 = ['f', 'g', 'h', 'i', 'j', 'l'];
console.log();
console.log(arr2);
console.log(arr2.reverse());
console.log(arr2);

// concat
const letters = arr.concat(arr2);
console.log();
console.log(arr);
console.log(letters);
console.log([...arr, ...arr2]);

// JOIN
console.log(letters.join(' - '));
*/

// 151. Looping Arrays: forEach
/*
for (const [i, movement] of movements.entries()) {
  if (movement > 0) {
    console.log(`Movments: ${i + 1}, you deposited ${movement}`);
  } else {
    console.log(`Movments: ${i + 1}, withdrew ${Math.abs(movement)}`);
  }
}
console.log();
movements.forEach((m, i) => {
  console.log(`Movments: ${i + 1}, you ${m > 0 ? "deposited" : "withdrew"} ${Math.abs(m)}`);
});
*/

// 157. The map Method
/*
const eurToUsd = 1.1;

const USDmovements = movements.map(m => m * eurToUsd);
console.log(movements);
console.log(USDmovements);

const USDmovementsFor = [];
for (const m of movements) {
  USDmovementsFor.push(m * eurToUsd);
}
console.log(USDmovementsFor);

const movDesc = movements.map((m, i) => 
  `Movments: ${i + 1}, you ${m > 0 ? "deposited" : "withdrew"} ${Math.abs(m)}`
);
console.log(movDesc);
*/

// 159. The filter Method
/*
const deposits = movements.filter(m => m > 0);
console.log(deposits);

console.log();

const withdrew = movements.filter(m => m < 0);
console.log(withdrew);
*/

// 160. The reduce Method
/*
const balance = movements.reduce((acc, m) => acc += m, 1)
console.log(balance);

const max = movements.reduce((acc, m) => acc < m ? m : acc, movements[0]);
console.log(max);
*/

// 162. The Magic of Chaining Methods
const eurToUsd = 1.1;
const usdDepositAmount = movements
  .filter(m => m > 0)
  .map(m => m * eurToUsd)
  .reduce((acc, m) => acc += m);
console.log(usdDepositAmount);
