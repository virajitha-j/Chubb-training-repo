import { Component, signal } from '@angular/core';
import { CricketScoreboard } from './cricket-scoreboard/cricket-scoreboard';

@Component({
  selector: 'app-root',
  imports: [CricketScoreboard],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  showCart = signal(true);

  toggleCart() {
    this.showCart.update(value => !value);
    // if value is true, it will become false and vice versa
  }

}