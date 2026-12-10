using Files.Application.Access.Models;
using WoD.Sdk.Beta.Be.Files.References;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Application.Files.Queries;

/// <summary>Reads the records that reference a file.</summary>
public sealed record GetFileReferencesQuery(FileRequestActor Actor, FileId Id)
    : IQuery<AppResult<IReadOnlyList<FileReference>>>;
