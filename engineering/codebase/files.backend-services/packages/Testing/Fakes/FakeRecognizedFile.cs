namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Represents a file the fake's checks accepted: the name to store it under and the type it was recognized as.</summary>
/// <param name="Name">The safe name, with the type's extension added when the given name had none.</param>
/// <param name="Type">The recognized type; none for bytes the fake does not know, which are stored as plain bytes.</param>
internal sealed record FakeRecognizedFile(string Name, FakeFileType? Type);
