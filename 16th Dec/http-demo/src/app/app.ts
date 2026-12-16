import { Component, signal } from '@angular/core';
import { User } from './user-service';
import { Users } from './users/users';

@Component({
  selector: 'app-root',
  imports: [Users],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('http-demo');
}
