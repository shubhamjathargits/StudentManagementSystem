using StudentManagementAPI.Models;
using StudentManagementAPI.Models.DTOs;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Services
{
    /// <summary>
    /// Business logic layer for Student operations. Talks to the repository
    /// and maps between entities and DTOs, and enforces business rules
    /// such as unique email validation.
    /// </summary>
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            var students = await _repository.GetAllAsync();
            return students.Select(MapToDto);
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            return student == null ? null : MapToDto(student);
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto dto)
        {
            if (await _repository.EmailExistsAsync(dto.Email))
            {
                throw new InvalidOperationException($"A student with email '{dto.Email}' already exists.");
            }

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                Course = dto.Course,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(student);
            _logger.LogInformation("Created student {StudentId} - {StudentName}", created.Id, created.Name);

            return MapToDto(created);
        }

        public async Task<bool> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            if (await _repository.EmailExistsAsync(dto.Email, id))
            {
                throw new InvalidOperationException($"A student with email '{dto.Email}' already exists.");
            }

            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Age = dto.Age;
            existing.Course = dto.Course;

            var result = await _repository.UpdateAsync(existing);
            _logger.LogInformation("Updated student {StudentId}", id);

            return result;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (result)
            {
                _logger.LogInformation("Deleted student {StudentId}", id);
            }
            return result;
        }

        private static StudentDto MapToDto(Student student)
        {
            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                Course = student.Course,
                CreatedDate = student.CreatedDate
            };
        }
    }
}
