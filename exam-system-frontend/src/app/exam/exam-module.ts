import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ExamRoutingModule } from './exam-routing-module';
import { ExamListComponent } from './components/exam-list/exam-list.component';
import { ExamDetail } from './components/exam-detail/exam-detail';

@NgModule({
  declarations: [ExamListComponent, ExamDetail],
  imports: [CommonModule, ReactiveFormsModule, FormsModule, RouterModule, ExamRoutingModule]
})
export class ExamModule { }