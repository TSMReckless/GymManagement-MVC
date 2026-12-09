namespace GymManagement.Services.Interfaces;

// Stores uploaded photos on disk, outside wwwroot (served through MemberController.Picture)
public interface IAttachmentService
{
    // Returns the stored file name, or null if the file isn't a real JPG/PNG
    string? Upload(IFormFile file, string folder);

    // Full path of a stored file, or null if it doesn't exist
    string? GetPath(string fileName, string folder);

    void Delete(string fileName, string folder);
}
