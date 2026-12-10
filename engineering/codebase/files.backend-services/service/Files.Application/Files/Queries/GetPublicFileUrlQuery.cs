using Files.Application.Access.Models;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Files.Urls;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Application.Files.Queries;

/// <summary>Reads the immutable URL of a public file.</summary>
public sealed record GetPublicFileUrlQuery(FileRequestActor Actor, FileId Id, int? Width)
    : IQuery<AppResult<Uri>>;
