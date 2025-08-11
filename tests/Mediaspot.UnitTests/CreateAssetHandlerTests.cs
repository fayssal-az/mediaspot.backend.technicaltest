using Mediaspot.Application.Assets.Commands.CreateAudio;
using Mediaspot.Application.Assets.Commands.CreateVideo;
using Mediaspot.Application.Common;
using Mediaspot.Domain.Assets;
using Moq;
using Shouldly;

namespace Mediaspot.UnitTests;

public class CreateAssetHandlerTests
{
    [Fact]
    public async Task CreateAudioAssetHandler_Should_Create_AudioAsset_When_ExternalId_Is_Unique()
    {
        var repo = new Mock<IAssetRepository>();
        var uow = new Mock<IUnitOfWork>();
        repo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Asset?)null);
        repo.Setup(r => r.AddAsync(It.IsAny<Asset>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new CreateAudioAssetHandler(repo.Object, uow.Object);
        var cmd = new CreateAudioAssetCommand("ext-unique", "Audio Title", "Audio Description", "en", 180.0, "/path/audio.mp3", 5242880, 320, 44100, "stereo");

        var id = await handler.Handle(cmd, CancellationToken.None);

        id.ShouldNotBe(Guid.Empty);
        repo.Verify(r => r.AddAsync(It.IsAny<AudioAsset>(), It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAudioAssetHandler_Should_Throw_When_ExternalId_Exists()
    {
        var repo = new Mock<IAssetRepository>();
        var uow = new Mock<IUnitOfWork>();
        var existingAsset = new AudioAsset("ext-unique", "Existing Audio", "desc", 120, 256, 44100, "mono");
        repo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(existingAsset);
        var handler = new CreateAudioAssetHandler(repo.Object, uow.Object);
        var cmd = new CreateAudioAssetCommand("ext-unique", "Audio Title", "Audio Description", "en", 180.0, "/path/audio.mp3", 5242880, 320, 44100, "stereo");

        await Should.ThrowAsync<InvalidOperationException>(() => handler.Handle(cmd, CancellationToken.None));
    }

    [Fact]
    public async Task CreateVideoAssetHandler_Should_Create_VideoAsset_When_ExternalId_Is_Unique()
    {
        var repo = new Mock<IAssetRepository>();
        var uow = new Mock<IUnitOfWork>();
        repo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((Asset?)null);
        repo.Setup(r => r.AddAsync(It.IsAny<Asset>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new CreateVideoAssetHandler(repo.Object, uow.Object);
        var cmd = new CreateVideoAssetCommand("ext-unique", "Video Title", "Video Description", "en", 120.0, "/path/video.mp4", 52428800, "H.264", "1920x1080", 30.0);

        var id = await handler.Handle(cmd, CancellationToken.None);

        id.ShouldNotBe(Guid.Empty);
        repo.Verify(r => r.AddAsync(It.IsAny<VideoAsset>(), It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateVideoAssetHandler_Should_Throw_When_ExternalId_Exists()
    {
        var repo = new Mock<IAssetRepository>();
        var uow = new Mock<IUnitOfWork>();
        var existingAsset = new VideoAsset("ext-unique", "Existing Video", "desc", 90, "1280x720", 24.0m, "H.264");
        repo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(existingAsset);
        var handler = new CreateVideoAssetHandler(repo.Object, uow.Object);
        var cmd = new CreateVideoAssetCommand("ext-unique", "Video Title", "Video Description", "en", 120.0, "/path/video.mp4", 52428800, "H.264", "1920x1080", 30.0);

        await Should.ThrowAsync<InvalidOperationException>(() => handler.Handle(cmd, CancellationToken.None));
    }
}
