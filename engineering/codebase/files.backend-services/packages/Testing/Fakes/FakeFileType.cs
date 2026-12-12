using WoD.Sdk.Beta.Be.Files.Store;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Describes one file type the fake recognizes: its extension, content type, kind and, when it has one, the
/// magic bytes that prove it.</summary>
/// <param name="Extension">The canonical extension, lowercase and without the dot.</param>
/// <param name="MimeType">The content type the file is stored and served as.</param>
/// <param name="Kind">The file's kind.</param>
/// <param name="Matches">Tells whether a file's bytes carry the type's magic bytes; none for a type recognized by its
/// name only.</param>
/// <param name="Aliases">The other extensions that name the same type.</param>
internal sealed record FakeFileType(string Extension, string MimeType, FileKind Kind, Func<byte[], bool>? Matches = null, params string[] Aliases);
