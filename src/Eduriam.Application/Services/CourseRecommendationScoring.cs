using Eduriam.Data.Entities;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Services;

public static class CourseRecommendationScoring
{
    public static int ComputeMatchScore(ProductPreferences? prefs, IEnumerable<ProductTag> tags)
    {
        if (prefs is null)
            return 0;

        var list = tags as IReadOnlyList<ProductTag> ?? tags.ToList();

        var score = 0;
        if (prefs.CodingExperience.HasValue
            && list.Any(t => t.Dimension == ProductPreferenceDimension.CodingExperience
                            && t.Value == (int)prefs.CodingExperience.Value))
        {
            score++;
        }

        if (prefs.AreaOfInterest.HasValue
            && list.Any(t => t.Dimension == ProductPreferenceDimension.AreaOfInterest
                            && t.Value == (int)prefs.AreaOfInterest.Value))
        {
            score++;
        }

        if (prefs.UserGoal.HasValue
            && list.Any(t => t.Dimension == ProductPreferenceDimension.UserGoal
                            && t.Value == (int)prefs.UserGoal.Value))
        {
            score++;
        }

        return score;
    }
}
