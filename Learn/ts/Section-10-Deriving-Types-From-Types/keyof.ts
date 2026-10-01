type User = { name: string; age: string; }

type UserKey = keyof User;

let validKey: UserKey;

validKey = "name";
validKey = "age";
// validKey = "12312";


function getProp<T extends object, U extends keyof T>(obj: T, key: U) {
    const val = obj[key];

    if (val === undefined || val === null) {
        throw new Error("Error: undefined or null value.");
    }

    return val;
}

const user2 = {userName: "azzaoui2", age: 30}; 


const val = getProp(user2, "userName");


console.log(val);

