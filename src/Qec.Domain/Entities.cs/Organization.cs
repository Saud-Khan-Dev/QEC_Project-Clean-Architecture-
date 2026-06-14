using Qec.Domain.Enums.OrganizationType;

namespace Qec.Domain.Entities.cs;

public class Organization
{
  public int Id { get; set; }
  public string Name { get; private set; } = null!;
  public string Code { get; private set; } = null!;
  public string Description { get; private set; } = null!;
  public bool IsSystemOrganization { get; set; } = false;
  public OrganizationType OrganizationType { get; private set; }
  public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
  private readonly List<User> _users = new();
  public IReadOnlyCollection<User> Users => _users;

  public Address Address { get; set; } = null!;

  public Organization(string name, string code, string description, OrganizationType organizationType)
  {
    Name = name;
    Code = code;
    Description = description;
    OrganizationType = organizationType;
  }

  public void AddUsersToOrganization(User user)
  {
    _users.Add(user);
  }
}