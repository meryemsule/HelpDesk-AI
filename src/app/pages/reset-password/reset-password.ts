import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-reset-password',
  imports: [FormsModule, RouterLink],
  templateUrl: './reset-password.html',
  styleUrl: '../auth.css',
})
export class ResetPassword {
  private auth = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  visible = signal(false);
  password = '';
  message = signal('');
  error = signal('');
  loading = signal(false);

  submit() {
    const q = this.route.snapshot.queryParamMap;
    this.loading.set(true);
    this.error.set('');
    this.auth.reset(q.get('email') ?? '', q.get('token') ?? '', this.password).subscribe({
      next: r => { this.message.set(r.message); setTimeout(() => this.router.navigate(['/login']), 1500); },
      error: e => {
        const errs = e.error?.errors ? Object.values(e.error.errors).flat().join(' ') : null;
        this.error.set(e.error?.error ?? errs ?? 'Şifre sıfırlanamadı.');
        this.loading.set(false);
      },
    });
  }
}
