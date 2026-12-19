import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: '../auth.css',
})
export class Login {
  private auth = inject(AuthService);
  private router = inject(Router);
  email = '';
  visible = signal(false);
  password = '';
  error = signal('');
  loading = signal(false);

  submit() {
    this.loading.set(true);
    this.error.set('');
    this.auth.login(this.email, this.password).subscribe({
      next: user => this.router.navigate([user.role === 'Admin' ? '/admin' : '/chat']),
      error: e => { this.error.set(e.error?.error ?? 'Giriş başarısız.'); this.loading.set(false); },
    });
  }
}
