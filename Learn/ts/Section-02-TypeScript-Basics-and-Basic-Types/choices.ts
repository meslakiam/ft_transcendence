// enum Role {
//     Admin,
//     Editor,
//     Guest,
// }

// let userRole: Role = Role.Admin;

type Role = "Admin" | "Editor" | "Guest" | "reader";
type User = {
    name: string;
    age: number;
    role: Role;
    permissions: string[];
}

let userRole: Role;

userRole = "Guest";

console.log(userRole);


let range: [1 | -1, 1 | -1] = [1, -1];

console.log(range);

function access(role: Role) {

}