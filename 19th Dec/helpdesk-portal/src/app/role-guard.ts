
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { Auth } from './auth';

export const roleGuard = () => {

  const auth = inject(Auth);
  const router = inject(Router);

  if (auth.isAdmin()) {
    return true;
  }

  return router.createUrlTree(['/dashboard/tickets']);
};
