// Exercise 02.23 TS — legacy/old-shop.js: written in 2012, ES5 only.
// It has 2 bugs. Fix them in Task 1 (only the 2 bugs), and keep it ES5.
(function () {
  'use strict';

  var shopName = 'Souk Online';
  var cart = [
    { name: 'Argan oil', price: 120, qty: 2 },
    { name: 'Mint tea', price: 35, qty: 3 },
    { name: 'Tajine pot', price: 250, qty: 1 }
  ];
  var customer = { name: 'Amina', coupon: null };

  console.log('--- ES5 ---');
  console.log('Shop: ' + shopName);

  var total = 0;
  for (var i = 0; i < cart.length; i++) {
    var line = cart[i].price * cart[i].qyt;
    console.log(cart[i].name + ' x' + cart[i].qty + ': ' + line + ' DH');
    total = total + line;
  }

  var coupon =
    customer.cupon !== null && customer.cupon !== undefined
      ? customer.cupon
      : 'none';
  var lastItem = cart[cart.length - 1];

  console.log('Customer: ' + customer.name + ' · coupon: ' + coupon);
  console.log('Last item: ' + lastItem.name);
  console.log('Total: ' + total + ' DH');
})();
