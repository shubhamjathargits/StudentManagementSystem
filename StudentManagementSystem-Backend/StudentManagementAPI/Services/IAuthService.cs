using StudentManagementAPI.Models.DTOs;

namespace StudentManagementAPI.Services
{
    /// <summary>
    /// Service contract for authentication logic.
    /// </summary>
    public interface IAuthService
    {
        string? Authenticate(LoginDto login);
    }
}
