
function addition(a: number, b: number): number {
    return a + b;
}
// function addition(a: number, b: number,c: number): number {  // function overloading is not supported in TypeScript, so we cannot have two functions with the same name and different parameters. We can achieve function overloading using optional parameters or default parameters.
//     return a + b+c;
// }

// console.log(addition()); //Error: Expected 2-3 arguments, but got 0. // function parameters are compulsory in TypeScript, so we cannot call the function without passing the required parameters.




// function salesNetProfit(cogs: number, expense: number, actualSales: number,gstPercent: number  ): number { 
    
//     let gstAmount = (actualSales * gstPercent) / 100;
//     return actualSales - (cogs + expense + gstAmount);
// }
// console.log(`Bajaj sales net profit is: ${salesNetProfit(12000, 13000, 150000, 18)}`); 

// function salesNetProfit(cogs: number, expense: number, actualSales: number,gstPercent: number=0  ): number {   //default parameter gstPercent is set to 0, so if we don't pass any value for gstPercent, it will be considered as 0.
    
//     let gstAmount = (actualSales * gstPercent) / 100;
//     return actualSales - (cogs + expense + gstAmount);
// }
// console.log(`Bajaj sales net profit is: ${salesNetProfit(12000, 13000, 150000)}`); //if default paramter is at the last of the parameter list, you can leave it while calling the function



// function salesNetProfit(cogs: number, expense: number=13000, actualSales: number,gstPercent: number=0  ): number {   
    
//     let gstAmount = (actualSales * gstPercent) / 100;
//     return actualSales - (cogs + expense + gstAmount);
// }
// console.log(`Bajaj sales net profit is: ${salesNetProfit(12000, undefined, 150000)}`);  //if default paramter is at the middle of the parameter list, you have to pass undefined for that parameter while calling the function, so that it will be considered as default value.

function salesNetProfit(cogs: number, expense: number, actualSales: number,gstPercent?: number  ): number {   //optional parameter must be at the end of the parameter list, so that we can leave it while calling the function. 
    
    gstPercent = gstPercent ?? 0; //if gstPercent is undefined, it will be considered as 0. as a parameter cannot be both optional and default, so we have to use nullish coalescing operator to set the default value for gstPercent.
    let gstAmount = (actualSales * gstPercent) / 100;
    return actualSales - (cogs + expense + gstAmount);
}





//REST Parameter - Packs the comma separated values into an array. It is used when we don't know 
// the number of parameters that will be passed to the function. There can only be one rest 
// parameter in a function definition, and it must be the last parameter in the parameter list, 
// so that it can pack all the remaining parameters into an array.

function printBajajOffices(country: string, ...cities: string[]): void { //rest parameter offices is of type string array, so it can take any number of string parameters.
    console.log(`In country ${country}`);
    for(const city of cities){
        console.log(`Bajaj offices are located in ${city}`);
    }

}
printBajajOffices("India", "Bangalore", "Pune", "Mumbai", "Delhi"); //we can pass any number of string parameters to the function, and it will pack them into an array and pass it to the function.


function printBajajOffices1(country: string, ...cities: string[]): void { //rest parameter offices is of type string array, so it can take any number of string parameters.
    console.log(`In country ${country}`);
    for(const city of cities){
        console.log(`Bajaj offices are located in ${city}`);
    }

}
const offices=["Bangalore", "Pune", "Mumbai", "Delhi"];
printBajajOffices1("India", ...offices); // SPREAD Operator - unpacks the array into comma separated values. It can be used in function calls, array literals, and object literals. 

//spread operator with objects
const PizzaOrder={
    orderId: 12345,
    orderDate: new Date(),
    orderStatus: "Order placed"
};
const PizzaInOven={
    ...PizzaOrder,
    orderStatus: "In Oven"
};
const PizzaOutForDelivery={
    ...PizzaInOven,
    orderStatus: "Out for Delivery" 
};
console.log(PizzaOrder);
console.log(PizzaInOven);
console.log(PizzaOutForDelivery);


















