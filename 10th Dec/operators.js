const arr=[1,2,3,4,5,6,7,8];

for(var i of arr){
    if(i%2==0) console.log(i + " is even");
    else console.log(i + " is odd");
}