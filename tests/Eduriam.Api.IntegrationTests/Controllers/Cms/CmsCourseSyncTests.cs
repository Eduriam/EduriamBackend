using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Services.Implementations;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Eduriam.Api.IntegrationTests.Controllers.Cms;

public sealed class CmsCourseSyncTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task AppliesRevisionOnceAndKeepsLearnerProgressAndGroupOrder()
    {
        var (userId, auth) = await SignUpAndConfirmAsync($"sync_{Guid.NewGuid():N}@example.com", "Password_123", "Course Learner");
        var clientId = $"sync-{Guid.NewGuid():N}";
        var secret = Guid.NewGuid().ToString("N");
        const string title = "Course sync integration fixture";
        await WithDbContextAsync(async db =>
        {
            db.ExternalApiClients.Add(new ExternalApiClient
            {
                ClientId = clientId, ClientSecret = ExternalClientsAuthService.HashSecret(secret),
                Name = clientId, ExpirationDate = DateTime.UtcNow.AddDays(1), Type = ExternalClientType.Cms
            });
            db.Products.Add(new Product { Name = title, Description = "Legacy course", Type = ProductType.Course,
                LogoId = "test", ThumbnailUrl = "https://example.com/image.png" });
            await db.SaveChangesAsync();
        });
        var mediaRoot = Path.Combine(Path.GetTempPath(), "eduriam-course-sync", Guid.NewGuid().ToString("N"));
        using var receiver = Factory!.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?> { ["CourseSync:Destination"] = "stage", ["CourseSync:MediaRoot"] = mediaRoot })));
        using var cms = receiver.CreateClient();
        var token = await cms.PostAsJsonAsync(TestRoutes.Cms.AuthToken,
            new ClientCredentialsAuthorizeModel { ClientId = clientId, ClientSecret = secret });
        token.EnsureSuccessStatusCode();
        cms.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
            (await token.Content.ReadFromJsonAsync<TokenResponseModel>())!.AccessToken);

        var asset = new byte[] { 1, 2, 3, 4 };
        var mediaKey = Convert.ToHexStringLower(SHA256.HashData(asset)) + ".wav";
        using var bytes = new ByteArrayContent(asset);
        (await cms.PutAsync($"/cms-api/course-sync-media/stage/{mediaKey}", bytes)).EnsureSuccessStatusCode();
        using var range = new HttpRequestMessage(HttpMethod.Get, $"/course-sync-media/{mediaKey}");
        range.Headers.Range = new RangeHeaderValue(1, 2);
        using var learner = receiver.CreateClient();
        using var media = await learner.SendAsync(range);
        media.StatusCode.Should().Be(HttpStatusCode.PartialContent);
        (await media.Content.ReadAsByteArrayAsync()).Should().Equal(2, 3);
        File.Delete(Path.Combine(mediaRoot, mediaKey));
        Directory.Delete(mediaRoot);

        var sourceId = Guid.NewGuid();
        var firstAtom = Guid.NewGuid();
        var secondAtom = Guid.NewGuid();
        using var explanation = JsonDocument.Parse("""{"scenes":[{"id":"scene","duration":1000,"slides":[]}]}""");
        using var exercise = JsonDocument.Parse("""{"components":[{"id":"answer","type":"TEXT_ANSWER","correctAnswer":"A"}]}""");
        CmsCourseAtom Atom(Guid id) => new(id, "Objective", explanation, [new("exercise", exercise)]);
        var course = new CmsCourseRevision("stage", sourceId, 20, title, "Managed course", "https://example.com/image.png", "test",
            [new(1, "Chapter", [new(2, "Section", [new(3, "Lesson", [[firstAtom, secondAtom]])])])],
            [Atom(firstAtom), Atom(secondAtom)]);
        var path = $"/cms-api/course-sync/{sourceId}";
        (await cms.PutAsJsonAsync(path, course with { Destination = "prod" })).StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await cms.PutAsJsonAsync(path, course)).EnsureSuccessStatusCode();

        var (productId, lessonId, oldAtomId) = await WithDbContextAsync(async db =>
        {
            var product = await db.Products.SingleAsync(x => x.CmsCourseId == sourceId);
            var lesson = await db.Lessons.SingleAsync(x => x.Section.Chapter.CourseId == product.Id);
            var atom = await db.Atoms.SingleAsync(x => x.CmsCourseId == sourceId && x.CmsAtomId == firstAtom);
            db.UserProducts.Add(new UserProduct { UserId = userId, ProductId = product.Id });
            db.UserLessons.Add(new UserLesson { UserId = userId, LessonId = lesson.Id, IsCompleted = true });
            db.UserAtomProgress.Add(new UserAtomProgress { UserId = userId, AtomId = atom.Id, Repetitions = 3 });
            await db.SaveChangesAsync();
            return (product.Id, lesson.Id, atom.Id);
        });
        (await Client!.GetAsync($"/api/products/{productId}")).EnsureSuccessStatusCode();
        SetBearerToken(auth.AccessToken);
        var session = await Client!.PostAsJsonAsync("/api/users/me/study-sessions",
            new StudySessionCreateModel { CourseId = productId, LessonId = lessonId, Mode = StudyBlockMode.Learn });
        session.EnsureSuccessStatusCode();
        (await session.Content.ReadFromJsonAsync<StudySessionModel>())!.StudyBlocks.Select(x => x.Type)
            .Should().Equal(StudyBlockType.Explanation, StudyBlockType.Explanation, StudyBlockType.Exercise, StudyBlockType.Exercise);

        (await cms.PutAsJsonAsync(path, course with { Revision = 21, Name = "Updated content" })).EnsureSuccessStatusCode();
        var older = await cms.PutAsJsonAsync(path, course);
        older.EnsureSuccessStatusCode();
        (await older.Content.ReadFromJsonAsync<CmsCourseRevisionResult>()).Should().Be(new CmsCourseRevisionResult(21, false));
        await WithDbContextAsync(async db =>
        {
            (await db.Products.SingleAsync(x => x.CmsCourseId == sourceId)).Name.Should().Be("Updated content");
            (await db.Products.SingleAsync(x => x.Name == title && x.CmsCourseId == null)).Description.Should().Be("Legacy course");
            (await db.UserLessons.SingleAsync(x => x.LessonId == lessonId && x.UserId == userId)).IsCompleted.Should().BeTrue();
            (await db.UserAtomProgress.SingleAsync(x => x.AtomId == oldAtomId && x.UserId == userId)).Repetitions.Should().Be(3);
        });
    }
}
