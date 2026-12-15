import { Component } from '@angular/core';
import { JsonPipe } from '@angular/common';

import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  selector: 'app-emp-experience',
  imports: [ReactiveFormsModule, JsonPipe],
  templateUrl: './emp-experience.html',
  styleUrl: './emp-experience.css'
})
export class EmpExperience {

  employeeForm = new FormGroup({

    name: new FormControl('', Validators.required),

    email: new FormControl('',[
      Validators.required,
      Validators.email]),

    experience: new FormArray([
      this.createExp()
    ])

  });

  createExp(){
    return new FormGroup({
      cname: new FormControl('',Validators.required),
      designation:new FormControl('',Validators.required),
      yoe:new FormControl(0,Validators.required),
      prev_sal:new FormControl(0,[
        Validators.required,
        Validators.min(0)
      ])
    })
  }
  get experience() {
    return this.employeeForm.controls.experience;
  }

  addExp() {
    this.experience.push(
      this.createExp()
    );
  }

  removeExp(index: number) {
    this.experience.removeAt(index);
  }

  get totalExperience(){
    let total=0;
    for(let e of this.experience.controls){
      let years=e.controls.yoe.value ?? 0;
      total+=years;
    }
    return total;
  }
  get totalCompanies(){
    let count_comp=0;
    for(let e of this.experience.controls){
      count_comp+=1;
    }
    return count_comp;
  }
  submitForm() {
    if (this.employeeForm.valid) {
      console.log(this.employeeForm.value);
    }
  }

}