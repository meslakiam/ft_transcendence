'use strict';

var firstname = "Wrong Name";

const person = {
    firstname: "alae",
    year: 1994,
    calcAge() {
        console.log(new Date().getFullYear() - this.year);
        const isMillenial = () => {
            console.log(this);
            console.log(this.year >= 1981 && this.year <= 1996) 
        }
        isMillenial()
    },

    greet() {
        console.log(`Hello ${this.firstname}`);
    }
}

person.calcAge();
person.greet();


//argumments keyword
function addExpr(a, b) {
    let sum = 0;
    console.log(arguments);
    for(let i = 0; i < arguments.length; i++) {
        if (typeof arguments[i] === 'number') {
            sum += arguments[i];
        }
        else {
            console.log(`invalid argument[${i}]: ${arguments[i]}`)
            return 0;
        }
    }
    return sum;
};

console.log(`addExpr: ${addExpr(1,2,3,4,5,6,7)}`);

