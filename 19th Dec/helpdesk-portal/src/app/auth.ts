
import { Injectable, signal } from '@angular/core';

export interface User {
  username: string;
  password: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  users: User[] = [
    {
      username: 'emilys',
      password: 'emilyspass',
      role: 'user'
    },
    {
      username: 'averyp',
      password: 'averyppass',
      role: 'admin'
    }
  ];

  currentUser = signal<User | null>(null);

  login(username: string, password: string) {
    const user = this.users.find(
      u => u.username === username && u.password === password
    );

    if (user) {
      this.currentUser.set(user);
      return true;
    }

    return false;
  }

  logout() {
    this.currentUser.set(null);
  }

  isLoggedIn() {
    return this.currentUser() !== null;
  }

  isAdmin() {
    return this.currentUser()?.role === 'admin';
  }
}
