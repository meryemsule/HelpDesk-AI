import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth.service';

@Component({
  selector: 'app-forgot-password',
  imports: [FormsModule, RouterLink],
  templateUrl: './forgot-password.html',
  styleUrl: '../auth.css',
})
export class ForgotPassword {
  private auth = inject(AuthService);
  email = '';
  message = signal('');
  error = signal('');
  loading = signal(false);

  submit() {
    this.loading.set(true);
    this.error.set('');
    this.auth.forgot(this.email).subscribe({
      next: r => { this.message.set(r.message); this.loading.set(false); },
      error: e => { this.error.set(e.error?.error ?? 'İstek başarısız.'); this.loading.set(false); },
    });
  }
}
