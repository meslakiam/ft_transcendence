

function add(a: number, b: number) {
    return a + b;
}


function log(message: string) {
    console.log(message);
}

function logAndThrow(errMessage: string): never {
    console.error(errMessage);
    throw new Error("hello");
}

// logAndThrow("test")


function performJob(cb: (msg: string) => void) {
    //...
    cb("hello");
}

performJob(log);
// performJob(add);

type User = {
    name: string;
    age: number;
    greet: (msg: string) => void;
}

const user2: User = {
    name: "alae",
    age: 30,
    greet(msg) {
        console.log(`${msg} ${this.name}`);
    }
}

user2.greet("hello");



