namespace Qec.Domain.Entities.cs;

public class Organization
{
  public int Id { get; set; }
  public string Name { get; private set; } = null!;
  public string Code { get; private set; } = null!;
  public string Description { get; private set; } = null!;

  public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

  private readonly List<User> _users = new();
  public IReadOnlyCollection<User> Users => _users;

  private Organization() { }

  public Organization(string name, string code, string description)
  {
    Name = name;
    Code = code;
    Description = description;
  }

  public void AddUsersToOrganization(User user)
  {
    _users.Add(user);
  }
}