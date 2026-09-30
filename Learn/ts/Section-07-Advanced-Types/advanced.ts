type DataStore = {
    [prop: string]: number | boolean;
};

let someObj: Record<string, string | number> = {
    a: "a",
    b: 1,
}

let store: DataStore = {};

store.id = 5;
store.isOpen = false;

console.log(store);


 const roles = ["admin", "gest", "editor"] as const;
// roles.push("test");

let test = roles[0];


const point = {
    x: 360319.33,
    y: 350345.34
} satisfies Record<string, number>;
console.log();

// console.log(point.z);