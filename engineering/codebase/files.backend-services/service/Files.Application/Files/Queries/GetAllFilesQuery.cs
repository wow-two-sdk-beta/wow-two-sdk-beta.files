using Files.Application.Access.Models;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Application.Files.Queries;

/// <summary>Pages the authorized tenant's files.</summary>
public sealed record GetAllFilesQuery(FileRequestActor Actor, FileQuery Criteria)
    : IQuery<AppResult<FilePage>>;
