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
    return function (_: Function) {
        console.log("RenderHTML Decorator")
        const el = document.getElementById(id);
        el && (el.innerHTML = html);
    }
}

@RenderHTML("<h1>Hello world</h1><p>This is a test of decorator</p>", "app")
@Logger("LOGGINE - Person")
class Person{
    name = "alae";
    constructor() {
        console.log("new person object created ...");
    }
}

// const p1 = new Person();
// console.log(p1);


//---

function Log(target: any, propertyName: string) {
    console.log("Property decorator!");
    console.log(target);
    console.log(propertyName);
}

class Product {
    @Log
    private _price: number;

    constructor(public title: string, price: number) {    
        this._price = price;
    }

    getPriceWithTax() {
        return this._price + this._price * 0.20;
    }

    get price() {
        return this._price;
    }
}