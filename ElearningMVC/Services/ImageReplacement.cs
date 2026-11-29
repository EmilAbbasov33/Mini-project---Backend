using ElearningMvc.Models.Entities;
using ElearningMvc.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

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

    /// <summary>Removes an entity by id and deletes its stored image after the database save succeeds.</summary>
    public static async Task<OperationResult> DeleteWithImageAsync<T>(
        DbContext context,
        IFileService files,
        int id,
        Func<T, string?> getImageUrl,
        string notFoundMessage,
        CancellationToken ct = default) where T : BaseEntity
    {
        var entity = await context.Set<T>().FindAsync([id], ct);
        if (entity == null) return OperationResult.NotFound(notFoundMessage);

        context.Set<T>().Remove(entity);
        await context.SaveChangesAsync(ct);
        files.DeleteFile(getImageUrl(entity));
        return OperationResult.Success();
    }
}
