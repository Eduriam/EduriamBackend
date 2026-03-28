using Eduriam.Application.Models.Sections;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class SectionMapper
{
    public partial SectionModel ToSectionModel(Section section);
    public partial IQueryable<SectionModel> ToSectionModelQueryable(IQueryable<Section> sections);
}
