using Files.Application.Files.Commands;
using Files.Infrastructure.Access.Extensions;
using WoD.Sdk.Beta.Be.Files.Module.Callers;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Files.Uploads;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Infrastructure.Files.CommandHandlers;

/// <inheritdoc />
public sealed class UploadFileCommandHandler(IFileUploadsBroker uploads, FilesCallerOverride callers)
    : ICommandHandler<UploadFileCommand, AppResult<FileModel>>
{
    /// <inheritdoc />
    public async ValueTask<AppResult<FileModel>> HandleAsync(UploadFileCommand request, CancellationToken ct)
    {
        using var caller = callers.Use(request.Actor);
        var result = await uploads.UploadAsync(request.Contents, request.Spec, ct);

        return result.Match(value => AppResult<FileModel>.Ok(value), error => AppResult<FileModel>.Fail(error));
    }
}
