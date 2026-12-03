
const ProductsInventory=[
    {
        productId:1,
        productName:"Samsung Galaxy",
        unitPrice:50000,
        quantity:10,
        companyName:"Samsung"
    },
    {
        productId:2,
        productName:"Apple iPhone",
        unitPrice:80000,
        quantity:5,
        companyName:"Apple"
    },
    {
        productId:3,
        productName:"Samsung Galaxy Note",
        unitPrice:40000,
        quantity:15,
        companyName:"Samsung"
    },
    {
        productId:4,
        productName:"Apple iPhone 12",
        unitPrice:90000,    
        quantity:8,
        companyName:"Apple"
    },
    {
        productId:5,
        productName:"OnePlus 9",
        unitPrice:60000,
        quantity:12,
        companyName:"OnePlus"
    }

];


function searchProducts(CompanyName:string):string[];
function searchProducts(stock:number):string[];
function searchProducts(param:string|number):string[]{
    const products=[...ProductsInventory];
    const result:string[]=[];
    if(typeof param==="number"){
        for(const product of products){
            if(product.quantity>=param){
                result.push(product.productName);
            }
        }
    } else {
        for(const product of products){
            if(product.companyName===param){
                result.push(product.productName);
            }
        }
    }
    return result;
}

searchProducts("Samsung").forEach(product=>console.log(product));
console.log("--------------------------------------------------");
searchProducts(10).forEach(product=>console.log(product));



































