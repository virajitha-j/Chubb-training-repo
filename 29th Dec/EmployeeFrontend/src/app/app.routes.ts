
import { Routes } from '@angular/router';

import { Home } from './home/home';
import { Employees } from './employees/employees';
import { NotFound } from './not-found/not-found';
import { Contact } from './contact/contact';


export const routes: Routes = [
  { path: '', component: Home },
  { path: 'employees', component: Employees },
  {path:'contact',component:Contact},
  { path: '**', component: NotFound }
];
