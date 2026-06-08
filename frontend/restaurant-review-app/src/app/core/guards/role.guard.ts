import { inject } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { UserRole } from '../models/user.model';

export const roleGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const requiredRole: UserRole = route.data['role'];

  if (!auth.isAuthenticated) return router.createUrlTree(['/auth/login']);
  if (auth.currentUser?.role === requiredRole) return true;

  // Redirect to appropriate dashboard
  return router.createUrlTree(['/restaurants']);
};
