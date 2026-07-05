using MapsterMapper;
using Moq;
using Qec.Application.Organization.DTOs;
using Qec.Application.Organization.Query.GetOrganizationById;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.OrganizationType;
using Qec.Domain.Repository.IOrganizationRepository;

public class GetOrganizationByIdQueryTest
{
  private readonly Mock<IOrganizationRepository> _organizationRepositoryMock;
  private readonly Mock<IMapper> _mapperMock;
  private readonly Mock<ICacheService> _cacheServiceMock;
  private readonly GetOrganizationByIdQueryHandler _handler;
  public GetOrganizationByIdQueryTest()
  {
    _organizationRepositoryMock = new Mock<IOrganizationRepository>();
    _cacheServiceMock = new Mock<ICacheService>();
    _mapperMock = new Mock<IMapper>();

    _handler = new GetOrganizationByIdQueryHandler(
        _organizationRepositoryMock.Object,
        _cacheServiceMock.Object,
        _mapperMock.Object);
  }

  [Fact]
  public async Task GetOrganizationQuery_WhenTheIdIsValid_AndReturnOrganization()
  {
    int organizationId = 1;

    var query = new GetOrganizationByIdQuery(organizationId);

    var organization = new Organization(
        "COMSATS",
        "CUI",
        "Islamabad",
        OrganizationType.University);

    var dto = new OrganizationResponseDto(
        1,
        "COMSATS",
        "CUI",
        "Islamabad");

    _cacheServiceMock
       .Setup(x => x.GetAsync(
           It.IsAny<string>(),
           It.IsAny<Func<Task<Organization?>>>(),
           It.IsAny<CancellationToken>()))
       .ReturnsAsync(organization);

    _mapperMock
 .Setup(x => x.Map<OrganizationResponseDto>(organization))
 .Returns(dto);
    var result = await _handler.Handle(
          query,
          CancellationToken.None);

    // Assert
    Assert.True(result.IsSuccess);

    Assert.NotNull(result.Value);

    Assert.Equal("COMSATS", result.Value.Name);

    Assert.Equal("CUI", result.Value.Code);

    _organizationRepositoryMock.Verify(
        x => x.GetOrganizationById(It.IsAny<int>()),
        Times.Never);
  }
}