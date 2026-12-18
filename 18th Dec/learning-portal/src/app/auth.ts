import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  isLoggedIn = signal(false);

  login(username: string, password: string): boolean {

    if (username === 'emily' && password === 'emilyspass') {
      this.isLoggedIn.set(true);
      return true;
    }

    return false;
  }

  logout() {
    this.isLoggedIn.set(false);
  }
}