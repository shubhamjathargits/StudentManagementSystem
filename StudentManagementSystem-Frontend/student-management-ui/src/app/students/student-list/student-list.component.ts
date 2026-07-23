import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { Student } from '../student.model';
import { StudentService } from '../student.service';
import { AuthService } from '../../auth/auth.service';

@Component({
  selector: 'app-student-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './student-list.component.html',
  styleUrls: ['./student-list.component.css']
})
export class StudentListComponent implements OnInit {
  private studentService = inject(StudentService);
  private authService = inject(AuthService);
  private router = inject(Router);

  students: Student[] = [];
  loading = true;
  errorMessage = '';
  successMessage = '';
  studentToDelete: Student | null = null;

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.loading = true;
    this.studentService.getAll().subscribe({
      next: (res) => {
        this.students = res.data;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to load students. Please try again.';
        this.loading = false;
      }
    });
  }

  addStudent(): void {
    this.router.navigate(['/students/new']);
  }

  editStudent(id: number): void {
    this.router.navigate(['/students/edit', id]);
  }

  confirmDelete(student: Student): void {
    this.studentToDelete = student;
  }

  cancelDelete(): void {
    this.studentToDelete = null;
  }

  deleteConfirmed(): void {
    if (!this.studentToDelete) return;
    const id = this.studentToDelete.id;

    this.studentService.delete(id).subscribe({
      next: () => {
        this.students = this.students.filter((s) => s.id !== id);
        this.successMessage = 'Student deleted successfully.';
        this.studentToDelete = null;
        setTimeout(() => (this.successMessage = ''), 3000);
      },
      error: () => {
        this.errorMessage = 'Failed to delete student.';
        this.studentToDelete = null;
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
