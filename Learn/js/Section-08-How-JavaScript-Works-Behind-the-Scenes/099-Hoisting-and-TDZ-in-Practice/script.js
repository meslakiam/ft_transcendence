'use strict';

// console.log(me);
// console.log(job);
// console.log(year);


//vars
var me = "alae";
let job = "developer";
const year = 1994;



console.log(addDecl(1, 1));
// console.log(addExpr(1, 1));
// console.log(addArrow(1, 1));


//function
function addDecl(a, b) {
    return a + b;
}

var addExpr = function (a, b) {
    return a + b;
}

const addArrow = (a, b) => a + b;


if (numProducts === 0)  deleteShoppingCart();

var numProducts = 10;


function deleteShoppingCart() {
    console.log(`All products are deleted`);
}

var x = 10;
let y = 0;
const z = 11;

console.log(x === window.x);
console.log(y === window.y);
console.log(z === window.z);

