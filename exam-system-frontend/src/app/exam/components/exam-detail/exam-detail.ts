import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ExamService } from '../../../core/services/exam.service';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-exam-detail',
  standalone: false,
  templateUrl: './exam-detail.html',
  styleUrl: './exam-detail.scss'
})
export class ExamDetail implements OnInit {
  exam: any = null;
  questions: any[] = [];
  answers: { [key: number]: any } = {};
  currentQuestionIndex = 0;
  loading = true;
  error = '';
  submitting = false;
  examStarted = false;
  examFinished = false;
  result: any = null;

  timeRemaining = 0;
  timerInterval: any = null;
  sessionId: number | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private examService: ExamService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    const examId = Number(this.route.snapshot.paramMap.get('id'));
    this.examService.getExamById(examId).subscribe({
      next: (data: any) => {
        this.exam = data;
        this.questions = data.questions || [];
        this.timeRemaining = (data.timeLimitMin || 60) * 60;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.error = 'Error al cargar el examen';
      }
    });
  }

  startExam(): void {
    const examId = this.exam.examId;
    this.examService.startExam(examId).subscribe({
      next: (data: any) => {
        this.sessionId = data.sessionId;
        this.examStarted = true;
        this.startTimer();
      },
      error: () => {
        this.error = 'Error al iniciar el examen';
      }
    });
  }

  startTimer(): void {
    this.timerInterval = setInterval(() => {
      this.timeRemaining--;
      if (this.timeRemaining <= 0) {
        clearInterval(this.timerInterval);
        this.submitExam();
      }
    }, 1000);
  }

  get formattedTime(): string {
    const hours = Math.floor(this.timeRemaining / 3600);
    const minutes = Math.floor((this.timeRemaining % 3600) / 60);
    const seconds = this.timeRemaining % 60;
    if (hours > 0) {
      return `${hours}:${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
    }
    return `${minutes}:${seconds.toString().padStart(2, '0')}`;
  }

  get currentQuestion(): any {
    return this.questions[this.currentQuestionIndex];
  }

  get progress(): number {
    if (this.questions.length === 0) return 0;
    return ((this.currentQuestionIndex + 1) / this.questions.length) * 100;
  }

  get totalPoints(): number {
    return this.questions.reduce((sum, q) => sum + (q.points || 1), 0);
  }

  onOpenTextAnswer(value: string): void {
    if (this.currentQuestion) {
      this.selectAnswer(this.currentQuestion.questionId, value);
    }
  }

  selectAnswer(questionId: number | null, optionId: any): void {
    if (questionId !== null) {
      this.answers[questionId] = optionId;
    }
  }

  getSelectedOption(questionId: number | null): number | null {
    if (questionId === null) return null;
    const value = this.answers[questionId];
    if (typeof value === 'boolean') return null;
    return value ?? null;
  }

  hasAnswer(questionId: number | null): boolean {
    if (questionId === null) return false;
    const answer = this.answers[questionId];
    return answer !== undefined && answer !== null;
  }

  getAnswerText(questionId: number | null): string {
    if (questionId === null) return '';
    return this.answers[questionId] ?? '';
  }

  previousQuestion(): void {
    if (this.currentQuestionIndex > 0) {
      this.currentQuestionIndex--;
    }
  }

  goToQuestion(index: number): void {
    this.currentQuestionIndex = index;
  }

  nextQuestion(): void {
    if (this.currentQuestionIndex < this.questions.length - 1) {
      this.currentQuestionIndex++;
    }
  }

  getBooleanOption(questionId: number | null): boolean | null {
    if (questionId === null) return null;
    const value = this.answers[questionId];
    if (typeof value === 'boolean') return value;
    return null;
  }

  submitExam(): void {
    if (this.timerInterval) {
      clearInterval(this.timerInterval);
    }
    this.submitting = true;

    const userId = this.getCurrentUserId();
    const submitDto = {
      sessionId: this.sessionId,
      userId: userId,
      answers: this.questions.map((q) => {
        const answer = this.answers[q.questionId];
        if (q.questionType === 'OpenText' || q.questionType === 'Respuesta abierta') {
          return {
            questionId: q.questionId,
            selectedOptionId: null,
            openTextAnswer: answer ?? null
          };
        }
        return {
          questionId: q.questionId,
          selectedOptionId: answer ?? null,
          openTextAnswer: null
        };
      })
    };

    this.examService.submitExam(submitDto).subscribe({
      next: (data: any) => {
        this.submitting = false;
        this.examFinished = true;
        this.result = data;
      },
      error: (err: any) => {
        this.submitting = false;
        this.error = err.error?.message || 'Error al enviar el examen';
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/exam']);
  }

  logout(): void {
    this.authService.logout();
  }

  getCurrentUserId(): number {
    const token = localStorage.getItem('token');
    if (!token) return 0;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return parseInt(payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/nameidentifier'], 10) || 0;
    } catch {
      return 0;
    }
  }

  ngOnDestroy(): void {
    if (this.timerInterval) {
      clearInterval(this.timerInterval);
    }
  }
}
