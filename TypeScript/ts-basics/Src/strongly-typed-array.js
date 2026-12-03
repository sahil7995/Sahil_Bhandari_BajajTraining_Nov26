"use strict";
const ids1 = [1, 2, 3, 4, 5];
const ids = [1, 2, 3, 4, 5, "Hello World"]; //ids can be of type number or string
ids1.push(6); // Valid as we are not changing the reference of the array, we are just adding a new element to it.
console.log(ids1);
ids1[0] = 10; //Valid as we are not changing the reference of the array, we are just changing the value of an existing element.
//# sourceMappingURL=strongly-typed-array.js.map