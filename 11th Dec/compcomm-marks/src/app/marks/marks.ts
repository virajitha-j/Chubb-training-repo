import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-marks',
  imports: [],
  templateUrl: './marks.html',
  styleUrl: './marks.css',
})
export class Marks {
  mathematics = input<number>(0);
  science = input<number>(0);
  english = input<number>(0);

  marksChanged = output<any>();

  increaseMarks(subject: string) {
    let math = this.mathematics();
    let sci = this.science();
    let eng = this.english();

    if (subject === "mathematics") {
      math += 5;
    }
    else if (subject === "science") {
      sci += 5;
    }
    else if (subject === "english") {
      eng += 5;
    }

    this.marksChanged.emit({
      mathematics: math,
      science: sci,
      english: eng
    });
  }

  decreaseMarks(subject: string) {
    let math = this.mathematics();
    let sci = this.science();
    let eng = this.english();

    if (subject === "mathematics") {
      math = Math.max(0, math - 5);
    }
    else if (subject === "science") {
      sci = Math.max(0, sci - 5);
    }
    else if (subject === "english") {
      eng = Math.max(0, eng - 5);
    }

    this.marksChanged.emit({
      mathematics: math,
      science: sci,
      english: eng
    });
  }

  resetMarks() {
    this.marksChanged.emit({
      mathematics: 75,
      science: 80,
      english: 85
    });
  }
}