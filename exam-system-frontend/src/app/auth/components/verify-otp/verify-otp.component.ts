import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-verify-otp',
  standalone: false,
  templateUrl: './verify-otp.component.html',
  styleUrl: './verify-otp.scss'
})
export class VerifyOtpComponent {
  otpForm: FormGroup;
  loading = false;
  error = '';
  email = localStorage.getItem('pendingEmail') || '';
  otpDigits: string[] = ['', '', '', '', '', ''];

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.otpForm = this.fb.group({
      code: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6)]]
    });
  }

  onDigitInput(index: number, event: Event): void {
    const input = event.target as HTMLInputElement;
    const value = input.value.replace(/[^0-9]/g, '');
    this.otpDigits[index] = value;
    input.value = value;

    this.updateHiddenCode();

    if (value && index < 5) {
      document.getElementById('otp-' + (index + 1))?.focus();
    }
  }

  onBackspace(index: number, event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.value && index > 0) {
      this.otpDigits[index - 1] = '';
      this.updateHiddenCode();
      document.getElementById('otp-' + (index - 1))?.focus();
    }
  }

  updateHiddenCode(): void {
    const code = this.otpDigits.join('');
    this.otpForm.patchValue({ code }, { emitEvent: false });
  }

  onSubmit(): void {
    if (this.otpForm.invalid) return;
    this.loading = true;
    this.error = '';

    this.authService.verifyOtp(this.email, this.otpForm.value.code).subscribe({
      next: () => {
        this.loading = false;
        localStorage.removeItem('pendingEmail');
        if (this.authService.isAdmin()) {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/exam']);
        }
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || 'Código inválido';
      }
    });
  }

  goToLogin(): void {
    this.router.navigate(['/auth/login']);
  }
}
