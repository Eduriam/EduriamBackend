using System.Text.Json;

namespace Eduriam.Application.Models.Courses;

public sealed record CmsCourseRevision(string Destination, Guid CourseId, long Revision, string Name,
    string Description, string ThumbnailUrl, string LogoId, IReadOnlyList<CmsCourseChapter> Chapters,
    IReadOnlyList<CmsCourseAtom> Atoms);

public sealed record CmsCourseChapter(int Id, string Name, IReadOnlyList<CmsCourseSection> Sections);
public sealed record CmsCourseSection(int Id, string Name, IReadOnlyList<CmsCourseLesson> Lessons);
public sealed record CmsCourseLesson(int Id, string Name, IReadOnlyList<IReadOnlyList<Guid>> Groups);
public sealed record CmsCourseAtom(Guid Id, string Objective, JsonDocument Explanation, IReadOnlyList<CmsCourseExercise> Exercises);
public sealed record CmsCourseExercise(string Key, JsonDocument Content);
public sealed record CmsCourseRevisionResult(long Revision, bool Applied);
