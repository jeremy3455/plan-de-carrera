import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AdminService } from '../../../core/services/admin.service';
import { ExamService } from '../../../core/services/exam.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-exam-monitor',
  standalone: false,
  templateUrl: './exam-monitor.html',
  styleUrl: './exam-monitor.scss'
})
export class ExamMonitor implements OnInit {
  exams: any[] = [];
  selectedExamId: number | null = null;
  monitoringData: any[] = [];
  loading = false;
  error = '';
  refreshInterval: any = null;

  constructor(
    private examService: ExamService,
    private adminService: AdminService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadExams();
  }

  loadExams(): void {
    this.examService.getExams().subscribe({
      next: (data: any[]) => {
        this.exams = data;
      },
      error: () => {
        this.error = 'Error al cargar los exámenes';
      }
    });
  }

  selectExam(examId: number): void {
    this.selectedExamId = examId;
    this.loadMonitoringData();
  }

  loadMonitoringData(): void {
    if (!this.selectedExamId) return;
    this.loading = true;
    this.error = '';

    this.adminService.getMonitoring(this.selectedExamId).subscribe({
      next: (data: any[]) => {
        this.monitoringData = data;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.error = 'Error al cargar datos de monitoreo';
      }
    });
  }

  startAutoRefresh(): void {
    this.stopAutoRefresh();
    this.refreshInterval = setInterval(() => {
      this.loadMonitoringData();
    }, 10000);
  }

  stopAutoRefresh(): void {
    if (this.refreshInterval) {
      clearInterval(this.refreshInterval);
      this.refreshInterval = null;
    }
  }

  toggleAutoRefresh(): void {
    if (this.refreshInterval) {
      this.stopAutoRefresh();
    } else {
      this.startAutoRefresh();
    }
  }

  get isAutoRefreshing(): boolean {
    return this.refreshInterval !== null;
  }

  getStatusColor(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
      case 'en_progreso':
        return '#34D399';
      case 'completed':
      case 'completado':
        return '#818CF8';
      case 'started':
      case 'iniciado':
        return '#FBBF24';
      default:
        return '#64748B';
    }
  }

  logout(): void {
    this.authService.logout();
  }

  goToQuestions(): void {
    this.router.navigate(['/admin/questions']);
  }

  ngOnDestroy(): void {
    this.stopAutoRefresh();
  }
}
