using Mediaspot.Domain.Assets;
using Mediaspot.Domain.Assets.ValueObjects;
using Mediaspot.Domain.Assets.Events;
using Shouldly;

namespace Mediaspot.UnitTests;

public class AssetTests
{
    [Fact]
    public void Constructor_Should_Set_Properties_And_Raise_AssetCreated()
    {
        var metadata = new Metadata("title", "desc", "en");
        var asset = new AudioAsset("ext-1", "title", "desc", 120, 320, 44100, "stereo");

        asset.ExternalId.ShouldBe("ext-1");
        asset.Metadata.Title.ShouldBe("title");
        asset.Metadata.Description.ShouldBe("desc");
        asset.DomainEvents.OfType<AssetCreated>().Any(ac => ac.AssetId == asset.Id).ShouldBeTrue();
    }

    [Fact]
    public void RegisterMediaFile_Should_Add_File_And_Raise_Event()
    {
        var asset = new VideoAsset("ext-2", "Test Video", "Test Description", 90, "1920x1080", 30.0m, "H.264");
        var path = new FilePath("/file.mp4");
        var duration = Duration.FromSeconds(10);

        var mf = asset.RegisterMediaFile(path, duration);

        asset.MediaFiles.ShouldContain(mf);
        asset.DomainEvents.OfType<MediaFileRegistered>().Any(reg => reg.AssetId == asset.Id && reg.MediaFileId == mf.Id.Value).ShouldBeTrue();
    }

    [Fact]
    public void UpdateMetadata_Should_Set_Metadata_And_Raise_Event()
    {
        var asset = new AudioAsset("ext-3", "Test Audio", "Test Description", 120, 320, 44100, "stereo");
        var newMeta = new Metadata("new", "d", "fr");

        asset.UpdateMetadata(newMeta);

        asset.Metadata.ShouldBe(newMeta);
        asset.DomainEvents.OfType<MetadataUpdated>().Any(mu => mu.AssetId == asset.Id).ShouldBeTrue();
    }

    [Fact]
    public void UpdateMetadata_Should_Throw_If_Title_Empty()
    {
        var asset = new VideoAsset("ext-4", "Test Video", "Test Description", 90, "1280x720", 24.0m, "H.264");
        var invalid = new Metadata("", null, null);

        Should.Throw<ArgumentException>(() => asset.UpdateMetadata(invalid));
    }

    [Fact]
    public void Archive_Should_Set_Archived_And_Raise_Event()
    {
        var asset = new AudioAsset("ext-5", "Test Audio", "Test Description", 120, 256, 44100, "mono");
        asset.Archive(_ => false);

        asset.Archived.ShouldBeTrue();
        asset.DomainEvents.OfType<AssetArchived>().Any(aa => aa.AssetId == asset.Id).ShouldBeTrue();
    }

    [Fact]
    public void Archive_Should_Throw_If_ActiveJobs()
    {
        var asset = new VideoAsset("ext-6", "Test Video", "Test Description", 60, "1920x1080", 29.97m, "H.265");
        Should.Throw<InvalidOperationException>(() => asset.Archive(_ => true));
    }

    [Fact]
    public void Archive_Should_Be_Idempotent()
    {
        var asset = new AudioAsset("ext-7", "Test Audio", "Test Description", 180, 192, 48000, "5.1");
        asset.Archive(_ => false);
        asset.Archive(_ => false);
        asset.Archived.ShouldBeTrue();
        asset.DomainEvents.OfType<AssetArchived>().Count().ShouldBe(1);
    }
}
