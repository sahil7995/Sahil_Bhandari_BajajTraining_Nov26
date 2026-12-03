
interface Physics {
    physicsMethod():string;
}

interface Chemistry {
    chemistryMethod():string;
}

interface Biology {
    biologyMethod():string;
}

interface ScienceDivisions extends Physics,Chemistry,Biology{

}
class Science implements Physics,Chemistry,Biology,ScienceDivisions{
    physicsMethod(): string {
        throw new Error("Method not implemented.");
    }
    chemistryMethod(): string {
        throw new Error("Method not implemented.");
    }
    biologyMethod(): string {
        throw new Error("Method not implemented.");
    }

}

const science:Science=new Science();
const physics:Physics=new Science();
const chemistry:Chemistry=new Science();
const biology:Biology=new Science();
const allDepts:ScienceDivisions=new Science();


interface Product{
    productId:number;
    productName:string;
    unitPrice:number;
    isBlackList?:boolean; //use ? if you dont want implementing class to write this field
}

class BajajProduct implements Product{
    productId: number;
    productName: string;
    unitPrice: number;    
}

function printProduct(product:Product):void{

}

const myProduct:Product={
    productId: 0,
    productName: "",
    unitPrice: 0
}
















