
enum FoodMenu{
    INDIAN=1,
    ITALIAN,
    AMERICAN,
    JAPANESE
}

let CustomerFoodChoice:FoodMenu=3;

switch(+CustomerFoodChoice){ //+CustomerFoodChoice is used to convert the enum value to number, as enum values are of type number by default.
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






















