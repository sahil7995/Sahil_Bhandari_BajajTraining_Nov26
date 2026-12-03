"use strict";
//Type inference - TypeScript automatically chooses the type of a variable based on its initial value and retains that type throughout its lifetime.
let x = 100;
// x="Hello World"; //TypeScript will throw an error here because x is inferred to be of type number, and we are trying to assign a string to it.
let y;
y = 100; //y is inferred to be of type number
console.log(y);
y = "Hello World"; //y is now inferred to be of type string   //here let will perform as var
console.log(y);
//Type annotation - TypeScript allows us to explicitly specify the type of a variable using type annotations. This can be useful when we want to ensure that a variable always has a specific type, regardless of its initial value.
let z;
let p; //p can be of type number or string
p = 100;
p = "Hello World";
function add(a, b) {
    return a + b;
}
//# sourceMappingURL=Type-inference-type-annotations.js.map