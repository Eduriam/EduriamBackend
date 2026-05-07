using System.Text.Json;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class AtomsServiceTests
{
    [Fact]
    public async Task CreateAtomAsync_PersistsAndReturnsId()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var id = await service.CreateAtomAsync(new AtomCreateModel { ObjectiveName = "New objective" });

        // Assert
        var atom = await db.Atoms.SingleAsync(a => a.Id == id);
        atom.ObjectiveName.Should().Be("New objective");
    }

    [Fact]
    public async Task UpdateAtomAsync_WhenFound_UpdatesObjectiveName()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Atoms.Add(new Atom { ObjectiveName = "Old" });
        await db.SaveChangesAsync();
        var atomId = (await db.Atoms.SingleAsync()).Id;
        var service = new AtomsService(db, new AtomMapper());

        // Act
        await service.UpdateAtomAsync(atomId, new AtomUpdateModel { ObjectiveName = "New" });

        // Assert
        (await db.Atoms.SingleAsync()).ObjectiveName.Should().Be("New");
    }

    [Fact]
    public async Task UpdateAtomAsync_WhenMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var act = () => service.UpdateAtomAsync(999, new AtomUpdateModel { ObjectiveName = "X" });

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Atoms.AtomNotFound);
    }

    [Fact]
    public async Task GetAtomByIdAsync_WhenMissing_ReturnsNull()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var model = await service.GetAtomByIdAsync(404);

        // Assert
        model.Should().BeNull();
    }

    [Fact]
    public async Task GetAtomByIdAsync_WhenFound_ReturnsModel()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Atoms.Add(new Atom { ObjectiveName = "O1" });
        await db.SaveChangesAsync();
        var id = (await db.Atoms.SingleAsync()).Id;
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var model = await service.GetAtomByIdAsync(id);

        // Assert
        model.Should().NotBeNull();
        model!.ObjectiveName.Should().Be("O1");
    }

    [Fact]
    public async Task DeleteAtomAsync_WhenMissing_DoesNotThrow()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var act = async () => await service.DeleteAtomAsync(999);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task DeleteAtomAsync_WhenNoDependencies_RemovesAtom()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Atoms.Add(new Atom { ObjectiveName = "Del" });
        await db.SaveChangesAsync();
        var id = (await db.Atoms.SingleAsync()).Id;
        var service = new AtomsService(db, new AtomMapper());

        // Act
        await service.DeleteAtomAsync(id);

        // Assert
        (await db.Atoms.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAtomAsync_WhenLessonAtomExists_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var lessonId = await CreateMinimalLessonAsync(db);
        var atom = new Atom { ObjectiveName = "A" };
        db.Atoms.Add(atom);
        await db.SaveChangesAsync();
        db.LessonAtoms.Add(new LessonAtom { AtomId = atom.Id, LessonId = lessonId, Order = 0 });
        await db.SaveChangesAsync();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var act = () => service.DeleteAtomAsync(atom.Id);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.AtomDeleteHasDependencies);
    }

    [Fact]
    public async Task DeleteAtomAsync_WhenExerciseExists_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var atom = new Atom { ObjectiveName = "A" };
        db.Atoms.Add(atom);
        await db.SaveChangesAsync();
        db.Exercises.Add(new Exercise { AtomId = atom.Id, EstimatedTimeMs = 1000 });
        await db.SaveChangesAsync();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var act = () => service.DeleteAtomAsync(atom.Id);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.AtomDeleteHasDependencies);
    }

    [Fact]
    public async Task DeleteAtomAsync_WhenUserAtomProgressExists_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        var atom = new Atom { ObjectiveName = "A" };
        db.Atoms.Add(atom);
        await db.SaveChangesAsync();
        db.UserAtomProgress.Add(new UserAtomProgress
        {
            UserId = 1,
            AtomId = atom.Id,
            Repetitions = 0,
            Interval = 0,
            Easiness = 2.5,
            ItemState = LessonItemState.New
        });
        await db.SaveChangesAsync();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var act = () => service.DeleteAtomAsync(atom.Id);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.AtomDeleteHasDependencies);
    }

    [Fact]
    public async Task DeleteAtomAsync_WhenStudyBlockExists_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var atom = new Atom { ObjectiveName = "A" };
        db.Atoms.Add(atom);
        await db.SaveChangesAsync();
        db.StudyBlocks.Add(new StudyBlock
        {
            AtomId = atom.Id,
            Type = StudyBlockType.Exercise,
            Mode = StudyBlockMode.Learn,
            Order = 0,
            Content = JsonDocument.Parse("""{"x":1}""")
        });
        await db.SaveChangesAsync();
        var service = new AtomsService(db, new AtomMapper());

        // Act
        var act = () => service.DeleteAtomAsync(atom.Id);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.AtomDeleteHasDependencies);
    }

    private static async Task<int> CreateMinimalLessonAsync(TestAppDbContext db)
    {
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "C",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        await db.SaveChangesAsync();
        var chapter = new Chapter { Name = "Ch", Order = 0, CourseId = course.Id, Product = course };
        db.Chapters.Add(chapter);
        await db.SaveChangesAsync();
        var section = new Section { Name = "S", Order = 0, ChapterId = chapter.Id, Chapter = chapter };
        db.Sections.Add(section);
        await db.SaveChangesAsync();
        var lesson = new Lesson
        {
            Name = "L",
            Description = null,
            ThumbnailUrl = "https://example.com/l.png",
            Order = 0,
            SectionId = section.Id,
            Section = section
        };
        db.Lessons.Add(lesson);
        await db.SaveChangesAsync();
        return lesson.Id;
    }
}
