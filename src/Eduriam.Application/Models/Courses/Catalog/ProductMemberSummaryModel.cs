namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductMemberSummaryModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public bool Premium { get; set; }
    public int? UserProgress { get; set; }
}
