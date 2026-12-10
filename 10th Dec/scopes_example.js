//global scope
let companyName="Tech Solutions";

function displayCompany(){
    console.log(companyName);
}

displayCompany();

console.log(companyName);

//function scope
function displayEmployee(){
    let employeeName="Anton"
    console.log(employeeName);
}

displayEmployee();

// console.log(employeeName); //reference error

//block scope
if(true){
    let salary=65000;
    const bonus=10000;

    console.log(salary);
    console.log(bonus);
}

//console.log(salary); //reference error