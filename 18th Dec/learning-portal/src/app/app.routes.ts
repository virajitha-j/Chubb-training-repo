import { Routes } from '@angular/router';

import { Home } from './home/home';
import { Courses } from './courses/courses';
import { Login } from './login/login';
import { Dashboard } from './dashboard/dashboard';
import { authGuard } from './auth-guard';

export const routes: Routes = [

  { path: 'home', component: Home },

  { path: 'courses', component: Courses },

  { path: 'login', component: Login },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard]
  },

  { path: '', redirectTo: 'home', pathMatch: 'full' },

  { path: '**', redirectTo: 'home' }

];