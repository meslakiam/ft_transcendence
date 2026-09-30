interface Authenticatable {
    email: string;
    password: string;

    login(): void;
    logout(): void; 
}

//extend the interface
interface Authenticatable {
    role: string;
}

class AuthenticatableUser implements Authenticatable {
    constructor(public email: string, public password: string, public role: string) {}

    login() {
        console.log(`${this.email} login`);
    }

    logout() {
        console.log(`${this.email} logout`);
    }
}

interface AuthenticatableAdmin extends Authenticatable {
    role: "admin" | "superAdmin"
}

const user: Authenticatable = {
    email: "test@example.com",
    password: "myStrongPassword",
    role: "tester",
    login() {
        console.log(`${this.email} login`);
    },
    logout() {
        console.log(`${this.email} logout`);
    }
}


console.log(user);
user.login();
user.logout();


const user3 = new AuthenticatableUser("alae@topoease.com", "myStrongPass", "developer");


console.log();
function authenticateUser(user: Authenticatable) {
    user.login();
    console.log(`User role: ${user.role}`);
    user.logout();
}

authenticateUser(user3);