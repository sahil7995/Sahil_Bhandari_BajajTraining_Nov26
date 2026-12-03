"use strict";
var FoodMenu;
(function (FoodMenu) {
    FoodMenu[FoodMenu["INDIAN"] = 1] = "INDIAN";
    FoodMenu[FoodMenu["ITALIAN"] = 2] = "ITALIAN";
    FoodMenu[FoodMenu["AMERICAN"] = 3] = "AMERICAN";
    FoodMenu[FoodMenu["JAPANESE"] = 4] = "JAPANESE";
})(FoodMenu || (FoodMenu = {}));
let CustomerFoodChoice = 3;
switch (+CustomerFoodChoice) { //+CustomerFoodChoice is used to convert the enum value to number, as enum values are of type number by default.
    case 1:
        console.log("You have selected Indian Food");
        break;
    case 2:
        console.log("You have selected Italian Food");
        break;
    case 3:
        console.log("You have selected American Food");
        break;
    case 4:
        console.log("You have selected Japanese Food");
        break;
    default:
        console.log("Invalid Choice of food");
        break;
}
//# sourceMappingURL=menu-enum.js.map