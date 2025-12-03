using AutoMapper;
using Lib.Server.Dtos;
using LIb.Core.Entities;

namespace Lib.Server.Profiles
{
    public class BookProfile : Profile
    {
        public BookProfile()
        {
            CreateMap<BookDtoRequest, Book>().ReverseMap();
            CreateMap<BookDtoResponse, Book>().ReverseMap();
        }
    }
}
