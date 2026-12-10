using WoD.Sdk.Beta.Be.Files.Module.Delivery.Models;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Mediator.Cqrs;
using WoD.Sdk.Beta.Be.Mediator.Result;

namespace WoD.Sdk.Beta.Be.Files.Module.Delivery.Queries;

/// <summary>Finds and opens a signed content download.</summary>
internal sealed record ReadSignedFileDeliveryQuery(string? Tenant, FileId Id, long Expires, string? Disposition, string? Signature, int? Width, FileDeliveryConditions Conditions)
    : IQuery<AppResult<FileDeliveryRead>>;
