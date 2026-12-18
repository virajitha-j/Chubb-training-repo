import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-courses',
  imports: [RouterLink],
  templateUrl: './courses.html',
  styleUrl: './courses.css'
})
export class Courses {

  route = inject(ActivatedRoute);

  selectedCategory = 'All';

  courses = [
    { id: 101, name: 'Angular Fundamentals', category: 'Development', duration: '40 hours', fee: '₹5,000' },
    { id: 102, name: 'Azure Fundamentals', category: 'Cloud', duration: '24 hours', fee: '₹4,000' },
    { id: 103, name: 'Python Programming', category: 'Development', duration: '30 hours', fee: '₹3,500' },
    { id: 104, name: 'AWS Fundamentals', category: 'Cloud', duration: '25 hours', fee: '₹4,500' },
    { id: 105, name: 'SQL Fundamentals', category: 'Database', duration: '20 hours', fee: '₹3,000' },
    { id: 106, name: 'MongoDB', category: 'Database', duration: '15 hours', fee: '₹2,500' }
  ];

  filteredCourses = this.courses;

  ngOnInit() {
    this.route.queryParamMap.subscribe(params => {

      this.selectedCategory = params.get('category') || 'All';

      if (this.selectedCategory === 'All') {
        this.filteredCourses = this.courses;
      }
      else {
        this.filteredCourses = this.courses.filter(
          course => course.category === this.selectedCategory
        );
      }

    });
  }
}