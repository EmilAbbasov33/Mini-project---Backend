using ElearningMvc.Services.Interfaces;

namespace ElearningMvc.Services;

/// <summary>Keeps an entity's image file and its database row consistent.</summary>
public static class ImageReplacement
{
    /// <summary>
    /// Uploads <paramref name="newFile"/> (when present), passes the URL to store to <paramref name="applyUrl"/>
    /// (the new upload, otherwise <paramref name="currentUrl"/>) and runs <paramref name="save"/>.
    /// The old image is deleted only after a successful save; if the save throws, the new upload is deleted,
    /// so neither an orphaned upload nor a broken image link is left behind.
    /// </summary>
    public static async Task SaveWithImageAsync(
        IFileService files,
        IFormFile? newFile,
        string? currentUrl,
        string folder,
        Action<string?> applyUrl,
        Func<Task> save,
        CancellationToken ct = default)
    {
        var uploadedUrl = newFile == null ? null : await files.UploadFileAsync(newFile, folder, ct);
        try
        {
            applyUrl(uploadedUrl ?? currentUrl);
            await save();
        }
        catch
        {
            files.DeleteFile(uploadedUrl);
            throw;
        }

        if (uploadedUrl != null)
        {
            files.DeleteFile(currentUrl);
        }
    }
}
