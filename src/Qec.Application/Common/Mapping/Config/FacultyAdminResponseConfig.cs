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
                    s.Role == Role.Admin
                        ? s.Admin!.Id
                        : s.Role == Role.Faculty
                            ? s.Faculty!.Id
                            : 0)

                .Map(d => d.EmployeeId, s =>
                    s.Role == Role.Admin
                        ? s.Admin!.EmployeeId
                        : s.Role == Role.Faculty
                            ? s.Faculty!.EmployeeId
                            : null)

                .Map(d => d.Qualification, s =>
                    s.Role == Role.Admin
                        ? s.Admin!.Qualification
                        : s.Role == Role.Faculty
                            ? s.Faculty!.Qualification
                            : null);


    }

}