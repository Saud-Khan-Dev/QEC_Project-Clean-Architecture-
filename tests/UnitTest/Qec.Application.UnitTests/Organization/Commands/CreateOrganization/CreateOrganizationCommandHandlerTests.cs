using FluentAssertions;
using MapsterMapper;
using Moq;
using Qec.Application.Common.Result;
using Qec.Application.Organization.Command.Create;
using Qec.Application.Organization.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Repository.IOrganizationRepository;

public class CreateOrganizationCommandHandlerTests
{
  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<IMapper> _mapperMock;

  private readonly CreateOrganizationCommandHandler _handler;

  public CreateOrganizationCommandHandlerTests()
  {
    _organizationRepositoryMock = new Mock<IOrganizationRepository>();
    _mapperMock = new Mock<IMapper>();

    _handler = new CreateOrganizationCommandHandler(
        _organizationRepositoryMock.Object,
        _mapperMock.Object);
  }

  [Fact]
  public async Task HandleCreateOrganization_WhenOrganizationIsValid_AndReturnOrganization()
  {
    // Arrange
    var dto = new CreateOrganizationDto(
        Name: "COMSATS",
        Code: "CUI",
        Description: "Islamabad Campus",
        OrganizationType: OrganizationType.University);

    var command = new CreateOrganizationCommand(dto);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationByCode(dto.Code))
        .ReturnsAsync((Organization?)null);

    _organizationRepositoryMock
        .Setup(x => x.AddOrganization(It.IsAny<Organization>()))
        .ReturnsAsync((Organization organization) => organization);

    var responseDto = new OrganizationResponseDto(
        Id: 1,
        Name: dto.Name,
        Code: dto.Code,
        Description: dto.Description);

    _mapperMock
        .Setup(x => x.Map<OrganizationResponseDto>(It.IsAny<Organization>()))
        .Returns(responseDto);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeTrue();

    result.Value.Should().NotBeNull();
    result.Value.Name.Should().Be(dto.Name);
    result.Value.Code.Should().Be(dto.Code);
    result.Value.Description.Should().Be(dto.Description);

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationByCode(dto.Code),
        Times.Once);

    _organizationRepositoryMock.Verify(
        x => x.AddOrganization(It.IsAny<Organization>()),
        Times.Once);

    _organizationRepositoryMock.Verify(
        x => x.SaveChangesInOrganizationTable(),
        Times.Once);
  }

  [Fact]
  public async Task Handle_WhenOrganizationCodeAlreadyExists_ShouldReturnError()
  {
    // Arrange
    var dto = new CreateOrganizationDto(
        "COMSATS",
        "CUI",
        "Islamabad Campus",
        OrganizationType.University);

    var command = new CreateOrganizationCommand(dto);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationByCode(dto.Code))
        .ReturnsAsync(new Organization(
            "Existing",
            "CUI",
            "Already Exists",
            OrganizationType.University));

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();

    _organizationRepositoryMock.Verify(
        x => x.AddOrganization(It.IsAny<Organization>()),
        Times.Never);

    _organizationRepositoryMock.Verify(
        x => x.SaveChangesInOrganizationTable(),
        Times.Never);
  }
}