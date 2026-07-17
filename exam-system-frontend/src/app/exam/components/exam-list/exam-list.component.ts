import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ExamService } from '../../../core/services/exam.service';

@Component({
  selector: 'app-exam-list',
  standalone: false,
  templateUrl: './exam-list.html',
  styleUrl: './exam-list.scss'
})
export class ExamListComponent implements OnInit {
  exams: any[] = [];
  loading = true;
  error = '';

  constructor(
    private examService: ExamService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.examService.getExams().subscribe({
      next: (data: any[]) => {
        this.exams = data;
        this.loading = false;
      },
      error: (err: any) => {
        this.loading = false;
        this.error = 'Error al cargar los exámenes';
      }
    });
  }

  startExam(examId: number): void {
    this.router.navigate(['/exam', examId]);
  }

  logout(): void {
    this.authService.logout();
  }
}