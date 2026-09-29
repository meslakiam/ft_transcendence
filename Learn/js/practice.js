const weekdays = ['mon', 'tue', 'wed', 'thu', 'fri', 'sat', 'sun'];
const openingHours = {
  [weekdays[3]]: { open: 12, close: 22 }, // thu  ← computed property name
  [weekdays[4]]: { open: 11, close: 23 }, // fri
  [weekdays[5]]: { open: 0, close: 24 },  // sat
};

const restaurant = {
  name: 'Classico Italiano',
  location: 'Via Angelo Tavanti 23, Firenze, Italy',
  categories: ['Italian', 'Pizzeria', 'Vegetarian', 'Organic'],
  starterMenu: ['Focaccia', 'Bruschetta', 'Garlic Bread', 'Caprese Salad'],
  mainMenu: ['Pizza', 'Pasta', 'Risotto'],
  openingHours, // ES6 shorthand → openingHours: openingHours

  order(starterIndex, mainIndex) {
    return [this.starterMenu[starterIndex], this.mainMenu[mainIndex]];
  },
  orderDelivery({ starterIndex = 1, mainIndex = 0, time = '20:00', address }) {
    console.log(`Order received! ${this.starterMenu[starterIndex]} and ${this.mainMenu[mainIndex]} will be delivered to ${address} at ${time}`);
  },
  orderPasta(ing1, ing2, ing3) {
    console.log(`Here is your delicious pasta with ${ing1}, ${ing2} and ${ing3}`);
  },
  orderPizza(mainIngredient, ...otherIngredients) {
    console.log(mainIngredient);
    console.log(otherIngredients);
  },
};

const game = {
  team1: 'Bayern Munich',
  team2: 'Borrussia Dortmund',
  players: [
    ['Neuer', 'Pavard', 'Martinez', 'Alaba', 'Davies', 'Kimmich', 'Goretzka', 'Coman', 'Muller', 'Gnarby', 'Lewandowski'],
    ['Burki', 'Schulz', 'Hummels', 'Akanji', 'Hakimi', 'Weigl', 'Witsel', 'Hazard', 'Brandt', 'Sancho', 'Gotze'],
  ],
  score: '4:0',
  scored: ['Lewandowski', 'Gnarby', 'Lewandowski', 'Hummels'],
  date: 'Nov 9th, 2037',
  odds: { team1: 1.33, x: 3.25, team2: 6.5 },
};

const question = new Map([
  ['question', 'what is the best progranning launguage in the world?'],
  [1, 'C'],
  [2, 'Java'],
  [3, 'JavaScript'],
  ['correct', 1],
  [true, 'correct'],
  [false, 'Try again!']
]);

const gameEvents = new Map([
  [17, '⚽️ GOAL'], [36, '🔁 Substitution'], [47, '⚽️ GOAL'], [61, '🔁 Substitution'],
  [64, '🔶 Yellow card'], [69, '🔴 Red card'], [70, '🔁 Substitution'], [72, '🔁 Substitution'],
  [76, '⚽️ GOAL'], [80, '⚽️ GOAL'], [92, '🔶 Yellow card'],
]);

console.log("a+very+nice+string".split("+"));
const [firstname, lastname] = "alae azzaoui".split(" ");
console.log(firstname);
console.log(lastname);
const newName = ["Mr. ", firstname, lastname.toUpperCase()].join(" ");
console.log(newName);
function capitalizeName(name) {
  const names = name.split(" ");
  const namesUpper = [];
  for(const n of names) {
    namesUpper.push(n.replace(n[0], n[0].toUpperCase()))
  }
  console.log(namesUpper.join(' '));
} 
capitalizeName('jessica ann smith davis'); 

const message = "Go to gate 23!"
const pad = 5
const padStart = message.length + pad
const padEnd = message.length + pad * 2;
const test = message.padStart(padStart, '-').padEnd(padEnd, '-')
console.log(test);

const maskCreaditCard = function (number) {
  const str = number + '';
  const last = str.slice(-4);
  return last.padStart(str.length, "*");
};
console.log(maskCreaditCard(234234234234));
console.log(maskCreaditCard("324234234234234234"));

const message2 = "bad weather.... All Departures Delayed...\n";
console.log(message2.repeat(5));

const planesInLine = function(n) {
  console.log(`There are ${n} planes in line ${'🛩'.repeat(n)}`);
}
planesInLine(5);

const textarea = document.createElement("textarea");
document.body.append(textarea);
const btn = document.createElement("button");
btn.style.display = "block";
btn.textContent = "OK"
btn.style.width = "80px";
btn.style.height = "30px";
btn.style.fontSize = "14px";
document.body.append(btn);

btn.addEventListener("click", function() {
  console.log(textarea.value);

  const row = textarea.value.split("\n");
  let result = "";
  console.log(row);

  for (const str of row) {
    let [f, s] = str.split("_");
    result += `${f[0].toUpperCase()}${f.slice(1)}${s[0].toUpperCase()}${s.slice(1)}\n`;
    console.log(result);
  }
  textarea.value = result;
})
