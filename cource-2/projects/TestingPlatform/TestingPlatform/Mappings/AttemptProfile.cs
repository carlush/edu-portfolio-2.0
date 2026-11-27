using AutoMapper;
using practice.Requests.Attempt;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Requests.Attempt;

namespace practice.Mappings;

public class AttemptProfile : Profile
{
    public AttemptProfile()
    {
        CreateMap<CreateAttemptRequest, AttemptDto>();
        CreateMap<UpdateAttemptRequest, AttemptDto>();
    }
}