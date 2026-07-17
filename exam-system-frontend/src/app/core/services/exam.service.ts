import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environments';

@Injectable({ providedIn: 'root' })
export class ExamService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getExams(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/exam`);
  }

  getExamById(examId: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/exam/${examId}`);
  }

  startExam(examId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/exam/${examId}/start`, {});
  }

  submitExam(submitDto: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/exam/submit`, submitDto);
  }
}