// function add(a,b,c){
//     if(!a ){
//          a=0;
//     }
//     if(!b){
//          b=0;
//     }
//     if(!c){
//          c=0;
//     }
//     return a+b+c;
// }
// console.log(add(1,2,3));
// console.log(add(1,2));
// console.log(add(1));

function add1(){
    if(arguments.length==1) return arguments[0];
    if(arguments.length==2) return arguments[0]+arguments[1];
    if(arguments.length==3) return arguments[0]+arguments[1]+arguments[2];
}
console.log(add1(1,2,3));
console.log(add1(1,2));
console.log(add1(1));



var Employee={
    name:"Manish",
    age:30,
    department:"IT",
    city:"Pune",
    getEmployeeDetails: function(){
         var employee = this; //this alaising, here this refers to Employee object
       setTimeout(function(){
             console.log(employee.name+" "+employee.age+" "+employee.department+" "+employee.city);
        },2000);
        }
    }
Employee.getEmployeeDetails();





