import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-policy-details',
  imports: [],
  templateUrl: './policy-details.html',
  styleUrl: './policy-details.css'
})
export class PolicyDetails {

  route = inject(ActivatedRoute);

  policyId = this.route.snapshot.paramMap.get('id');

}