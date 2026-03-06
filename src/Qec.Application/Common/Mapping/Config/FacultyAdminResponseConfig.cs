using Mapster;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;

namespace Qec.Application.Common.Mapping.Config;

public class FacultyAdminResponseConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<User, AcademicPersonResponse>()

            .Map(d => d.Name, s => s.Name)
            .Map(d => d.Email, s => s.Email)
            .Map(d => d.Role, s => s.Role.ToString())


            .Map(d => d.Id, s =>
                s.Admin != null
                    ? s.Admin.Id
                    : s.Faculty != null
                        ? s.Faculty.Id
                        : 0)

            .Map(d => d.EmployeeId, s =>
                s.Admin != null
                    ? s.Admin.EmployeeId
                    : s.Faculty != null
                        ? s.Faculty.EmployeeId
                        : null)

            .Map(d => d.Qualification, s =>
                s.Admin != null
                    ? s.Admin.Qualification
                    : s.Faculty != null
                        ? s.Faculty.Qualification
                        : null);


    }

}