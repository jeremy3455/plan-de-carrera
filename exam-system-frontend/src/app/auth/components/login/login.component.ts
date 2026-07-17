import { Component, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrl: './login.scss'
})
export class LoginComponent {
  loginForm: FormGroup;
  otpForm: FormGroup;
  loading = false;
  error = '';

  showOtpModal = false;
  pendingEmail = '';
  otpDigits: string[] = ['', '', '', '', '', ''];
  otpLoading = false;
  otpError = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private cd: ChangeDetectorRef
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
    this.otpForm = this.fb.group({
      code: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6)]]
    });
  }

  onSubmit(): void {
    if (this.loginForm.invalid) return;
    this.loading = true;
    this.error = '';

    const { email, password } = this.loginForm.value;

    this.authService.login(email, password).subscribe({
      next: (response) => {
        this.loading = false;
        if (response.requiresOtp) {
          this.pendingEmail = response.email;
          localStorage.setItem('pendingEmail', response.email);
          this.otpDigits = ['', '', '', '', '', ''];
          this.otpForm.reset({ code: '' });
          this.otpError = '';
          this.showOtpModal = true;
          this.cd.detectChanges();
        } else if (response.token) {
          localStorage.setItem('token', response.token);
          if (this.authService.isAdmin()) {
            this.router.navigate(['/admin']);
          } else {
            this.router.navigate(['/exam']);
          }
        }
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || 'Error al iniciar sesión';
      }
    });
  }

  onDigitInput(index: number, event: Event): void {
    const input = event.target as HTMLInputElement;
    const value = input.value.replace(/[^0-9]/g, '');
    this.otpDigits[index] = value;
    input.value = value;
    this.updateOtpCode();
    if (value && index < 5) {
      document.getElementById('otp-' + (index + 1))?.focus();
    }
  }

  onBackspace(index: number, event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.value && index > 0) {
      this.otpDigits[index - 1] = '';
      this.updateOtpCode();
      document.getElementById('otp-' + (index - 1))?.focus();
    }
  }

  updateOtpCode(): void {
    const code = this.otpDigits.join('');
    this.otpForm.patchValue({ code }, { emitEvent: false });
  }

  onVerifyOtp(): void {
    if (this.otpForm.invalid) return;
    this.otpLoading = true;
    this.otpError = '';

    this.authService.verifyOtp(this.pendingEmail, this.otpForm.value.code).subscribe({
      next: (response) => {
        this.otpLoading = false;
        this.showOtpModal = false;
        this.cd.detectChanges();
        localStorage.removeItem('pendingEmail');
        const token = localStorage.getItem('token');
        if (!token) {
          this.otpError = 'Error: token no encontrado';
          this.otpLoading = false;
          return;
        }
        if (this.authService.isAdmin()) {
          this.router.navigateByUrl('/admin', { replaceUrl: true });
        } else {
          this.router.navigateByUrl('/exam', { replaceUrl: true });
        }
      },
      error: (err) => {
        this.otpLoading = false;
        this.otpError = err.error?.message || 'Código inválido';
      }
    });
  }

  closeOtpModal(): void {
    this.showOtpModal = false;
    this.otpDigits = ['', '', '', '', '', ''];
    this.otpError = '';
  }
}