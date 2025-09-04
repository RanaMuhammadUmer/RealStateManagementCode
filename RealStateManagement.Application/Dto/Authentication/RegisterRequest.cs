namespace RealStateManagement.Application.Dto.Authentication;

public record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password);