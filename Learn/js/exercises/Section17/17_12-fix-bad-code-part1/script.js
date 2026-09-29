// Exercise 17.12 — Let's fix some bad code: part 1
// Read exercise.md first. Open index.html, then the console (F12).
// The code below WORKS: make it clean, and keep the exact same output.

var orders = [
  { amount: 45, item: 'Tajine 🥘', waiter: 'karim' },
  { amount: 12, item: 'Mint tea 🍵', waiter: 'karim' },
  { amount: 450, item: 'Wedding cake 🎂', waiter: 'salma' },
  { amount: 18, item: 'Msemen 🫓', waiter: 'salma' },
  { amount: 90, item: 'Couscous 🍲', waiter: 'karim' },
  { amount: 250, item: 'Party menu 🎉', waiter: 'karim' },
];

var lims = {
  karim: 100,
  salma: 400,
};

var add = function (a, i, w) {
  if (!w) w = 'karim';
  w = w.toLowerCase();

  var l;
  if (lims[w]) {
    l = lims[w];
  } else {
    l = 0;
  }

  if (a <= l) {
    orders.push({ amount: a, item: i, waiter: w });
  }
};
add(30, 'Harira 🥣');
add(350, 'Birthday menu 🎈', 'Salma');
add(20, 'Juice 🍊', 'Youssef');

var check = function () {
  for (var el of orders) {
    var l;
    if (lims[el.waiter]) {
      l = lims[el.waiter];
    } else {
      l = 0;
    }

    if (el.amount > l) {
      el.flag = 'needs manager';
    }
  }
};
check();

var bigOnes = function (lim) {
  var out = '';
  for (var el of orders) {
    if (el.amount >= lim) {
      out += el.item.slice(-2) + ' / ';
    }
  }
  out = out.slice(0, -2);
  console.log(out);
};
bigOnes(200);

console.log(orders);
