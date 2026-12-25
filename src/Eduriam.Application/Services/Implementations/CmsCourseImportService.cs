using System.Text.Json;
using Eduriam.Application.Models.Courses;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public sealed class CmsCourseImportService(AppDbContext db)
{
    public async Task<CmsCourseRevisionResult> ApplyAsync(CmsCourseRevision model, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({model.CourseId.ToString()}, 1963570271))", token);

        var product = await db.Products.IgnoreQueryFilters()
            .Include(x => x.Chapters).ThenInclude(x => x.Sections).ThenInclude(x => x.Lessons).ThenInclude(x => x.LessonAtoms)
            .AsSplitQuery().SingleOrDefaultAsync(x => x.CmsCourseId == model.CourseId, token);
        if (product?.CmsRevision is long current && current >= model.Revision)
            return new(current, false);

        if (product is null)
        {
            product = new Product { Type = ProductType.Course, CmsCourseId = model.CourseId };
            db.Products.Add(product);
        }

        product.Name = model.Name;
        product.Description = model.Description;
        product.ThumbnailUrl = model.ThumbnailUrl;
        product.LogoId = model.LogoId;
        product.CmsRevision = model.Revision;

        var atoms = await db.Atoms.IgnoreQueryFilters().Include(x => x.StudyBlocks)
            .Where(x => x.CmsCourseId == model.CourseId).ToDictionaryAsync(x => x.CmsAtomId!.Value, token);
        foreach (var atom in atoms.Values)
            foreach (var block in atom.StudyBlocks)
                block.CmsArchived = true;
        foreach (var source in model.Atoms)
        {
            if (!atoms.TryGetValue(source.Id, out var atom))
            {
                atom = new Atom { CmsCourseId = model.CourseId, CmsAtomId = source.Id };
                db.Atoms.Add(atom);
                atoms.Add(source.Id, atom);
            }
            atom.ObjectiveName = source.Objective;
            SetBlock(atom, "explanation", StudyBlockType.Explanation, StudyBlockMode.Learn, 0, source.Explanation);
            var order = 0;
            foreach (var exercise in source.Exercises)
            {
                SetBlock(atom, exercise.Key, StudyBlockType.Exercise, StudyBlockMode.Learn, order, exercise.Content);
                SetBlock(atom, exercise.Key, StudyBlockType.Exercise, StudyBlockMode.Review, order++, exercise.Content);
            }
        }

        var chapters = product.Chapters.Where(x => x.CmsId.HasValue).ToDictionary(x => x.CmsId!.Value);
        var sections = chapters.Values.SelectMany(x => x.Sections).Where(x => x.CmsId.HasValue).ToDictionary(x => x.CmsId!.Value);
        var lessons = sections.Values.SelectMany(x => x.Lessons).Where(x => x.CmsId.HasValue).ToDictionary(x => x.CmsId!.Value);
        foreach (var chapter in chapters.Values) chapter.CmsArchived = true;
        foreach (var section in sections.Values) section.CmsArchived = true;
        foreach (var lesson in lessons.Values) lesson.CmsArchived = true;

        foreach (var (sourceChapter, chapterOrder) in model.Chapters.Select((value, order) => (value, order)))
        {
            if (!chapters.TryGetValue(sourceChapter.Id, out var chapter))
            {
                chapter = new Chapter { CmsId = sourceChapter.Id, Product = product };
                db.Chapters.Add(chapter);
            }
            chapter.Name = sourceChapter.Name;
            chapter.Order = chapterOrder;
            chapter.CmsArchived = false;
            foreach (var (sourceSection, sectionOrder) in sourceChapter.Sections.Select((value, order) => (value, order)))
            {
                if (!sections.TryGetValue(sourceSection.Id, out var section))
                {
                    section = new Section { CmsId = sourceSection.Id };
                    db.Sections.Add(section);
                }
                section.Chapter = chapter;
                section.Name = sourceSection.Name;
                section.Order = sectionOrder;
                section.CmsArchived = false;
                foreach (var (sourceLesson, lessonOrder) in sourceSection.Lessons.Select((value, order) => (value, order)))
                {
                    if (!lessons.TryGetValue(sourceLesson.Id, out var lesson))
                    {
                        lesson = new Lesson { CmsId = sourceLesson.Id };
                        db.Lessons.Add(lesson);
                    }
                    lesson.Section = section;
                    lesson.Name = sourceLesson.Name;
                    lesson.ThumbnailUrl = model.ThumbnailUrl;
                    lesson.Order = lessonOrder;
                    lesson.CmsArchived = false;
                    SetPlacements(lesson, sourceLesson.Groups, atoms);
                }
            }
        }

        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return new(model.Revision, true);
    }

    private void SetPlacements(Lesson lesson, IReadOnlyList<IReadOnlyList<Guid>> groups, Dictionary<Guid, Atom> atoms)
    {
        var retained = groups.SelectMany(x => x).Select(id => atoms[id].Id).ToHashSet();
        foreach (var existing in lesson.LessonAtoms.Where(x => !retained.Contains(x.AtomId)).ToList())
            db.LessonAtoms.Remove(existing);

        var order = 0;
        foreach (var (group, index) in groups.Select((value, groupOrder) => (value, groupOrder)))
        foreach (var id in group)
        {
            var atom = atoms[id];
            var placement = atom.Id == 0 ? null : lesson.LessonAtoms.SingleOrDefault(x => x.AtomId == atom.Id);
            if (placement is null)
            {
                placement = new LessonAtom { Lesson = lesson, Atom = atom };
                db.LessonAtoms.Add(placement);
            }
            placement.Order = order++;
            placement.CmsGroupOrder = index;
        }
    }

    private static void SetBlock(Atom atom, string key, StudyBlockType type, StudyBlockMode mode, int order, JsonDocument content)
    {
        var block = atom.StudyBlocks.SingleOrDefault(x => x.CmsKey == key && x.Type == type && x.Mode == mode);
        if (block is null)
        {
            block = new StudyBlock { CmsKey = key, Type = type, Mode = mode };
            atom.StudyBlocks.Add(block);
        }
        block.Order = order;
        block.Content = content;
        block.CmsArchived = false;
    }
}
