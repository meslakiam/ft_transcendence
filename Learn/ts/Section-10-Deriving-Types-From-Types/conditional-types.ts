type StringArray = string[];
// type ElementType<T extends any[]> = T[number];

// type Example1 = ElementType<StringArray>;


type GetElementType<T> = T extends any[] ? T[number] : T;

type Example1 = GetElementType<StringArray>;

let firstName = "alae";


type Example2 = typeof firstName;


function getFullName<T extends object>(person: T) {
    if ("firstName" in person && "lastName" in person)
        return `${person.firstName} ${person.lastName}`;
}

