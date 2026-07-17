import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { AdminService } from '../../../core/services/admin.service';
import { ExamService } from '../../../core/services/exam.service';
import { AuthService } from '../../../core/services/auth.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-question-manager',
  standalone: false,
  templateUrl: './question-manager.html',
  styleUrl: './question-manager.scss',
})
export class QuestionManager implements OnInit {
  questionForm: FormGroup;
  loading = false;
  success = '';
  error = '';

  exams: any[] = [];
  selectedExamId: number | null = null;
  questions: any[] = [];
  loadingQuestions = false;

  editingQuestionId: number | null = null;
  showForm = false;

  topics = [
    { id: 1, name: 'Matemáticas' },
    { id: 2, name: 'Historia' },
    { id: 3, name: 'Programación' },
    { id: 4, name: 'Ciencias' },
  ];

  questionTypes = [
    { value: 'MultipleChoice', label: 'Opción múltiple' },
    { value: 'TrueFalse', label: 'Verdadero / Falso' },
    { value: 'OpenText', label: 'Respuesta abierta' },
    { value: 'Selection', label: 'Selección' },
  ];

  constructor(
    private fb: FormBuilder,
    private adminService: AdminService,
    private examService: ExamService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router,
  ) {
    this.questionForm = this.fb.group({
      examId: ['', Validators.required],
      questionText: ['', Validators.required],
      questionType: ['MultipleChoice', Validators.required],
      points: [1, Validators.required],
      options: this.fb.array([this.createOption(), this.createOption()]),
    });
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const newExam = params['newExam'];
      const openForm = params['openForm'] === 'true';
      this.loadExams(newExam ? Number(newExam) : null, openForm);
    });
  }

  loadExams(selectExamId?: number | null, autoOpen?: boolean): void {
    this.examService.getExams().subscribe({
      next: (data: any[]) => {
        this.exams = data;
        if (selectExamId) {
          this.selectExam(selectExamId);
          if (autoOpen) {
            setTimeout(() => {
              this.openNewQuestion();
              this.router.navigate([], { relativeTo: this.route, queryParams: null });
            }, 200);
          }
        }
      },
      error: () => {
        this.error = 'Error al cargar los exámenes';
      }
    });
  }

  selectExam(examId: number): void {
    this.selectedExamId = examId;
    this.loadQuestions();
  }

  loadQuestions(): void {
    if (!this.selectedExamId) return;
    this.loadingQuestions = true;
    this.error = '';

    this.adminService.getQuestions(this.selectedExamId).subscribe({
      next: (data: any[]) => {
        this.questions = data;
        this.loadingQuestions = false;
      },
      error: () => {
        this.loadingQuestions = false;
        this.error = 'Error al cargar las preguntas';
      }
    });
  }

  openNewQuestion(): void {
    this.editingQuestionId = null;
    this.showForm = true;
    this.questionForm.patchValue({
      examId: this.selectedExamId || '',
      questionType: 'MultipleChoice',
      points: 1
    });
    this.options.clear();
    this.options.push(this.createOption());
    this.options.push(this.createOption());
    this.success = '';
    this.error = '';
  }

  openEditQuestion(question: any): void {
    this.editingQuestionId = question.questionId;
    this.showForm = true;
    this.questionForm.patchValue({
      examId: question.examId,
      questionText: question.questionText,
      questionType: question.questionType,
      points: question.points,
    });

    this.options.clear();
    if (question.options && question.options.length > 0) {
      question.options.forEach((opt: any) => {
        this.options.push(this.fb.group({
          optionText: [opt.optionText, Validators.required],
          isCorrect: [opt.isCorrect || false],
        }));
      });
    } else {
      this.options.push(this.createOption());
      this.options.push(this.createOption());
    }
    this.success = '';
    this.error = '';
  }

  closeForm(): void {
    this.showForm = false;
    this.editingQuestionId = null;
  }

  createOption(): FormGroup {
    return this.fb.group({
      optionText: ['', Validators.required],
      isCorrect: [false],
    });
  }

  get options(): FormArray {
    return this.questionForm.get('options') as FormArray;
  }

  addOption(): void {
    this.options.push(this.createOption());
  }

  removeOption(index: number): void {
    if (this.options.length > 2) {
      this.options.removeAt(index);
    }
  }

  get questionType(): string {
    return this.questionForm.get('questionType')?.value;
  }

  onSubmit(): void {
    if (this.questionForm.invalid) return;
    this.loading = true;
    this.success = '';
    this.error = '';

    const formValue = this.questionForm.value;

    const dto: any = {
      examId: Number(formValue.examId),
      questionText: formValue.questionText,
      questionType: formValue.questionType,
      points: formValue.points,
      options: formValue.questionType === 'OpenText' ? [] : formValue.options,
    };

    if (this.editingQuestionId) {
      dto.questionId = this.editingQuestionId;
    }

    this.adminService.addQuestion(dto).subscribe({
      next: () => {
        this.loading = false;
        this.success = this.editingQuestionId
          ? '¡Pregunta actualizada exitosamente!'
          : '¡Pregunta agregada exitosamente!';
        this.showForm = false;
        this.editingQuestionId = null;
        this.loadQuestions();
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || 'Error al guardar pregunta';
      }
    });
  }

  deleteQuestion(questionId: number): void {
    if (!confirm('¿Estás seguro de eliminar esta pregunta?')) return;

    this.loading = true;
    this.error = '';

    this.adminService.deleteQuestion(questionId).subscribe({
      next: () => {
        this.loading = false;
        this.success = 'Pregunta eliminada';
        this.loadQuestions();
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || 'Error al eliminar pregunta';
      }
    });
  }

  getTypeLabel(value: string): string {
    const type = this.questionTypes.find(t => t.value === value);
    return type ? type.label : value;
  }

  logout(): void {
    this.authService.logout();
  }

  onTypeChange(type: string): void {
    const optionsArray = this.options;
    if (type === 'OpenText') {
      optionsArray.controls.forEach(control => {
        control.get('optionText')?.clearValidators();
        control.get('optionText')?.updateValueAndValidity();
      });
    } else {
      optionsArray.controls.forEach(control => {
        control.get('optionText')?.setValidators(Validators.required);
        control.get('optionText')?.updateValueAndValidity();
      });
    }
  }
}
