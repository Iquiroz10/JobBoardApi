using JobBoard.Domain.Enums;
namespace JobBoard.Application.DTOs.Auth;

public class AuthResponse
{
    public required string Token { get; set; }
    public required string FullName { get; set; }
    public required string Email { get; set; }
    public required UserRole Role { get; set; }
}