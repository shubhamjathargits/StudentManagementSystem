using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models.DTOs
{
    /// <summary>
    /// DTO used for the login request.
    /// </summary>
    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
