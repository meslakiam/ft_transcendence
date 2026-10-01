"use strict";
let validKey;
validKey = "name";
validKey = "age";
// validKey = "12312";
function getProp(obj, key) {
    const val = obj[key];
    if (val === undefined || val === null) {
        throw new Error("Error: undefined or null value.");
    }
    return val;
}
const user2 = { userName: "azzaoui2", age: 30 };
const val = getProp(user2, "userName");
console.log(val);
