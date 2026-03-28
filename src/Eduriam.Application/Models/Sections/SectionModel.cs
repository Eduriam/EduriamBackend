namespace Eduriam.Application.Models.Sections;

public class SectionModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public int ChapterId { get; set; }
    public int Order { get; set; }
}
