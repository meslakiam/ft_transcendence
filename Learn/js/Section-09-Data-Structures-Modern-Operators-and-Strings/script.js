'use strict';

const weekdays = ['mon', 'tue', 'wed', 'thu', 'fri', 'sat', 'sun'];

const openingHours = {
  [weekdays[3]]: {
    open: 12,
    close: 22,
  },
  [weekdays[4]]: {
    open: 11,
    close: 23,
  },
  [weekdays[5]]: {
    open: 0, // Open 24 hours
    close: 24,
  },
};

// Data needed for first part of the section
const restaurant = {
  name: 'Classico Italiano',
  location: 'Via Angelo Tavanti 23, Firenze, Italy',
  categories: ['Italian', 'Pizzeria', 'Vegetarian', 'Organic'],
  starterMenu: ['Focaccia', 'Bruschetta', 'Garlic Bread', 'Caprese Salad'],
  mainMenu: ['Pizza', 'Pasta', 'Risotto'],

  openingHours,

  order(firstIndex, mainIndex) {
    return [this.starterMenu[firstIndex], this.starterMenu[mainIndex]];
  },

  orderDelivery({firstIndex = 1, mainIndex = 0, time = '20:00', address}) {
    console.log(`firstIndex: ${firstIndex}\nmainIndex: ${mainIndex}\ntime: ${time}\naddress: ${address}`);
  },

  orderPasta(ing1, ing2, ing3) {
    console.log(`Here is your delicious pasta with ${ing1}, ${ing2}, and ${ing3}`);
  },

  orderPizza(mainIngredient, ...otherIngredients) {
    console.log(`mainIngredient: ${mainIngredient}\notherIngredients: ${otherIngredients}`);
  }
};


//124. Maps: Fundamentals
/*
const rest = new Map();
rest.set('name', 'Classico Italiano');
rest.set(1, 'Firenze, Italy');
rest.set(2, 'Lisbon, portugal');
console.log(rest);

rest.set('categories', ['Italian', 'Pizzeria', 'Vegetarian', 'Organic'])
  .set('open', 11)
  .set('close', 23)
  .set(true, 'We are open :D')
  .set(false, 'We are closed :(');

console.log(rest.get('name'));
console.log(rest.get(true));
console.log(rest.get(1));

const time = 21;
console.log(rest.get(time > rest.get('open') && time < rest.get('close')));

console.log(rest.has("categories"));
rest.delete(2)
rest.set(document.querySelector('h1'), "Heading");
console.log(rest);
console.log(rest.size);
// rest.clear();

console.log(rest);

const arr = [2,4];
rest.set(arr, "Test");

console.log(rest.get(arr));
*/

// 120. Looping Objects: Object Keys, Values, and Entries

//properaties name
/*
const properaties = Object.keys(openingHours);
let openStr = `We are open on ${properaties.length} days: `;
for (const day of properaties) {
  openStr += `${day}, `;
} 
openStr= openStr.slice(0, openStr.length - 2);
console.log(openStr);

//properaties values
const values = Object.values(openingHours);
console.log(values);

//Entries object
const entries = Object.entries(openingHours);
console.log(entries);

for (const [day, {open, close}] of entries) {
  console.log(`day: ${day}, open: ${open}, close: ${close}`);
}
*/


//119. Optional Chaining (?.)
/*
console.log(restaurant.openingHours.mon);
// console.log(restaurant.openingHours.mon.open);
console.log(restaurant.openingHours.mon?.open);
for (const day of weekdays) {
  console.log(day);
  restaurant.openingHours[day]?.open !== undefined && 
  console.log(restaurant.openingHours[day]);
}

//methodes
console.log(restaurant.order?.(0, 1) ?? "Method does not exsist");
console.log(restaurant.order1?.(0, 1) ?? "Method does not exsist");

// arrays
const users = [{
  name: 'alae',
  email: 'azzaoui@outlook.com'
}]
console.log(users[0]?.name ?? "user does not exists");
*/




// 118. Enhanced Object Literals
/*
console.log(restaurant);
*/

// 117. Looping Arrays: The for-of Loop
/*
const menu = [...restaurant.mainMenu, ...restaurant.starterMenu];
for (const item of menu) console.log(item);

for (const [i, value] of menu.entries()) {
  console.log(`${i + 1}: ${value}`);
}
*/

//video 116 Coding Challenge 1
/* 
We're building a football betting app (soccer for my American friends 😅)!

Suppose we get data from a web service about a certain game (below). In this challenge we're gonna work with the data. So here are your tasks:

1. Create one player array for each team (variables 'players1' and 'players2')
2. The first player in any player array is the goalkeeper and the others are field players. For Bayern Munich (team 1) create one variable ('gk') with the goalkeeper's name, and one array ('fieldPlayers') with all the remaining 10 field players
3. Create an array 'allPlayers' containing all players of both teams (22 players)
4. During the game, Bayern Munich (team 1) used 3 substitute players. So create a new array ('players1Final') containing all the original team1 players plus 'Thiago', 'Coutinho' and 'Perisic'
5. Based on the game.odds object, create one variable for each odd (called 'team1', 'draw' and 'team2')
6. Write a function ('printGoals') that receives an arbitrary number of player names (NOT an array) and prints each of them to the console, along with the number of goals that were scored in total (number of player names passed in)
7. The team with the lower odd is more likely to win. Print to the console which team is more likely to win, WITHOUT using an if/else statement or the ternary operator.

TEST DATA FOR 6: Use players 'Davies', 'Muller', 'Lewandowski' and 'Kimmich'. Then, call the function again with players from game.scored

GOOD LUCK 😀
*/
/*
const game = {
  team1: 'Bayern Munich',
  team2: 'Borrussia Dortmund',
  players: [
    [
      'Neuer',
      'Pavard',
      'Martinez',
      'Alaba',
      'Davies',
      'Kimmich',
      'Goretzka',
      'Coman',
      'Muller',
      'Gnarby',
      'Lewandowski',
    ],
    [
      'Burki',
      'Schulz',
      'Hummels',
      'Akanji',
      'Hakimi',
      'Weigl',
      'Witsel',
      'Hazard',
      'Brandt',
      'Sancho',
      'Gotze',
    ],
  ],
  score: '4:0',
  scored: ['Lewandowski', 'Gnarby', 'Lewandowski', 'Hummels'],
  date: 'Nov 9th, 2037',
  odds: {
    team1: 1.33,
    x: 3.25,
    team2: 6.5,
  },
};

//player array for each team
const [players1, players2] = [...game.players];
console.log(players1);
console.log(players2);

//the goalkeeper and the others are field players
const [gk, ...fieldPlayers] = players1;
console.log(`gk: ${gk}`);
console.log(`fieldPlayers: ${fieldPlayers}`);


//array 'allPlayers' containing all players
// const allPlayers = [...game.players[0], ...game.players[1]];
// const allPlayers = [...players1, ...players2];
let allPlayers = [];
allPlayers = allPlayers.concat(...game.players)
console.log(allPlayers); 

//new array ('players1Final') the original team1 players plus 'Thiago', 'Coutinho' and 'Perisic'
const players1Final = [...players1, 'Thiago', 'Coutinho', 'Perisic'];
console.log(players1Final);

//one variable for each odd (called 'team1', 'draw' and 'team2')
const {team1, x: draw, team2} = game.odds;
console.log(team1);
console.log(draw);
console.log(team2);


//function ('printGoals')
function printGoals(...playes) {
  console.log(`The players scored are: `)
  playes.forEach(p => console.log(p));
  console.log(`Total scored is: ${playes.length}`);
}
printGoals(...game.scored);


//The team with the lower odd is more likely to win
game.odds.team1 < game.odds.team2 && console.log("team 1 win");
game.odds.team1 > game.odds.team2 && console.log("team 2 win");
game.odds.team1 === game.odds.team2 && console.log("no team win");
*/



// 115. Logical Assignment Operators
/*
const rest1 = {
  name: "Capri",
  numGests: 0
};

const rest2 = {
  name: "La Piazza",
  owner: "Giovanni Rossi",
};

//Or assignment operator
rest1.owner ??= "<ANONYMOUS>";
rest1.numGests ??= 10;


// nullish assignment operator
rest2.owner ??= "<ANONYMOUS>";
rest2.numGests ??= 10;

console.log(rest1);
console.log(rest2);
*/

// 114. The Nullish Coalescing Operator (??)
/*
const numGuests = restaurant.numGuests ?? 10;
console.log(`numGuests: ${numGuests}`);
*/

//113. Short Circuiting (&& and ||)
/*
console.log("--- OR ---");
const n = 1;
console.log(n || 'alae');
console.log('' || 'alae');
console.log(true || 'alae');
console.log(undefined || null);
restaurant.numGuests = restaurant.numGuests === undefined ? 10 : restaurant.numGuests;
console.log(`restaurant.numGuests: ${restaurant.numGuests}`);


//something is not logical to do because undefuned, null and 0 are the same
const guest2 = restaurant.numGuests || 10;
console.log(`guest2: ${guest2}`);


console.log("--- AND ---");
console.log(0 && 'alae');
console.log(8 && "alae");

console.log('Hello' && 23 && null && 'alae');

//practical example
if (restaurant.orderPizza) {
  restaurant.orderPizza('mushrooms', 'spinach');
}

restaurant.orderPizza && restaurant.orderPizza('mushrooms', 'spinach');
*/

//112. Rest Pattern and Parameters
/*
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

function add(...parms) {
  let sum = 0;
  parms.forEach(n => sum += n);
  return sum;
}

console.log(add(1, 2, 3));
console.log(add(1, 2, 3, 2, 1));
console.log(add(1, 1));

const x = [1, 2, 3];
console.log(add(...x));

restaurant.orderPizza('mushrooms', 'onion', 'olives', 'spinach');
*/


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
