import { Component, OnInit } from '@angular/core';
import { of, interval } from 'rxjs';
import { map, filter, take } from 'rxjs/operators';


@Component({
  selector: 'app-exercises',
  imports: [],
  templateUrl: './exercises.html',
  styleUrl: './exercises.css',
})
export class Exercises {
  squares: number[] = [];
  filteredSalaries: number[] = [];
  tenNumbers: number[] = [];
  multiplesOfFive: number[] = [];
  oddSquares: number[] = [];

  exercise1() {

    let observable = of(1, 2, 3, 4, 5);

    observable.pipe(
      map(num => num * num)
    ).subscribe(value => {
      console.log(value);
    });

  }

  exercise2() {

    let salaries = of(25000, 60000, 45000, 80000, 55000);

    salaries.pipe(
      filter(salary => salary > 50000)
    ).subscribe(value => {
      console.log(value);
    });

  }

  exercise3() {

    let observable = interval(1000);

    observable.pipe(
      take(10)
    ).subscribe(value => {
      console.log(value);
    });

  }

  exercise4() {

    let observable = interval(1000);

    observable.pipe(
      map(num => (num + 1) * 5),
      take(10)
    ).subscribe(value => {
      console.log(value);
    });

  }
  
  exercise5() {

    let observable = interval(1000);

    observable.pipe(
      map(num => num + 1),
      filter(num => num % 2 !== 0),
      map(num => num * num),
      take(5)
    ).subscribe(value => {
      console.log(value);
    });

  }

  
}
