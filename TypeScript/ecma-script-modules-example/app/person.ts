
console.log("Person Module started");

export default abstract class Person{
    constructor(public firstName:string,public lastName:string,public city:string){
        console.log('Perons class Constructor Executed!');
    }
    getPersonInfO():string{
        return `Person ${this.firstName} ${this.lastName} ${this.city}`;
    }
}

console.log("Person Module Ended");



























