"use strict";
let firstName = "alae";
function getFullName(person) {
    if ("firstName" in person && "lastName" in person) {
        return `${person.firstName} ${person.lastName}`;
    }
    return undefined;
}
const fullName1 = getFullName({ firstName: "alae" });
const fullName2 = getFullName({ firstName: "alae", lastName: "azzaoui" });
console.log(fullName1);
console.log(fullName2);
