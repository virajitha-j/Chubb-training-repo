import { Component } from '@angular/core';
import { interval, Subscription, map, takeWhile } from 'rxjs';

@Component({
  selector: 'app-countdown',
  imports: [],
  templateUrl: './countdown.html',
  styleUrl: './countdown.css'
})
export class Countdown {

  timeLeft=10;
  status='Ready to start';

  timerSubscription: Subscription | null = null;

  startTimer() {
    if (this.timerSubscription) return;

    if (this.timeLeft===0) {
      this.timeLeft = 10;
    }

    this.status = 'Timer running...';

    this.timerSubscription = interval(1000).pipe(
      map(count => this.timeLeft - count - 1),
      takeWhile(time => time >= 0)
    ).subscribe({
      next: (time) => {
        this.timeLeft = time;
      },
      complete: () => {
        this.status = 'Time is up!';
        this.timerSubscription = null;
      },
      error: (err) => {
        console.log(err);
        this.status = 'Something went wrong';
        this.timerSubscription = null;
      }
    });
  }

  stopTimer() {
    if (this.timerSubscription) {
      this.timerSubscription.unsubscribe();
      this.timerSubscription = null;
      this.status = 'Timer stopped';
    }
  }

  resetTimer() {
    this.stopTimer();
    this.timeLeft = 10;
    this.status = 'Ready to start';
  }
}