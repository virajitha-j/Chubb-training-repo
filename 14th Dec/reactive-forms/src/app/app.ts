import { Component } from '@angular/core';
import { RxjsDemo } from './rxjs-demo/rxjs-demo';

@Component({
  selector: 'app-root',
  imports: [RxjsDemo],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}