using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models.DTOs;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    /// <summary>
    /// CRUD endpoints for managing students. All endpoints require a valid JWT.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        /// <summary>Get all students.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(ApiResponse<IEnumerable<StudentDto>>.SuccessResponse(students));
        }

        /// <summary>Get a single student by id.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound(ApiResponse<object>.FailureResponse($"Student with id {id} was not found."));
            }
            return Ok(ApiResponse<StudentDto>.SuccessResponse(student));
        }

        /// <summary>Create a new student.</summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStudentDto dto)
        {
            var created = await _studentService.CreateStudentAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id },
                ApiResponse<StudentDto>.SuccessResponse(created, "Student created successfully"));
        }

        /// <summary>Update an existing student.</summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateStudentDto dto)
        {
            var updated = await _studentService.UpdateStudentAsync(id, dto);
            if (!updated)
            {
                return NotFound(ApiResponse<object>.FailureResponse($"Student with id {id} was not found."));
            }
            return Ok(ApiResponse<object>.SuccessResponse(new { }, "Student updated successfully"));
        }

        /// <summary>Delete a student.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _studentService.DeleteStudentAsync(id);
            if (!deleted)
            {
                return NotFound(ApiResponse<object>.FailureResponse($"Student with id {id} was not found."));
            }
            return Ok(ApiResponse<object>.SuccessResponse(new { }, "Student deleted successfully"));
        }
    }
}
