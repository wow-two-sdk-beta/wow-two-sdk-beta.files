using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Foundation.Results;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Recognizes the few file types the fake knows by name and magic bytes; anything else is stored as plain
/// bytes. The Formats registry is the full table, which the fake does not take on.</summary>
internal static class FakeFileTypes
{
    /// <summary>Holds the content type of bytes the fake does not recognize.</summary>
    public const string OctetStream = "application/octet-stream";

    private static readonly FakeFileType[] Known =
    [
        new("png", "image/png", FileKind.Image, bytes => StartsWith(bytes, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A)),
        new("jpg", "image/jpeg", FileKind.Image, bytes => StartsWith(bytes, 0xFF, 0xD8, 0xFF), "jpeg"),
        new("gif", "image/gif", FileKind.Image, bytes => StartsWith(bytes, 0x47, 0x49, 0x46, 0x38)),
        new("webp", "image/webp", FileKind.Image, bytes => bytes.Length > 12 && StartsWith(bytes, 0x52, 0x49, 0x46, 0x46) && bytes.AsSpan(8, 4).SequenceEqual("WEBP"u8)),
        new("svg", "image/svg+xml", FileKind.Vector),
        new("pdf", "application/pdf", FileKind.Pdf, bytes => StartsWith(bytes, 0x25, 0x50, 0x44, 0x46, 0x2D)),
        new("zip", "application/zip", FileKind.Archive, bytes => StartsWith(bytes, 0x50, 0x4B, 0x03, 0x04)),
        new("txt", "text/plain", FileKind.Text, null, "log"),
        new("md", "text/markdown", FileKind.Markdown, null, "markdown"),
        new("json", "application/json", FileKind.Data),
        new("csv", "text/csv", FileKind.Data),
    ];

    /// <summary>Checks a name and bytes the way an upload does and names the type to store them as.</summary>
    /// <param name="name">The name the uploader gave.</param>
    /// <param name="declaredContentType">The content type the uploader declared; it counts only when the name has no
    /// extension.</param>
    /// <param name="bytes">The file's bytes.</param>
    /// <returns>The safe name, with the type's extension added when the name had none, and the type; a name or
    /// content-mismatch failure otherwise.</returns>
    public static Result<FakeRecognizedFile> Validate(string? name, string? declaredContentType, byte[] bytes)
    {
        if (SafeName(name) is not { } safe)
            return Result<FakeRecognizedFile>.Fail(FilesErrors.NameInvalid());

        var extension = ExtensionOf(safe);
        var claimed = extension.Length > 0 ? FromExtension(extension) : FromMimeType(declaredContentType);
        if (claimed is null)
        {
            var detected = Known.FirstOrDefault(type => type.Matches?.Invoke(bytes) == true);
            return Result<FakeRecognizedFile>.Ok(new FakeRecognizedFile(detected is not null && extension.Length == 0 ? $"{safe}.{detected.Extension}" : safe, detected));
        }

        // A type proved by its bytes must carry them; one known by name only must not carry another type's.
        var contradicted = claimed.Matches is not null
            ? !claimed.Matches(bytes)
            : Known.Any(type => type != claimed && type.Matches?.Invoke(bytes) == true);
        if (contradicted)
            return Result<FakeRecognizedFile>.Fail(FilesErrors.ContentMismatch());

        return Result<FakeRecognizedFile>.Ok(new FakeRecognizedFile(extension.Length == 0 ? $"{safe}.{claimed.Extension}" : safe, claimed));
    }

    /// <summary>Cleans a file name to its last path segment.</summary>
    /// <param name="name">The name to clean.</param>
    /// <returns>The name; none when it is blank or longer than <see cref="FilesConstants.MaxNameLength"/>.</returns>
    public static string? SafeName(string? name)
    {
        var safe = name?[(name.LastIndexOfAny(['/', '\\']) + 1)..].Trim();
        return string.IsNullOrEmpty(safe) || safe.Length > FilesConstants.MaxNameLength ? null : safe;
    }

    /// <summary>Finds the type a name's extension names.</summary>
    /// <param name="name">The file name.</param>
    /// <returns>The type; none when the extension is missing or unknown.</returns>
    public static FakeFileType? FromName(string name) => FromExtension(ExtensionOf(name));

    /// <summary>Finds the type a content type names.</summary>
    /// <param name="mimeType">The content type, parameters ignored.</param>
    /// <returns>The type; none when the content type is missing or unknown.</returns>
    public static FakeFileType? FromMimeType(string? mimeType)
    {
        var bare = mimeType?.Split(';')[0].Trim();
        return Known.FirstOrDefault(type => string.Equals(type.MimeType, bare, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Finds the extension a content type is served under in a public URL.</summary>
    /// <param name="mimeType">The stored content type.</param>
    /// <returns>The extension; <c>bin</c> for a content type the fake does not know.</returns>
    public static string ExtensionOfMimeType(string mimeType) => FromMimeType(mimeType)?.Extension ?? "bin";

    private static FakeFileType? FromExtension(string extension) =>
        Known.FirstOrDefault(type => type.Extension == extension || type.Aliases.Contains(extension));

    private static string ExtensionOf(string name)
    {
        var dot = name.LastIndexOf('.');
        return dot > 0 && dot < name.Length - 1 ? name[(dot + 1)..].ToLowerInvariant() : string.Empty;
    }

    private static bool StartsWith(byte[] bytes, params byte[] prefix) => bytes.AsSpan().StartsWith(prefix);
}
