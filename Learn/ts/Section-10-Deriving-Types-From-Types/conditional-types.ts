type StringArray = string[];
// type ElementType<T extends any[]> = T[number];

// type Example1 = ElementType<StringArray>;


type GetElementType<T> = T extends any[] ? T[number] : T;

type Example1 = GetElementType<StringArray>;

let firstName = "alae";


type Example2 = typeof firstName;

type FullNamePerson = {firstName: string, lastName: string};
type FullNameOrNothing<T> = T extends FullNamePerson ? string : undefined;

function getFullName<T extends object>(person: T): FullNameOrNothing<T>  {
    if ("firstName" in person && "lastName" in person) {
        return `${person.firstName} ${person.lastName}` as FullNameOrNothing<T>;
    }
    return undefined as FullNameOrNothing<T>;
}

const fullName1 = getFullName({firstName: "alae"});
const fullName2 = getFullName({firstName: "alae", lastName: "azzaoui"});

console.log(fullName1);
console.log(fullName2);
