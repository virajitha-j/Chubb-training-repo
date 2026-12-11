import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

/*@Component({
  selector: 'app-employee',
  imports: [],
  templateUrl: './employee.html',
  styleUrl: './employee.css',
})
export class Employee {
  employeeId = 101;
  employeeName = 'Rahul Sharma';
  designation = 'Software Architect';
  experience = 18;
  salary = 85000;
  department = 'IT';

  isDisabled = true;
  website = 'https://angular.dev';
}

//Event binding
//checkbox checked 

//radio button selected 

//text box - onchange, onBlur

@Component({
  imports:[],
  selector:'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})

export class Employee{
  salary=75000

  increaseSalary(){
    this.salary = this.salary+5000;
  }
  decreaseSalary(){
    this.salary = this.salary-5000;
  }
  resetSalary(){
    this.salary = 75000;
  }

}*/

// one way data binding - interpolation

//two way data binding - ng model

@Component({
  imports:[FormsModule],
  selector:'app-employee',
  styleUrl:'./employee.css',
  templateUrl:'./employee.html',
})

export class Employee{
  employeeId=101;
  employeeName='Rahul sharma';
  designation='Software Aechitect';
  experience=18;
  salary=85000;
  department='IT';
  updateEmployeeDetails(){
    console.log('Employee details updated successfully')
  }
}