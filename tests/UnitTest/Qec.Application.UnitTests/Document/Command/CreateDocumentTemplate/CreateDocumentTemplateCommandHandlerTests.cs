using FluentAssertions;
using Moq;
using Qec.Application.Document.Command.CreateDocumentTemplate;
using Qec.Application.Document.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class CreateDocumentTemplateCommandHandlerTests
{
  private readonly Mock<IUserRepository> _userRepositoryMock;
  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<IDocumentTemplateRepository> _documentTemplateRepositoryMock;

  private readonly CreateDocumentTemplateCommandHandler _handler;

  public CreateDocumentTemplateCommandHandlerTests()
  {
    _userRepositoryMock = new();
    _organizationRepositoryMock = new();
    _documentTemplateRepositoryMock = new();

    _handler = new CreateDocumentTemplateCommandHandler(
        _userRepositoryMock.Object,
        _organizationRepositoryMock.Object,
        _documentTemplateRepositoryMock.Object);
  }

  [Fact]
  public async Task CreateDocumentTemplate_WhenRequestIsValid_ShouldReturnSuccess()
  {
    // Arrange
    var dto = new CreateDocumentTemplateDto(
        OrganizationId: 1,
        DocumentTitle: "FYP Proposal",
        Description: "Proposal Template",
        Keywords: new List<DocumentTemplateKeywordsDto>
        {
                new("AI"),
                new("Machine Learning")
        },
        StartingDateTime: DateTime.UtcNow,
        EndingDateTime: DateTime.UtcNow.AddDays(30),
        CreatedByUserId: 10,
        Role: Role.Student);

    var command = new CreateDocumentTemplateCommand(dto);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    var user = new User(
        "Admin",
        "admin@test.com",
        "hashed",
        Role.Admin,
        Gender.Male,
        "03001234567");

    user.AssignOrganizationId(dto.OrganizationId);

    var admin = new Admin(user.Id, "EMP101", "Phd");

    user.AttachAdmin(admin);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(dto.OrganizationId))
        .ReturnsAsync(organization);

    _userRepositoryMock
        .Setup(x => x.GetAdminByIdAsync(
            organization.Id,
            dto.CreatedByUserId))
        .ReturnsAsync(user);

    _documentTemplateRepositoryMock
        .Setup(x => x.CreateDocumentTemplate(It.IsAny<DocumentTemplate>()))
        .Returns(Task.CompletedTask);

    _documentTemplateRepositoryMock
        .Setup(x => x.SaveChangesInDocumentTable())
        .Returns(Task.CompletedTask);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().BeTrue();

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(dto.OrganizationId),
        Times.Once);

    _userRepositoryMock.Verify(
        x => x.GetAdminByIdAsync(
            organization.Id,
            dto.CreatedByUserId),
        Times.Once);

    _documentTemplateRepositoryMock.Verify(
        x => x.CreateDocumentTemplate(It.IsAny<DocumentTemplate>()),
        Times.Once);

    _documentTemplateRepositoryMock.Verify(
        x => x.SaveChangesInDocumentTable(),
        Times.Once);
  }

  [Fact]
  public async Task CreateDocumentTemplate_WhenOrganizationDoesNotExist_ShouldReturnError()
  {
    // Arrange
    var dto = new CreateDocumentTemplateDto(
        1,
        "Template",
        "Description",
        new List<DocumentTemplateKeywordsDto>(),
        DateTime.UtcNow,
        DateTime.UtcNow.AddDays(10),
        5,
        Role.Student);

    var command = new CreateDocumentTemplateCommand(dto);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(dto.OrganizationId))
        .ReturnsAsync((Organization?)null);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();
    result.Message.Should().Be("No Organization Found");

    _documentTemplateRepositoryMock.Verify(
        x => x.CreateDocumentTemplate(It.IsAny<DocumentTemplate>()),
        Times.Never);

    _documentTemplateRepositoryMock.Verify(
        x => x.SaveChangesInDocumentTable(),
        Times.Never);
  }

  [Fact]
  public async Task CreateDocumentTemplate_WhenAdminDoesNotExist_ShouldReturnError()
  {
    // Arrange
    var dto = new CreateDocumentTemplateDto(
        1,
        "Template",
        "Description",
        new List<DocumentTemplateKeywordsDto>(),
        DateTime.UtcNow,
        DateTime.UtcNow.AddDays(10),
        5,
        Role.Student);

    var command = new CreateDocumentTemplateCommand(dto);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(dto.OrganizationId))
        .ReturnsAsync(organization);

    _userRepositoryMock
        .Setup(x => x.GetAdminByIdAsync(
            organization.Id,
            dto.CreatedByUserId))
        .ReturnsAsync((User?)null);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();
    result.Message.Should().Be("No User Found");

    _documentTemplateRepositoryMock.Verify(
        x => x.CreateDocumentTemplate(It.IsAny<DocumentTemplate>()),
        Times.Never);

    _documentTemplateRepositoryMock.Verify(
        x => x.SaveChangesInDocumentTable(),
        Times.Never);
  }

  [Fact]
  public async Task CreateDocumentTemplate_WhenUserIsNotAdmin_ShouldReturnError()
  {
    // Arrange
    var dto = new CreateDocumentTemplateDto(
        1,
        "Template",
        "Description",
        new List<DocumentTemplateKeywordsDto>(),
        DateTime.UtcNow,
        DateTime.UtcNow.AddDays(10),
        5,
        Role.Student);

    var command = new CreateDocumentTemplateCommand(dto);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    var facultyUser = new User(
        "Faculty",
        "faculty@test.com",
        "hashed",
        Role.Faculty,
        Gender.Male,
        "03001234567");

    facultyUser.AssignOrganizationId(dto.OrganizationId);

    // Notice:
    // No AttachAdmin()

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(dto.OrganizationId))
        .ReturnsAsync(organization);

    _userRepositoryMock
        .Setup(x => x.GetAdminByIdAsync(
            organization.Id,
            dto.CreatedByUserId))
        .ReturnsAsync(facultyUser);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();
    result.Message.Should().Be("No User Found");

    _documentTemplateRepositoryMock.Verify(
        x => x.CreateDocumentTemplate(It.IsAny<DocumentTemplate>()),
        Times.Never);

    _documentTemplateRepositoryMock.Verify(
        x => x.SaveChangesInDocumentTable(),
        Times.Never);
  }
}