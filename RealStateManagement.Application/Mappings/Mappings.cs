using AutoMapper;
using RealStateManagement.Application.Dto.Authentication;
using RealStateManagement.Application.Dto.Property;
using RealStateManagement.Domain.Entities.RealState;
using RealStateManagement.Domain.Entities.Users;

namespace RealStateManagement.Application.Mappings
{
    public class Mappings : Profile
    {
        public Mappings()
        {
            CreateMap<User, RegisterRequest>();

            CreateMap<RegisterRequest, User>()
            .ConstructUsing((src, ctx) =>
                new User(
                    src.FirstName,
                    src.LastName,
                    src.Email,
                    ctx.Items["HashPassword"].ToString()!
                )
            );

            CreateMap<User, AuthenticationResponse>()
            .ConstructUsing((src, ctx) =>
                new AuthenticationResponse
                (src.Id, src.FirstName, src.LastName, src.Email, ctx.Items["token"].ToString()!)
             );

            CreateMap<Property, PropertyDto>();
            CreateMap<Favorite, FavoriteDto>();
        }
    }
}
