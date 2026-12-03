
const Offices:string []=["Bangalore","Pune","Mumbai","Delhi"];

for(let i=0;i<Offices.length;i++){
    if(Offices[i]==="Pune"){
        break;
    }
    console.log(`Bajaj offices are located in ${Offices[i]}`);
}

Offices.forEach(function(office){ //forEach is a method of array which takes a callback function as an argument and executes the callback function for each element of the array.
    if(office==="Pune")return; //we cannot break the forEach loop, so we use return to skip the current iteration and move to the next iteration which does not terminate the loop, it just skips the current iteration and moves to the next iteration.
    console.log(`Bajaj offices are located in ${office}`);
});

for(const office of Offices){ //for of loop is used to iterate over the elements of an array. It is similar to forEach method but it is more readable and less verbose.
    if(office==="Pune")break; //we can break the for of loop, so we use break to terminate the loop when the condition is met.
    console.log(`Bajaj offices are located in ${office}`);
}


console.log("for-of loop internal implementation");
let item = Offices[Symbol.iterator](); //Symbol.iterator is a method of array which returns an iterator object which has a next() method which returns the next element of the array.
console.log(item.next()); //{ value: 'Bangalore', done: false } //value is the current element of the array and done is a boolean which indicates whether the iteration is complete or not.
console.log(item.next());
console.log(item.next());
console.log(item.next());
console.log(item.next()); //{ value: undefined, done: true } //value is undefined because the iteration is complete and there are no more elements in the array.














