using System.Reflection;
using WoD.Sdk.Beta.Be.Files;
using WoD.Sdk.Beta.Be.Files.Client;
using WoD.Sdk.Beta.Be.Files.Formats;
using WoD.Sdk.Beta.Be.Files.Module;
using WoD.Sdk.Beta.Be.Files.Server.Delivery;
using WoD.Sdk.Beta.Be.Testing.Architecture;

namespace Files.Tests.Architecture.Naming;

/// <summary>
/// Entity rule over every package of the family: each entity it declares ends with <c>Entity</c>
/// (entity convention § Type name).
/// </summary>
public sealed class EntityNamingTests : EntityNamingTestBase
{
    protected override IEnumerable<Assembly> Assemblies =>
    [
        typeof(FilesScopeConstants).Assembly,
        typeof(FileTypeConstants).Assembly,
        typeof(FilesModuleServiceCollectionExtensions).Assembly,
        typeof(FilesClientOptions).Assembly,
        typeof(FilesDeliveryEndpointMetadata).Assembly,
    ];
}
