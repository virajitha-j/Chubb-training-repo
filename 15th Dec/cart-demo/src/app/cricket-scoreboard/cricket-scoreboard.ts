
import { Component } from '@angular/core';
import { BehaviorSubject, Subscription } from 'rxjs';

@Component({
  selector: 'app-cricket-scoreboard',
  imports: [],
  templateUrl: './cricket-scoreboard.html',
  styleUrl: './cricket-scoreboard.css',
})
export class CricketScoreboard {

  score = new BehaviorSubject<number>(0);

  total_score = 0;

  subscriber1Value: number = 0;
  subscriber2Value: number | null = null;

  subscriber1Active = false;
  subscriber2Active = false;

  sub1: Subscription | null = null;
  sub2: Subscription | null = null;

  constructor() {
    this.subscribe1();
  }

  addOne() {
    this.total_score++;
    this.score.next(this.total_score);
  }

  addFour() {
    this.total_score += 4;
    this.score.next(this.total_score);
  }

  addSix() {
    this.total_score += 6;
    this.score.next(this.total_score);
  }

  resetScore() {
    this.total_score = 0;
    this.score.next(0);

    this.subscriber1Value = 0;
    this.subscriber2Value = null;
  }

  subscribe1() {
    if (!this.subscriber1Active) {
      this.sub1 = this.score.subscribe(value => {
        this.subscriber1Value = value;
        console.log('Subscriber 1:', value);
      });

      this.subscriber1Active = true;
    }
  }

  subscribe2() {
    if (!this.subscriber2Active) {
      this.sub2 = this.score.subscribe(value => {
        this.subscriber2Value = value;
        console.log('Subscriber 2:', value);
      });

      this.subscriber2Active = true;
    }
  }

  unsubscribe1() {
    this.sub1?.unsubscribe();
    this.subscriber1Active = false;
  }

  unsubscribe2() {
    this.sub2?.unsubscribe();
    this.subscriber2Active = false;
  }

  toggleSubscription1() {
    if (this.subscriber1Active) {
      this.unsubscribe1();
    } else {
      this.subscribe1();
    }
  }

  toggleSubscription2() {
    if (this.subscriber2Active) {
      this.unsubscribe2();
    } else {
      this.subscribe2();
    }
  }
}
