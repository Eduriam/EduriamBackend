using Eduriam.Application.Models.Atoms;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class AtomMapper
{
    public partial GetLessonItemInLessonModel ToGetLessonItemInLessonModel(Atom atom);
    public partial IEnumerable<GetLessonItemInLessonModel> ToGetLessonItemInLessonModels(IEnumerable<Atom> atoms);

    public partial AtomModel ToAtomModel(Atom atom);
    public partial IQueryable<AtomModel> ToAtomModelQueryable(IQueryable<Atom> atoms);
}
