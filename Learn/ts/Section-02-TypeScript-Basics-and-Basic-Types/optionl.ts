function generateError(msg?: string) {
    console.log(msg);
    // throw new Error(msg);
}

generateError();


type User = {
    name: string;
    age: 30;
    role?: "admin" | "viewer" | "editor";
}

let input = null;

const didProvideInput = input ?? false;
console.log(didProvideInput);