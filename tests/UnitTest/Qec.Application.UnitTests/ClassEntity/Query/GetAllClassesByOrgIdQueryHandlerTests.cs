using FluentAssertions;
using MapsterMapper;
using Moq;
using Qec.Application.Class.DTOs;
using Qec.Application.Class.Query.GetAllClassesByOrgId;
using Qec.Application.StudyMaterial.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

public class GetAllClassesByOrgIdQueryHandlerTests
{
  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<IClassRepository> _classRepositoryMock;
  private readonly Mock<IMapper> _mapperMock;
  private readonly Mock<ICacheService> _cacheServiceMock;

  private readonly GetAllClassesByOrgIdQueryHandler _handler;

  public GetAllClassesByOrgIdQueryHandlerTests()
  {
    _organizationRepositoryMock = new();
    _classRepositoryMock = new();
    _mapperMock = new();
    _cacheServiceMock = new();

    _handler = new GetAllClassesByOrgIdQueryHandler(
        _organizationRepositoryMock.Object,
        _mapperMock.Object,
        _classRepositoryMock.Object,
        _cacheServiceMock.Object);
  }

  [Fact]
  public async Task Handle_WhenOrganizationIdIsInvalid_ReturnError()
  {
    // Arrange
    var query = new GetAllClassesByOrgIdQuery(0);

    // Act
    var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(It.IsAny<int>()),
        Times.Never);
  }

  [Fact]
  public async Task Handle_WhenOrganizationDoesNotExist_ReturnError()
  {
    // Arrange
    var query = new GetAllClassesByOrgIdQuery(1);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(query.OrganizationId))
        .ReturnsAsync((Organization?)null);

    // Act
    var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(query.OrganizationId),
        Times.Once);

    _cacheServiceMock.Verify(
        x => x.GetAsync(
            It.IsAny<string>(),
            It.IsAny<Func<Task<List<Class>>>>(),
            It.IsAny<CancellationToken>()),
        Times.Never);
  }
  [Fact]
  public async Task Handle_WhenNoClassesExist_ReturnError()
  {
    // Arrange
    var query = new GetAllClassesByOrgIdQuery(1);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(query.OrganizationId))
        .ReturnsAsync(organization);

    _cacheServiceMock
        .Setup(x => x.GetAsync(
            It.IsAny<string>(),
            It.IsAny<Func<Task<List<Class>>>>(),
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(new List<Class>());

    // Act
    var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();

    _cacheServiceMock.Verify(
        x => x.GetAsync(
            It.IsAny<string>(),
            It.IsAny<Func<Task<List<Class>>>>(),
            It.IsAny<CancellationToken>()),
        Times.Once);
  }
  [Fact]
  public async Task Handle_WhenClassesExist_ReturnSuccess()
  {
    // Arrange
    var query = new GetAllClassesByOrgIdQuery(1);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    var classes = new List<Class>
    {
        new Class(1, "BSCS-5A", 101),
        new Class(1, "BSSE-6A", 102)
    };

    var response = new List<ClassResponseDto>
    {
        new ClassResponseDto(
            1,
            1,
            101,
            "BSCS-5A",
            new List<StudyMaterialDto
            >()),

        new ClassResponseDto(
            2,
            1,
            102,
            "BSSE-6A",
            new List<StudyMaterialDto>())
    };

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(query.OrganizationId))
        .ReturnsAsync(organization);

    _cacheServiceMock
        .Setup(x => x.GetAsync(
            It.IsAny<string>(),
            It.IsAny<Func<Task<List<Class>>>>(),
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(classes);

    _mapperMock
        .Setup(x => x.Map<List<ClassResponseDto>>(classes))
        .Returns(response);

    // Act
    var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeTrue();

    result.Value.Should().HaveCount(2);

    result.Value[0].ClassName.Should().Be("BSCS-5A");
    result.Value[1].ClassName.Should().Be("BSSE-6A");

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(query.OrganizationId),
        Times.Once);

    _cacheServiceMock.Verify(
        x => x.GetAsync(
            It.IsAny<string>(),
            It.IsAny<Func<Task<List<Class>>>>(),
            It.IsAny<CancellationToken>()),
        Times.Once);

    _mapperMock.Verify(
        x => x.Map<List<ClassResponseDto>>(classes),
        Times.Once);
  }
}