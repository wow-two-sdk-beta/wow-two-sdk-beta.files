using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace WoD.Sdk.Beta.Be.Files.Module.Imports.Commands;

/// <summary>Opens a file import with an initial push token.</summary>
internal sealed record OpenFileImportCommand(FileImportSpec Spec) : ICommand<AppResult<FileImportTicketModel>>;
