import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { StudentPayload } from '../student.model';
import { StudentService } from '../student.service';

@Component({
  selector: 'app-student-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './student-form.component.html',
  styleUrls: ['./student-form.component.css']
})
export class StudentFormComponent implements OnInit {
  private studentService = inject(StudentService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  studentId: number | null = null;
  isEditMode = false;
  loading = false;
  errorMessage = '';

  formData: StudentPayload = {
    name: '',
    email: '',
    age: 18,
    course: ''
  };

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.studentId = Number(idParam);
      this.isEditMode = true;
      this.loadStudent(this.studentId);
    }
  }

  loadStudent(id: number): void {
    this.loading = true;
    this.studentService.getById(id).subscribe({
      next: (res) => {
        const s = res.data;
        this.formData = { name: s.name, email: s.email, age: s.age, course: s.course };
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to load student details.';
        this.loading = false;
      }
    });
  }

  onSubmit(): void {
    this.errorMessage = '';

    if (!this.formData.name || !this.formData.email || !this.formData.course) {
      this.errorMessage = 'Please fill in all required fields.';
      return;
    }

    this.loading = true;

    const request$ = this.isEditMode && this.studentId
      ? this.studentService.update(this.studentId, this.formData)
      : this.studentService.create(this.formData);

    request$.subscribe({
      next: () => {
        this.loading = false;
        this.router.navigate(['/students']);
      },
      error: (err) => {
        this.loading = false;
        this.errorMessage = err?.error?.message || 'Something went wrong. Please try again.';
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/students']);
  }
}
