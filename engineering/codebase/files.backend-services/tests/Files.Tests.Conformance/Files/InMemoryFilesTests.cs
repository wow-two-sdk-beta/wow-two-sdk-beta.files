using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using WoD.Sdk.Beta.Be.Files.Audit;
using WoD.Sdk.Beta.Be.Files.References;
using WoD.Sdk.Beta.Be.Files.Store;
using WoD.Sdk.Beta.Be.Files.Testing.Fakes;
using WoD.Sdk.Beta.Be.Files.Testing.Files;
using WoD.Sdk.Beta.Be.Files.Uploads;
using WoD.Sdk.Beta.Be.Files.Urls;
using WoD.Sdk.Beta.Be.Foundation.Errors;
using WoD.Sdk.Beta.Be.Foundation.Results;

namespace Files.Tests.Conformance.Files;

/// <summary>What the in-memory fake adds beyond the contract suite: its registration, its public URLs, and the
/// image-preset read that has no variants to pick.</summary>
public sealed class InMemoryFilesTests
{
    /// <summary>One line swaps every broker, over one store, even when a real one was registered first.</summary>
    [Fact]
    public void AddFakeFiles_ShouldResolveEveryBrokerToOneStore_WhateverWasRegisteredBefore()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IFileStoreBroker>(_ => throw new InvalidOperationException("The real broker was resolved."));
        services.AddFakeFiles();

        using var provider = services.BuildServiceProvider(validateScopes: true);
        var files = provider.GetRequiredService<InMemoryFiles>();

        provider.GetRequiredService<IFileUploadsBroker>().Should().BeSameAs(files.Uploads);
        provider.GetRequiredService<IFileStoreBroker>().Should().BeSameAs(files.Store);
        provider.GetRequiredService<IFileReferencesBroker>().Should().BeSameAs(files.References);
        provider.GetRequiredService<IFileUrlsBroker>().Should().BeSameAs(files.Urls);
        provider.GetRequiredService<IFileAuditBroker>().Should().BeSameAs(files.Audit);
        provider.GetRequiredService<InMemoryFiles>().Should().BeSameAs(files);
    }

    /// <summary>The fake stamps with the host's clock and the configured tenant.</summary>
    [Fact]
    public async Task AddFakeFiles_ShouldStampWithTheHostClockAndTheConfiguredTenant()
    {
        var now = new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var services = new ServiceCollection();
        services.AddSingleton<TimeProvider>(new FixedTime(now));
        services.AddFakeFiles(options => options.TenantId = "scfd");

        using var provider = services.BuildServiceProvider(validateScopes: true);
        var file = Value(await Upload(provider.GetRequiredService<IFileUploadsBroker>(), "logo.png"));

        file.Should().Match<FileModel>(model => model.TenantId == "scfd" && model.CreatedAtUtc == now);
    }

    /// <summary>A public file's URL is the same for the same bytes, on the fake's base, and the default tenant has no
    /// tenant segment while another tenant has.</summary>
    [Fact]
    public async Task GetPublicUrlAsync_ShouldBeDeterministic_OnTheFakeBase()
    {
        var files = new InMemoryFiles();
        var first = Value(await Upload(files.Uploads, "a.png", FileVisibility.Public));
        var second = Value(await Upload(files.Uploads, "b.png", FileVisibility.Public));
        var other = files.ForTenant("other-tenant");
        var third = Value(await Upload(other.Uploads, "c.png", FileVisibility.Public));

        var url = Value(await files.Urls.GetPublicUrlAsync(first.Id));

        url.Should().Be(new Uri($"https://files.fake/m/{FilesSamples.Sha256(FilesSamples.Png)}.png"));
        Value(await files.Urls.GetPublicUrlAsync(second.Id)).Should().Be(url);
        Value(await other.Urls.GetPublicUrlAsync(third.Id)).Should().Be(new Uri($"https://files.fake/t/other-tenant/m/{FilesSamples.Sha256(FilesSamples.Png)}.png"));
    }

    /// <summary>An image preset opens the original, whole; an unknown preset is refused.</summary>
    [Fact]
    public async Task OpenImageAsync_ShouldOpenTheOriginal_ForAPresetAndRefuseAnUnknownOne()
    {
        var files = new InMemoryFiles();
        var file = Value(await Upload(files.Uploads, "a.png"));

        var opened = Value(await files.Store.OpenImageAsync(file.Id, "s2"));
        await using var stream = opened.Content;
        using var copy = new MemoryStream();
        await stream.CopyToAsync(copy);

        copy.ToArray().Should().Equal(FilesSamples.Png);
        opened.Range.Should().BeNull();
        Error(await files.Store.OpenImageAsync(file.Id, "s9")).Type.Should().Be(AppErrorType.Validation);
    }

    /// <summary>A range outside the file is refused, as the module refuses it.</summary>
    [Fact]
    public async Task OpenReadAsync_ShouldFailValidation_WhenTheRangeStartsPastTheEnd()
    {
        var files = new InMemoryFiles();
        var file = Value(await Upload(files.Uploads, "a.png"));

        Error(await files.Store.OpenReadAsync(file.Id, new ByteRange(file.Size, null))).Type.Should().Be(AppErrorType.Validation);
    }

    /// <summary>A file past its expiry is gone, unless a record still uses it.</summary>
    [Fact]
    public async Task GetAsync_ShouldFailNotFound_WhenTheFileExpiredWithoutAReference()
    {
        var clock = new FixedTime(new DateTimeOffset(2030, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var files = new InMemoryFiles(time: clock);
        var expiry = clock.GetUtcNow().AddHours(1);
        var bare = Value(await Upload(files.Uploads, "a.png", expiresAt: expiry));
        var used = Value(await Upload(files.Uploads, "b.png", expiresAt: expiry));
        Done(await files.References.AttachAsync(used.Id, new FileReference("blog.post", "1")));

        clock.Advance(TimeSpan.FromHours(2));

        Error(await files.Store.GetAsync(bare.Id)).Type.Should().Be(AppErrorType.FileNotFound);
        Value(await files.Store.GetAsync(used.Id)).Id.Should().Be(used.Id);
    }

    private static async Task<Result<FileModel>> Upload(IFileUploadsBroker uploads, string name, FileVisibility visibility = FileVisibility.Private, DateTimeOffset? expiresAt = null)
    {
        using var content = new MemoryStream(FilesSamples.Png);
        return await uploads.UploadAsync(content, new UploadSpec { Name = name, Visibility = visibility, ExpiresAtUtc = expiresAt });
    }

    private static T Value<T>(Result<T> result) where T : notnull =>
        result is Result<T>.Success success
            ? success.Value
            : throw new Xunit.Sdk.XunitException(((Result<T>.Failure)result).Error.Message);

    private static AppError Error<T>(Result<T> result) where T : notnull =>
        result is Result<T>.Failure failure ? failure.Error : throw new Xunit.Sdk.XunitException("The call succeeded.");

    private static void Done(Result result)
    {
        if (result is Result.Failure failure)
            throw new Xunit.Sdk.XunitException(failure.Error.Message);
    }

    private sealed class FixedTime(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset now = start;

        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan by) => now += by;
    }
}
