using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class LessonMapper
{
    [MapperIgnoreTarget(nameof(GetLessonModel.BackgroundImageUrl))]
    [MapperIgnoreTarget(nameof(GetLessonModel.VideoId))]
    [MapperIgnoreTarget(nameof(GetLessonModel.Icon))]
    [MapperIgnoreTarget(nameof(GetLessonModel.OrderOnMap))]
    [MapperIgnoreTarget(nameof(GetLessonModel.LessonItems))]
    public partial GetLessonModel ToGetLessonModel(Lesson lesson);
    public partial LessonModel ToLessonModel(Lesson lesson);

    public partial IQueryable<LessonModel> ToLessonModelQueryable(IQueryable<Lesson> lessons);
    public partial IEnumerable<LessonModel> ToLessonModels(IEnumerable<Lesson> lessons);
}
