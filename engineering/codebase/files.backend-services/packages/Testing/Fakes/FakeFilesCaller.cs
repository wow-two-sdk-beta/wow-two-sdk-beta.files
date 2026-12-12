namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Represents who a fake broker acts for: one tenant, and the subject and organization it stamps.</summary>
/// <param name="TenantId">The tenant whose files the broker sees.</param>
/// <param name="OrganizationId">The organization stamped on uploads.</param>
/// <param name="SubjectId">The subject stamped on uploads and audit entries.</param>
internal sealed record FakeFilesCaller(string TenantId, string? OrganizationId, string? SubjectId);
