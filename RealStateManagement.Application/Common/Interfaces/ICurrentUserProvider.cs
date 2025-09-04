using RealStateManagement.Application.Common.Models;

namespace RealStateManagement.Application.Common.Interfaces;

public interface ICurrentUserProvider
{
    CurrentUser GetCurrentUser();
}