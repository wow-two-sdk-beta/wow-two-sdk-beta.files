using Files.Application.Access.Models;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Application.Files.Commands;

/// <summary>Soft-deletes a file.</summary>
public sealed record DeleteFileCommand(FileRequestActor Actor, FileId Id)
    : ICommand<AppResult<FileModel>>;
