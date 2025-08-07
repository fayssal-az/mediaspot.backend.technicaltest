using Mediaspot.Application.Commands.CreateTitle;
using Mediaspot.Application.Common;
using Mediaspot.Domain.Title;
using Mediaspot.Domain.ValueObjects;
using Moq;
using Shouldly;


namespace Mediaspot.UnitTests;

public sealed class CreateTitleHandlerTests
{
    private readonly Mock<ITitleRepository> _titleRepository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly CreateTitleHandler _handler;

    public CreateTitleHandlerTests()
    {
        _titleRepository = new Mock<ITitleRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _handler = new CreateTitleHandler(_titleRepository.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task Handle_Should_Create_Title_When_Name_Is_Unique()
    {
        // Arrange
        var command = new CreateTitleCommand("Inception", "A mind-bending thriller", new DateTime(2010, 7, 16), "Movie");

        _titleRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Title?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.ShouldNotBe(Guid.Empty);
        _titleRepository.Verify(r => r.AddAsync(It.IsAny<Title>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Name_Already_Exists()
    {
        // Arrange
        var command = new CreateTitleCommand("Existing Title", "Description", DateTime.UtcNow, "Movie");
        var existingTitle = new Title("Existing Title", "Description", DateTime.UtcNow, TitleType.Movie);

        _titleRepository.Setup(r => r.GetByNameAsync(command.Name, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTitle);

        // Act & Assert
        var exception = await Should.ThrowAsync<InvalidOperationException>(() =>
            _handler.Handle(command, CancellationToken.None));

        exception.Message.ShouldContain("A title with the name 'Existing Title' already exists");
        _titleRepository.Verify(r => r.AddAsync(It.IsAny<Title>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}