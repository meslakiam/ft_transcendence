'use strict';

// Data needed for a later exercise
const flights =
  '_Delayed_Departure;fao93766109;txl2133758440;11:25+_Arrival;bru0943384722;fao93766109;11:45+_Delayed_Arrival;hel7439299980;fao93766109;12:05+_Departure;fao93766109;lis2323639855;12:30';

const italianFoods = new Set([
  'pasta',
  'gnocchi',
  'tomatoes',
  'olive oil',
  'garlic',
  'basil',
]);

const mexicanFoods = new Set([
  'tortillas',
  'beans',
  'rice',
  'tomatoes',
  'avocado',
  'garlic',
]);

// Data needed for first part of the section
const restaurant = {
  name: 'Classico Italiano',
  location: 'Via Angelo Tavanti 23, Firenze, Italy',
  categories: ['Italian', 'Pizzeria', 'Vegetarian', 'Organic'],
  starterMenu: ['Focaccia', 'Bruschetta', 'Garlic Bread', 'Caprese Salad'],
  mainMenu: ['Pizza', 'Pasta', 'Risotto'],

  openingHours: {
    thu: {
      open: 12,
      close: 22,
    },
    fri: {
      open: 11,
      close: 23,
    },
    sat: {
      open: 0, // Open 24 hours
      close: 24,
    },
  },

  order: function (firstIndex, mainIndex) {
    return [this.starterMenu[firstIndex], this.starterMenu[mainIndex]];
  },

  orderDelivery: function ({firstIndex = 1, mainIndex = 0, time = '20:00', address}) {
    console.log(`firstIndex: ${firstIndex}\nmainIndex: ${mainIndex}\ntime: ${time}\naddress: ${address}`);
  },

  orderPasta: function (ing1, ing2, ing3) {
    console.log(`Here is your delicious pasta with ${ing1}, ${ing2}, and ${ing3}`);
  }
};


//112. Rest Pattern and Parameters

//Spread, because on right side of =
const arr = [1, 2, ...[3, 5]];
console.log(arr);

//REST, because on Left side of = 
const [a, b, ...others] = [1, 2, 3, 4, 5, 6];
console.log(`a: ${a}\nb: ${b}\nothers: ${others}`);

const [pizza, ,risotto, ...others2] = [...restaurant.mainMenu, ...restaurant.starterMenu];
console.log(`pizza: ${pizza}\nrisotto: ${risotto}\nothers2: ${others2}`);

//Object
const {sat, ...weekDays} = restaurant.openingHours;
console.log(sat, weekDays);

//111. The Spread Operator
/*
const arr = [7, 8, 9];
const newArr = [1, 2, ...arr];
console.log(arr);
console.log(newArr);


console.log(restaurant.mainMenu);
const newMenue = [...restaurant.mainMenu, "Gnocchi"];
console.log(newMenue);

//copy array
const mainMenuCopy = [...restaurant.mainMenu];
mainMenuCopy.push("Lasagna");
console.log(mainMenuCopy);
console.log(restaurant.mainMenu);

//join arrays
const arr1 = [1, 2, 3], arr2 = [4, 5, 6];
const joinedArr = [...arr1, ...arr2];
console.log(arr1);
console.log(arr2);
console.log(joinedArr);


//strings to array
const str = 'alae';
const letters = [...str, ' ', 'A'];
console.log(letters);
console.log(`${[...str]}`); 

//real world example
const ingredients = document.querySelectorAll('.ingredient');
const btn = document.querySelector('#btn');
btn.addEventListener('click', () => {
  let ingredientsArray = [];
  ingredients.forEach((ingredient) => {
    ingredientsArray.push(ingredient.value);
  });
  restaurant.orderPasta(...ingredientsArray);
});

//Objects
const newRestaurant = {
  foundedIn: 1998,
  ...restaurant,
  founder: 'Giuseppe'
}
console.log(newRestaurant);


const restaurantCopy = {...restaurant};
restaurantCopy.name = "Ristorante Roma";
console.log(restaurantCopy.name);
console.log(restaurant.name);
*/


//Destructuring object video 110
/*
const {name, openingHours, categories} = restaurant;
console.log(`name: ${name}\nopeningHours: ${openingHours}\ncategories: ${categories}`);

const {name: restaurantName, openingHours: hours, categories: tags} = restaurant;
console.log(`restaurantName: ${restaurantName}\nhours: ${hours}\ntags: ${tags}`);

const {menu = [], starterMenu: starter = []} = restaurant;
console.log(menu, starter);

let a = 111, b = 999;
const obj = {a: 10, b: 20, c: 30};
console.log(`a: ${a}, b: ${b}`);
({a, b} = obj);
console.log(`a: ${a}, b: ${b}`);

const {fri: {open: o, close: c} } = restaurant.openingHours;
console.log(`o: ${o}, c: ${c}`);

restaurant.orderDelivery({
  time: '22:30',
  address: 'Via del Sole, 21',
  mainIndex: 2,
  firstIndex: 2,
}); 

restaurant.orderDelivery({
  address: 'Via del Sole, 21',
});
*/


//Destructuring Arrays video 108
/*
const [a, b, c] = [1, 2, 3];
console.log(b);

let [first, ,second] = restaurant.categories;
console.log(first, second);

[second, first] = [first, second];

console.log(first, second);

const [start, main] = restaurant.order(2, 0);

console.log(start, main);


const nested = [1, 2, [3, 4]];
const [d, , [e, f]] = nested;

console.log(`d: ${d}, e: ${e}, f: ${f}`);

const [g=0, h=0, i=0] = [1, 2];
console.log(`g: ${g}, h: ${h}, i: ${i}`); \
*/

