using ElearningMvc.Services.Interfaces;

namespace ElearningMvc.Services.Implementations;

/// <summary>
/// Stores uploaded images under <c>wwwroot/uploads/{folder}</c>.
/// Only files inside that uploads directory can ever be deleted, so template
/// images shipped in <c>wwwroot/img</c> are never touched.
/// </summary>
public class FileService(IWebHostEnvironment environment, ILogger<FileService>? logger = null) : IFileService
{
    private const string UploadsFolder = "uploads";

    private string UploadsRoot => Path.GetFullPath(Path.Combine(environment.WebRootPath, UploadsFolder));

    public async Task<string> UploadFileAsync(IFormFile file, string folderName, CancellationToken ct = default)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Yüklənəcək fayl seçilməyib.", nameof(file));

        if (string.IsNullOrWhiteSpace(folderName) || folderName.IndexOfAny(['/', '\\', '.']) >= 0)
            throw new ArgumentException("Qovluq adı yalnız sadə ad ola bilər.", nameof(folderName));

        // Input models validate this already; re-check so the service is safe on its own.
        var error = await ImageFileValidator.ValidateAsync(file, ct);
        if (error != null)
            throw new InvalidOperationException(error);

        var directory = Path.Combine(UploadsRoot, folderName);
        Directory.CreateDirectory(directory);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        await using (var stream = new FileStream(Path.Combine(directory, fileName), FileMode.CreateNew))
        {
            await file.CopyToAsync(stream, ct);
        }

        return $"{UploadsFolder}/{folderName}/{fileName}";
    }

    public string? CopyFile(string? relativeFilePath, string folderName)
    {
        if (string.IsNullOrWhiteSpace(relativeFilePath) || string.IsNullOrWhiteSpace(folderName) || folderName.IndexOfAny(['/', '\\', '.']) >= 0)
            return null;

        var source = Path.GetFullPath(Path.Combine(environment.WebRootPath, relativeFilePath));
        if (!source.StartsWith(UploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) || !File.Exists(source))
            return null;

        var directory = Path.Combine(UploadsRoot, folderName);
        Directory.CreateDirectory(directory);

        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(source).ToLowerInvariant()}";
        try
        {
            File.Copy(source, Path.Combine(directory, fileName));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger?.LogWarning(ex, "Could not copy uploaded file {Path}", relativeFilePath);
            return null;
        }

        return $"{UploadsFolder}/{folderName}/{fileName}";
    }

    public void DeleteFile(string? relativeFilePath)
    {
        if (string.IsNullOrWhiteSpace(relativeFilePath))
            return;

        var fullPath = Path.GetFullPath(Path.Combine(environment.WebRootPath, relativeFilePath));
        if (!fullPath.StartsWith(UploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            return; // Not an uploaded file (e.g. a bundled template image) or a traversal attempt.

        try
        {
            File.Delete(fullPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A leftover file must not block the database operation that triggered the delete.
            logger?.LogWarning(ex, "Could not delete uploaded file {Path}", relativeFilePath);
        }
    }
}
