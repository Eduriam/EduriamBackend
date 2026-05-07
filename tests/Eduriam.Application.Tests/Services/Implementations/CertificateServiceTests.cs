using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class CertificateServiceTests
{
    [Fact]
    public async Task GenerateCertificateAsync_WhenUserProductMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var currentUser = Substitute.For<ICurrentUserContext>();
        currentUser.UserId.Returns(1);
        var service = new CertificateService(db, currentUser, new CertificateMapper());

        // Act
        var act = () => service.GenerateCertificateAsync(404);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.EnrollmentNotFound);
    }

    [Fact]
    public async Task GenerateCertificateAsync_WhenEnrollmentOwnedByAnotherUser_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "C",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        db.Users.AddRange(
            new User { Id = 1, Name = "a", UserName = "a", Email = "a@e.com" },
            new User { Id = 2, Name = "b", UserName = "b", Email = "b@e.com" });
        await db.SaveChangesAsync();

        db.UserProducts.Add(new UserProduct { UserId = 2, ProductId = course.Id, StudyMode = CourseStudyMode.Learn, CompletedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
        var upId = (await db.UserProducts.SingleAsync()).Id;

        var currentUser = Substitute.For<ICurrentUserContext>();
        currentUser.UserId.Returns(1);
        var service = new CertificateService(db, currentUser, new CertificateMapper());

        // Act
        var act = () => service.GenerateCertificateAsync(upId);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.EnrollmentNotFound);
    }

    [Fact]
    public async Task GenerateCertificateAsync_WhenNotCompleted_DoesNothing()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "C",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        db.UserProducts.Add(new UserProduct { UserId = 1, ProductId = course.Id, StudyMode = CourseStudyMode.Learn, CompletedAt = null });
        await db.SaveChangesAsync();
        var upId = (await db.UserProducts.SingleAsync()).Id;

        var currentUser = Substitute.For<ICurrentUserContext>();
        currentUser.UserId.Returns(1);
        var service = new CertificateService(db, currentUser, new CertificateMapper());

        // Act
        await service.GenerateCertificateAsync(upId);
        await db.SaveChangesAsync();

        // Assert
        (await db.Certificates.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task GenerateCertificateAsync_WhenCertificateAlreadyExists_IsIdempotent()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var completedAt = new DateTime(2026, 4, 1, 12, 0, 0, DateTimeKind.Utc);
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "C",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var up = new UserProduct { UserId = 1, ProductId = course.Id, StudyMode = CourseStudyMode.Learn, CompletedAt = completedAt };
        db.UserProducts.Add(up);
        await db.SaveChangesAsync();
        db.Certificates.Add(new Certificate { UserId = 1, UserProductId = up.Id, CreatedAt = completedAt, User = await db.Users.SingleAsync(), UserProduct = up });
        await db.SaveChangesAsync();

        var currentUser = Substitute.For<ICurrentUserContext>();
        currentUser.UserId.Returns(1);
        var service = new CertificateService(db, currentUser, new CertificateMapper());

        // Act
        await service.GenerateCertificateAsync(up.Id);
        await db.SaveChangesAsync();

        // Assert
        (await db.Certificates.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task GenerateCertificateAsync_WhenCompletedAndNoCertificate_CreatesCertificate()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var completedAt = new DateTime(2026, 5, 1, 8, 0, 0, DateTimeKind.Utc);
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "CourseName",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        var user = new User { Id = 1, Name = "UserName", UserName = "u", Email = "e@example.com" };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var up = new UserProduct { UserId = 1, ProductId = course.Id, StudyMode = CourseStudyMode.Learn, CompletedAt = completedAt };
        db.UserProducts.Add(up);
        await db.SaveChangesAsync();

        var currentUser = Substitute.For<ICurrentUserContext>();
        currentUser.UserId.Returns(1);
        var service = new CertificateService(db, currentUser, new CertificateMapper());

        // Act
        await service.GenerateCertificateAsync(up.Id);
        await db.SaveChangesAsync();

        // Assert
        var cert = await db.Certificates.SingleAsync();
        cert.UserProductId.Should().Be(up.Id);
        cert.CreatedAt.Should().Be(completedAt);
    }

    [Fact]
    public async Task GetCertificateAsync_WhenOwned_ReturnsModel()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var completedAt = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "Prod",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        var user = new User { Id = 1, Name = "CertUser", UserName = "u", Email = "e@example.com" };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var up = new UserProduct { UserId = 1, ProductId = course.Id, StudyMode = CourseStudyMode.Learn, CompletedAt = completedAt };
        db.UserProducts.Add(up);
        await db.SaveChangesAsync();
        var cert = new Certificate { UserId = 1, UserProductId = up.Id, CreatedAt = completedAt, User = user, UserProduct = up };
        db.Certificates.Add(cert);
        await db.SaveChangesAsync();

        var currentUser = Substitute.For<ICurrentUserContext>();
        currentUser.UserId.Returns(1);
        var service = new CertificateService(db, currentUser, new CertificateMapper());

        // Act
        var model = await service.GetCertificateAsync(cert.Id);

        // Assert
        model.UserName.Should().Be("CertUser");
        model.ProductName.Should().Be("Prod");
    }

    [Fact]
    public async Task GetCertificateAsync_WhenNotOwned_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "C",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        db.Users.AddRange(
            new User { Id = 1, Name = "a", UserName = "a", Email = "a@e.com" },
            new User { Id = 2, Name = "b", UserName = "b", Email = "b@e.com" });
        await db.SaveChangesAsync();
        var up = new UserProduct { UserId = 2, ProductId = course.Id, StudyMode = CourseStudyMode.Learn, CompletedAt = DateTime.UtcNow };
        db.UserProducts.Add(up);
        await db.SaveChangesAsync();
        var cert = new Certificate
        {
            UserId = 2,
            UserProductId = up.Id,
            CreatedAt = DateTime.UtcNow,
            User = await db.Users.SingleAsync(u => u.Id == 2),
            UserProduct = up
        };
        db.Certificates.Add(cert);
        await db.SaveChangesAsync();

        var currentUser = Substitute.For<ICurrentUserContext>();
        currentUser.UserId.Returns(1);
        var service = new CertificateService(db, currentUser, new CertificateMapper());

        // Act
        var act = () => service.GetCertificateAsync(cert.Id);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Courses.CertificateNotFound);
    }
}
