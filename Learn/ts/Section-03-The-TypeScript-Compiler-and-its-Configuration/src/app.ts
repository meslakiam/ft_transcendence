import fs from "node:fs";


let firstName: string;

firstName = "alae";

console.log(firstName);

const add = (a: number, b: number) => a + b;

console.log(add(1, 10));

fs.writeFileSync("test.txt", "Hello World");