
import { Routes } from '@angular/router';

import { Home } from './home/home';
import { Login } from './login/login';
import { Dashboard } from './dashboard/dashboard';
import { Tickets } from './tickets/tickets';
import { TicketDetails } from './ticket-details/ticket-details';
import { Summary } from './summary/summary';
import { Admin } from './admin/admin';
import { AccessDenied } from './access-denied/access-denied';

import { authGuard } from './auth-guard';
import { roleGuard } from './role-guard';
import { ticketResolver } from './ticket-resolver';

export const routes: Routes = [

  {
    path: '',
    component: Home
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: 'access-denied',
    component: AccessDenied
  },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard],

    children: [

      {
        path: 'tickets',
        component: Tickets
      },

      {
        path: 'tickets/:id',
        component: TicketDetails,
        canActivate: [roleGuard],
        resolve: {
          ticket: ticketResolver
        }
      },

      {
        path: 'summary',
        component: Summary,
        canActivate: [roleGuard]
      },

      {
        path: '',
        redirectTo: 'tickets',
        pathMatch: 'full'
      }

    ]
  },

  {
    path: 'admin',
    component: Admin,
    canActivate: [authGuard, roleGuard]
  },

  {
    path: '**',
    redirectTo: ''
  }

];
