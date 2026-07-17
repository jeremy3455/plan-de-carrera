import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app.component';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptorsFromDi, HTTP_INTERCEPTORS } from '@angular/common/http';
import { provideAnimations } from '@angular/platform-browser/animations';
import { JwtInterceptor } from './app/core/interceptors/jwt-interceptor';
import { AuthGuard } from './app/core/guards/auth-guard';
import { AdminGuard } from './app/core/guards/admin-guard';

bootstrapApplication(AppComponent, {
  providers: [
    provideAnimations(),
    provideHttpClient(withInterceptorsFromDi()),
    {
      provide: HTTP_INTERCEPTORS,
      useClass: JwtInterceptor,
      multi: true
    },
    AuthGuard,
    AdminGuard,
    provideRouter([
      { path: '', redirectTo: 'auth/login', pathMatch: 'full' },
      {
        path: 'auth',
        loadChildren: () => import('./app/auth/auth-module').then(m => m.AuthModule)
      },
      {
        path: 'exam',
        loadChildren: () => import('./app/exam/exam-module').then(m => m.ExamModule),
        canActivate: [AuthGuard]
      },
      {
        path: 'admin',
        loadChildren: () => import('./app/admin/admin-module').then(m => m.AdminModule),
        canActivate: [AuthGuard, AdminGuard]
      },
      { path: '**', redirectTo: 'auth/login' }
    ])
  ]
}).catch(err => console.error(err));