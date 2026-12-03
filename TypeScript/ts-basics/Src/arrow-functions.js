"use strict";
var Employee = {
    name: "Manish",
    age: 30,
    department: "IT",
    city: "Pune",
    getEmployeeDetails: function () {
        setTimeout(() => {
            console.log(this.name + " " + this.age + " " + this.department + " " + this.city);
        }, 2000);
    }
};
Employee.getEmployeeDetails();
const logger = () => console.log("this is a logger function");
logger();
const square = (num) => num * num;
console.log(square(5));
const bajajPuneSalesNetProfit = (cogs, expense, actualSales, gstPercent) => {
    const gstAmount = (actualSales * gstPercent) / 100;
    return actualSales - (cogs + expense + gstAmount);
};
console.log(`Bajaj Pune sales net profit is: ${bajajPuneSalesNetProfit(12000, 13000, 150000, 18)}`);
//# sourceMappingURL=arrow-functions.js.map