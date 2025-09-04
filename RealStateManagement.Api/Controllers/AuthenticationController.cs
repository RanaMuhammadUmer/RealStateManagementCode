using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealStateManagement.Application.Authentication.Common;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Application.Dto.Authentication;

namespace RealStateManagement.Api.Controllers;

[Route("[controller]")]
[AllowAnonymous]
public class AuthenticationController : ApiController
{
    private readonly IUsersService _usersService;
    private readonly ILogger<AuthenticationController> _logger;

    public AuthenticationController(IUsersService usersService, ILogger<AuthenticationController> logger)
    {
        _usersService = usersService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {

        var authResult = await _usersService.RegisterUserAsyn(request, cancellationToken);

        return authResult.Match(
            authResult => base.Ok(authResult),
            Problem);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var authResult = await _usersService.LoginAsync(request, cancellationToken);

        if (authResult.IsError && authResult.FirstError == AuthenticationErrors.InvalidCredentials)
        {
            return Problem(
                detail: authResult.FirstError.Description,
                statusCode: StatusCodes.Status401Unauthorized);
        }

        return authResult.Match(
            authResult => Ok(authResult),
            Problem);
    }
}