import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CartBehaviourSubject } from './cart-behaviour-subject/cart-behaviour-subject';

@Component({
  selector: 'app-root',
  imports: [CartBehaviourSubject],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}