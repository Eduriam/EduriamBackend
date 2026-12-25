using Eduriam.Data.Entities;
using Eduriam.Data.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<User, Role, int>(options)
{
    private const string AppSchema = "eduriam";

    public DbSet<UserFollow> Following { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductPrerequisite> ProductPrerequisites { get; set; }
    public DbSet<StudyPathProduct> StudyPathProducts { get; set; }
    public DbSet<ProductTag> ProductTags { get; set; }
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
    public DbSet<ExternalApiClient> ExternalApiClients { get; set; }
    public DbSet<UserToken> UserRefreshTokens { get; set; }
    public DbSet<Avatar> Avatars { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<ReportContext> ReportContexts { get; set; }
    public DbSet<Chest> Chests { get; set; }
    public DbSet<UserChest> UserChests { get; set; }
    public DbSet<Achievement> Achievements { get; set; }
    public DbSet<AchievementLevel> AchievementLevels { get; set; }
    public DbSet<UserAchievement> UserAchievements { get; set; }
    public DbSet<ShopItem> ShopItems { get; set; }
    public DbSet<UserShopItem> UserShopItems { get; set; }
    public DbSet<UserNotice> UserNotices { get; set; }
    public DbSet<UserDeviceToken> UserDeviceTokens { get; set; }
    public DbSet<FeedItem> FeedItems { get; set; }
    public DbSet<FeedItemReaction> FeedItemReactions { get; set; }
    public DbSet<FeedItemSeen> FeedItemSeens { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<StudySessionStatistics> StudySessionStatistics { get; set; }
    public DbSet<StudyReminderDelivery> StudyReminderDeliveries { get; set; }
    public DbSet<LeagueTournament> LeagueTournaments { get; set; }
    public DbSet<TournamentGroup> TournamentGroups { get; set; }
    public DbSet<TournamentGroupUser> TournamentGroupUsers { get; set; }
    public DbSet<Preferences> Preferences { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema(AppSchema);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        builder.Entity<Product>().HasIndex(x => x.CmsCourseId).IsUnique();
        builder.Entity<Atom>().HasIndex(x => new { x.CmsCourseId, x.CmsAtomId }).IsUnique();
        builder.Entity<Chapter>().HasQueryFilter(x => !x.CmsArchived);
        builder.Entity<Section>().HasQueryFilter(x => !x.CmsArchived);
        builder.Entity<Lesson>().HasQueryFilter(x => !x.CmsArchived);
        builder.Entity<StudyBlock>().HasQueryFilter(x => !x.CmsArchived);
        builder.Seed();
    }
}
