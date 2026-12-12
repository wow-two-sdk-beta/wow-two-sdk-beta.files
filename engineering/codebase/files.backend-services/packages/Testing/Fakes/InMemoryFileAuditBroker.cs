using System.Globalization;
using WoD.Sdk.Beta.Be.Files.Audit;
using WoD.Sdk.Beta.Be.Foundation.Results;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Integrates the fake audit trail: what the other fake brokers did to the caller's tenant's files, newest
/// first.</summary>
internal sealed class InMemoryFileAuditBroker(InMemoryFilesState state, FakeFilesCaller caller) : IFileAuditBroker
{
    /// <inheritdoc />
    public Task<Result<FileAuditPage>> ListAsync(FileAuditQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        long? before = null;
        if (query.Cursor is not null)
        {
            if (!long.TryParse(query.Cursor, NumberStyles.None, CultureInfo.InvariantCulture, out var sequence))
                return Task.FromResult(Result<FileAuditPage>.Fail(FilesErrors.CursorInvalid()));
            before = sequence;
        }

        lock (state.Gate)
        {
            var rows = state.Trail(caller.TenantId)
                .Where(entry => before is not { } cursor || entry.Sequence < cursor)
                .Where(entry => query.FileId is not { } fileId || entry.FileId == fileId)
                .Where(entry => query.Action is not { } action || entry.Action == action);

            var limit = Math.Clamp(query.Limit, 1, FilesConstants.MaxPageSize);
            var page = rows.Take(limit + 1).ToList();
            var next = page.Count > limit ? page[limit - 1].Sequence.ToString(CultureInfo.InvariantCulture) : null;
            return Task.FromResult(Result<FileAuditPage>.Ok(new FileAuditPage(page.Take(limit).ToList(), next)));
        }
    }
}
