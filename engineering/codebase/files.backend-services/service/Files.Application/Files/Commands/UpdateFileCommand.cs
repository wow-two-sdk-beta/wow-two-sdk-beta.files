using Files.Application.Access.Models;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Application.Files.Commands;

/// <summary>Updates a file's metadata.</summary>
public sealed record UpdateFileCommand(FileRequestActor Actor, FileId Id, FilePatch Patch)
    : ICommand<AppResult<FileModel>>;
