"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
var __param = (this && this.__param) || function (paramIndex, decorator) {
    return function (target, key) { decorator(target, key, paramIndex); }
};
function Logger(loggingMessage) {
    console.log("Logger");
    return function (constructor) {
        console.log("Logger Decorator");
        console.log(loggingMessage);
        console.dir(constructor);
    };
}
function RenderHTML(html, id) {
    console.log("RenderHTML");
    return function (originalConstractor) {
        console.log("RenderHTML Decorator");
        const el = document.getElementById(id);
        el && el.insertAdjacentHTML("beforeend", html);
        return class extends originalConstractor {
            constructor(...args) {
                super(args);
                console.log("RenderHTML Decorator");
                const el2 = document.getElementById(id);
                if (args && args[0] && typeof args[0] === "string")
                    html = `<p>User: ${args[0]} created </p>`;
                el2 && el2.insertAdjacentHTML("beforeend", html);
            }
        };
    };
}
let Person = class Person {
    constructor(name) {
        this.name = name;
        console.log(`new person name: ${name} object created ...`);
        this.name = name;
    }
};
Person = __decorate([
    Logger("LOGGINE - Person"),
    RenderHTML("<h1>Hello world</h1><p>This is a test of decorator</p>", "app")
], Person);
const p1 = new Person("alae");
const p2 = new Person("alaeeddine");
const p3 = new Person("alaeeddine azzaoui");
console.log(p1);
function Log(target, propertyName) {
    console.log("Property decorator!");
    console.log(target);
    console.log(propertyName);
}
function Log2() {
    return function (target, name, descriptor) {
        console.log("Accessor Decorator!");
        console.log("Accessor Decorator!", target);
        console.log("Accessor Decorator!", target === Product.prototype);
        console.log("Accessor Decorator!", name);
        console.log("Accessor Decorator!", descriptor);
    };
}
function Log3() {
    return function (target, name, descriptor) {
        console.log("Log3", target);
        console.log("Log3", name);
        console.log("Log3", descriptor);
    };
}
function Log4() {
    return function (target, name, position) {
        console.log("log4:", target);
        console.log("log4:", name);
        console.log("log4:", position);
    };
}
let Product = class Product {
    constructor(title, price) {
        this.title = title;
        this._price = price;
    }
    getPriceWithTax() {
        return this._price + this._price * 0.20;
    }
    get price() {
        return this._price;
    }
};
__decorate([
    Log
], Product.prototype, "_price", void 0);
__decorate([
    Log3()
], Product.prototype, "getPriceWithTax", null);
__decorate([
    Log2()
], Product.prototype, "price", null);
Product = __decorate([
    __param(0, Log4())
], Product);
function Autobind(_, _2, descriptor) {
    const originalMethod = descriptor.value;
    return {
        configurable: true,
        enumerable: false,
        get() {
            return originalMethod.bind(this);
        },
    };
}
class Print {
    constructor(message) {
        this.message = message;
    }
    showMessage() {
    }
}
__decorate([
    Autobind
], Print.prototype, "showMessage", null);
const p = new Print("object 1 message");
const p02 = new Print("object 02 message");
const btn = document.querySelector("button");
if (!btn)
    throw new Error("button not found!!");
btn.addEventListener('click', p.showMessage);
function Required(target, propertyName) {
    console.log("Required:", target);
    console.log("Required:", propertyName);
}
function PositiveNumber() {
}
class Course {
    constructor(title, price) {
        this.title = title;
        this.price = price;
    }
}
__decorate([
    Required
], Course.prototype, "title", void 0);
let courses = [];
const elTitle = document.getElementById("title");
const elPrice = document.getElementById("price");
const form = document.querySelector("form");
form.addEventListener("submit", function (event) {
    event.preventDefault();
    const title = elTitle.value;
    const price = +elPrice.value;
    courses.push(new Course(title, price));
    console.log(courses);
});
//# sourceMappingURL=app.js.map