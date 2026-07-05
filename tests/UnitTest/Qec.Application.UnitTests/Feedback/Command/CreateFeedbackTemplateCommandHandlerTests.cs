using FluentAssertions;
using Moq;
using Qec.Application.Feedback.Command.CreateFeedbackTemplate;
using Qec.Application.Feedback.Dtos;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Feedback.FeedbackAbout;
using Qec.Domain.Enums.Feedback.FeedbackFor;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IOrganizationRepository;

public class CreateFeedbackTemplateCommandHandlerTests
{
  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<IFeedbackRepository> _feedbackRepositoryMock;

  private readonly CreateFeedbackTemplateCommandHandler _handler;

  public CreateFeedbackTemplateCommandHandlerTests()
  {
    _organizationRepositoryMock = new();
    _feedbackRepositoryMock = new();

    _handler = new CreateFeedbackTemplateCommandHandler(
        _organizationRepositoryMock.Object,
        _feedbackRepositoryMock.Object);
  }

  [Fact]
  public async Task CreateFeedbackTemplate_WhenRequestIsValid_ShouldReturnSuccess()
  {
    // Arrange
    var dto = new CreateFeedbackDto(
        Title: "Faculty Feedback",
        Message: "Please provide your feedback.",
        Target: FeedbackFor.Faculty,
        Subject: FeedbackAbout.Faculty,
        CreatedBy: 1,
        StartTime: DateTime.UtcNow,
        EndTime: DateTime.UtcNow.AddDays(7),
        OrganizationId: 1,
        FeedbackQuestions: new List<FeedbackQuestionDto>
        {
                new("How was the teaching quality?"),
                new("Was the course content useful?")
        });

    var command = new CreateFeedbackTemplateCommand(dto);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(dto.OrganizationId))
        .ReturnsAsync(organization);

    _feedbackRepositoryMock
        .Setup(x => x.CreateFeedback(It.IsAny<Feedback>()))
        .Returns(Task.CompletedTask);

    _feedbackRepositoryMock
        .Setup(x => x.SaveChangesInFeedbackTable())
        .Returns(Task.CompletedTask);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().BeTrue();

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(dto.OrganizationId),
        Times.Once);

    _feedbackRepositoryMock.Verify(
        x => x.CreateFeedback(It.IsAny<Feedback>()),
        Times.Once);

    _feedbackRepositoryMock.Verify(
        x => x.SaveChangesInFeedbackTable(),
        Times.Once);
  }

  [Fact]
  public async Task CreateFeedbackTemplate_WhenOrganizationDoesNotExist_ShouldReturnError()
  {
    // Arrange
    var dto = new CreateFeedbackDto(
        Title: "Faculty Feedback",
        Message: "Please provide your feedback.",
        Target: FeedbackFor.Faculty,
        Subject: FeedbackAbout.Faculty,
        CreatedBy: 1,
        StartTime: DateTime.UtcNow,
        EndTime: DateTime.UtcNow.AddDays(7),
        OrganizationId: 1,
        FeedbackQuestions: new List<FeedbackQuestionDto>
        {
                new("Question 1")
        });

    var command = new CreateFeedbackTemplateCommand(dto);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(dto.OrganizationId))
        .ReturnsAsync((Organization?)null);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();
    result.Message.Should().Be("No Organization found");

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(dto.OrganizationId),
        Times.Once);

    _feedbackRepositoryMock.Verify(
        x => x.CreateFeedback(It.IsAny<Feedback>()),
        Times.Never);

    _feedbackRepositoryMock.Verify(
        x => x.SaveChangesInFeedbackTable(),
        Times.Never);
  }
}