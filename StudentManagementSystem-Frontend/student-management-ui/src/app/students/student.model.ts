export interface Student {
  id: number;
  name: string;
  email: string;
  age: number;
  course: string;
  createdDate: string;
}

export interface StudentPayload {
  name: string;
  email: string;
  age: number;
  course: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}
