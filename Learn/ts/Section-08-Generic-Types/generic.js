"use strict";
let names = ["name1", "name2"];
let store = {};
store.name = "alae";
store.isInstructor = false;
function merge(a, b) {
    return [a, b];
}
const arr = merge(1, "name");
console.log(arr);
function mergeObj(a, b) {
    return { ...a, ...b };
}
const obj = mergeObj({ fullName: "alae" }, { age: 30 });
console.log(obj);
class UserCls {
    id;
    constructor(id) {
        this.id = id;
    }
}
const u1 = new UserCls("1");
console.log(u1);
