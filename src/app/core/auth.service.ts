import { Injectable, PLATFORM_ID, inject, signal } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { map, switchMap, tap } from 'rxjs';
import { API } from './api';

export interface AuthResponse { role?: string; token: string; fullName: string; email: string; firstName: string; lastName: string; }

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private isBrowser = isPlatformBrowser(inject(PLATFORM_ID));
  user = signal<AuthResponse | null>(this.load());

  private load(): AuthResponse | null {
    if (!this.isBrowser) return null;
    try { const raw = localStorage.getItem('auth'); return raw ? JSON.parse(raw) : null; } catch { return null; }
  }

  get token() { return this.user()?.token ?? null; }
  isLoggedIn() { return !!this.token; }

  login(email: string, password: string) {
    return this.http.post<AuthResponse>(`${API}/auth/login`, { email, password }).pipe(map(r => ({ ...r, fullName: r.firstName + " " + r.lastName })), tap(r => this.store(r)));
  }
  register(firstName: string, lastName: string, email: string, password: string) {
    return this.http.post(API + '/auth/register', { firstName, lastName, email, password })
      .pipe(switchMap(() => this.login(email, password)));
  }
  forgot(email: string) { return this.http.post<{ message: string }>(`${API}/auth/forgot-password`, { email }); }
  reset(email: string, token: string, newPassword: string) {
    return this.http.post<{ message: string }>(`${API}/auth/reset-password`, { email, token, newPassword });
  }
  logout() { if (this.isBrowser) localStorage.removeItem('auth'); this.user.set(null); }

  private store(r: AuthResponse) {
    if (this.isBrowser) localStorage.setItem('auth', JSON.stringify(r));
    this.user.set(r);
  }
}
