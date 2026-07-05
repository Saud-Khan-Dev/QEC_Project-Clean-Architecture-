using FluentAssertions;
using Moq;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Users.Student.Command.CreateAccount;
using Qec.Application.Users.Student.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class CreateAccountCommandHandlerTests
{

  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<IUserRepository> _userRepositoryMock;
  private readonly Mock<IHasher> _hasherMock;
  private readonly Mock<IJwtToken> _jwtTokenMock;

  private readonly CreateAccountCommandHandler _handler;

  public CreateAccountCommandHandlerTests()
  {
    _organizationRepositoryMock = new();
    _userRepositoryMock = new();
    _hasherMock = new();
    _jwtTokenMock = new();

    _handler = new CreateAccountCommandHandler(
        _organizationRepositoryMock.Object,
        _jwtTokenMock.Object,
        _userRepositoryMock.Object,
        _hasherMock.Object);
  }

    [Fact]
    public async Task CreateAccount_WhenRequestIsValid_ReturnSuccess()
    {
        // Arrange
        var dto = new CreateAccountDto(
            OrganizationId: 1,
            Name: "Saud Khan",
            Email: "saud@test.com",
            Password: "Password123",
            Gender: Gender.Male,
            PhoneNumber: "03001234567");

        var command = new CreateAccountCommand(dto);

        var organization = new Organization(
            "COMSATS",
            "CUI",
            "Islamabad",
            OrganizationType.University);

        var user = new User(
            dto.Name,
            dto.Email,
            "hashed-password",
            Role.Student,
            dto.Gender,
            dto.PhoneNumber);

        // Simulate database-generated values
        user.Id = 1;
        user.AssignOrganizationId(dto.OrganizationId);

        var student = new Student(user.Id, false, false);
        user.AttachStudent(student);

        _organizationRepositoryMock
            .Setup(x => x.GetOrganizationById(dto.OrganizationId))
            .ReturnsAsync(organization);

        _userRepositoryMock
            .Setup(x => x.GetStudentByEmail(dto.OrganizationId, dto.Email))
            .ReturnsAsync((User?)null);

        _hasherMock
            .Setup(x => x.Hash(dto.Password))
            .Returns("hashed-password");

        _userRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .ReturnsAsync(user);

        _userRepositoryMock
            .Setup(x => x.SaveChangesInUserTable())
            .Returns(Task.CompletedTask);

        _jwtTokenMock
            .Setup(x => x.GenerateToken(It.IsAny<User>()))
            .Returns("jwt-token");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        result.Value.Should().NotBeNull();
        result.Value.Name.Should().Be(dto.Name);
        result.Value.Email.Should().Be(dto.Email);
        result.Value.OrganizationId.Should().Be(dto.OrganizationId);
        result.Value.Role.Should().Be(Role.Student.ToString());
        result.Value.Token.Should().Be("jwt-token");

        _organizationRepositoryMock.Verify(
            x => x.GetOrganizationById(dto.OrganizationId),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.GetStudentByEmail(dto.OrganizationId, dto.Email),
            Times.Once);

        _hasherMock.Verify(
            x => x.Hash(dto.Password),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<User>()),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.SaveChangesInUserTable(),
            Times.Once);

        _jwtTokenMock.Verify(
            x => x.GenerateToken(It.IsAny<User>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAccount_WhenOrganizationDoesNotExist_ReturnError()
    {
        // Arrange
        var dto = new CreateAccountDto(
            1,
            "Saud Khan",
            "saud@test.com",
            "Password123",
            Gender.Male,
            "03001234567");

        var command = new CreateAccountCommand(dto);

        _organizationRepositoryMock
            .Setup(x => x.GetOrganizationById(dto.OrganizationId))
            .ReturnsAsync((Organization?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();

        _organizationRepositoryMock.Verify(
            x => x.GetOrganizationById(dto.OrganizationId),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.GetStudentByEmail(It.IsAny<int>(), It.IsAny<string>()),
            Times.Never);

        _userRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<User>()),
            Times.Never);

        _jwtTokenMock.Verify(
            x => x.GenerateToken(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAccount_WhenEmailAlreadyExists_ReturnError()
    {
        // Arrange
        var dto = new CreateAccountDto(
            1,
            "Saud Khan",
            "saud@test.com",
            "Password123",
            Gender.Male,
            "03001234567");

        var command = new CreateAccountCommand(dto);

        var organization = new Organization(
            "COMSATS",
            "CUI",
            "Islamabad",
            OrganizationType.University);

        var existingUser = new User(
            "Existing User",
            dto.Email,
            "hash",
            Role.Student,
            dto.Gender,
            dto.PhoneNumber);

        _organizationRepositoryMock
            .Setup(x => x.GetOrganizationById(dto.OrganizationId))
            .ReturnsAsync(organization);

        _userRepositoryMock
            .Setup(x => x.GetStudentByEmail(dto.OrganizationId, dto.Email))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();

        _organizationRepositoryMock.Verify(
            x => x.GetOrganizationById(dto.OrganizationId),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.GetStudentByEmail(dto.OrganizationId, dto.Email),
            Times.Once);

        _hasherMock.Verify(
            x => x.Hash(It.IsAny<string>()),
            Times.Never);

        _userRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<User>()),
            Times.Never);

        _jwtTokenMock.Verify(
            x => x.GenerateToken(It.IsAny<User>()),
            Times.Never);
    }


}