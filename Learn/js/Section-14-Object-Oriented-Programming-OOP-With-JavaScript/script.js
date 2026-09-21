'use strict';

const Person = function(firstName, lastName, birthDay) {
    this.firstName = firstName;
    this.lastName = lastName;
    this.birthDay = birthDay;
    
    //this is bad
    // this.calcAge = function() {
    //     return new Date().getFullYear() - birthDay;
    // }
}

Person.prototype.calcAge = function() {
    return (new Date().getFullYear() - this.birthDay);
}

Person.hey = function() {
   // console.log(`Hey here`);
   // console.log(this);
}

Person.hey();

const p4 = new Person("alae","azzaoui", 1996);

// 231. Inheritance Between "Classes": Constructor Functions
const Student = function(firstName, lastName, birthDay, course) {
    Person.call(this, firstName, lastName, birthDay);
    this.course = course;
}
Student.__proto__ = Person;
Student.prototype = Object.create(Person.prototype);
Student.prototype.constractor = Student;

Student.prototype.introuduce = function() {
   // console.log(`hello, I am ${this.firstName}, I study ${this.course}`);
}

const p7 = new Student("some", "one", 1996, "JS");

// console.log("p7: ", p7);
// console.log(p7.calcAge());

// console.log(p7.__proto__)

// console.log(Student.prototype)

// console.log(p7 instanceof Student);

// console.dir(Person);
// console.dir(Student);
// console.dir(Student.prototype);
// console.dir(Student.__proto__);
// console.log(Student.__proto__.__proto__);
// console.log(Student.__proto__.__proto__.__proto__);
// console.log(Student.__proto__.__proto__.__proto__.__proto__);






// p4.hey(); //error function not found

/*
const p2 = new Person("alae1","azzaoui1", 1994);

//// console.log(p2.calcAge());

//// console.log(p instanceof Person);

//// console.log(p);

// console.log(p.__proto__);
// console.log(Person.prototype);
// console.log(p.__proto__.isPrototypeOf(p2));

Person.prototype.someProp = 'hello';
// console.log(p.someProp);
// console.log(p2.someProp);

// console.log(`has firstName: ${p.hasOwnProperty("firstName")}`);

p.someProp = "hey"
// console.log(p.someProp);
// console.log(p2.someProp);

// console.log(p.__proto__);
// console.log(p.__proto__.__proto__);
// console.log(p.__proto__.__proto__.__proto__);

// console.dir(Person.prototype.constructor)

const arr = [1, 3,4,5 ,6, 1,2,3,4,5,6];
// console.log(arr.__proto__);

Array.prototype.unique = function() {
    return [...new Set(this)];
}

// console.log(arr.unique());

const h1 = document.querySelector("h1");
// console.log(h1);
// console.log(h1.__proto__);
// console.log(h1.__proto__.__proto__);
// console.log(h1.__proto__.__proto__.__proto__);
// console.log(h1.__proto__.__proto__.__proto__.__proto__);
// console.log(h1.__proto__.__proto__.__proto__.__proto__.__proto__);
// console.log(h1.__proto__.__proto__.__proto__.__proto__.__proto__.__proto__);
// console.log(h1.__proto__.__proto__.__proto__.__proto__.__proto__.__proto__.__proto__);
*/


// 225. CHALLENGE #1
/*
const Car = function(make, speed = 0) {
    this.make = make;
    this.speed = speed;
} 


Car.prototype.accelerate = function () {
    this.speed += 10
    this.printSpeed();
}
Car.prototype.brake = function() {
    this.speed -= 5
    this.printSpeed();
}

Car.prototype.printSpeed = function() {
   // console.log(`the new car ${this.make} speed is: ${this.speed} klm/h`);
}

const bmw = new Car("BMW");
const mercedes = new Car("Mercedes");

for(let i = 0; i < 12; i++) {
    bmw.accelerate();
}
for(let i = 0; i < 10; i++) {
    mercedes.accelerate();
}
mercedes.brake();
*/



//226. ES6 Classes
// const PersonCls = class {}


// const p2 = new Person("alae", 1996); //error the class is not hoisted

class PersonCls {
    constructor(fullName, birthDay) {
        //// console.log(`hello ${fullName}`)
        this.fullName = fullName;
        this.birthDay = birthDay;
    }

    //methods will be add to the prototype
    calcAge() {
        return new Date().getFullYear() - this.birthDay;
    }

    get age() {
        return this.calcAge();
    }

    set fullName(fullName) {
        if (fullName.includes(' '))  {
            this._fullName = fullName;
        }
    }

    get fullName() {
        return this._fullName;
    }
    
    static hey() {
       // console.log(`Hey here`);
       // console.log(this);
    }
}
 
PersonCls.prototype.greet = function () {
   // console.log(`Hey ${this._fullName}`);
}

const p = new PersonCls("alae azzaoui", 1994);
//// console.log(p);
//// console.log(p.calcAge());
p.greet();


//class are first-class citizes
function createAnObjectOfYourClass(yourClass, ...args) {
    return new yourClass(...args);
}

const p3 = createAnObjectOfYourClass(PersonCls, "alae3 azzaoui", 1996);
//// console.log(p3);
// p3.greet();


//227. Setters and Getters

const account = {
    owner: "alae",
    movements: [122, 32, 23, 3224,547, 456],

    get lastMovement() {
        return this.movements[this.movements.length - 1];
    },

    set lastMovement(mov) {
        this.movements.push(mov);
    }
}

//// console.log(account.lastMovement);
// account.lastMovement = 10;
//// console.log(account.lastMovement);
//// console.log(account);



//// console.log(p.age);
PersonCls.hey();


//229. Object.create

const PersonProto = {
    calcAge() {
        return new Date().getFullYear() - this.birthDay;
    },

    init(name, birthDay) {
        this.name = name;
        this.birthDay = birthDay;
    }
}

const p5 = Object.create(PersonProto);

p5.name = "alae";
p5.birthDay = 1994;

//// console.dir(p5);                                        //my object p5
//// console.log(typeof p5);

//// console.log(p5.__proto__);                              //PersonProto
//// console.log(typeof p5.__proto__);

//// console.log(p5.__proto__.__proto__);                    //Object proto
//// console.log(typeof p5.__proto__.__proto__);

//// console.log(p5.__proto__.__proto__.__proto__);          //null
//// console.log(typeof p5.__proto__.__proto__.__proto__);

//// console.log(p.calcAge())

const p6 = Object.create(PersonProto);
p6.init("alae6", 1996);
//// console.log(p6);


// 233. Inheritance Between "Classes": ES6 Classes


class StudentCls extends PersonCls {
    constructor(fullName, birthDay, course) {
        super(fullName, birthDay);
        this.course = course;
    }
    introuduce() {
        // console.log(`hello, I am ${this.fullName}, I study ${this.course}`);
    }

    calcAge() {
        return `I am ${super.calcAge()} year old`
    }
}

// console.dir(StudentCls);
// console.dir(StudentCls.prototype);
// console.dir(StudentCls.__proto__);
// console.log(StudentCls.__proto__.__proto__);
// console.log(StudentCls.__proto__.__proto__.__proto__);
// console.log(StudentCls.__proto__.__proto__.__proto__.__proto__);

const s1 = new StudentCls("alae azzaoui", 1996, "JS");

s1.introuduce();
// console.log(s1.calcAge());

//234. Inheritance Between "Classes": Object.create

const PersonProto2 = {
    calcAge() {
        return new Date().getFullYear() - this.birthDay;
    },

    init(name, birthDay) {
        this.name = name;
        this.birthDay = birthDay;
    }
}

const p10 = Object.create(PersonProto2);
const StudentProto = Object.create(PersonProto2);
StudentProto.init = function(name, birthDay, course) {
    PersonProto2.init.call(this, name, birthDay);
    this.course = course;
}

StudentProto.introuduce = function() {
   // console.log(`hello, I am ${this.name}, I study ${this.course}`);
}

const p11 = Object.create(StudentProto);

p11.init("alae11", 1996, "JS");

// console.log(p11.calcAge());
// console.log("p11", p11);
p11.introuduce();

p10.name = "alae";
p10.birthDay = 1994;


class Account {
    #pin;
    #movements = [];
    bank = "Bankist";
    local = navigator.language;

    constructor(owner, currency, pin) {
        this.owner = owner;
        this.currency = currency;
        this.#pin = pin;

        console.log(`Tank you for opening an account, ${owner}`);
    }

    withdraw(mov) {
        if (mov > 0)
            mov *= -1;
        this.#movements.push(mov);
        return this;
    }

    deposit(mov) {
        if (mov < 0)
            mov *= -1;
        this.#movements.push(mov);
        return this;
    }

    #approveLoan(val) {
        return true;
    }

    requestLoan(val) {
        if (this.#approveLoan(val)) {
            this.deposit(val);
            console.log(`Loan approved`);
        }
        return this; 
    }
}

const acc1 = new Account("alae", "MAD", 100000);

acc1.deposit(1231).withdraw(341);
// acc1.#approveLoan(10);

// console.log(acc1);
console.log(this); // window  (global scope → this = window object)

function calcAge (birthYear) {
  console.log(this); // undefined  (simple call, strict mode)
};

calcAge(1996);