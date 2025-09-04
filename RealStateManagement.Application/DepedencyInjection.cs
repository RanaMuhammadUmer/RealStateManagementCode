using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RealStateManagement.Application.Common.Repositories.Interfaces;
using RealStateManagement.Application.Services.Implementations;
using RealStateManagement.Application.Services.Interfaces;

namespace RealStateManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection));

        services.AddScoped<IUsersService, UserService>();
        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IFavoritesServices, FavoriteService>();

        services.AddValidatorsFromAssemblyContaining<BaseService>();
        return services;
    }
}