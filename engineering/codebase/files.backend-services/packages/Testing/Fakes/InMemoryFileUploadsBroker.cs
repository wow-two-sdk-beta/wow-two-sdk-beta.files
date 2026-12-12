using System.Security.Cryptography;
using WoD.Sdk.Beta.Be.Files.Audit;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Files.Uploads;
using WoD.Sdk.Beta.Be.Foundation.Errors;
using WoD.Sdk.Beta.Be.Foundation.Results;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Integrates the fake upload: reads the bytes, checks the name against them, hashes them and stores the file
/// ready at once.</summary>
/// <remarks>No app policy applies: any size, type and app is accepted. Image variants are never made.</remarks>
internal sealed class InMemoryFileUploadsBroker(InMemoryFilesState state, FakeFilesCaller caller) : IFileUploadsBroker
{
    /// <inheritdoc />
    public async Task<Result<FileModel>> UploadAsync(Stream content, UploadSpec spec, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(spec);

        using var copy = new MemoryStream();
        await content.CopyToAsync(copy, cancellationToken);
        var bytes = copy.ToArray();
        var idempotencyKey = string.IsNullOrWhiteSpace(spec.IdempotencyKey) ? null : spec.IdempotencyKey;

        lock (state.Gate)
        {
            if (idempotencyKey is not null && state.FindByKey(caller.TenantId, idempotencyKey) is { } earlier)
                return Result<FileModel>.Ok(earlier.Model);

            if (spec.VariantPresets is { } presets
                && (presets.Count > 5 || presets.Any(preset => !ImageVariantPresets.TryGetWidth(preset, out _))))
                return Refuse(FilesErrors.VariantPresetsInvalid(), spec.AppId);

            var checkedFile = FakeFileTypes.Validate(spec.Name, spec.ContentType, bytes);
            if (checkedFile is Result<FakeRecognizedFile>.Failure invalid)
                return Refuse(invalid.Error, spec.AppId);

            var recognized = ((Result<FakeRecognizedFile>.Success)checkedFile).Value;

            var model = new FileModel
            {
                Id = FileId.New(),
                TenantId = caller.TenantId,
                OrganizationId = caller.OrganizationId,
                AppId = spec.AppId,
                OwnerId = caller.SubjectId,
                Name = recognized.Name,
                ContentType = recognized.Type?.MimeType ?? FakeFileTypes.OctetStream,
                Kind = recognized.Type?.Kind ?? FileKind.Generic,
                Size = bytes.Length,
                Sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes)),
                Visibility = spec.Visibility,
                State = FileState.Ready,
                CreatedAtUtc = state.Time.GetUtcNow(),
                ExpiresAtUtc = spec.ExpiresAtUtc?.ToUniversalTime(),
            };
            state.Add(model, bytes, idempotencyKey);
            state.Record(caller, model.Id, FileAuditAction.Upload, model.Size, spec.AppId);
            return Result<FileModel>.Ok(model);
        }
    }

    /// <summary>Records a refused upload and answers with its error.</summary>
    private Result<FileModel> Refuse(AppError error, string? appId)
    {
        state.Record(caller, fileId: null, FileAuditAction.Upload, appId: appId, refusal: error);
        return Result<FileModel>.Fail(error);
    }
}
