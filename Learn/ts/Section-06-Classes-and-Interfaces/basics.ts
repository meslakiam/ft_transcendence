// class User {
//     fullName: string;
//     age: number;

//     constructor(fullName: string, age: number) {
//         this.fullName = fullName;
//         this.age = age;
//     }
   
// }


class User {
    readonly hobbies: string[] = [];
    constructor(public fullName: string, private age: number) {}

    greet() {
        console.log(`I am ${this.fullName} and I have ${this.age} years`);
    }
}

const user1 = new User("alae1", 30);
const user2 = new User("alae2", 32);


console.log(user1);
console.log(user2);
user2.greet();

// console.log(user1.age);

// user1.hobbies = []; //error