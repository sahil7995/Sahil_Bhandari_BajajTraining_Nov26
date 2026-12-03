"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
console.log("Person Module started");
class Person {
    firstName;
    lastName;
    city;
    constructor(firstName, lastName, city) {
        this.firstName = firstName;
        this.lastName = lastName;
        this.city = city;
        console.log('Perons class Constructor Executed!');
    }
    getPersonInfO() {
        return `Person ${this.firstName} ${this.lastName} ${this.city}`;
    }
}
exports.default = Person;
console.log("Person Module Ended");
//# sourceMappingURL=person.js.map