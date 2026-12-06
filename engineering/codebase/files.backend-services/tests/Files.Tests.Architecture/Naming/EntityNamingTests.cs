using System.Reflection;
using WoW.Two.Sdk.Beta.Be.Files;
using WoW.Two.Sdk.Beta.Be.Files.Client;
using WoW.Two.Sdk.Beta.Be.Files.Formats;
using WoW.Two.Sdk.Beta.Be.Files.Module;
using WoW.Two.Sdk.Beta.Be.Files.Server.Delivery;
using WoW.Two.Sdk.Beta.Be.Testing.Architecture;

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
