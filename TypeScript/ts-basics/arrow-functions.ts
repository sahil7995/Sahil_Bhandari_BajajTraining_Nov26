
var Employee={
    name:"Manish",
    age:30,
    department:"IT",
    city:"Pune",
    getEmployeeDetails: function(){
       setTimeout(()=>{ //arrow function does not have its own this, it takes the this value from the enclosing context, which is the Employee object in this case. So, we can access the properties of the Employee object using this keyword inside the arrow function.
             console.log(this.name+" "+this.age+" "+this.department+" "+this.city);
        },2000);
        }
    }
Employee.getEmployeeDetails();



const logger=()=> console.log("this is a logger function");
logger();

const square=(num:number): number => num*num;
console.log(square(5));

const bajajPuneSalesNetProfit=(cogs:number,expense:number,actualSales:number,gstPercent:number):number=>{
    const gstAmount=(actualSales*gstPercent)/100;
    return actualSales-(cogs+expense+gstAmount);
}
console.log(`Bajaj Pune sales net profit is: ${bajajPuneSalesNetProfit(12000,13000,150000,18)}`);





















