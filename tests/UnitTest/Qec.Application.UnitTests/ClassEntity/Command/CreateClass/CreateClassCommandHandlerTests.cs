using FluentAssertions;
using MapsterMapper;
using Moq;
using Qec.Application.Class.Command.Create;
using Qec.Application.Class.DTOs;
using Qec.Application.StudyMaterial.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IClassRepository;

public class CreateClassCommandHandlerTests
{
  private readonly Mock<IClassRepository> _classRepositoryMock;
  private readonly Mock<IMapper> _mapperMock;

  private readonly CreateClassCommandHandler _handler;

  public CreateClassCommandHandlerTests()
  {
    _classRepositoryMock = new Mock<IClassRepository>();
    _mapperMock = new Mock<IMapper>();

    _handler = new CreateClassCommandHandler(
        _classRepositoryMock.Object,
        _mapperMock.Object);
  }

  [Fact]
  public async Task Handle_WhenClassIsValid_ReturnClassResponse()
  {
    // Arrange
    var classDto = new ClassDto(
        OrganizationId: 1,
        CreatedById: 101,
        ClassName: "BSCS-5A"
    );

    var command = new CreateClassCommand(classDto);

    var classEntity = new Class(
        classDto.OrganizationId,
        classDto.ClassName,
        classDto.CreatedById
    );

    _classRepositoryMock
        .Setup(x => x.AddClass(It.IsAny<Class>()))
        .ReturnsAsync(classEntity);

    _classRepositoryMock
        .Setup(x => x.SaveChangesInClassTable())
        .Returns(Task.CompletedTask);

    var response = new ClassResponseDto(
        Id: 1,
        OrganizationId: classDto.OrganizationId,
        CreatedById: classDto.CreatedById,
        ClassName: classDto.ClassName,
        StudyMaterials: new List<StudyMaterialDto>()
    );

    _mapperMock
        .Setup(x => x.Map<ClassResponseDto>(It.IsAny<Class>()))
        .Returns(response);

    // Act
    var result = await _handler.Handle(command, CancellationToken.None);

    // Assert
    result.IsSuccess.Should().BeTrue();

    result.Value.Should().NotBeNull();
    result.Value.Id.Should().Be(1);
    result.Value.OrganizationId.Should().Be(classDto.OrganizationId);
    result.Value.CreatedById.Should().Be(classDto.CreatedById);
    result.Value.ClassName.Should().Be(classDto.ClassName);
    result.Value.StudyMaterials.Should().BeEmpty();

    _classRepositoryMock.Verify(
        x => x.AddClass(It.IsAny<Class>()),
        Times.Once);

    _classRepositoryMock.Verify(
        x => x.SaveChangesInClassTable(),
        Times.Once);

    _mapperMock.Verify(
        x => x.Map<ClassResponseDto>(It.IsAny<Class>()),
        Times.Once);
  }
}