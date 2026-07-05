using System.Runtime.CompilerServices;
using Qec.Domain.Enums.Roles;

namespace Qec.Domain.Entities.cs;

public class User
{
  public int Id { get; set; }
  public int OrganizationId { get; private set; }
  public Organization Organization { get; private set; } = null!;
  public string Name { get; private set; } = null!;
  public string Email { get; private set; } = null!;
  public string PasswordHash { get; private set; } = null!;
  public Role Role { get; private set; }
  public bool IsActive { get; set; } = true;
  public string? PhoneNumber { get; set; }
  public Gender? Gender { get; set; }
  public DateTime? DateOfJoining { get; set; } = DateTime.UtcNow;

  public Admin? Admin { get; private set; }
  public Faculty? Faculty { get; private set; }
  public Student? Student { get; private set; }

  private User() { }

  public User(string name, string email, string passwordHash, Role role, Gender gender, string phoneNumber)
  {
    Name = name;
    Email = email;
    PasswordHash = passwordHash;
    Role = role;
    Gender = gender;
    PhoneNumber = phoneNumber;
  }

  public void AttachAdmin(Admin admin)
  {
    Admin = admin;
  }
  public void AttachFaculty(Faculty faculty)
  {
    Faculty = faculty;
  }
  public void AttachStudent(Student student)
  {
    Student = student;
  }

  public void AssignOrganizationId(int organizationId)
  {
    OrganizationId = organizationId;
  }


  public void UpdateUserData(string name, string email, string? passwordHash, string phoneNumber)
  {
    if (!string.IsNullOrEmpty(passwordHash))
    {
      PasswordHash = passwordHash;
    }
    Name = name;
    Email = email;
    PhoneNumber = phoneNumber;
  }
  
  public void ResetPassword(string newPassword)
  {
    PasswordHash = newPassword;
  }

}