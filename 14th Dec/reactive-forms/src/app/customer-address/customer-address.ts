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
  selector: 'app-customer-address',
  imports: [ReactiveFormsModule, JsonPipe],
  templateUrl: './customer-address.html',
  styleUrl: './customer-address.css',
})
export class CustomerAddress {
  customerForm = new FormGroup({
    name: new FormControl('',Validators.required),

    number: new FormControl('',
      [Validators.required,Validators.minLength(10)

      ]),
    addresses:new FormArray([
      new FormControl('',Validators.required)
    ])
  });

  get addresses(){
    return this.customerForm.controls.addresses;
  }

  addAddress(){
    if (this.addresses.length < 5) {
    this.addresses.push(
      new FormControl('',Validators.required)
    )
  }
  }
  removeAddress(index:number){
    this.addresses.removeAt(index);
  }
   submitForm() {
    if (this.customerForm.valid) {
      console.log(this.customerForm.value);
    }
  }

}
