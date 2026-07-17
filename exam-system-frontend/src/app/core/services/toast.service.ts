import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

export interface Toast {
  id: number;
  message: string;
  type: 'success' | 'error' | 'info' | 'warning';
  icon: string;
  duration: number;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private toasts$ = new BehaviorSubject<Toast[]>([]);
  toasts = this.toasts$.asObservable();
  private counter = 0;

  show(message: string, type: 'success' | 'error' | 'info' | 'warning' = 'success', duration = 4000): void {
    const icons = { success: '✈️', error: '❌', info: 'ℹ️', warning: '⚠️' };
    const toast: Toast = {
      id: ++this.counter,
      message,
      type,
      icon: icons[type],
      duration
    };

    const current = this.toasts$.value;
    this.toasts$.next([...current, toast]);

    setTimeout(() => this.remove(toast.id), duration);
  }

  remove(id: number): void {
    const current = this.toasts$.value.filter(t => t.id !== id);
    this.toasts$.next(current);
  }

  success(message: string): void { this.show(message, 'success'); }
  error(message: string): void { this.show(message, 'error'); }
  info(message: string): void { this.show(message, 'info'); }
  warning(message: string): void { this.show(message, 'warning'); }
}