using FluentAssertions;
using MapsterMapper;
using Moq;
using Qec.Application.Course.DTOs;
using Qec.Application.Course.Query.GetAllCoursesByCreatorId;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IOrganizationRepository;

public class GetAllCoursesByCreatorIdQueryHandlerTests
{
  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<ICourseRepository> _courseRepositoryMock;
  private readonly Mock<IMapper> _mapperMock;

  private readonly GetAllCoursesByCreatorIdQueryHandler _handler;

  public GetAllCoursesByCreatorIdQueryHandlerTests()
  {
    _organizationRepositoryMock = new Mock<IOrganizationRepository>();
    _courseRepositoryMock = new Mock<ICourseRepository>();
    _mapperMock = new Mock<IMapper>();

    _handler = new GetAllCoursesByCreatorIdQueryHandler(
        _organizationRepositoryMock.Object,
        _courseRepositoryMock.Object,
        _mapperMock.Object);
  }

  [Fact]
  public async Task Handle_WhenCoursesExist_ReturnSuccess()
  {
    // Arrange
    int organizationId = 1;
    int createdById = 101;

    var query = new GetAllCoursesByCreatorIdQuery(
        organizationId,
        createdById);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    var courses = new List<Course>
        {
            new Course(
                organizationId,
                "OOP",
                "Object Oriented Programming",
                3,
                2,
                false,
                true,
                createdById),

            new Course(
                organizationId,
                "Database",
                "Database Systems",
                3,
                1,
                false,
                true,
                createdById)
        };

    var response = new List<CourseResponseDto>
        {
            new CourseResponseDto(
                1,
                organizationId,
                "OOP",
                "Object Oriented Programming",
                3,
                2,
                createdById,
                false,
                true),

            new CourseResponseDto(
                2,
                organizationId,
                "Database",
                "Database Systems",
                3,
                1,
                createdById,
                false,
                true)
        };

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(organizationId))
        .ReturnsAsync(organization);

    _courseRepositoryMock
        .Setup(x => x.GetAllCoursesByCreatorId(
            organizationId,
            createdById))
        .ReturnsAsync(courses);

    _mapperMock
        .Setup(x => x.Map<List<CourseResponseDto>>(courses))
        .Returns(response);

    // Act
    var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeTrue();

    result.Value.Should().NotBeNull();
    result.Value.Should().HaveCount(2);

    result.Value[0].CourseTitle.Should().Be("OOP");
    result.Value[1].CourseTitle.Should().Be("Database");

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(organizationId),
        Times.Once);

    _courseRepositoryMock.Verify(
        x => x.GetAllCoursesByCreatorId(
            organizationId,
            createdById),
        Times.Once);

    _mapperMock.Verify(
        x => x.Map<List<CourseResponseDto>>(courses),
        Times.Once);
  }

  [Fact]
  public async Task Handle_WhenOrganizationDoesNotExist_ReturnError()
  {
    // Arrange
    var query = new GetAllCoursesByCreatorIdQuery(1, 101);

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

    _courseRepositoryMock.Verify(
        x => x.GetAllCoursesByCreatorId(
            It.IsAny<int>(),
            It.IsAny<int>()),
        Times.Never);
  }

  [Fact]
  public async Task Handle_WhenNoCoursesExist_ReturnError()
  {
    // Arrange
    int organizationId = 1;
    int createdById = 101;

    var query = new GetAllCoursesByCreatorIdQuery(
        organizationId,
        createdById);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    _organizationRepositoryMock
        .Setup(x => x.GetOrganizationById(organizationId))
        .ReturnsAsync(organization);

    _courseRepositoryMock
        .Setup(x => x.GetAllCoursesByCreatorId(
            organizationId,
            createdById))
        .ReturnsAsync(new List<Course>());

    // Act
    var result = await _handler.Handle(query, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeFalse();

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(organizationId),
        Times.Once);

    _courseRepositoryMock.Verify(
        x => x.GetAllCoursesByCreatorId(
            organizationId,
            createdById),
        Times.Once);

    _mapperMock.Verify(
        x => x.Map<List<CourseResponseDto>>(It.IsAny<List<Course>>()),
        Times.Never);
  }
}