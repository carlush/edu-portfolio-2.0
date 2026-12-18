using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastructure.Mappings
{
    public class AttemptProfile : Profile
    {
        public AttemptProfile()
        {
            CreateMap<DateTimeOffset, DateTime>().ConvertUsing(src => src.UtcDateTime);
            CreateMap<DateTime, DateTimeOffset>().ConvertUsing(src => new DateTimeOffset(src));
            CreateMap<Attempt, AttemptDto>().ReverseMap();
        }
    }
}