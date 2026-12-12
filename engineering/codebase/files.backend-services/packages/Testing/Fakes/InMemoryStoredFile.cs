using WoD.Sdk.Beta.Be.Files.References;
using WoD.Sdk.Beta.Be.Files.Store;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Holds one file in the fake's store: its metadata, its bytes and the records that use it.</summary>
/// <param name="model">The file's metadata as first stored.</param>
/// <param name="bytes">The file's bytes.</param>
/// <param name="sequence">The file's position in upload order; later files have larger ones.</param>
/// <param name="idempotencyKey">The key of the upload that stored it, when it had one.</param>
internal sealed class InMemoryStoredFile(FileModel model, byte[] bytes, long sequence, string? idempotencyKey)
{
    /// <summary>Gets or sets the file's metadata; a change replaces it.</summary>
    public FileModel Model { get; set; } = model;

    /// <summary>Gets the file's bytes.</summary>
    public byte[] Bytes { get; } = bytes;

    /// <summary>Gets the file's position in upload order.</summary>
    public long Sequence { get; } = sequence;

    /// <summary>Gets the key of the upload that stored the file.</summary>
    public string? IdempotencyKey { get; } = idempotencyKey;

    /// <summary>Gets the records that use the file, oldest first.</summary>
    public List<FileReference> References { get; } = [];
}
