import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  username = '';
  password = '';
  errorMessage = '';

  auth = inject(AuthService);
  router = inject(Router);

  login() {

    const success = this.auth.login(this.username, this.password);

    if (success) {
      this.router.navigate(['/dashboard']);
    }
    else {
      this.errorMessage = 'Invalid username or password';
    }
  }
}