// ES5 Classes - function as a class
function Person(name, age) {
    this.name = name;
    this.age = age;
    this.getDetails = function() {
        return this.name + " is " + this.age + " years old";
    }

}
var person1 = new Person("Sahil", 25);
console.log(person1.getDetails());


//syntactically sugar coated class in ES6 meaning it is just a syntax, under the hood it is still a function
class Employee {
    constructor(fName, lName, city) {
        this.firstName = fName;
        this.lastName = lName;
        this.city = city;
    }
    #_socialId;
    firstName;
    lastName;
    city;
    getPersonDetails(){
        return `${this.firstName} ${this.lastName} is from ${this.city}`;
    }
}

var employee1 = new Employee("Sahil", "Bhandari", "Pune");
console.log(employee1.getPersonDetails());



























