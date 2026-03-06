using Mapster;
using Qec.Application.Organization.DTOs;

namespace Qec.Application.Common.Mapping.Config;

public class OrganizationConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Domain.Entities.cs.Organization, OrganizationResponseDto>()
         .Map(dest => dest, src => src);

        config.NewConfig<Domain.Entities.cs.Organization, GetAllOrganizationsDto>();

    }
}