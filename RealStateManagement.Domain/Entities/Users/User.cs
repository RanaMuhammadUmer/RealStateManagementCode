using RealStateManagement.Domain.Common.Interfaces;
using RealStateManagement.Domain.Entities.Common;

namespace RealStateManagement.Domain.Entities.Users;

public class User : BaseEntity
{
    public string FirstName { get; } = null!;
    public string LastName { get; } = null!;
    public string Email { get; } = null!;

    private readonly string Password = null!;

    public User(
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        Guid? id = null)
            : base(id ?? Guid.NewGuid())
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = passwordHash;
    }

    public bool IsCorrectPasswordHash(string password, IPasswordHasher passwordHasher)
    {
        return passwordHasher.IsCorrectPassword(password, this.Password);
    }

    private User() { }
}