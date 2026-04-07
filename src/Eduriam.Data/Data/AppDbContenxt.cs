using Eduriam.Data.Entities;
using Eduriam.Data.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User, Role, int>(options)
{
    public DbSet<UserFollow> Following { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CoursePrerequisite> CoursePrerequisites { get; set; }
    public DbSet<StudyPath> StudyPaths { get; set; }
    public DbSet<StudyPathCourse> StudyPathCourses { get; set; }
    public DbSet<CourseTag> CourseTags { get; set; }
    public DbSet<Chapter> Chapters { get; set; }
    public DbSet<Section> Sections { get; set; }
    public DbSet<UserProduct> UserProducts { get; set; }
    public DbSet<Certificate> Certificates { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<UserLesson> UserLessons { get; set; }
    public DbSet<Atom> Atoms { get; set; }
    public DbSet<StudyBlock> StudyBlocks { get; set; }
    public DbSet<LessonAtom> LessonAtoms { get; set; }
    public DbSet<UserAtomProgress> UserAtomProgress { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<CmsClient> CmsClients { get; set; }
    public DbSet<UserToken> UserRefreshTokens { get; set; }
    public DbSet<Avatar> Avatars { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<ReportContext> ReportContexts { get; set; }
    public DbSet<Chest> Chests { get; set; }
    public DbSet<UserChest> UserChests { get; set; }
    public DbSet<Achievement> Achievements { get; set; }
    public DbSet<UserAchievement> UserAchievements { get; set; }
    public DbSet<ShopItem> ShopItems { get; set; }
    public DbSet<UserShopItem> UserShopItems { get; set; }
    public DbSet<UserNotice> UserNotices { get; set; }
    public DbSet<FeedItem> FeedItems { get; set; }
    public DbSet<FeedItemReaction> FeedItemReactions { get; set; }
    public DbSet<FeedItemSeen> FeedItemSeens { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        builder.Seed();
    }
}
