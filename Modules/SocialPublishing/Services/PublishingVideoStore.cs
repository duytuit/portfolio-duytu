using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.SocialPublishing.Models;

namespace PortfolioMvc.Modules.SocialPublishing.Services;

public sealed class PublishingVideoStore
{
    public const long MaxUploadBytes = 100L * 1024 * 1024;
    private readonly SocialPublishingDb _db;
    private readonly string _directory;

    public PublishingVideoStore(SocialPublishingDb db, IWebHostEnvironment environment)
    {
        _db = db;
        _directory = Path.Combine(environment.ContentRootPath, "App_Data", "SocialPublishing", "Videos");
    }

    public string PathFor(Guid id) => Path.Combine(_directory, id.ToString("N") + ".mp4");

    public async Task<string?> AddAsync(IFormFile file, string title, CancellationToken ct)
    {
        if (file.Length is < 12 or > MaxUploadBytes ||
            !Path.GetExtension(file.FileName).Equals(".mp4", StringComparison.OrdinalIgnoreCase))
            return "Chọn video MP4 tối đa 100 MB.";

        await using var input = file.OpenReadStream();
        var header = new byte[12];
        var read = 0;
        while (read < header.Length)
        {
            var count = await input.ReadAsync(header.AsMemory(read), ct);
            if (count == 0) return "Tệp MP4 không hợp lệ.";
            read += count;
        }
        if (Encoding.ASCII.GetString(header, 4, 4) != "ftyp")
            return "Tệp MP4 không hợp lệ.";

        var video = new PublishingVideo
        {
            Id = Guid.NewGuid(), Title = title.Trim(), FileSize = file.Length, CreatedAt = DateTimeOffset.UtcNow
        };
        Directory.CreateDirectory(_directory);
        var path = PathFor(video.Id);
        var created = false;
        try
        {
            await using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            {
                created = true;
                await output.WriteAsync(header, ct);
                await input.CopyToAsync(output, ct);
                output.Position = 0;
                using var hash = SHA256.Create();
                video.Sha256 = Convert.ToHexString(await hash.ComputeHashAsync(output, ct));
            }
        }
        catch
        {
            if (created) File.Delete(path);
            throw;
        }

        _db.PublishingVideos.Add(video);
        try
        {
            await _db.SaveChangesAsync(ct);
            return null;
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            File.Delete(path);
            return "Video này đã có trong thư viện.";
        }
    }
}
