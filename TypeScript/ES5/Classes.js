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





http://localhost:6677/auth-callback?code=q98p5WvhBA5CduLTfD68OysdtOaPnBed1jzg_TnzKiuZk5VQExYLgry8SN5ilndDno4B9UjPSyLFaTd95VO43CzZt22QSbP-jERhE-4su0zDHDGwcAvOVNoi9hi0U5yHemmZ2BMSp1MNfx1XAyyhQN_MZuB1G1VWC04PIql80uyBJ1xYeKby1nDeUWyuztFUmjnCnN42T4xhLJ_hMQvCp3p_ypHnEx23A7hd4zq40C2JsqXjjfyoKQ6vFnlgEqL-sjTJ6z6EUGdTBktOu619Fyn4fufuHSaEHTfERqgcPG3CeDCw8zrTuqhbD7TG92wH9XsfEnBftcRfBcbC6encyqz40Oo0pdNSBPOwvBjfXf6hu7voc372eKuR89alltDY_woZmAXV6XS4j5abps9-_WZnImmR3Ohdv6jQlHi0mVftEBVqnG1Cg8CGbV1bpnnnuVGPlFqHllivT-5J2Jmt11and2Z84Zi2CGS3N-uhz8vsjhDTDztQNBLttrbQBHg3





















