// Exercise 02.23 — old-shop.js: written in 2012, ES5 only. Don't change this file.
(function () {
  'use strict';

  var shopName = 'Souk Online';
  var cart = [
    { name: 'Argan oil', price: 120, qty: 2 },
    { name: 'Mint tea', price: 35, qty: 3 },
    { name: 'Tajine pot', price: 250, qty: 1 }
  ];
  var customer = { name: 'Amina', coupon: null };

  function lineTotal(item) {
    return item.price * item.qty;
  }

  console.log('--- ES5 ---');
  console.log('Shop: ' + shopName);

  var total = 0;
  for (var i = 0; i < cart.length; i++) {
    console.log(cart[i].name + ' x' + cart[i].qty + ': ' + lineTotal(cart[i]) + ' DH');
    total = total + lineTotal(cart[i]);
  }

  var coupon =
    customer.coupon !== null && customer.coupon !== undefined
      ? customer.coupon
      : 'none';
  var lastItem = cart[cart.length - 1];

  console.log('Customer: ' + customer.name + ' · coupon: ' + coupon);
  console.log('Last item: ' + lastItem.name);
  console.log('Total: ' + total + ' DH');
})();
