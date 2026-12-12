using System.Globalization;
using WoD.Sdk.Beta.Be.Files.Audit;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Foundation.Results;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Integrates the fake store: the caller's tenant's files, read, listed, changed, deleted and restored in
/// memory.</summary>
/// <remarks>There are no image variants, so an image preset opens the original. A deleted file stays restorable for
/// good: no retention runs and no sweep purges it.</remarks>
internal sealed class InMemoryFileStoreBroker(InMemoryFilesState state, FakeFilesCaller caller) : IFileStoreBroker
{
    /// <inheritdoc />
    public Task<Result<FileModel>> GetAsync(FileId id, CancellationToken cancellationToken = default)
    {
        lock (state.Gate)
        {
            return Task.FromResult(state.Find(caller.TenantId, id, includeDeleted: true) is { } file
                ? Result<FileModel>.Ok(file.Model)
                : Result<FileModel>.Fail(FilesErrors.FileNotFound()));
        }
    }

    /// <inheritdoc />
    public Task<Result<FileContent>> OpenReadAsync(FileId id, ByteRange? range = null, CancellationToken cancellationToken = default)
    {
        lock (state.Gate)
            return Task.FromResult(Open(id, range));
    }

    /// <inheritdoc />
    public Task<Result<FileContent>> OpenImageAsync(FileId id, string preset, CancellationToken cancellationToken = default)
    {
        if (!ImageVariantPresets.TryGetWidth(preset, out _))
            return Task.FromResult(Result<FileContent>.Fail(FilesErrors.VariantPresetsInvalid()));

        lock (state.Gate)
            return Task.FromResult(Open(id, range: null));
    }

    /// <inheritdoc />
    public Task<Result<FilePage>> ListAsync(FileQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        long? before = null;
        if (query.Cursor is not null)
        {
            if (!long.TryParse(query.Cursor, NumberStyles.None, CultureInfo.InvariantCulture, out var sequence))
                return Task.FromResult(Result<FilePage>.Fail(FilesErrors.CursorInvalid()));
            before = sequence;
        }

        lock (state.Gate)
        {
            var rows = state.Live(caller.TenantId, query.IncludeDeleted)
                .Where(file => query.AppId is null || file.Model.AppId == query.AppId)
                .Where(file => query.OwnerId is null || file.Model.OwnerId == query.OwnerId)
                .Where(file => query.Kind is not { } kind || file.Model.Kind == kind)
                .Where(file => query.State is not { } fileState || file.Model.State == fileState)
                .Where(file => query.CreatedAfterUtc is not { } after || file.Model.CreatedAtUtc > after.ToUniversalTime())
                .Where(file => before is not { } cursor || file.Sequence < cursor);

            var limit = Math.Clamp(query.Limit, 1, FilesConstants.MaxPageSize);
            var page = rows.Take(limit + 1).ToList();
            var next = page.Count > limit ? page[limit - 1].Sequence.ToString(CultureInfo.InvariantCulture) : null;
            return Task.FromResult(Result<FilePage>.Ok(new FilePage(page.Take(limit).Select(file => file.Model).ToList(), next)));
        }
    }

    /// <inheritdoc />
    public Task<Result<FileModel>> UpdateAsync(FileId id, FilePatch patch, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(patch);

        lock (state.Gate)
        {
            if (state.Find(caller.TenantId, id, includeDeleted: false) is not { } file)
                return Task.FromResult(Result<FileModel>.Fail(FilesErrors.FileNotFound()));

            var changed = file.Model;
            if (patch.Name is not null)
            {
                if (FakeFileTypes.SafeName(patch.Name) is not { } name)
                    return Task.FromResult(Result<FileModel>.Fail(FilesErrors.NameInvalid()));

                // A new extension must name the stored type, so a rename never turns checked bytes into another type.
                if (FakeFileTypes.FromName(name) is { } claimed && claimed.MimeType != file.Model.ContentType)
                    return Task.FromResult(Result<FileModel>.Fail(FilesErrors.ContentMismatch()));
                changed = changed with { Name = name };
            }

            if (patch.Visibility is { } visibility)
                changed = changed with { Visibility = visibility };
            if (patch.ExpiresAtUtc is { } expiresAt)
                changed = changed with { ExpiresAtUtc = expiresAt.ToUniversalTime() };

            file.Model = changed;
            state.Record(caller, id, FileAuditAction.Update, appId: changed.AppId);
            return Task.FromResult(Result<FileModel>.Ok(changed));
        }
    }

    /// <inheritdoc />
    public Task<Result<FileModel>> DeleteAsync(FileId id, CancellationToken cancellationToken = default)
    {
        lock (state.Gate)
        {
            if (state.Find(caller.TenantId, id, includeDeleted: true) is not { } file)
                return Task.FromResult(Result<FileModel>.Fail(FilesErrors.FileNotFound()));

            if (file.Model.DeletedAtUtc is null)
            {
                file.Model = file.Model with { DeletedAtUtc = state.Time.GetUtcNow() };
                state.Record(caller, id, FileAuditAction.Delete, appId: file.Model.AppId);
            }

            return Task.FromResult(Result<FileModel>.Ok(file.Model));
        }
    }

    /// <inheritdoc />
    public Task<Result<FileModel>> RestoreAsync(FileId id, CancellationToken cancellationToken = default)
    {
        lock (state.Gate)
        {
            if (state.Find(caller.TenantId, id, includeDeleted: true) is not { } file)
                return Task.FromResult(Result<FileModel>.Fail(FilesErrors.FileNotFound()));

            if (file.Model.DeletedAtUtc is not null)
            {
                file.Model = file.Model with { DeletedAtUtc = null };
                state.Record(caller, id, FileAuditAction.Restore, appId: file.Model.AppId);
            }

            return Task.FromResult(Result<FileModel>.Ok(file.Model));
        }
    }

    /// <summary>Opens a live file's bytes, whole or a range clamped to the file, and audits the read.</summary>
    private Result<FileContent> Open(FileId id, ByteRange? range)
    {
        if (state.Find(caller.TenantId, id, includeDeleted: false) is not { } file)
            return Result<FileContent>.Fail(FilesErrors.FileNotFound());

        var size = file.Bytes.LongLength;
        var from = range?.From ?? 0;
        var to = Math.Min(range?.To ?? size - 1, size - 1);
        if (range is not null && (from < 0 || from >= size || to < from))
            return Result<FileContent>.Fail(FilesErrors.RangeInvalid(size));

        var length = size == 0 ? 0 : to - from + 1;
        var content = new MemoryStream(file.Bytes, (int)from, (int)length, writable: false);
        state.Record(caller, id, FileAuditAction.Download, length, file.Model.AppId);
        return Result<FileContent>.Ok(new FileContent(content, file.Model.ContentType, length, size, range is null ? null : new ByteRange(from, to)));
    }
}
