using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;

namespace Qec.Domain.Behaviors.User;

public static class UserBehaviors
{
  public static void AttachAdmin(Entities.cs.User user, Admin admin)
  {
    if (user.Role != Role.Admin)
    {
      throw new InvalidOperationException("Cannot attach Admin profile to non-admin user.");
    }
    user.AttachAdmin(admin);
  }
  public static void AttachFaculty(Entities.cs.User user, Faculty faculty)
  {
    if (user.Role != Role.Faculty)
    {
      throw new InvalidOperationException("Cannot attach Faculty profile to non-faculty user.");

    }
    user.AttachFaculty(faculty);
  }
  public static void AttachStudent(Entities.cs.User user, Student student)
  {
    if (user.Role != Role.Student)
      throw new InvalidOperationException("Cannot attach Student profile to non-student user.");

    user.AttachStudent(student);
  }

  public static void AssignOrganizationId(Entities.cs.User user, int organizationId)
  {
    if (organizationId < 0 || organizationId == 0)
    {
      throw new InvalidOperationException("Invalid Id");
    }

    user.AssignOrganizationId(organizationId);
  }
}