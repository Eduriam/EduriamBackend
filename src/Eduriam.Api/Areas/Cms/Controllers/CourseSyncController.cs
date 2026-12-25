using System.Text.Json;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Services.Implementations;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public sealed class CourseSyncController(CmsCourseImportService importer, IConfiguration configuration,
    IWebHostEnvironment environment) : BaseCmsApiController
{
    [HttpPut("{courseId:guid}")]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CmsCourseRevisionResult>> Apply(Guid courseId, CmsCourseRevision revision, CancellationToken token)
    {
        var destination = ReadDestination(configuration, environment);
        if (destination is not ("stage" or "prod")) return NotFound();
        if (revision.Destination != destination) return Conflict("The course revision targets another environment.");
        if (courseId != revision.CourseId || !Valid(revision)) return BadRequest("Invalid course revision.");
        return Ok(await importer.ApplyAsync(revision, token));
    }

    internal static string? ReadDestination(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var destination = configuration["CourseSync:Destination"];
        if (environment.IsStaging() && destination != "stage" || environment.IsProduction() && destination != "prod")
            return null;
        return destination is "stage" or "prod" ? destination : null;
    }

    private static bool Valid(CmsCourseRevision model)
    {
        if (model.CourseId == Guid.Empty || model.Revision <= 0 || !Text(model.Name, Product.NameMaxLength)
            || !Text(model.Description, Product.DescriptionMaxLength) || !Text(model.LogoId, Product.LogoIdMaxLength)
            || !Text(model.ThumbnailUrl, Lesson.ThumbnailUrlMaxLength)
            || !Uri.TryCreate(model.ThumbnailUrl, UriKind.Absolute, out var thumbnail) || thumbnail.Scheme is not ("http" or "https")
            || model.Chapters is not { Count: > 0 } || model.Atoms is not { Count: > 0 })
            return false;

        var chapters = new HashSet<int>();
        var sections = new HashSet<int>();
        var lessons = new HashSet<int>();
        var atoms = new HashSet<Guid>();
        var used = new HashSet<Guid>();
        foreach (var atom in model.Atoms)
        {
            if (atom is null || atom.Id == Guid.Empty || !atoms.Add(atom.Id) || !Text(atom.Objective, Atom.ObjectiveNameMaxLength)
                || !HasArray(atom.Explanation, "scenes") || atom.Exercises is not { Count: > 0 }) return false;
            var keys = new HashSet<string>();
            foreach (var exercise in atom.Exercises)
                if (exercise is null || !Text(exercise.Key, 300) || !keys.Add(exercise.Key)
                    || !HasArray(exercise.Content, "components")) return false;
        }
        foreach (var chapter in model.Chapters)
        {
            if (chapter is null || chapter.Id <= 0 || !chapters.Add(chapter.Id) || !Text(chapter.Name, Chapter.NameMaxLength)
                || chapter.Sections is null) return false;
            foreach (var section in chapter.Sections)
            {
                if (section is null || section.Id <= 0 || !sections.Add(section.Id) || !Text(section.Name, Section.NameMaxLength)
                    || section.Lessons is null) return false;
                foreach (var lesson in section.Lessons)
                {
                    if (lesson is null || lesson.Id <= 0 || !lessons.Add(lesson.Id) || !Text(lesson.Name, Lesson.NameMaxLength)
                        || lesson.Groups is not { Count: > 0 }) return false;
                    var placed = new HashSet<Guid>();
                    foreach (var group in lesson.Groups)
                    {
                        if (group is not { Count: > 0 }) return false;
                        foreach (var atom in group)
                        {
                            if (!atoms.Contains(atom) || !placed.Add(atom)) return false;
                            used.Add(atom);
                        }
                    }
                }
            }
        }
        return lessons.Count > 0 && used.SetEquals(atoms);
    }

    private static bool Text(string? value, int limit) => !string.IsNullOrWhiteSpace(value) && value.Length <= limit;

    private static bool HasArray(JsonDocument? document, string key)
        => document?.RootElement is { ValueKind: JsonValueKind.Object } root && root.TryGetProperty(key, out var items)
            && items.ValueKind == JsonValueKind.Array && items.GetArrayLength() > 0;
}
