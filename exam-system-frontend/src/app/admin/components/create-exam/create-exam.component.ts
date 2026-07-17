import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AdminService } from '../../../core/services/admin.service';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';

@Component({
  selector: 'app-create-exam',
  standalone: false,
  templateUrl: './create-exam.component.html',
  styleUrl: './create-exam.component.scss'
})
export class CreateExamComponent {
  examForm: FormGroup;
  loading = false;

  topics = [
    { id: 1, name: 'Matemáticas' },
    { id: 2, name: 'Historia' },
    { id: 3, name: 'Programación' },
    { id: 4, name: 'Ciencias' },
    { id: 5, name: 'Lenguaje' },
    { id: 6, name: 'Geografía' },
  ];

  constructor(
    private fb: FormBuilder,
    private adminService: AdminService,
    private authService: AuthService,
    private router: Router,
    private toast: ToastService
  ) {
    this.examForm = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(3)]],
      description: ['', Validators.maxLength(500)],
      topicId: ['', Validators.required],
      timeLimitMin: [30, [Validators.required, Validators.min(5), Validators.max(240)]],
      passingScore: [60, [Validators.required, Validators.min(0), Validators.max(100)]],
    });
  }

  onSubmit(): void {
    if (this.examForm.invalid) return;
    this.loading = true;

    const formValue = this.examForm.value;

    const dto = {
      title: formValue.title,
      description: formValue.description,
      topicId: Number(formValue.topicId),
      timeLimitMin: Number(formValue.timeLimitMin),
      passingScore: Number(formValue.passingScore),
    };

    this.adminService.createExam(dto).subscribe({
      next: (response: any) => {
        this.loading = false;
        this.toast.success('¡Examen creado exitosamente! Redirigiendo...');
        this.examForm.reset({ timeLimitMin: 30, passingScore: 60 });
        setTimeout(() => {
          this.router.navigate(['/admin/questions']);
        }, 2000);
      },
      error: (err: any) => {
        this.loading = false;
        this.toast.error(err.error?.message || 'Error al crear el examen');
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/questions']);
  }

  logout(): void {
    this.authService.logout();
  }
}