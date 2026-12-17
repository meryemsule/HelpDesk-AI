import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: '../auth.css',
})
export class Register {
  private auth = inject(AuthService);
  private router = inject(Router);
  firstName = '';
  lastName = '';
  email = '';
  visible = signal(false);
  password = '';
  error = signal('');
  loading = signal(false);

  submit() {
    this.loading.set(true);
    this.error.set('');
    this.auth.register(this.firstName, this.lastName, this.email, this.password).subscribe({
      next: () => this.router.navigate(['/chat']),
      error: e => {
        const errs = e.error?.errors ? Object.values(e.error.errors).flat().join(' ') : null;
        this.error.set(e.error?.error ?? errs ?? 'Kayıt başarısız.');
        this.loading.set(false);
      },
    });
  }
}
