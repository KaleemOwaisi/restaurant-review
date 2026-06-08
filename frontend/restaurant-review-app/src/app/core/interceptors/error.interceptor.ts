import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { MessageService } from 'primeng/api';

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {
  constructor(
    private router: Router,
    private auth: AuthService,
    private messageService: MessageService
  ) {}

  intercept(req: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    return next.handle(req).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.auth.logout();
        } else if (error.status === 403) {
          this.messageService.add({ severity: 'error', summary: 'Access Denied', detail: 'You do not have permission.' });
        } else if (error.status === 0) {
          this.messageService.add({ severity: 'error', summary: 'Network Error', detail: 'Cannot connect to server.' });
        }
        return throwError(() => error);
      })
    );
  }
}
