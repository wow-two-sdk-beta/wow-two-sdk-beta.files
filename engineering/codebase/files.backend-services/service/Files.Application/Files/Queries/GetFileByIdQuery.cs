using Files.Application.Access.Models;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Application.Files.Queries;

/// <summary>Reads one file's metadata.</summary>
public sealed record GetFileByIdQuery(FileRequestActor Actor, FileId Id)
    : IQuery<AppResult<FileModel>>;
