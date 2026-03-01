using AutoMapper;
using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Models.Exercises;
using Eduriam.Data.Entities;

namespace Eduriam.Application.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Exercise, GetExerciseModel>()
            .IncludeAllDerived()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.GetType().Name));
        CreateMap<ExerciseCreateModel, Exercise>()
            .IncludeAllDerived();
        CreateMap<Atom, GetLessonItemInLessonModel>();
    }
}
