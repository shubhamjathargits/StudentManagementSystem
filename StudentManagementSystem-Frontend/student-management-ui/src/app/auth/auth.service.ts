import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { ApiResponse } from '../students/student.model';

const TOKEN_KEY = 'sms_auth_token';
const API_URL = 'http://localhost:5000/api/auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);

  login(username: string, password: string): Observable<ApiResponse<{ token: string }>> {
    return this.http
      .post<ApiResponse<{ token: string }>>(`${API_URL}/login`, { username, password })
      .pipe(
        tap((res) => {
          if (res.success && res.data?.token) {
            localStorage.setItem(TOKEN_KEY, res.data.token);
          }
        })
      );
  }

  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
