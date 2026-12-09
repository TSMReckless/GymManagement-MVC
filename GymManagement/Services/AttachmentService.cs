using GymManagement.Services.Interfaces;
using GymManagement.Validation;

namespace GymManagement.Services;

public class AttachmentService : IAttachmentService
{
    private readonly string _root;
    private readonly ILogger<AttachmentService> _logger;

    public AttachmentService(IWebHostEnvironment env, ILogger<AttachmentService> logger)
    {
        // <project>/Uploads — not under wwwroot, so files can't be requested directly
        _root = Path.Combine(env.ContentRootPath, "Uploads");
        _logger = logger;
    }

    public string? Upload(IFormFile file, string folder)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!PhotoFileAttribute.AllowedExtensions.Contains(extension)
            || file.Length == 0 || file.Length > PhotoFileAttribute.MaxBytes
            || !HasImageSignature(file))
        {
            return null;
        }

        var directory = Path.Combine(_root, folder);
        Directory.CreateDirectory(directory);

        // Never use the client's file name: random name + checked extension
        var fileName = $"{Guid.NewGuid()}{extension}";
        using var stream = File.Create(Path.Combine(directory, fileName));
        file.CopyTo(stream);
        return fileName;
    }

    public string? GetPath(string fileName, string folder)
    {
        // GetFileName strips any "../" so the path can't leave the folder
        var path = Path.Combine(_root, folder, Path.GetFileName(fileName));
        return File.Exists(path) ? path : null;
    }

    public void Delete(string fileName, string folder)
    {
        var path = GetPath(fileName, folder);
        if (path is null)
        {
            return;
        }

        try
        {
            File.Delete(path);
        }
        catch (IOException ex)
        {
            // The member row is already gone; a leftover file is not worth failing the request
            _logger.LogWarning(ex, "Could not delete photo {FileName}", fileName);
        }
    }

    // JPG starts with FF D8 FF, PNG with 89 50 4E 47
    private static bool HasImageSignature(IFormFile file)
    {
        Span<byte> header = stackalloc byte[4];
        using var stream = file.OpenReadStream();
        if (stream.Read(header) < 4)
        {
            return false;
        }

        var isJpg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        return isJpg || isPng;
    }
}
