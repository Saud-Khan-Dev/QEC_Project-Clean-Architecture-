using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class UpdateUserDataCommandHandler(IOrganizationRepository organizationRepository, IUserRepository userRepository)
    : IRequestHandler<UpdateUserDataCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(UpdateUserDataCommand request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
        {
            return Result<bool>.Error("No Organization Found");
        }
        var user = await userRepository.GetUserByIdAsync(organization.Id, request.UserId);
        if (user == null)
        {
            return Result<bool>.Error("No User Founds");
        }
        var hashedPassword = string.Empty;
        if (!string.IsNullOrEmpty(request.UpdateInformationDto.NewPassword))
        {
            //Hashing Password and Then Store it in hashesdpassword variable
            hashedPassword = request.UpdateInformationDto.NewPassword;
        }
        user.UpdateUserData(request.UpdateInformationDto.Name, request.UpdateInformationDto.Email, hashedPassword, request.UpdateInformationDto.PhoneNumber);
        await userRepository.SaveChangesInUserTable();
        return Result<bool>.Ok(true);
    }
}
