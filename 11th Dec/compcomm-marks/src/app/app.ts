import { Component } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { Marks } from './marks/marks';

@Component({
  imports: [Marks, DecimalPipe],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  name = 'Arjun Kumar';
  mathematics = 75;
  science = 80;
  english = 85;

  get totalMarks() {
    return this.mathematics + this.science + this.english;
  }

  get percentage() {
    return (this.totalMarks / 300) * 100;
  }

  get result() {
    return this.totalMarks >= 100 ? "Pass" : "Fail";
  }

  updateMarks(marks: any) {
    this.mathematics = marks.mathematics;
    this.science = marks.science;
    this.english = marks.english;
  }
}