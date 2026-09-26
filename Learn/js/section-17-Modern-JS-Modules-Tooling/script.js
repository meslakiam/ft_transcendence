// import { addToCart, totalPrice as price, tq } from "./shoppingCart.js"

// console.log("Importing module")

// addToCart("dev book", 4);

// console.log(price, tq);

// import * as shoppingCart from "./shoppingCart.js"


// console.log("improted shoppingCart: ", shoppingCart);
// shoppingCart.addToCart("dev book", 10);

// console.log(shoppingCart.totalPrice, shoppingCart.tq);

// import add, {shippingCost} from "./shoppingCart.js"

// console.log(shippingCost);
// add("books", 4);
// add("course", 5);
// add("AI", 1);
// console.log(shippingCost);

// import {data} from "./shoppingCart.js"

// console.log("form script", data.data.objects[0])

// console.log("Importing module")


const cart = (function () {
    const _cart = new Map();
    let _totalPrice = 0;

    function add(product, quantity, price) {
        if (_cart.has(product))
            return false;

        _cart.set(product, { quantity, price });
        _totalPrice += price * quantity;
        return true;
    }

    function remove(product) {
        if (!_cart.has(product))
            return false;
        const p = _cart.get(product);
        _totalPrice -= p.quantity * p.price;
        return true;
    }

    function addQuantity(product, quantity) {
        if (!_cart.has(product))
            return false;

        const p = _cart.get(product);
        p.quantity += quantity;
        _totalPrice += p.price * quantity;
        return true;
    }

    function getTotalPrice() {
        return _totalPrice;
    }

    function getCart() {
        return new Map(_cart);
    }

    return {
        add,
        remove,
        addQuantity,
        getTotalPrice,
        getCart
    }
})();

console.log(cart);
cart.add("book", 1, 20);
cart.add("course", 1, 10);
console.log(cart.getTotalPrice());
const m = cart.getCart();
m.delete("book");
console.log(m, cart.getCart());



import addMapEntry from "./node_modules/lodash-es/_addMapEntry.js"

const map = new Map();

addMapEntry(map, ["hello", "world"])
    .set("aa", "aaa")
    .set("zz", "aaa");
console.log(map);
for (const obj of map.entries()) {
    console.log(obj);
    console.log(typeof obj);

}

const test = [];
console.log(typeof test);

