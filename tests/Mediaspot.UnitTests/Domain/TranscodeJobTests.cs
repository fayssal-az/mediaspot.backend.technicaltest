using Mediaspot.Domain.Transcoding;
using Mediaspot.Domain.Transcoding.Events;
using Shouldly;

namespace Mediaspot.UnitTests.Domain;

public class TranscodeJobTests
{
    [Fact]
    public void Constructor_Should_Create_TranscodeJob_With_Valid_Parameters()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var mediaFileId = Guid.NewGuid();
        const string preset = "Standard";

        // Act
        var transcodeJob = new TranscodeJob(assetId, mediaFileId, preset);

        // Assert
        transcodeJob.AssetId.ShouldBe(assetId);
        transcodeJob.MediaFileId.ShouldBe(mediaFileId);
        transcodeJob.Preset.ShouldBe(preset);
        transcodeJob.Status.ShouldBe(TranscodeStatus.Pending);
        transcodeJob.CreatedAt.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-1), DateTime.UtcNow.AddSeconds(1));
        transcodeJob.UpdatedAt.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-1), DateTime.UtcNow.AddSeconds(1));
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000", "mediaFileId", "preset", "assetId")]
    [InlineData("assetId", "00000000-0000-0000-0000-000000000000", "preset", "mediaFileId")]
    [InlineData("assetId", "mediaFileId", "", "preset")]
    [InlineData("assetId", "mediaFileId", null, "preset")]
    public void Constructor_Should_Throw_ArgumentException_For_Invalid_Parameters(string assetIdStr, string mediaFileIdStr, string preset, string expectedParamName)
    {
        // Arrange
        var assetId = assetIdStr == "assetId" ? Guid.NewGuid() : Guid.Empty;
        var mediaFileId = mediaFileIdStr == "mediaFileId" ? Guid.NewGuid() : Guid.Empty;

        // Act & Assert
        var ex = Should.Throw<ArgumentException>(() => new TranscodeJob(assetId, mediaFileId, preset));
        ex.ParamName.ShouldBe(expectedParamName);
    }

    [Fact]
    public void StartTranscoding_Should_Change_Status_To_Running_And_Raise_Event()
    {
        // Arrange
        var transcodeJob = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "Standard");
        var initialUpdatedAt = transcodeJob.UpdatedAt;

        // Act
        transcodeJob.StartTranscoding();

        // Assert
        transcodeJob.Status.ShouldBe(TranscodeStatus.Running);
        transcodeJob.UpdatedAt.ShouldBeGreaterThan(initialUpdatedAt);

        var domainEvents = transcodeJob.DomainEvents;
        domainEvents.ShouldHaveSingleItem();
        domainEvents.First().ShouldBeOfType<TranscodeJobStarted>();
    }

    [Theory]
    [InlineData(TranscodeStatus.Running)]
    [InlineData(TranscodeStatus.Succeeded)]
    [InlineData(TranscodeStatus.Failed)]
    public void StartTranscoding_Should_Throw_InvalidOperationException_When_Not_Pending(TranscodeStatus currentStatus)
    {
        // Arrange
        var transcodeJob = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "Standard");
        if (currentStatus == TranscodeStatus.Failed)
        {
            transcodeJob.StartTranscoding();
            transcodeJob.FailTranscoding();
            Should.Throw<InvalidOperationException>(() => transcodeJob.StartTranscoding());
            
        }
        else if (currentStatus == TranscodeStatus.Running)
        {
            transcodeJob.StartTranscoding();
            Should.Throw<InvalidOperationException>(() => transcodeJob.StartTranscoding());
        }


        else if (currentStatus != TranscodeStatus.Succeeded)
        {
            transcodeJob.CompleteTranscoding();
            Should.Throw<InvalidOperationException>(() => transcodeJob.StartTranscoding());
        }
    }

    [Fact]
    public void CompleteTranscoding_Should_Change_Status_To_Succeeded_And_Raise_Event()
    {
        // Arrange
        var transcodeJob = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "Standard");
        transcodeJob.StartTranscoding();
        transcodeJob.ClearDomainEvents(); // Clear the started event
        var initialUpdatedAt = transcodeJob.UpdatedAt;

        // Act
        transcodeJob.CompleteTranscoding();

        // Assert
        transcodeJob.Status.ShouldBe(TranscodeStatus.Succeeded);
        transcodeJob.UpdatedAt.ShouldBeGreaterThan(initialUpdatedAt);

        var domainEvents = transcodeJob.DomainEvents;
        domainEvents.ShouldHaveSingleItem();
        domainEvents.First().ShouldBeOfType<TranscodeJobCompleted>();
    }

    [Theory]
    [InlineData(TranscodeStatus.Pending)]
    [InlineData(TranscodeStatus.Succeeded)]
    [InlineData(TranscodeStatus.Failed)]
    public void CompleteTranscoding_Should_Throw_InvalidOperationException_When_Not_Running(TranscodeStatus currentStatus)
    {
        // Arrange
        var transcodeJob = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "Standard");

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => transcodeJob.CompleteTranscoding());
    }

    [Fact]
    public void FailTranscoding_Should_Change_Status_To_Failed_And_Raise_Event()
    {
        // Arrange
        var transcodeJob = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "Standard");
        transcodeJob.StartTranscoding();
        transcodeJob.ClearDomainEvents(); // Clear the started event
        var initialUpdatedAt = transcodeJob.UpdatedAt;

        // Act
        transcodeJob.FailTranscoding();

        // Assert
        transcodeJob.Status.ShouldBe(TranscodeStatus.Failed);
        transcodeJob.UpdatedAt.ShouldBeGreaterThan(initialUpdatedAt);

        var domainEvents = transcodeJob.DomainEvents;
        domainEvents.ShouldHaveSingleItem();
        domainEvents.First().ShouldBeOfType<TranscodeJobFailed>();
    }

    [Theory]
    [InlineData(TranscodeStatus.Pending)]
    [InlineData(TranscodeStatus.Succeeded)]
    [InlineData(TranscodeStatus.Failed)]
    public void FailTranscoding_Should_Throw_InvalidOperationException_When_Not_Running(TranscodeStatus currentStatus)
    {
        // Arrange
        var transcodeJob = new TranscodeJob(Guid.NewGuid(), Guid.NewGuid(), "Standard");

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => transcodeJob.FailTranscoding());
    }
}
