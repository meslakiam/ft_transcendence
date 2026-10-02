type clsType = typeof Person;

function logger<T extends new (...args: any[]) => any >(target: T, ctx: ClassDecoratorContext) {
    console.log("\nclass logger decorator");
    console.log(target);
    console.log(ctx);
    return class extends target {
        constructor(...args: any[]) {
            super(args);
            console.log("\nclass constructor called");
            console.log(this);
        }
    }   
}

function autobind(target: (...args: any[]) => any, ctx: ClassMethodDecoratorContext) {
    console.log("\nMethod decorator")
    console.log("this is target:", target);
    console.log("this is ctx:", ctx);

    ctx.addInitializer(function(this: any) {
        this[ctx.name] = this[ctx.name].bind(this);
    });

    return function(this: any) {
        console.log("Executing original function");
        target.call(this);
        
    }
}

function replacer(initVal: any) {   
    return function fieldLogger(target: undefined, ctx: ClassFieldDecoratorContext) {
        console.log("\nfield Logger decorator");
        console.log(target);
        console.log(ctx);
        
        return (initValue: any) => {
            console.log(`the value is: ${initValue}`);
            return initVal;
        }
    }
}

@logger
class Person {
    @replacer("'some one else'")
    name = "alae";

    @autobind
    greet() {
        console.log(`Hi, I am ${this.name}`);
    }
}

const p = new Person();
console.log(p);
p.greet();

console.log();
const p2 = new Person();

console.log();
const greet = p.greet;
greet();