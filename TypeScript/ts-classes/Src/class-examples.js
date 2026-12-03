"use strict";
// class Person{
//     // firstName!: string;   // ! Tells TypeScript that this property will be initialized in runtime, not in the constructor. This is called definite assignment assertion.
//     firstName: string;
//     lastName: string;
//     city: string;
//     getPersonInfo():string{
//         return `First Name: ${this.firstName}, Last Name: ${this.lastName}, City: ${this.city}`;    
//     }
// }
// const person:Person =new Person();
// person.firstName = "Sahil";
// person.lastName = "Bhandari";
// person.city = "Pune";   
// console.log(person.getPersonInfo());
// console.log(typeof(Person));  // Returns 'function' because classes in TypeScript are syntactic sugar over JavaScript's prototype-based inheritance and are implemented as functions in the underlying JavaScript code.
// class Person1{
//     constructor(firstName?: string, lastName?: string, city?: string){
//         this.firstName = firstName;
//         this.lastName = lastName;
//         this.city = city;
//     }
//     firstName: string | undefined;
//     lastName: string | undefined;
//     city: string | undefined;
//     getPersonInfo():string{
//         return `First Name: ${this.firstName}, Last Name: ${this.lastName}, City: ${this.city}`;    
//     }
// }
// const person1:Person1 = new Person1("Sahil", "Bhandari", "Pune");
// // person1.firstName = "Sahil";
// // person1.lastName = "Bhandari";
// // person1.city = "Pune";
// console.log(person1.getPersonInfo());
// //'Constructor properties syntax' allows you to declare and initialize class properties directly in the constructor parameters.
// class Person2{
//     constructor(public firstName?: string, public lastName?: string, public city?: string){
//     }
//     private _address:string ;
//     get address():string{
//         return this._address;
//     }
//     set address(value:string){
//         this._address=value;
//     }
//     getPersonInfo():string{
//         return `First Name: ${this.firstName}, Last Name: ${this.lastName}, City: ${this.city}`;    
//     }
// }
// const person2:Person2 = new Person2("Sahil", "Bhandari", "Pune");
// person2.address = "Pune, Maharashtra, India";
// console.log(person2.address);
// console.log(person2.getPersonInfo());
// abstract class Person3{
//     constructor(public firstName?: string, public lastName?: string, public city?: string){
//     }
//     private _address:string ;
//     get address():string{
//         return this._address;
//     }
//     set address(value:string){
//         this._address=value;
//     }
//     getPersonInfo():string{
//         return `First Name: ${this.firstName}, Last Name: ${this.lastName}, City: ${this.city}`;    
//     }
//     abstract changeAddress(oldAddress:string, newAddress:string):boolean;  // Abstract method that must be implemented by any non-abstract subclass.
// }
// class Customer extends Person3{
//     changeAddress(oldAddress: string, newAddress: string): boolean {
//         throw new Error("Method not implemented.");
//     }
//     customerId: number;
// }
// const customer:Customer = new Customer("Sahil", "Bhandari", "Pune");
// customer.customerId = 1;
// customer.address = "Pune, Maharashtra, India";
// console.log(customer.address);
// customer.changeAddress("Pune, Maharashtra, India", "Mumbai, Maharashtra, India");
// console.log(customer.address);
// console.log(customer.getPersonInfo());
class Counter {
    static Count = 1;
    static incrementCount() {
        return this.Count++;
    }
}
console.log(Counter.incrementCount());
console.log(Counter.incrementCount());
const counter = new Counter();
class Parent {
}
class Child extends Parent {
}
class GrandChild extends Child {
}
//# sourceMappingURL=class-examples.js.map