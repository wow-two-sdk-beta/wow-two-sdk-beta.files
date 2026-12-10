using Files.Application.Access.Models;
using WoD.Sdk.Beta.Be.Files.References;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Mediator;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace Files.Application.Files.Commands;

/// <summary>Detaches a file from a record.</summary>
public sealed record DetachFileReferenceCommand(FileRequestActor Actor, FileId Id, FileReference Reference)
    : ICommand<AppResult<Unit>>;
