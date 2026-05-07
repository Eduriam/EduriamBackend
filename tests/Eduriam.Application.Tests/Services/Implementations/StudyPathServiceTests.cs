using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.StudyPaths;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class StudyPathServiceTests
{
    private static StudyPathCreateModel BuildCreateModel(params int[] courseIds)
        => new()
        {
            Name = "Study path",
            Description = "Description text",
            ThumbnailUrl = "https://example.com/path.png",
            LogoId = "logo-id",
            CourseIds = courseIds
        };

    private static StudyPathUpdateModel BuildUpdateModel(params int[] courseIds)
        => new()
        {
            Name = "Updated path",
            Description = "Updated description",
            ThumbnailUrl = "https://example.com/path2.png",
            LogoId = "logo-id-2",
            CourseIds = courseIds
        };

    [Fact]
    public async Task CreateStudyPathAsync_WhenCourseIdInvalid_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "C1",
            Description = "D",
            ThumbnailUrl = "https://example.com/c.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);

        // Act
        var act = () => service.CreateStudyPathAsync(BuildCreateModel(course.Id, 99999));

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Common.ValidationFailed);
    }

    [Fact]
    public async Task CreateStudyPathAsync_WhenCourseIsNotCourseType_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var pathProduct = new Product
        {
            Type = ProductType.StudyPath,
            Name = "P",
            Description = "D",
            ThumbnailUrl = "https://example.com/p.png",
            LogoId = "logo"
        };
        db.Products.Add(pathProduct);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);

        // Act
        var act = () => service.CreateStudyPathAsync(BuildCreateModel(pathProduct.Id));

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Common.ValidationFailed);
    }

    [Fact]
    public async Task CreateStudyPathAsync_WhenDuplicateCourseIds_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var course = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        db.Products.Add(course);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);

        // Act
        var act = () => service.CreateStudyPathAsync(BuildCreateModel(course.Id, course.Id));

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Common.ValidationFailed);
    }

    [Fact]
    public async Task CreateStudyPathAsync_WhenValid_CreatesPathWithOrderedPathItems()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var c1 = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        var c2 = new Product { Type = ProductType.Course, Name = "C2", Description = "D", ThumbnailUrl = "https://e.com/2.png", LogoId = "l" };
        db.Products.AddRange(c1, c2);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);

        // Act
        var pathId = await service.CreateStudyPathAsync(BuildCreateModel(c1.Id, c2.Id));

        // Assert
        var path = await db.Products.Include(p => p.PathItems).SingleAsync(p => p.Id == pathId);
        path.Type.Should().Be(ProductType.StudyPath);
        var ordered = path.PathItems.OrderBy(x => x.Order).ToList();
        ordered.Should().HaveCount(2);
        ordered[0].ProductId.Should().Be(c1.Id);
        ordered[0].Order.Should().Be(0);
        ordered[1].ProductId.Should().Be(c2.Id);
        ordered[1].Order.Should().Be(1);
    }

    [Fact]
    public async Task GetStudyPathByIdAsync_WhenProductIsNotStudyPath_ReturnsNull()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var course = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        db.Products.Add(course);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);

        // Act
        var result = await service.GetStudyPathByIdAsync(course.Id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetStudyPathByIdAsync_WhenExists_ReturnsCoursesOrderedByPathItemOrder()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var c1 = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        var c2 = new Product { Type = ProductType.Course, Name = "C2", Description = "D", ThumbnailUrl = "https://e.com/2.png", LogoId = "l" };
        db.Products.AddRange(c1, c2);
        await db.SaveChangesAsync();

        var path = new Product
        {
            Type = ProductType.StudyPath,
            Name = "P",
            Description = "D",
            ThumbnailUrl = "https://e.com/p.png",
            LogoId = "l"
        };
        path.PathItems.Add(new StudyPathProduct { ProductId = c1.Id, Order = 5 });
        path.PathItems.Add(new StudyPathProduct { ProductId = c2.Id, Order = 0 });

        db.Products.Add(path);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);

        // Act
        var result = await service.GetStudyPathByIdAsync(path.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Courses.Select(x => x.Id).Should().ContainInOrder(c2.Id, c1.Id);
    }

    [Fact]
    public async Task UpdateStudyPathAsync_WhenMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new StudyPathService(db);

        // Act
        var act = () => service.UpdateStudyPathAsync(404, BuildUpdateModel());

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.StudyPathNotFound);
    }

    [Fact]
    public async Task UpdateStudyPathAsync_WhenValid_RemovesOldItems_AndAppliesNewOrder()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var c1 = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        var c2 = new Product { Type = ProductType.Course, Name = "C2", Description = "D", ThumbnailUrl = "https://e.com/2.png", LogoId = "l" };
        var c3 = new Product { Type = ProductType.Course, Name = "C3", Description = "D", ThumbnailUrl = "https://e.com/3.png", LogoId = "l" };
        db.Products.AddRange(c1, c2, c3);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);
        var pathId = await service.CreateStudyPathAsync(BuildCreateModel(c1.Id, c2.Id));

        // Act
        await service.UpdateStudyPathAsync(pathId, BuildUpdateModel(c3.Id));

        // Assert
        var path = await db.Products.Include(p => p.PathItems).SingleAsync(p => p.Id == pathId);
        path.PathItems.Should().HaveCount(1);
        path.PathItems.Single().ProductId.Should().Be(c3.Id);
        path.PathItems.Single().Order.Should().Be(0);
    }

    [Fact]
    public async Task UpdateStudyPathAsync_ReplacesPathItemsInOrder()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var c1 = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        var c2 = new Product { Type = ProductType.Course, Name = "C2", Description = "D", ThumbnailUrl = "https://e.com/2.png", LogoId = "l" };
        db.Products.AddRange(c1, c2);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);
        var pathId = await service.CreateStudyPathAsync(BuildCreateModel(c1.Id, c2.Id));

        // Act
        await service.UpdateStudyPathAsync(pathId, BuildUpdateModel(c2.Id, c1.Id));

        // Assert
        var path = await db.Products.Include(p => p.PathItems).SingleAsync(p => p.Id == pathId);
        var ordered = path.PathItems.OrderBy(x => x.Order).ToList();
        ordered[0].ProductId.Should().Be(c2.Id);
        ordered[1].ProductId.Should().Be(c1.Id);
    }

    [Fact]
    public async Task DeleteStudyPathAsync_WhenMissing_DoesNotThrow()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new StudyPathService(db);

        // Act
        var act = async () => await service.DeleteStudyPathAsync(999);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task DeleteStudyPathAsync_WhenExists_RemovesPath()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var c1 = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        db.Products.Add(c1);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);
        var pathId = await service.CreateStudyPathAsync(BuildCreateModel(c1.Id));

        // Act
        await service.DeleteStudyPathAsync(pathId);

        // Assert
        (await db.Products.AnyAsync(p => p.Id == pathId)).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteStudyPathAsync_WhenProductIsNotStudyPath_DoesNotDelete()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var course = new Product { Type = ProductType.Course, Name = "C1", Description = "D", ThumbnailUrl = "https://e.com/1.png", LogoId = "l" };
        db.Products.Add(course);
        await db.SaveChangesAsync();
        var service = new StudyPathService(db);

        // Act
        await service.DeleteStudyPathAsync(course.Id);

        // Assert
        (await db.Products.AnyAsync(p => p.Id == course.Id && p.Type == ProductType.Course)).Should().BeTrue();
    }
}
