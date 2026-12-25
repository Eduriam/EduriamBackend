using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public sealed partial class CourseSyncMediaController(IConfiguration configuration, IWebHostEnvironment environment) : BaseCmsApiController
{
    private const int MaxBytes = 100_000_000;

    [HttpPut("{destination}/{key}")]
    [RequestSizeLimit(MaxBytes)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Upload(string destination, string key, CancellationToken token)
    {
        if (destination != CourseSyncController.ReadDestination(configuration, environment)) return Conflict();
        var target = Resolve(key);
        if (target is null) return NotFound();
        if (Request.ContentLength is > MaxBytes or <= 0) return BadRequest();
        if (System.IO.File.Exists(target.Value.Path)) return NoContent();

        Directory.CreateDirectory(Path.GetDirectoryName(target.Value.Path)!);
        var temporary = target.Value.Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await using (var output = System.IO.File.Create(temporary))
                await Request.Body.CopyToAsync(output, token);
            await using (var input = System.IO.File.OpenRead(temporary))
            {
                if (input.Length == 0) return BadRequest();
                var hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(input, token));
                if (!key.StartsWith(hash + ".", StringComparison.Ordinal)) return BadRequest("Media digest does not match.");
            }
            try { System.IO.File.Move(temporary, target.Value.Path); }
            catch (IOException) when (System.IO.File.Exists(target.Value.Path)) { }
            return NoContent();
        }
        finally { System.IO.File.Delete(temporary); }
    }

    [AllowAnonymous]
    [HttpGet("/course-sync-media/{key}")]
    public IActionResult Read(string key)
    {
        var target = Resolve(key);
        if (target is null || !System.IO.File.Exists(target.Value.Path)) return NotFound();
        Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return PhysicalFile(target.Value.Path, target.Value.ContentType, enableRangeProcessing: true);
    }

    private (string Path, string ContentType)? Resolve(string key)
    {
        if (CourseSyncController.ReadDestination(configuration, environment) is not ("stage" or "prod")
            || configuration["CourseSync:MediaRoot"] is not { Length: > 0 } root || !MediaKey().IsMatch(key)) return null;
        var type = Path.GetExtension(key) switch
        {
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".mp4" => "video/mp4",
            ".webm" => "video/webm",
            ".mp3" => "audio/mpeg",
            ".wav" => "audio/wav",
            _ => null
        };
        return type is null ? null : (Path.GetFullPath(Path.Combine(root, key)), type);
    }

    [GeneratedRegex(@"\A[a-f0-9]{64}\.[a-z0-9]{3,4}\z", RegexOptions.CultureInvariant)]
    private static partial Regex MediaKey();
}
