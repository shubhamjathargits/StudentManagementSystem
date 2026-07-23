namespace StudentManagementAPI.Models.DTOs
{
    /// <summary>
    /// DTO used to return student data to the client.
    /// </summary>
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Course { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}
