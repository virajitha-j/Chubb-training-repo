import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Counter } from './counter/counter';
import { Temp } from './temp/temp';


@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Counter,Temp],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('testing-demo');
}
