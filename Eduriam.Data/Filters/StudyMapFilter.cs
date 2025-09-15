using Eduriam.Data.Entities.Enums;

namespace Eduriam.Data.Filters
{
    public class StudyMapFilter
    {
        public LessonLevel? Level { get; set; }
        public int? Page {  get; set; }
        public int? Limit { get; set;}
    }
}
