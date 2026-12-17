import { API } from './api';
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = inject(AuthService).token;
  return next(token && req.url.startsWith(API + '/') ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req);
};
