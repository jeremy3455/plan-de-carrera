import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ExamListComponent } from './components/exam-list/exam-list.component';
import { ExamDetail } from './components/exam-detail/exam-detail';

const routes: Routes = [
  { path: '', component: ExamListComponent },
  { path: ':id', component: ExamDetail }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ExamRoutingModule { }