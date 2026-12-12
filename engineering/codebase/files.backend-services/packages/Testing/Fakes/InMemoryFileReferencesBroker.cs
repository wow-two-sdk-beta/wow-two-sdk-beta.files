using WoD.Sdk.Beta.Be.Files.References;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Foundation.Results;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Integrates the fake references: which records use a file, kept with the file in memory.</summary>
/// <remarks>A file with a reference outlives its expiry, as in the module; no orphan retention runs.</remarks>
internal sealed class InMemoryFileReferencesBroker(InMemoryFilesState state, FakeFilesCaller caller) : IFileReferencesBroker
{
    /// <inheritdoc />
    public Task<Result> AttachAsync(FileId id, FileReference reference, CancellationToken cancellationToken = default)
    {
        if (!IsValid(reference))
            return Task.FromResult(Result.Fail(FilesErrors.ReferenceInvalid()));

        lock (state.Gate)
        {
            if (state.Find(caller.TenantId, id, includeDeleted: false) is not { } file)
                return Task.FromResult(Result.Fail(FilesErrors.FileNotFound()));

            if (!file.References.Contains(reference))
                file.References.Add(reference);
            return Task.FromResult(Result.Ok());
        }
    }

    /// <inheritdoc />
    public Task<Result> DetachAsync(FileId id, FileReference reference, CancellationToken cancellationToken = default)
    {
        if (!IsValid(reference))
            return Task.FromResult(Result.Fail(FilesErrors.ReferenceInvalid()));

        lock (state.Gate)
        {
            if (state.Find(caller.TenantId, id, includeDeleted: true) is not { } file)
                return Task.FromResult(Result.Fail(FilesErrors.FileNotFound()));

            return Task.FromResult(file.References.Remove(reference) ? Result.Ok() : Result.Fail(FilesErrors.ReferenceNotFound()));
        }
    }

    /// <inheritdoc />
    public Task<Result<IReadOnlyList<FileReference>>> ListAsync(FileId id, CancellationToken cancellationToken = default)
    {
        lock (state.Gate)
        {
            return Task.FromResult(state.Find(caller.TenantId, id, includeDeleted: true) is { } file
                ? Result<IReadOnlyList<FileReference>>.Ok(file.References.ToList())
                : Result<IReadOnlyList<FileReference>>.Fail(FilesErrors.FileNotFound()));
        }
    }

    /// <summary>Tells whether a reference names a record: a type and an id of 1 to the limit's characters, not blank.</summary>
    private static bool IsValid(FileReference reference) =>
        !string.IsNullOrWhiteSpace(reference.RecordType) && reference.RecordType.Length <= FilesConstants.MaxReferenceLength
        && !string.IsNullOrWhiteSpace(reference.RecordId) && reference.RecordId.Length <= FilesConstants.MaxReferenceLength;
}
