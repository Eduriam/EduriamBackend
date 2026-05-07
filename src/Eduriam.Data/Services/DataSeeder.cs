using System.Text.Json;
using System.Text.Json.Serialization;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Services;
internal static class DataSeeder
{
    private static readonly JsonSerializerOptions ShopItemImageSeedJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static ModelBuilder Seed(this ModelBuilder builder)
        => builder.SeedRoles()
            .SeedChests()
            .SeedAchievements()
            .SeedShopItems();

    private static ModelBuilder SeedRoles(this ModelBuilder builder)
    {
        builder.Entity<Role>()
            .HasData(
                new Role
                {
                    Id = 1,
                    Name = nameof(UserRole.User),
                    NormalizedName = nameof(UserRole.User).ToUpperInvariant(),
                    ConcurrencyStamp = "79512724-002f-48dd-a350-e2c9da58c16e"
                },
                new Role
                {
                    Id = 2,
                    Name = nameof(UserRole.PremiumUser),
                    NormalizedName = nameof(UserRole.PremiumUser).ToUpperInvariant(),
                    ConcurrencyStamp = "b4c54af3-d853-4b4f-a1aa-edbb4b1c2a48"
                },
                new Role
                {
                    Id = 3,
                    Name = nameof(UserRole.Admin),
                    NormalizedName = nameof(UserRole.Admin).ToUpperInvariant(),
                    ConcurrencyStamp = "0445887c-fe78-447d-8543-cfab7c52be9b"
                }
            );
        return builder;
    }

    private static ModelBuilder SeedChests(this ModelBuilder builder)
    {
        builder.Entity<Chest>()
            .HasData(new Chest
            {
                Id = 1,
                Name = "Basic chest",
                MinValue = 10,
                MaxValue = 25
            });

        return builder;
    }

    private static ModelBuilder SeedAchievements(this ModelBuilder builder)
    {
        builder.Entity<Achievement>()
            .HasData(
                new Achievement
                {
                    Id = 1,
                    Name = "Lesson Master",
                    Description = "Complete lessons to reach each tier.",
                    Type = AchievementType.LessonCompletions,
                },
                new Achievement
                {
                    Id = 2,
                    Name = "Mastery Builder",
                    Description = "Complete reviews to reach each tier.",
                    Type = AchievementType.ReviewCompletions,
                },
                new Achievement
                {
                    Id = 3,
                    Name = "Course Explorer",
                    Description = "Finish courses to reach each tier.",
                    Type = AchievementType.CourseCompletions,
                },
                new Achievement
                {
                    Id = 4,
                    Name = "Streak Keeper",
                    Description = "Maintain your daily streak to reach each tier.",
                    Type = AchievementType.StreakDays,
                },
                new Achievement
                {
                    Id = 5,
                    Name = "Perfect Performer",
                    Description = "Complete lessons with a perfect score to reach each tier.",
                    Type = AchievementType.PerfectLessonCompletions,
                },
                new Achievement
                {
                    Id = 6,
                    Name = "Supportive Friend",
                    Description = "Send reactions in the feed to reach each tier.",
                    Type = AchievementType.FeedReactions,
                },
                new Achievement
                {
                    Id = 7,
                    Name = "League Climber",
                    Description = "Reach higher leagues from Iron to Mythic.",
                    Type = AchievementType.LeagueTier,
                },
                new Achievement
                {
                    Id = 8,
                    Name = "Rising Competitor",
                    Description = "Finish 1st in any league.",
                    Type = AchievementType.LeagueFirstPlaceAny,
                },
                new Achievement
                {
                    Id = 9,
                    Name = "League Legend",
                    Description = "Finish 1st in the highest league.",
                    Type = AchievementType.LeagueFirstPlaceMythic,
                });

        builder.Entity<AchievementLevel>()
            .HasData(
                new AchievementLevel { Id = 1, AchievementId = 1, LevelOrder = 1, Goal = 10 },
                new AchievementLevel { Id = 2, AchievementId = 1, LevelOrder = 2, Goal = 25 },
                new AchievementLevel { Id = 3, AchievementId = 1, LevelOrder = 3, Goal = 50 },
                new AchievementLevel { Id = 4, AchievementId = 1, LevelOrder = 4, Goal = 100 },
                new AchievementLevel { Id = 5, AchievementId = 1, LevelOrder = 5, Goal = 250 },
                new AchievementLevel { Id = 6, AchievementId = 1, LevelOrder = 6, Goal = 500 },
                new AchievementLevel { Id = 7, AchievementId = 1, LevelOrder = 7, Goal = 1000 },
                new AchievementLevel { Id = 8, AchievementId = 2, LevelOrder = 1, Goal = 1 },
                new AchievementLevel { Id = 9, AchievementId = 2, LevelOrder = 2, Goal = 10 },
                new AchievementLevel { Id = 10, AchievementId = 2, LevelOrder = 3, Goal = 25 },
                new AchievementLevel { Id = 11, AchievementId = 2, LevelOrder = 4, Goal = 50 },
                new AchievementLevel { Id = 12, AchievementId = 2, LevelOrder = 5, Goal = 100 },
                new AchievementLevel { Id = 13, AchievementId = 2, LevelOrder = 6, Goal = 250 },
                new AchievementLevel { Id = 14, AchievementId = 2, LevelOrder = 7, Goal = 500 },
                new AchievementLevel { Id = 15, AchievementId = 2, LevelOrder = 8, Goal = 1000 },
                new AchievementLevel { Id = 16, AchievementId = 3, LevelOrder = 1, Goal = 1 },
                new AchievementLevel { Id = 17, AchievementId = 3, LevelOrder = 2, Goal = 3 },
                new AchievementLevel { Id = 18, AchievementId = 3, LevelOrder = 3, Goal = 5 },
                new AchievementLevel { Id = 19, AchievementId = 3, LevelOrder = 4, Goal = 10 },
                new AchievementLevel { Id = 20, AchievementId = 4, LevelOrder = 1, Goal = 3 },
                new AchievementLevel { Id = 21, AchievementId = 4, LevelOrder = 2, Goal = 7 },
                new AchievementLevel { Id = 22, AchievementId = 4, LevelOrder = 3, Goal = 14 },
                new AchievementLevel { Id = 23, AchievementId = 4, LevelOrder = 4, Goal = 30 },
                new AchievementLevel { Id = 24, AchievementId = 4, LevelOrder = 5, Goal = 50 },
                new AchievementLevel { Id = 25, AchievementId = 4, LevelOrder = 6, Goal = 100 },
                new AchievementLevel { Id = 26, AchievementId = 4, LevelOrder = 7, Goal = 180 },
                new AchievementLevel { Id = 27, AchievementId = 4, LevelOrder = 8, Goal = 365 },
                new AchievementLevel { Id = 28, AchievementId = 4, LevelOrder = 9, Goal = 730 },
                new AchievementLevel { Id = 29, AchievementId = 4, LevelOrder = 10, Goal = 1000 },
                new AchievementLevel { Id = 30, AchievementId = 5, LevelOrder = 1, Goal = 1 },
                new AchievementLevel { Id = 31, AchievementId = 5, LevelOrder = 2, Goal = 3 },
                new AchievementLevel { Id = 32, AchievementId = 5, LevelOrder = 3, Goal = 10 },
                new AchievementLevel { Id = 33, AchievementId = 5, LevelOrder = 4, Goal = 25 },
                new AchievementLevel { Id = 34, AchievementId = 5, LevelOrder = 5, Goal = 50 },
                new AchievementLevel { Id = 35, AchievementId = 5, LevelOrder = 6, Goal = 100 },
                new AchievementLevel { Id = 36, AchievementId = 5, LevelOrder = 7, Goal = 250 },
                new AchievementLevel { Id = 37, AchievementId = 6, LevelOrder = 1, Goal = 1 },
                new AchievementLevel { Id = 38, AchievementId = 6, LevelOrder = 2, Goal = 5 },
                new AchievementLevel { Id = 39, AchievementId = 6, LevelOrder = 3, Goal = 20 },
                new AchievementLevel { Id = 40, AchievementId = 6, LevelOrder = 4, Goal = 50 },
                new AchievementLevel { Id = 41, AchievementId = 6, LevelOrder = 5, Goal = 100 },
                new AchievementLevel { Id = 42, AchievementId = 7, LevelOrder = 1, Goal = (int)LeagueType.Iron },
                new AchievementLevel { Id = 43, AchievementId = 7, LevelOrder = 2, Goal = (int)LeagueType.Bronze },
                new AchievementLevel { Id = 44, AchievementId = 7, LevelOrder = 3, Goal = (int)LeagueType.Silver },
                new AchievementLevel { Id = 45, AchievementId = 7, LevelOrder = 4, Goal = (int)LeagueType.Gold },
                new AchievementLevel { Id = 46, AchievementId = 7, LevelOrder = 5, Goal = (int)LeagueType.Platinum },
                new AchievementLevel { Id = 47, AchievementId = 7, LevelOrder = 6, Goal = (int)LeagueType.Emerald },
                new AchievementLevel { Id = 48, AchievementId = 7, LevelOrder = 7, Goal = (int)LeagueType.Ruby },
                new AchievementLevel { Id = 49, AchievementId = 7, LevelOrder = 8, Goal = (int)LeagueType.Sapphire },
                new AchievementLevel { Id = 50, AchievementId = 7, LevelOrder = 9, Goal = (int)LeagueType.Diamond },
                new AchievementLevel { Id = 51, AchievementId = 7, LevelOrder = 10, Goal = (int)LeagueType.Mythic },
                new AchievementLevel { Id = 52, AchievementId = 8, LevelOrder = 1, Goal = 1 },
                new AchievementLevel { Id = 53, AchievementId = 9, LevelOrder = 1, Goal = 1 });

        return builder;
    }

    private static ModelBuilder SeedShopItems(this ModelBuilder builder)
    {
        builder.Entity<ShopItem>()
            .HasData(
                CreateStreakFreezeShopItem(2001, "Streak freeze", 100m, "streak-freeze-1"),
                CreateAvatarShopItem(1001, "Oči 1", 0m, "avatar-eyes-1", new ShopAvatarSubsetSeed(Eyes: AvatarEyes.Eyes1)),
                CreateAvatarShopItem(1002, "Oči 2", 300m, "avatar-eyes-2", new ShopAvatarSubsetSeed(Eyes: AvatarEyes.Eyes2)),
                CreateAvatarShopItem(1003, "Výraz 1", 0m, "avatar-expression-1", new ShopAvatarSubsetSeed(Expression: AvatarExpression.Expression1)),
                CreateAvatarShopItem(1004, "Výraz 2", 300m, "avatar-expression-2", new ShopAvatarSubsetSeed(Expression: AvatarExpression.Expression2)),
                CreateAvatarShopItem(1005, "Účes 1", 0m, "avatar-hair-1", new ShopAvatarSubsetSeed(Hair: AvatarHair.Hair1)),
                CreateAvatarShopItem(1006, "Účes 2", 300m, "avatar-hair-2", new ShopAvatarSubsetSeed(Hair: AvatarHair.Hair2)),
                CreateAvatarShopItem(1007, "Žádné", 0m, "avatar-hair-none", new ShopAvatarSubsetSeed(Hair: AvatarHair.None)),
                CreateAvatarShopItem(1008, "Brýle 1", 0m, "avatar-accessories-1", new ShopAvatarSubsetSeed(Accessories: AvatarAccessories.Glasses1)),
                CreateAvatarShopItem(1009, "Žádné", 0m, "avatar-accessories-none", new ShopAvatarSubsetSeed(Accessories: AvatarAccessories.None)),
                CreateAvatarShopItem(1010, "Vousy 1", 0m, "avatar-beard-1", new ShopAvatarSubsetSeed(Beard: AvatarBeard.Beard1)),
                CreateAvatarShopItem(1011, "Vousy 2", 300m, "avatar-beard-2", new ShopAvatarSubsetSeed(Beard: AvatarBeard.Beard2)),
                CreateAvatarShopItem(1012, "Žádné", 0m, "avatar-beard-none", new ShopAvatarSubsetSeed(Beard: AvatarBeard.None)),
                CreateAvatarShopItem(1013, "Klobouk 1", 0m, "avatar-headwear-1", new ShopAvatarSubsetSeed(Headwear: AvatarHeadwear.Hat1)),
                CreateAvatarShopItem(1014, "Klobouk 2", 600m, "avatar-headwear-2", new ShopAvatarSubsetSeed(Headwear: AvatarHeadwear.Hat2)),
                CreateAvatarShopItem(1015, "Žádné", 0m, "avatar-headwear-none", new ShopAvatarSubsetSeed(Headwear: AvatarHeadwear.None)),
                CreateAvatarShopItem(1016, "Tričko 1", 0m, "avatar-clothing-1", new ShopAvatarSubsetSeed(Clothing: AvatarClothing.Shirt1)),
                CreateAvatarShopItem(1017, "Tričko 2", 300m, "avatar-clothing-2", new ShopAvatarSubsetSeed(Clothing: AvatarClothing.Shirt2)));

        return builder;
    }

    private static ShopItem CreateStreakFreezeShopItem(int id, string name, decimal price, string imageId)
        => new()
        {
            Id = id,
            Name = name,
            Price = price,
            Type = ShopItemType.StreakFreeze,
            ImageJson = SerializeShopItemImage(
                new ShopItemImageSeed(
                    imageId,
                    ShopImageKind.Illustration,
                    Illustration: new ShopIllustrationSubsetSeed(ShopIllustrationKind.StreakFreeze))),
            RequiredAchievementId = null,
            MaxPurchasesPerUser = 2
        };

    private static ShopItem CreateAvatarShopItem(int id, string name, decimal price, string imageId, ShopAvatarSubsetSeed avatar)
        => new()
        {
            Id = id,
            Name = name,
            Price = price,
            Type = ShopItemType.AvatarCosmetic,
            ImageJson = SerializeShopItemImage(new ShopItemImageSeed(imageId, ShopImageKind.Avatar, Avatar: avatar)),
            RequiredAchievementId = null,
            MaxPurchasesPerUser = 1
        };

    private static string SerializeShopItemImage(ShopItemImageSeed model)
        => JsonSerializer.Serialize(model, ShopItemImageSeedJsonOptions);

    private sealed record ShopItemImageSeed(
        string Id,
        ShopImageKind Kind,
        ShopIllustrationSubsetSeed? Illustration = null,
        ShopAvatarSubsetSeed? Avatar = null);

    private sealed record ShopIllustrationSubsetSeed(ShopIllustrationKind Kind);

    private sealed record ShopAvatarSubsetSeed(
        AvatarEyes? Eyes = null,
        AvatarExpression? Expression = null,
        AvatarHair? Hair = null,
        AvatarAccessories? Accessories = null,
        AvatarBeard? Beard = null,
        AvatarHeadwear? Headwear = null,
        AvatarClothing? Clothing = null);
}
