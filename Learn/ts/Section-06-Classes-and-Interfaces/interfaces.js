"use strict";
class AuthenticatableUser {
    email;
    password;
    role;
    constructor(email, password, role) {
        this.email = email;
        this.password = password;
        this.role = role;
    }
    login() {
        console.log(`${this.email} login`);
    }
    logout() {
        console.log(`${this.email} logout`);
    }
}
const user = {
    email: "test@example.com",
    password: "myStrongPassword",
    role: "tester",
    login() {
        console.log(`${this.email} login`);
    },
    logout() {
        console.log(`${this.email} logout`);
    }
};
console.log(user);
user.login();
user.logout();
const user3 = new AuthenticatableUser("alae@topoease.com", "myStrongPass", "developer");
console.log();
function authenticateUser(user) {
    user.login();
    console.log(`User role: ${user.role}`);
    user.logout();
}
authenticateUser(user3);
