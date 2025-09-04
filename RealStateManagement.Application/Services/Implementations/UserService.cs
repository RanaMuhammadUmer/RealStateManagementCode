using AutoMapper;
using ErrorOr;
using Microsoft.Extensions.Logging;
using RealStateManagement.Application.Authentication.Common;
using RealStateManagement.Application.Common.Interfaces;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Application.Dto.Authentication;
using RealStateManagement.Domain.Common.Interfaces;
using RealStateManagement.Domain.Entities.Users;

namespace RealStateManagement.Application.Services.Implementations
{
    public class UserService : BaseService, IUsersService
    {
        private readonly IUsersRepository _usersRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public UserService(IUsersRepository userRepository,
            IPasswordHasher passwordHasher,
            IMapper mapper, IUnitOfWork unitOfWork,
            IJwtTokenGenerator jwtTokenGenerator,
            IServiceProvider serviceProvider,
            ILogger<UserService> logger) : base(serviceProvider, logger)
        {
            _usersRepository = userRepository;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<ErrorOr<AuthenticationResponse>> RegisterUserAsyn(RegisterRequest request, CancellationToken cancellationToken)
        {
            var result = await ValidateAsync<RegisterRequest>(request);

            if (!result.Value)
            {
                return result.Errors;
            }

            if (await _usersRepository.ExistsByEmailAsync(request.Email, cancellationToken))
            {
                return Error.Conflict(description: "User already exists");
            }

            var hashPasswordResult = _passwordHasher.HashPassword(request.Password);

            if (hashPasswordResult.IsError)
            {
                return hashPasswordResult.Errors;
            }

            var user = _mapper.Map<User>(request, opt => opt.Items["HashPassword"] = hashPasswordResult.Value);


            await _usersRepository.AddUserAsync(user, cancellationToken);
            await _unitOfWork.CommitChangesAsync();

            var token = _jwtTokenGenerator.GenerateToken(user);

            return new AuthenticationResponse(user.Id, user.FirstName, user.LastName, user.Email, token);
        }

        public async Task<ErrorOr<AuthenticationResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            var user = await _usersRepository.GetByEmailAsync(request.Email, cancellationToken);

            return user is null || !user.IsCorrectPasswordHash(request.Password, _passwordHasher)
                ? AuthenticationErrors.InvalidCredentials
                : _mapper.Map<AuthenticationResponse>(user,
                opt => opt.Items["token"] = _jwtTokenGenerator.GenerateToken(user));
        }
    }
}
