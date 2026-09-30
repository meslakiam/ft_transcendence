"use strict";
const fileSource = {
    type: "file",
    path: 'some/path/to/file.csv',
};
const dbSource = {
    type: "db",
    connectionUrl: 'some-connection-url',
};
function isFile(source) {
    return source.type === "file";
}
function loadData(source) {
    if (isFile(source)) {
        console.log(`open path ${source.path}`);
        return;
    }
    console.log(`connect to database ${source.connectionUrl}`);
}
loadData(fileSource);
console.log();
loadData(dbSource);
class User {
    name;
    constructor(name) {
        this.name = name;
    }
    join() {
        // ...
    }
}
class Admin {
    constructor(permissions) { }
    scan() {
        // ...
    }
}
const user = new User('Max');
const admin = new Admin(['ban', 'restore']);
function init(entity) {
    if (entity instanceof User) {
        entity.join();
        return;
    }
    entity.scan();
}
