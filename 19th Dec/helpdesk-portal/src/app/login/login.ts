
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  auth = inject(Auth);
  router = inject(Router);

  username = '';
  password = '';
  error = '';

  login() {

    const success = this.auth.login(
      this.username,
      this.password
    );

    if (success) {
      this.router.navigate(['/dashboard/tickets']);
    } else {
      this.error = 'Invalid username or password';
    }
  }
}
