import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExamMonitor } from './exam-monitor';

describe('ExamMonitor', () => {
  let component: ExamMonitor;
  let fixture: ComponentFixture<ExamMonitor>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ExamMonitor],
    }).compileComponents();

    fixture = TestBed.createComponent(ExamMonitor);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
