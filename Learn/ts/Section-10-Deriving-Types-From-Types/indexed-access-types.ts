// const appUser = {
//     name: "alae",
//     age: 30,
//     Permissions: [{id: "p1", title: "admin", description: "can do everything"}]
// }

// type AppUser = typeof appUser;


type AppUser = {
    name: string;
    age: number;
    permissions: {
        id: string;
        title: string;
        description: string;
    }[];
}


type Perms = AppUser["permissions"];
type Perm = Perms[number];

type Names = string[];
type Name = Names[number]