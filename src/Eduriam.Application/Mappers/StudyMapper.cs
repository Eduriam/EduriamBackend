using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class StudyMapper
{
    public partial StudyBlockModel ToStudyBlockModel(StudyBlock block);
    public partial IQueryable<StudyBlockModel> ToStudyBlockModelQueryable(IQueryable<StudyBlock> blocks);

    public partial StudySessionBlockModel ToStudySessionBlockModel(StudyBlock block);
    public partial IQueryable<StudySessionBlockModel> ToStudySessionBlockModelQueryable(IQueryable<StudyBlock> blocks);
    public partial IEnumerable<StudySessionBlockModel> ToStudySessionBlockModels(IEnumerable<StudyBlock> blocks);
}
