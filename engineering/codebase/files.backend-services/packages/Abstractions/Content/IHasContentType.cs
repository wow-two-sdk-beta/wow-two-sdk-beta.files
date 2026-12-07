namespace WoW.Two.Sdk.Beta.Be.Files.Content;

/// <summary>Defines access to a file's content type.</summary>
public interface IHasContentType
{
    /// <summary>Gets the file's media type.</summary>
    string ContentType { get; }
}
