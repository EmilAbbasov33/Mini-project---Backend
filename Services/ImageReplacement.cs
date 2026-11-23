using ElearningMvc.Services.Interfaces;

namespace ElearningMvc.Services;

/// <summary>
/// Keeps an entity's image file and its database row consistent.
/// <code>
/// using var image = await ImageReplacement.BeginAsync(fileService, model.ImageFile, entity.ImageUrl, "courses", ct);
/// entity.ImageUrl = image.Url;
/// await context.SaveChangesAsync(ct);
/// image.Commit();   // the old file is deleted only now
/// </code>
/// If the save throws, disposing without <see cref="Commit"/> deletes the newly uploaded file,
/// so neither an orphaned upload nor a broken image link is left behind.
/// </summary>
public sealed class ImageReplacement : IDisposable
{
    private readonly IFileService _files;
    private readonly string? _previousUrl;
    private readonly string? _uploadedUrl;
    private bool _committed;

    private ImageReplacement(IFileService files, string? previousUrl, string? uploadedUrl)
    {
        _files = files;
        _previousUrl = previousUrl;
        _uploadedUrl = uploadedUrl;
    }

    /// <summary>The URL the entity should store: the new upload if there is one, otherwise the current image.</summary>
    public string? Url => _uploadedUrl ?? _previousUrl;

    public static async Task<ImageReplacement> BeginAsync(
        IFileService files, IFormFile? newFile, string? currentUrl, string folder, CancellationToken ct = default)
    {
        var uploaded = newFile == null ? null : await files.UploadFileAsync(newFile, folder, ct);
        return new ImageReplacement(files, currentUrl, uploaded);
    }

    /// <summary>Call after the database save succeeded: removes the image that was replaced.</summary>
    public void Commit()
    {
        _committed = true;
        if (_uploadedUrl != null)
        {
            _files.DeleteFile(_previousUrl);
        }
    }

    public void Dispose()
    {
        if (!_committed && _uploadedUrl != null)
        {
            _files.DeleteFile(_uploadedUrl);
        }
    }
}
