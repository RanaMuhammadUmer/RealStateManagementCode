using ErrorOr;
using RealStateManagement.Application.Dto.Authentication;

namespace RealStateManagement.Application.Common.Repositories.Interfaces;

public interface IUsersService
{
    Task<ErrorOr<AuthenticationResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
   
    Task<ErrorOr<AuthenticationResponse>> RegisterUserAsyn(RegisterRequest request, CancellationToken cancellationToken);
}