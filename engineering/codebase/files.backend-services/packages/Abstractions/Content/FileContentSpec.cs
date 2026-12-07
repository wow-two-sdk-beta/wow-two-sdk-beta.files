namespace WoW.Two.Sdk.Beta.Be.Files.Content;

/// <summary>Represents the specification of a file's content.</summary>
public sealed record FileContentSpec : IHasContentType, IHasContent<ReadOnlyMemory<byte>>
{
    /// <inheritdoc />
    public required string ContentType { get; init; }

    /// <inheritdoc />
    public required ReadOnlyMemory<byte> Content { get; init; }
}
