"use strict";
function getLength(val) {
    if (typeof val === "string") {
        const numOfWords = val.split(' ').length;
        return `you have ${numOfWords} words`;
    }
    return val.length;
}
const numberOfWords = getLength("does this work?");
console.log(numberOfWords);
const numItems = getLength(["sport", "cookies"]);
