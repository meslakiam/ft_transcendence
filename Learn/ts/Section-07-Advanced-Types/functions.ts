

function getLength(val: any[]): number;
function getLength(val: string): string;
function getLength(val: string | any[]) {
    if (typeof val === "string") {
        const numOfWords = val.split(' ').length;
        return `you have ${numOfWords} words`;
    }
    return val.length;
}

const numberOfWords = getLength("does this work?");

console.log(numberOfWords);

const numItems = getLength(["sport", "cookies"]);

