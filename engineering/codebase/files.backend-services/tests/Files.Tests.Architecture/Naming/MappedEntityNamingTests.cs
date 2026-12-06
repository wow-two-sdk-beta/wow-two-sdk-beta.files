using Microsoft.EntityFrameworkCore;
using WoW.Two.Sdk.Beta.Be.Files.Module;
using WoW.Two.Sdk.Beta.Be.Files.Module.Persistence;
using WoW.Two.Sdk.Beta.Be.Testing.Data.Architecture;

namespace Files.Tests.Architecture.Naming;

/// <summary>
/// Mapped-entity rule over the module's <see cref="FilesDbContext"/>: every entity type its model maps ends with
/// <c>Entity</c> (entity convention § Type name). The model builds against an unreachable host, so no connection opens.
/// </summary>
public sealed class MappedEntityNamingTests : MappedEntityNamingTestBase
{
    protected override DbContext CreateContext()
    {
        var builder = new DbContextOptionsBuilder<FilesDbContext>();
        builder.UseFilesStore(new FilesModuleOptions { ConnectionString = "Host=127.0.0.1;Port=1;Database=unused;Timeout=1" });

        return new FilesDbContext(builder.Options);
    }
}
