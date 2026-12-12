namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Configures the in-memory Files fake: who its brokers act for and where the URLs they issue point.</summary>
public sealed class FakeFilesOptions
{
    /// <summary>Gets or sets the tenant the fake's brokers act for; a safe storage key segment
    /// (<see cref="FilesConstants.TenantIdPattern"/>). URLs of this tenant carry no tenant segment, as the module's
    /// default tenant's do.</summary>
    public string TenantId { get; set; } = "default";

    /// <summary>Gets or sets the organization stamped on the files the fake stores.</summary>
    public string? OrganizationId { get; set; }

    /// <summary>Gets or sets the subject stamped on the files the fake stores as their owner, and on audit entries.</summary>
    public string? SubjectId { get; set; } = "fake-subject";

    /// <summary>Gets or sets the base of every URL the fake issues; it is obviously fake and serves nothing.</summary>
    public Uri BaseUrl { get; set; } = new("https://files.fake");
}
