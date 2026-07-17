import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { QuestionManager } from './components/question-manager/question-manager';
import { ExamMonitor } from './components/exam-monitor/exam-monitor';
import { CreateExamComponent } from './components/create-exam/create-exam.component';

const routes: Routes = [
  { path: '', redirectTo: 'questions', pathMatch: 'full' },
  { path: 'questions', component: QuestionManager },
  { path: 'create', component: CreateExamComponent },
  { path: 'monitor', component: ExamMonitor }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AdminRoutingModule { }