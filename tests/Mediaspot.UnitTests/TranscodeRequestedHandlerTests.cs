using Mediaspot.Application.Events;
using Mediaspot.Application.Common;
using Mediaspot.Domain.Assets.Events;
using Mediaspot.Domain.Transcoding;
using Mediaspot.Domain.Assets;
using Moq;

namespace Mediaspot.UnitTests;

public class TranscodeRequestedHandlerTests
{
    [Fact]
    public async Task Handle_Should_Add_TranscodeJob_And_Save()
    {
        var repo = new Mock<ITranscodeJobRepository>();
        var assetRepo = new Mock<IAssetRepository>();
        var uow = new Mock<IUnitOfWork>();

        var assetId = Guid.NewGuid();
        var mediaFileId = Guid.NewGuid();
        var asset = new VideoAsset("external-id", "Test Asset", "Test Description", 120, "1920x1080", 30.0m, "H.264");

        repo.Setup(r => r.AddAsync(It.IsAny<TranscodeJob>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        assetRepo.Setup(r => r.GetAsync(assetId, It.IsAny<CancellationToken>())).ReturnsAsync(asset);
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new TranscodeRequestedHandler(repo.Object, assetRepo.Object, uow.Object);
        var evt = new TranscodeRequested(assetId, mediaFileId, "preset");

        await handler.Handle(evt, CancellationToken.None);

        repo.Verify(r => r.AddAsync(It.Is<TranscodeJob>(j => j.AssetId == evt.AssetId && j.MediaFileId == evt.MediaFileId && j.Preset == evt.TargetPreset), It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
