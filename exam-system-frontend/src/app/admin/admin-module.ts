import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { AdminRoutingModule } from './admin-routing-module';
import { QuestionManager } from './components/question-manager/question-manager';
import { ExamMonitor } from './components/exam-monitor/exam-monitor';
import { CreateExamComponent } from './components/create-exam/create-exam.component';

@NgModule({
  declarations: [QuestionManager, ExamMonitor, CreateExamComponent],
  imports: [CommonModule, ReactiveFormsModule, FormsModule, AdminRoutingModule]
})
export class AdminModule { }