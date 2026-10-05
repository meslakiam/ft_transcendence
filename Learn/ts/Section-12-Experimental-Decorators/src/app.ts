// Code goes here!
function Logger(loggingMessage: string) {
    console.log("Logger");
    return function (constructor: Function) {
        console.log("Logger Decorator")
        console.log(loggingMessage);
        console.dir(constructor);
    }
}

function RenderHTML(html: string, id: string) {
    console.log("RenderHTML")
    return function<T extends new (...agrs: any[]) => any> (originalConstractor: T) {
        console.log("RenderHTML Decorator")
        const el = document.getElementById(id);
        el && el.insertAdjacentHTML("beforeend", html)

        return class extends originalConstractor {
            constructor(...args: any[]) {
                super(args);
                console.log("RenderHTML Decorator")
                const el2 = document.getElementById(id);
                if (args && args[0] && typeof args[0] === "string")
                    html = `<p>User: ${args[0]} created </p>`;
                el2 && el2.insertAdjacentHTML("beforeend", html)
            }
        }
    }
}

@Logger("LOGGINE - Person")
@RenderHTML("<h1>Hello world</h1><p>This is a test of decorator</p>", "app")
class Person {
    constructor(public name: string) {
        console.log(`new person name: ${name} object created ...`);
        this.name = name;
    }
}

const p1 = new Person("alae");
const p2 = new Person("alaeeddine");
const p3 = new Person("alaeeddine azzaoui");


console.log(p1);


//---

function Log(target: any, propertyName: string) {
    console.log("Property decorator!");
    console.log(target);
    console.log(propertyName);
}

function Log2<T>() {
    return function (target: any, name: string, descriptor: TypedPropertyDescriptor<T>) {
        console.log("Accessor Decorator!");
        
        console.log("Accessor Decorator!", target);
        console.log("Accessor Decorator!", target === Product.prototype);
        console.log("Accessor Decorator!", name);
        console.log("Accessor Decorator!", descriptor);
    }
}

function Log3<T>() {
    return function(target: any, name: string, descriptor: TypedPropertyDescriptor<T>) {
        console.log("Log3", target);
        console.log("Log3", name);
        console.log("Log3", descriptor);
    }
}

function Log4<T>() {
    return function(target: any, name: undefined, position: T) {
        console.log("log4:", target);
        console.log("log4:", name);
        console.log("log4:", position);

    }
}

class Product {
    @Log
    private _price: number;

    constructor(@Log4() public title: string, price: number) {    
        this._price = price;
    }

    @Log3()
    getPriceWithTax() {
        return this._price + this._price * 0.20;
    }

    @Log2()
    get price() {
        return this._price;
    }
}

//---

function Autobind(_: any, _2: string, descriptor: PropertyDescriptor) {
  const originalMethod = descriptor.value;
  return {
    configurable: true,
    enumerable: false,
    get() {
      return originalMethod.bind(this);   // `this` = the object the method is read from
    },
  } as PropertyDescriptor;
}


class Print {
    constructor(public message: string) {

    }

    @Autobind
    showMessage() {
        // console.log(this.message);
    }
}



const p = new Print("object 1 message");
const p02 = new Print("object 02 message");


const btn = document.querySelector("button");
if (!btn)
    throw new Error("button not found!!");

btn.addEventListener('click', p.showMessage);


//---

function Required(target: any, propertyName: string) {
    console.log("Required:", target);
    console.log("Required:", propertyName);
}

function PositiveNumber() {

}

class Course {
    @Required
    title: string;
    
    // @PositiveNumber
    price: number;

    constructor(title: string, price: number) {
        this.title = title;
        this.price = price
    }
}


let courses: Course[] = [];
const elTitle = document.getElementById("title")! as HTMLInputElement;
const elPrice = document.getElementById("price")! as HTMLInputElement;
const form = document.querySelector("form")!;

form.addEventListener("submit", function(event) {
    event.preventDefault();

    const title = elTitle.value;
    const price = +elPrice.value;

    courses.push(new Course(title, price));
    console.log(courses);
})



