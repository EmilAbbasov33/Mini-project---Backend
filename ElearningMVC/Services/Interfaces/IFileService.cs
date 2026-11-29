using Microsoft.AspNetCore.Http;

namespace ElearningMvc.Services.Interfaces;

public interface IFileService
{
    Task<string> UploadFileAsync(IFormFile file, string folderName, CancellationToken ct = default);
    void DeleteFile(string? relativeFilePath);

    /// <summary>Copies an uploaded file into another uploads folder; null when the source is not a copyable upload.</summary>
    string? CopyFile(string? relativeFilePath, string folderName);
}
