"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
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
    return function (_) {
        console.log("RenderHTML Decorator");
        const el = document.getElementById(id);
        el && (el.innerHTML = html);
    };
}
let Person = class Person {
    constructor() {
        this.name = "alae";
        console.log("new person object created ...");
    }
};
Person = __decorate([
    RenderHTML("<h1>Hello world</h1><p>This is a test of decorator</p>", "app"),
    Logger("LOGGINE - Person")
], Person);
function Log(target, propertyName) {
    console.log("Property decorator!");
    console.log(target);
    console.log(propertyName);
}
class Product {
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
}
__decorate([
    Log
], Product.prototype, "_price", void 0);
//# sourceMappingURL=app.js.map