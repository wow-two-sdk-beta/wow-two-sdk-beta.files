using System.Text.RegularExpressions;
using WoD.Sdk.Beta.Be.Files.Audit;
using WoD.Sdk.Beta.Be.Files.References;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Files.Testing.Files;
using WoD.Sdk.Beta.Be.Files.Uploads;
using WoD.Sdk.Beta.Be.Files.Urls;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Fakes the Files contract in memory: every broker over one shared store, with no database, no blob store and
/// no service to start.</summary>
/// <remarks>
/// <para>The fake keeps the contract's rules a test leans on: a tenant sees only its own files, an upload honours its
/// visibility and idempotency key and is ready at once, a deleted file hides until restored, a reference keeps a file
/// past its expiry, and every upload, read, change, delete and restore is audited.</para>
/// <para>It leaves out what needs the real store: <b>image variants</b> (an upload makes none, a width never changes a
/// URL, and <see cref="IFileStoreBroker.OpenImageAsync"/> opens the original), app policies and size limits, retention
/// and the sweep, and serving a URL. It recognizes only the common types (png, jpg, gif, webp, svg, pdf, zip, txt, md,
/// json, csv) and stores anything else as plain bytes.</para>
/// <para>Register it in a test host with <see cref="FakeFilesServiceCollectionExtensions.AddFakeFiles"/>. The store
/// lives and dies with its instance: build one per test, or share one across a host's tests and read it back through
/// the brokers.</para>
/// </remarks>
public sealed class InMemoryFiles
{
    private readonly InMemoryFilesState state;
    private readonly FakeFilesCaller caller;

    /// <summary>Initializes an empty store with the brokers of one caller.</summary>
    /// <param name="options">Who the brokers act for and where URLs point; the defaults when none.</param>
    /// <param name="time">The clock files and URLs are stamped with; the system clock when none.</param>
    /// <exception cref="ArgumentException">The tenant is not a safe storage key segment.</exception>
    public InMemoryFiles(FakeFilesOptions? options = null, TimeProvider? time = null)
        : this(Open(options ?? new FakeFilesOptions(), time ?? TimeProvider.System))
    {
    }

    private InMemoryFiles((InMemoryFilesState State, FakeFilesCaller Caller) opened)
        : this(opened.State, opened.Caller)
    {
    }

    private InMemoryFiles(InMemoryFilesState state, FakeFilesCaller caller)
    {
        if (!Regex.IsMatch(caller.TenantId, FilesConstants.TenantIdPattern))
            throw new ArgumentException($"The tenant must match {FilesConstants.TenantIdPattern}.");

        this.state = state;
        this.caller = caller;
        Uploads = new InMemoryFileUploadsBroker(state, caller);
        Store = new InMemoryFileStoreBroker(state, caller);
        References = new InMemoryFileReferencesBroker(state, caller);
        Urls = new InMemoryFileUrlsBroker(state, caller);
        Audit = new InMemoryFileAuditBroker(state, caller);
        Brokers = new FilesBrokerSet(Uploads, Store, References, Urls, Audit);
    }

    /// <summary>Gets the tenant these brokers act for.</summary>
    public string TenantId => caller.TenantId;

    /// <summary>Gets the upload broker.</summary>
    public IFileUploadsBroker Uploads { get; }

    /// <summary>Gets the store broker.</summary>
    public IFileStoreBroker Store { get; }

    /// <summary>Gets the references broker.</summary>
    public IFileReferencesBroker References { get; }

    /// <summary>Gets the URLs broker.</summary>
    public IFileUrlsBroker Urls { get; }

    /// <summary>Gets the audit broker.</summary>
    public IFileAuditBroker Audit { get; }

    /// <summary>Gets every broker as one set, as the conformance suite takes them.</summary>
    public FilesBrokerSet Brokers { get; }

    /// <summary>Opens the same store as another tenant: its brokers see that tenant's files and none of this one's.</summary>
    /// <param name="tenantId">The other tenant, a safe storage key segment.</param>
    /// <param name="subjectId">The subject the other brokers stamp; this one's when none.</param>
    /// <returns>The other tenant's view of the store.</returns>
    /// <exception cref="ArgumentException">The tenant is not a safe storage key segment.</exception>
    public InMemoryFiles ForTenant(string tenantId, string? subjectId = null) =>
        new(state, new FakeFilesCaller(tenantId, caller.OrganizationId, subjectId ?? caller.SubjectId));

    private static (InMemoryFilesState State, FakeFilesCaller Caller) Open(FakeFilesOptions options, TimeProvider time) =>
        (new InMemoryFilesState(time, options.BaseUrl, options.TenantId), new FakeFilesCaller(options.TenantId, options.OrganizationId, options.SubjectId));
}
