using Microsoft.AspNetCore.Http;

namespace ElearningMvc.Services.Interfaces;

public interface IFileService
{
    Task<string> UploadFileAsync(IFormFile file, string folderName, CancellationToken ct = default);
    void DeleteFile(string? relativeFilePath);
}
