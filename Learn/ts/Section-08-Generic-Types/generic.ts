let names: Array<string> = ["name1", "name2"];


type DataStore<T> = {
    [key: string]: T;
};

let store: DataStore<string | boolean> = {};

store.name = "alae";
store.isInstructor = false;


function merge<T, U>(a: T, b: U) {
    return [a, b];
}

const arr = merge(1, "name");
console.log(arr);

function mergeObj<T extends object, U extends object>(a: T, b: U) {
    return {...a, ...b};
} 

const obj = mergeObj({fullName: "alae"}, {age: 30});

console.log(obj);


class UserCls<T> {
    constructor(public id: T) {}
}

const u1 = new UserCls<string>("1");

console.log(u1);