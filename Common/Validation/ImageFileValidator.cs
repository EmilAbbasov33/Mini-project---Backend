using System.ComponentModel.DataAnnotations;

namespace ElearningMvc.Common.Validation;

/// <summary>
/// Single source of truth for which uploaded images are acceptable:
/// size limit, extension whitelist and a check that the file content
/// really starts with that format's signature ("magic bytes").
/// </summary>
public static class ImageFileValidator
{
    public const long MaxFileSizeBytes = 2 * 1024 * 1024;

    // Extension -> accepted leading bytes of that format (null = any byte).
    private static readonly Dictionary<string, byte?[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = [[0xFF, 0xD8, 0xFF]],
        [".jpeg"] = [[0xFF, 0xD8, 0xFF]],
        [".png"] = [[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]],
        [".gif"] = [Ascii("GIF87a"), Ascii("GIF89a")],
        // "RIFF" <4-byte size> "WEBP"
        [".webp"] = [[.. Ascii("RIFF"), null, null, null, null, .. Ascii("WEBP")]]
    };

    private static readonly int HeaderLength = Signatures.Values.SelectMany(s => s).Max(s => s.Length);

    /// <summary>
    /// Returns a user-facing error message, or <c>null</c> when the file is acceptable.
    /// Synchronous because <see cref="ValidationAttribute"/> cannot be async; it reads only the first few bytes.
    /// </summary>
    public static string? Validate(IFormFile file)
    {
        var (error, signatures) = CheckMetadata(file);
        if (error != null) return error;

        var header = new byte[HeaderLength];
        using var stream = file.OpenReadStream();
        var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
        return SignatureError(header, read, signatures!);
    }

    /// <inheritdoc cref="Validate"/>
    public static async Task<string?> ValidateAsync(IFormFile file, CancellationToken ct = default)
    {
        var (error, signatures) = CheckMetadata(file);
        if (error != null) return error;

        var header = new byte[HeaderLength];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        return SignatureError(header, read, signatures!);
    }

    private static (string? Error, byte?[][]? Signatures) CheckMetadata(IFormFile file)
    {
        if (file.Length == 0)
            return ("Yüklənəcək fayl boşdur.", null);

        if (file.Length > MaxFileSizeBytes)
            return ($"Faylın həcmi {MaxFileSizeBytes / 1024 / 1024} MB-dan çox ola bilməz.", null);

        return Signatures.TryGetValue(Path.GetExtension(file.FileName), out var signatures)
            ? (null, signatures)
            : ("Yalnız şəkil faylları (.jpg, .jpeg, .png, .webp, .gif) qəbul edilir.", null);
    }

    private static string? SignatureError(byte[] header, int read, byte?[][] signatures)
    {
        var matches = signatures.Any(signature =>
            read >= signature.Length &&
            signature.Select((expected, i) => expected == null || expected == header[i]).All(match => match));

        return matches ? null : "Faylın məzmunu seçilmiş şəkil formatına uyğun deyil.";
    }

    private static byte?[] Ascii(string text) => text.Select(c => (byte?)c).ToArray();
}

/// <summary>Validates an optional <see cref="IFormFile"/> property with <see cref="ImageFileValidator"/>.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AllowedImageAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file)
            return ValidationResult.Success;

        var error = ImageFileValidator.Validate(file);
        return error == null ? ValidationResult.Success : new ValidationResult(error, [validationContext.MemberName!]);
    }
}
