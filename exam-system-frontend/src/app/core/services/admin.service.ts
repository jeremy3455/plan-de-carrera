import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environments';
@Injectable({ providedIn: 'root' })
export class AdminService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  createExam(dto: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/admin/exams`, dto);
  }

  addQuestion(dto: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/admin/questions`, dto);
  }

  getQuestions(examId: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/exam/${examId}`);
  }

  deleteQuestion(questionId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/admin/questions/${questionId}`);
  }

  getMonitoring(examId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/admin/monitoring/${examId}`);
  }
}