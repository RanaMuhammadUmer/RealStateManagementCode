namespace RealStateManagement.Application.Dto.Authentication;

public record LoginRequest(
    string Email,
    string Password);