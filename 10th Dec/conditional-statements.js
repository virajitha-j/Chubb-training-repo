let experience=18;

if(experience>=15){
    console.log("senior architect");
}
else if(experience>=8){
    console.log("Technical lead");
}
else if(experience>=3){
    console.log("Software Engineer");
}
else{
    console.log("Junior Developer");
}

// execution cycle - 1 
//compiler directly goes to the case instead of checking every condition
//performance improves
let department="IT";
switch(department){
    case "IT":
        console.log("Information Technology")
        break;

    case "HR":
        console.log("Human Resources")
        break;
    
    case "Finance":
        console.log("Finance Department")
        break;

    default:
        console.log("Invalid Department")

}