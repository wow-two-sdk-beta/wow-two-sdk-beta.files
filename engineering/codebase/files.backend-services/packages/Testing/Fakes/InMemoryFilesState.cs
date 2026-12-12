using WoD.Sdk.Beta.Be.Files.Audit;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Foundation.Errors;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Holds what every fake broker shares: the files, their bytes and references, and the audit trail, behind
/// one lock. Brokers take <see cref="Gate"/> around each call.</summary>
/// <param name="time">The clock files and URLs are stamped with.</param>
/// <param name="baseUrl">The base of every URL the fake issues.</param>
/// <param name="defaultTenantId">The tenant whose URLs carry no tenant segment.</param>
internal sealed class InMemoryFilesState(TimeProvider time, Uri baseUrl, string defaultTenantId)
{
    private readonly Dictionary<FileId, InMemoryStoredFile> files = [];
    private readonly List<(string TenantId, FileAuditEntryModel Entry)> audit = [];
    private long fileSequence;
    private long auditSequence;

    /// <summary>Gets the lock every broker holds while it reads or changes the store.</summary>
    public Lock Gate { get; } = new();

    /// <summary>Gets the clock files and URLs are stamped with.</summary>
    public TimeProvider Time { get; } = time;

    /// <summary>Gets the base of every URL the fake issues.</summary>
    public Uri BaseUrl { get; } = baseUrl;

    /// <summary>Gets the tenant whose URLs carry no tenant segment.</summary>
    public string DefaultTenantId { get; } = defaultTenantId;

    /// <summary>Gets the tenant's files that are still there: not past their expiry without a reference.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="includeDeleted">Whether deleted, still restorable files count.</param>
    /// <returns>The files, newest first.</returns>
    public IEnumerable<InMemoryStoredFile> Live(string tenantId, bool includeDeleted)
    {
        var now = Time.GetUtcNow();
        return files.Values.Where(file => IsLive(file, tenantId, includeDeleted, now)).OrderByDescending(file => file.Sequence);
    }

    /// <summary>Finds one of the tenant's files that is still there.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="id">The file.</param>
    /// <param name="includeDeleted">Whether a deleted, still restorable file counts.</param>
    /// <returns>The file; none when the tenant holds no such file.</returns>
    public InMemoryStoredFile? Find(string tenantId, FileId id, bool includeDeleted) =>
        files.TryGetValue(id, out var file) && IsLive(file, tenantId, includeDeleted, Time.GetUtcNow()) ? file : null;

    /// <summary>Finds the tenant's file an earlier upload stored under an idempotency key, deleted or not.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="idempotencyKey">The key.</param>
    /// <returns>The file; none when no upload used the key.</returns>
    public InMemoryStoredFile? FindByKey(string tenantId, string idempotencyKey) =>
        files.Values.FirstOrDefault(file => file.Model.TenantId == tenantId && file.IdempotencyKey == idempotencyKey);

    /// <summary>Stores a new file.</summary>
    /// <param name="model">The file's metadata.</param>
    /// <param name="bytes">The file's bytes.</param>
    /// <param name="idempotencyKey">The upload's idempotency key.</param>
    /// <returns>The stored file.</returns>
    public InMemoryStoredFile Add(FileModel model, byte[] bytes, string? idempotencyKey)
    {
        var file = new InMemoryStoredFile(model, bytes, ++fileSequence, idempotencyKey);
        files[model.Id] = file;
        return file;
    }

    /// <summary>Adds an entry to the tenant's audit trail.</summary>
    /// <param name="caller">The caller the entry is for.</param>
    /// <param name="fileId">The file; none for an upload refused before a file existed.</param>
    /// <param name="action">What the call did.</param>
    /// <param name="bytes">The bytes received or served.</param>
    /// <param name="appId">The app the call came from.</param>
    /// <param name="refusal">The error that refused the call; none for a call that succeeded.</param>
    public void Record(FakeFilesCaller caller, FileId? fileId, FileAuditAction action, long? bytes = null, string? appId = null, AppError? refusal = null) =>
        audit.Add((caller.TenantId, new FileAuditEntryModel
        {
            Sequence = ++auditSequence,
            FileId = fileId,
            Action = action,
            Outcome = refusal is null ? FileAuditOutcome.Ok : FileAuditOutcome.Refused,
            ErrorCode = refusal?.Type.ToString(),
            SubjectId = caller.SubjectId,
            AppId = appId,
            Bytes = bytes,
            OccurredAtUtc = Time.GetUtcNow(),
        }));

    /// <summary>Gets the tenant's audit entries, newest first.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The entries.</returns>
    public IEnumerable<FileAuditEntryModel> Trail(string tenantId) =>
        audit.Where(row => row.TenantId == tenantId).Select(row => row.Entry).OrderByDescending(entry => entry.Sequence);

    private static bool IsLive(InMemoryStoredFile file, string tenantId, bool includeDeleted, DateTimeOffset now) =>
        file.Model.TenantId == tenantId
        && (includeDeleted || file.Model.DeletedAtUtc is null)
        && (file.Model.ExpiresAtUtc is null || file.Model.ExpiresAtUtc > now || file.References.Count > 0);
}
