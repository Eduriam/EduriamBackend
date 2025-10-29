using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Entities;

namespace Eduriam.Application.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Exercise, GetExerciseModel>()
            .IncludeAllDerived()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.GetType().Name));
        CreateMap<CreateExerciseModel, Exercise>()
            .IncludeAllDerived();
        CreateMap<Atom, GetLessonItemInLessonModel>();
    }
}