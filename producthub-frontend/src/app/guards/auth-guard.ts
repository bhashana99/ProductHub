import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { isTokenExpired } from '../utils/jwt.helper';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);
  const token = localStorage.getItem('token');

  if (token && !isTokenExpired(token)) {
    return true; 
  } else {
    localStorage.removeItem('token'); 
    router.navigate(['/login']); 
    return false;
  }
};
