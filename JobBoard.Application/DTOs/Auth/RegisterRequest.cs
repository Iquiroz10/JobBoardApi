using JobBoard.Domain.Enums;
namespace JobBoard.Application.DTOs.Auth;
public class RegisterRequest
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string FullName { get; set; }
    public required UserRole Role { get; set; } // "Employer" or "JobSeeker"
}