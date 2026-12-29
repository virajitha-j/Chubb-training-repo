import { Component, OnInit ,signal} from '@angular/core';
import { Employee } from '../models/employee';
import { EmployeeService } from '../employee.service';


@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [],
  templateUrl: './employees.html',
  styleUrl: './employees.css'
})
export class Employees implements OnInit {

  employees = signal<Employee[]>([]);

  constructor(private employeeService: EmployeeService) {}

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    this.employeeService.getEmployees().subscribe({
      next: (data) => {
        console.log('Employees received:', data);
        this.employees.set(data);
      },
      error: (error) => {
        console.log('Error fetching employees:', error);
      }
    });
  }
}
