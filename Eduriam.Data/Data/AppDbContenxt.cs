using Eduriam.Data.Entities;
using Eduriam.Data.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Data;

public class AppDbContenxt(DbContextOptions<AppDbContenxt> options) : IdentityDbContext<User, Role, int>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContenxt).Assembly);
        
        DataSeeder.SeedData(builder);
    }

    public DbSet<UserFollow> Following { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<UserCourse> UserCourses { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<UserLesson> UserLessons { get; set; }
    public DbSet<Atom> LessonItems { get; set; }
    public DbSet<LessonAtoms> LessonItemsLessons { get; set; }
    public DbSet<UserAtomProgress> UserLessonItems { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
}
