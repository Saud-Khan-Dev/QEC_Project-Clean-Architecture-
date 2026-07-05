using FluentAssertions;
using MapsterMapper;
using Moq;
using Qec.Application.Course.Command.CreateCourse;
using Qec.Application.Course.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class CreateCourseCommandHandlerTests
{
  private readonly Mock<ICourseRepository> _courseRepositoryMock;
  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<IUserRepository> _userRepositoryMock;
  private readonly Mock<IMapper> _mapperMock;
  private readonly CreateCourseCommandHandler _handler;
  public CreateCourseCommandHandlerTests()
  {
    _courseRepositoryMock = new Mock<ICourseRepository>();
    _organizationRepositoryMock = new Mock<IOrganizationRepository>();
    _userRepositoryMock = new Mock<IUserRepository>();
    _mapperMock = new Mock<IMapper>();
    _handler = new CreateCourseCommandHandler(_organizationRepositoryMock.Object, _userRepositoryMock.Object, _courseRepositoryMock.Object, _mapperMock.Object);
  }

    [Fact]
    public async Task CreateCourseCommand_WhenCourseIsValid_AndReturnCourseResponse()
    {

        var courseDto = new CreateCourseDto(
            OrganizationId: 1,
            CourseTitle: "Object Oriented Programming",
            Description: "Learn OOP concepts in depth",
            LectureHours: 3,
            LabHours: 2,
            CreatedBy: 101,
            IsElective: false,
            IsActive: true
        );

        var command = new CreateCourseCommand(courseDto);

        var organization = new Organization(
            "COMSATS",
            "CUI",
            "Islamabad",
            OrganizationType.University);

        // Fake Faculty User
        var user = new User(
            name: "John Doe",
            email: "john@uni.com",
            passwordHash: "hashed-password",
            role: Role.Faculty,
            gender: Gender.Male,
            phoneNumber: "03001234567"
        );

        user.AssignOrganizationId(1);

        var faculty = new Faculty(
            userId: user.Id,
            employeeId: "EMP-001",
            qualification: "MS Computer Science"
        );

        user.AttachFaculty(faculty);

        // Setup Organization mock
        _organizationRepositoryMock
            .Setup(x => x.GetOrganizationById(courseDto.OrganizationId))
            .ReturnsAsync(organization);

        // Setup Faculty mock
        _userRepositoryMock
            .Setup(x => x.GetFacultyByIdAsync(
                organization.Id,
                courseDto.CreatedBy))
            .ReturnsAsync(user);

        // Setup Course repository
        _courseRepositoryMock
            .Setup(x => x.AddCourse(It.IsAny<Course>()))
            .ReturnsAsync((Course course) => course);

        _courseRepositoryMock
            .Setup(x => x.SaveCourseInTable())
            .Returns(Task.CompletedTask);

        // Expected response
        var courseResponse = new CourseResponseDto(
            1,
            courseDto.OrganizationId,
            courseDto.CourseTitle,
            courseDto.Description,
            courseDto.LectureHours,
            courseDto.LabHours,
            courseDto.CreatedBy,
            courseDto.IsElective,
            courseDto.IsActive
        );

        _mapperMock
            .Setup(x => x.Map<CourseResponseDto>(It.IsAny<Course>()))
            .Returns(courseResponse);


        var result = await _handler.Handle(command, CancellationToken.None);


        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();

        result.Value.Id.Should().Be(1);
        result.Value.OrganizationId.Should().Be(courseDto.OrganizationId);
        result.Value.CourseTitle.Should().Be(courseDto.CourseTitle);
        result.Value.Description.Should().Be(courseDto.Description);
        result.Value.LectureHours.Should().Be(courseDto.LectureHours);
        result.Value.LabHours.Should().Be(courseDto.LabHours);
        result.Value.CreatedBy.Should().Be(courseDto.CreatedBy);
        result.Value.IsElective.Should().Be(courseDto.IsElective);
        result.Value.IsActive.Should().Be(courseDto.IsActive);


        _organizationRepositoryMock.Verify(
            x => x.GetOrganizationById(courseDto.OrganizationId),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.GetFacultyByIdAsync(
                organization.Id,
                courseDto.CreatedBy),
            Times.Once);

        _courseRepositoryMock.Verify(
            x => x.AddCourse(It.IsAny<Course>()),
            Times.Once);

        _courseRepositoryMock.Verify(
            x => x.SaveCourseInTable(),
            Times.Once);

        _mapperMock.Verify(
            x => x.Map<CourseResponseDto>(It.IsAny<Course>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateCourseCommand_WhenFacultyDoesNotExist_ReturnError()
    {
        // Arrange
        var courseDto = new CreateCourseDto(
            1,
            "OOP",
            "Description",
            3,
            2,
            101,
            false,
            true);

        var command = new CreateCourseCommand(courseDto);

        var organization = new Organization(
            "COMSATS",
            "CUI",
            "Islamabad",
            OrganizationType.University);

        _organizationRepositoryMock
            .Setup(x => x.GetOrganizationById(courseDto.OrganizationId))
            .ReturnsAsync(organization);

        _userRepositoryMock
            .Setup(x => x.GetFacultyByIdAsync(
                organization.Id,
                courseDto.CreatedBy))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("User Not Found");

        _courseRepositoryMock.Verify(
            x => x.AddCourse(It.IsAny<Course>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateCourseCommand_WhenOrganizationDoesNotExist_ReturnError()
    {
        // Arrange
        var courseDto = new CreateCourseDto(
            1,
            "OOP",
            "Description",
            3,
            2,
            101,
            false,
            true);

        var command = new CreateCourseCommand(courseDto);

        _organizationRepositoryMock
            .Setup(x => x.GetOrganizationById(courseDto.OrganizationId))
            .ReturnsAsync((Organization?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Organization Not Found");

        _organizationRepositoryMock.Verify(
            x => x.GetOrganizationById(courseDto.OrganizationId),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.GetFacultyByIdAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);

        _courseRepositoryMock.Verify(
            x => x.AddCourse(It.IsAny<Course>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateCourseCommand_ShouldPassCorrectCourseToRepository()
    {
        // Arrange
        var courseDto = new CreateCourseDto(
            1,
            "OOP",
            "Description",
            3,
            2,
            101,
            false,
            true);

        var command = new CreateCourseCommand(courseDto);

        var organization = new Organization(
            "COMSATS",
            "CUI",
            "Islamabad",
            OrganizationType.University);

        var user = new User(
            "John",
            "john@test.com",
            "hash",
            Role.Faculty,
            Gender.Male,
            "03001234567");

        user.AssignOrganizationId(1);

        _organizationRepositoryMock
            .Setup(x => x.GetOrganizationById(1))
            .ReturnsAsync(organization);

        _userRepositoryMock
            .Setup(x => x.GetFacultyByIdAsync(
                organization.Id,
                courseDto.CreatedBy))
            .ReturnsAsync(user);

        _courseRepositoryMock
            .Setup(x => x.AddCourse(It.IsAny<Course>()))
            .ReturnsAsync((Course c) => c);

        _courseRepositoryMock
            .Setup(x => x.SaveCourseInTable())
            .Returns(Task.CompletedTask);

        _mapperMock
            .Setup(x => x.Map<CourseResponseDto>(It.IsAny<Course>()))
            .Returns(new CourseResponseDto(
                1,
                1,
                "OOP",
                "Description",
                3,
                2,
                101,
                false,
                true));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _courseRepositoryMock.Verify(
            x => x.AddCourse(It.Is<Course>(c =>
                c.OrganizationId == courseDto.OrganizationId &&
                c.CourseTitle == courseDto.CourseTitle &&
                c.Description == courseDto.Description &&
                c.LectureHours == courseDto.LectureHours &&
                c.LabHours == courseDto.LabHours &&
                c.CreatedBy == courseDto.CreatedBy &&
                c.IsElective == courseDto.IsElective &&
                c.IsActive == courseDto.IsActive)),
            Times.Once);
    }
}