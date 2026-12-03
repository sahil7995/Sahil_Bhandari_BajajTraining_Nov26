//1.var variable are not block scoped
//2.variables and functions are hoisted
//3.Re-declaration of variables in the same scope is allowed

console.log("Hello, World!");

var Customer={
    customerId:1,
    contactName:"Sahil Bhandari",
    city:"Pune"
};

console.log("Customer id " + Customer.customerId + " with the name " + Customer.contactName + " is from city " + Customer.city);
console.log("Customer id %d with the name %s is from city %s", Customer.customerId, Customer.contactName, Customer.city);