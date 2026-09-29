class UserAdvanced {
    constructor(private _firstname: string, private _lastname: string){}


    get firstName() {
        return this._firstname;
    }

    get lastName() {
        return this._lastname;
    }

    set firstName(firstname: string) {
        if (!/^[a-zA-Z]+$/g.test(firstname)) {
            throw new Error(`Firstname ${firstname} is invalid`);
        }
        this._firstname = firstname;
    }
}

const u1 = new UserAdvanced("alae", "azzaoui");

u1.firstName = "alaeeddine";
console.log(`Hello ${u1.firstName} ${u1.lastName}`);
