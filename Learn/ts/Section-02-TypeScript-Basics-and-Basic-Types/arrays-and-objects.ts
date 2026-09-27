let hobbies = ["sports", "cooking"];

// hobbies.push(21);

// let users: (string | number)[] = [];

let users: Array<string | number> = [];

users.push("Hello");
users.push("World");

users.push(10);
users.forEach((u) => console.log(u));

console.log(users);

let range: [number, number] = [1, 10];

console.log(range);

let user: {
  name: string;
  age: number | string;
  hobbies: string[];
  role: {
    description: string;
    id: number;
  }
} = {
  name: "alae",
  age: 30,
  hobbies: ["sports", "cooking"],
  role: {
    description: "Admin",
    id: 1
  }
};


console.log(user2);


let val: {} = 'some text'; //this is mean not null value

console.log(typeof val);

let data: object;

data = {
    name: "alae",
    age: 30
}

console.log(data);


const someObj = {
    'name': 'alae',
    0: 30
}

console.log("someObj", someObj);

let data2: Record<string, string | number>;

data2 = {
    name: 'alae',
    test: 12
}

console.log("data2", data2);