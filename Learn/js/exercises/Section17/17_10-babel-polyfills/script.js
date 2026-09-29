// Exercise 17.10 — Configuring Babel and polyfilling
// Read exercise.md first. Build it with npm run build, and read the files in dist/.

// TODO Task 3 — polyfills (later)

// Modern code to test (don't change it)
const cart = [
  { product: 'Mint tea', quantity: 1 },
  { product: 'Msemen', quantity: 3 },
];

class Waiter {
  #greeting = 'Marhaba';

  constructor(name) {
    this.name = name;
    console.log(`${this.#greeting}, ${this.name}`);
  }
}
const karim = new Waiter('Karim');

const table = cart.length > 5 ? 7 : undefined;
console.log(table ?? 'no table yet');

console.log(cart.find(item => item.quantity >= 2));

Promise.resolve('TEST').then(x => console.log(x));

const serve = async () => {
  await Promise.resolve();
  return 'served';
};
serve().then(result => console.log(result));
