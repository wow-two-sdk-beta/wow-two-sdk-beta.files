using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WoD.Sdk.Beta.Be.Files.Audit;
using WoD.Sdk.Beta.Be.Files.References;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Files.Uploads;
using WoD.Sdk.Beta.Be.Files.Urls;

namespace WoD.Sdk.Beta.Be.Files.Testing.Fakes;

/// <summary>Registers the in-memory Files fake in a test host.</summary>
public static class FakeFilesServiceCollectionExtensions
{
    /// <summary>Swaps every Files broker for the in-memory fake: the uploads, store, references, URLs and audit brokers
    /// all resolve to one singleton <see cref="InMemoryFiles"/> store, whatever registered them before.</summary>
    /// <remarks>Call it after the host's own registrations (a test host's service override does). The fake stamps files
    /// with the host's <see cref="TimeProvider"/> when one is registered, else the system clock. Resolve
    /// <see cref="InMemoryFiles"/> to read the store back or to reach another tenant's view.</remarks>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Changes the tenant, the stamped subject and the URL base; none keeps the defaults.</param>
    /// <returns>The service collection.</returns>
    public static IServiceCollection AddFakeFiles(this IServiceCollection services, Action<FakeFilesOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var options = new FakeFilesOptions();
        configure?.Invoke(options);

        services.RemoveAll<InMemoryFiles>();
        services.RemoveAll<IFileUploadsBroker>();
        services.RemoveAll<IFileStoreBroker>();
        services.RemoveAll<IFileReferencesBroker>();
        services.RemoveAll<IFileUrlsBroker>();
        services.RemoveAll<IFileAuditBroker>();

        services.AddSingleton(provider => new InMemoryFiles(options, provider.GetService<TimeProvider>()));
        services.AddSingleton<IFileUploadsBroker>(provider => provider.GetRequiredService<InMemoryFiles>().Uploads);
        services.AddSingleton<IFileStoreBroker>(provider => provider.GetRequiredService<InMemoryFiles>().Store);
        services.AddSingleton<IFileReferencesBroker>(provider => provider.GetRequiredService<InMemoryFiles>().References);
        services.AddSingleton<IFileUrlsBroker>(provider => provider.GetRequiredService<InMemoryFiles>().Urls);
        services.AddSingleton<IFileAuditBroker>(provider => provider.GetRequiredService<InMemoryFiles>().Audit);
        return services;
    }
}
