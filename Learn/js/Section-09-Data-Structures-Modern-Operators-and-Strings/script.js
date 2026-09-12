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
};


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