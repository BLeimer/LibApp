using AutoMapper;
using Lib.Server.Dtos;
using LIb.Core.Entities;

namespace Lib.Server.Profiles
{
    public class AuthorProfile : Profile
    {
        public AuthorProfile()
        {
            CreateMap<AuthorDtoResponse, Author>().ReverseMap();
            CreateMap<AuthorDtoRequest, Author>().ReverseMap();
        }
    }
}
