using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Files.Urls;
using WoD.Sdk.Beta.Be.Foundation.Errors;
using WoD.Sdk.Beta.Be.Foundation.Results;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Integrates the fake URLs: signed links to the caller's tenant's files, and the content-addressed link of a
/// public one, all on the fake's base address.</summary>
/// <remarks>Nothing serves these URLs. A public URL is the same for the same bytes: <c>/m/{sha256}.{extension}</c>. A
/// signed URL carries an expiry and a signature that is a plain hash, not a secret's. With no variants, a width never
/// changes the URL.</remarks>
internal sealed class InMemoryFileUrlsBroker(InMemoryFilesState state, FakeFilesCaller caller) : IFileUrlsBroker
{
    /// <inheritdoc />
    public Task<Result<SignedFileUrl>> IssueAsync(FileId id, UrlSpec spec, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(spec);

        if (spec.Width is <= 0)
            return Task.FromResult(Result<SignedFileUrl>.Fail(WidthInvalid()));

        lock (state.Gate)
        {
            if (state.Find(caller.TenantId, id, includeDeleted: false) is null)
                return Task.FromResult(Result<SignedFileUrl>.Fail(FilesErrors.FileNotFound()));

            var lifetime = spec.Lifetime <= TimeSpan.Zero ? TimeSpan.FromMinutes(5) : spec.Lifetime;
            var expires = (state.Time.GetUtcNow() + lifetime).ToUnixTimeSeconds();
            var disposition = spec.Disposition == FileDisposition.Attachment ? "a" : "i";
            var payload = string.Create(CultureInfo.InvariantCulture, $"fake\n{caller.TenantId}\n{id}\n{expires}\n{disposition}");
            var signature = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            var path = string.Create(CultureInfo.InvariantCulture, $"{FilesRouteConstants.SignedFile}/{id}?exp={expires}&d={disposition}&sig={signature}");
            return Task.FromResult(Result<SignedFileUrl>.Ok(new SignedFileUrl(Build(path), DateTimeOffset.FromUnixTimeSeconds(expires))));
        }
    }

    /// <inheritdoc />
    public Task<Result<Uri>> GetPublicUrlAsync(FileId id, int? width = null, CancellationToken cancellationToken = default)
    {
        if (width is <= 0)
            return Task.FromResult(Result<Uri>.Fail(WidthInvalid()));

        lock (state.Gate)
        {
            if (state.Find(caller.TenantId, id, includeDeleted: false) is not { } file)
                return Task.FromResult(Result<Uri>.Fail(FilesErrors.FileNotFound()));
            if (file.Model.Visibility != FileVisibility.Public)
                return Task.FromResult(Result<Uri>.Fail(FilesErrors.FileNotPublic()));

            var extension = FakeFileTypes.ExtensionOfMimeType(file.Model.ContentType);
            return Task.FromResult(Result<Uri>.Ok(Build($"{FilesRouteConstants.PublicFile}/{file.Model.Sha256}.{extension}")));
        }
    }

    /// <summary>Builds a URL on the fake's base address, under a tenant segment unless it is the default tenant.</summary>
    private Uri Build(string path)
    {
        var prefix = caller.TenantId == state.DefaultTenantId ? string.Empty : $"t/{caller.TenantId}/";
        return new Uri($"{state.BaseUrl.ToString().TrimEnd('/')}/{prefix}{path}");
    }

    private static AppError WidthInvalid() => AppErrorFactory.Validation("The width must be at least 1 pixel.");
}
