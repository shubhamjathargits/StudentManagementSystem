import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiResponse, Student, StudentPayload } from './student.model';

const API_URL = 'http://localhost:5000/api/students';

@Injectable({ providedIn: 'root' })
export class StudentService {
  private http = inject(HttpClient);

  getAll(): Observable<ApiResponse<Student[]>> {
    return this.http.get<ApiResponse<Student[]>>(API_URL);
  }

  getById(id: number): Observable<ApiResponse<Student>> {
    return this.http.get<ApiResponse<Student>>(`${API_URL}/${id}`);
  }

  create(payload: StudentPayload): Observable<ApiResponse<Student>> {
    return this.http.post<ApiResponse<Student>>(API_URL, payload);
  }

  update(id: number, payload: StudentPayload): Observable<ApiResponse<object>> {
    return this.http.put<ApiResponse<object>>(`${API_URL}/${id}`, payload);
  }

  delete(id: number): Observable<ApiResponse<object>> {
    return this.http.delete<ApiResponse<object>>(`${API_URL}/${id}`);
  }
}
