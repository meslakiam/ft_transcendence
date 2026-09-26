console.log("exporting modul");

export let shippingCost = 10;
const cart = [];


export function addToCart(product, quantity) {
    cart.push({product, quantity});
    console.log(`${quantity} ${product} added to the cart`);
    shippingCost += quantity * 2;
}

const totalPrice = 123;
const totalQuantity = 10;

export {totalPrice, totalQuantity as tq}


export default addToCart;

// const response = await fetch('http://localhost:5000/countries/v5/names.common/portugal');

// export const data = await response.json();
// console.log("from shoppingCart", data.data.objects[0]);
