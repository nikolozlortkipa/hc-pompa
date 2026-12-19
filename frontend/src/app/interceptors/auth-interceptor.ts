import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { getValidToken, TOKEN_KEY } from '../services/auth-token';
import { ProfileService } from '../services/profile-service';
import { ReviewInboxService } from '../services/review-inbox.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const profileService = inject(ProfileService);
  const reviewInbox = inject(ReviewInboxService);

  const endSession = () => {
    localStorage.removeItem(TOKEN_KEY);
    profileService.clearProfile();
    reviewInbox.clear();
    if (router.url.startsWith('/console')) router.navigate(['/login']);
  };

  const hadToken = localStorage.getItem(TOKEN_KEY) !== null;
  const token = getValidToken();

  // The stored token expired while the app was open: log out right away
  // instead of sending a request that the backend will only reject.
  if (hadToken && !token) endSession();

  if (token) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(req).pipe(
    catchError(error => {
      // Token was revoked server-side (logout on all devices, deleted user…).
      if (token && error instanceof HttpErrorResponse && error.status === 401) endSession();
      return throwError(() => error);
    })
  );
};
