using Eduriam.Data.Entities.Relations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configs
{
    public class UserCourseConfiguration : IEntityTypeConfiguration<UserCourse>
    {
        public void Configure(EntityTypeBuilder<UserCourse> builder)
        {
            builder
            .HasOne(uc => uc.SelectedLesson)
            .WithMany()
            .HasForeignKey(uc => uc.SelectedLessonId)
            .IsRequired(false);
        }
    }
}
