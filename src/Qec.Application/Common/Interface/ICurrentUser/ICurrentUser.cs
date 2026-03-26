namespace Qec.Application.Common.Interface.ICurrentUser;

public interface ICurrentUser
{
  public int CurrentUserId { get; }
  public string CurrentUserRole { get; }
  public int OrganizationId { get; }

}