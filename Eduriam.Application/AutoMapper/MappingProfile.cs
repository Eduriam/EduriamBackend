using AutoMapper;
using Eduriam.Application.Models.Exercises.Inbound;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Exercises;

namespace Eduriam.Application.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Exercise, GetExerciseModel>()
            .IncludeAllDerived()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.GetType().Name));

        CreateMap<BuildWordExercise, GetBuildWordExerciseModel>();
        CreateMap<FillInSentenceExercise, GetFillInSentenceExerciseModel>();
        CreateMap<FillInTableExercise, GetFillInTableExerciseModel>();
        CreateMap<ListeningExercise, GetListeningExerciseModel>();
        CreateMap<ReadAloudExercise, GetReadAloudExerciseModel>();
        CreateMap<ReadingExercise, GetReadingExerciseModel>();
        CreateMap<RepeatAudioExercise, GetRepeatAudioExerciseModel>();
        CreateMap<ShortListeningExercise, GetShortListeningExerciseModel>();
        CreateMap<SpeechExercise, GetSpeechExerciseModel>();
        CreateMap<TextExercise, GetTextExerciseModel>();

        CreateMap<CreateExerciseModel, Exercise>()
            .IncludeAllDerived();

        CreateMap<CreateBuildWordExerciseModel, BuildWordExercise>();
        CreateMap<CreateFillInSentenceExerciseModel, FillInSentenceExercise>();
        CreateMap<CreateFillInTableExerciseModel, FillInTableExercise>();
        CreateMap<CreateListeningExerciseModel, ListeningExercise>();
        CreateMap<CreateReadAloudExerciseModel, ReadAloudExercise>();
        CreateMap<CreateReadingExerciseModel, ReadingExercise>();
        CreateMap<CreateRepeatAudioExerciseModel, RepeatAudioExercise>();
        CreateMap<CreateShortListeningExerciseModel, ShortListeningExercise>();
        CreateMap<CreateSpeechExerciseModel, SpeechExercise>();
        CreateMap<CreateTextExerciseModel, TextExercise>();

        CreateMap<LessonItem, GetLessonItemInLessonModel>()
            .Include<Word, GetWordInLessonModel>();

        CreateMap<Word, GetWordInLessonModel>();
    }
}