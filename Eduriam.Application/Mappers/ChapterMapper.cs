using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class ChapterMapper
{
    public partial ChapterModel ToChapterModel(Chapter chapter);
    public partial IQueryable<ChapterModel> ToChapterModelQueryable(IQueryable<Chapter> chapters);
}
