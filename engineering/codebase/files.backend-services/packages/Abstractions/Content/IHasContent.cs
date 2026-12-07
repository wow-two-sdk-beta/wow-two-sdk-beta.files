namespace WoW.Two.Sdk.Beta.Be.Files.Content;

/// <summary>Defines access to a file's content.</summary>
/// <typeparam name="TContent">The representation of the file's content.</typeparam>
public interface IHasContent<out TContent>
{
    /// <summary>Gets the file's content.</summary>
    TContent Content { get; }
}
