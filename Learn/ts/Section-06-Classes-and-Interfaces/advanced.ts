class UserAdvanced {
    constructor(protected _firstname: string, private _lastname: string){}


    get firstName() {
        return this._firstname;
    }

    get lastName() {
        return this._lastname;
    }

    set firstName(firstname: string) {
        if (!/^[a-zA-Z]+$/g.test(firstname)) {
            throw new Error(`Invalid firstname: "${firstname}"`);
        }
        this._firstname = firstname;
    }

    static greet() {
        console.log("Hello!");
    }
}
const u1 = new UserAdvanced("alae", "azzaoui");
console.log(`before change:\nHello ${u1.firstName} ${u1.lastName}`);


try {
    console.log(`\ntry to change:`);
    u1.firstName = "alaeeddine1";
    console.log(`Hello ${u1.firstName} ${u1.lastName}`);
} catch(ex) {
    console.log(`${ex}`)
}

console.log();

UserAdvanced.greet();


class Employee extends UserAdvanced {
    constructor(_firstname: string, _lastname: string, private _jobTitle: string) {
        super(_firstname, _lastname);
    }

    set jobTitle(jobTitle: string) {
        this._jobTitle = jobTitle;
    }

    get jobTitle() {
        return this._jobTitle;
    }

    work() {
        console.log(`${this._firstname} is working`);
    }
}

const e1 = new Employee("alae", "azzaoui", "dev");

console.log(e1);

abstract class UIElement {
    constructor(public indentifier: string) {}

    clone(targetLocation: string) {
        // logic to duplicate the UI element
    }
}

// const test = new UIElement("test"); // cannot create an instance of a abstract class

class SideDrawerElement extends UIElement {
    constructor(indentifier: string) {
        super(indentifier);
    }
}

const el = new SideDrawerElement("side 1");