import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from './core/auth.service';
import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'chat' },
  { path: 'login', loadComponent: () => import('./pages/login/login').then(m => m.Login) },
  { path: 'register', loadComponent: () => import('./pages/register/register').then(m => m.Register) },
  { path: 'forgot-password', loadComponent: () => import('./pages/forgot-password/forgot-password').then(m => m.ForgotPassword) },
  { path: 'reset-password', loadComponent: () => import('./pages/reset-password/reset-password').then(m => m.ResetPassword) },
  { path: 'admin', canActivate: [authGuard, () => inject(AuthService).user()?.role === 'Admin' || inject(Router).createUrlTree(['/chat'])],
    loadComponent: () => import('./pages/admin/admin').then(m => m.Admin) },
  { path: 'chat', canActivate: [authGuard], loadComponent: () => import('./pages/chat/chat').then(m => m.Chat) },
  { path: '**', redirectTo: 'chat' },
];
