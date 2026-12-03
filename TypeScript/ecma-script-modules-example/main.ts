
console.log("Main Module started");

import { square } from "./app/advance-math";
import basicMathMessage,{addition,subtraction,multiplication,division} from "./app/basic-maths"
import Customer from "./app/customer"

console.log(basicMathMessage());
console.log(`Addition - ${addition(100,200)}`)
console.log(`Subtraction - ${subtraction(500,200)}`)
console.log(`Multiplication - ${multiplication(10,450)}`)
console.log(`Division - ${division(1000,200)}`)
console.log(`Square - ${square(12)}`)

const c1=new Customer("Pravin","r.d","Pune");
console.log(c1.getPersonInfO());

console.log("Main Module Ended");



































