using Qec.Application.Common.Interface.Security;

namespace Qec.Infrastructure.Security.PasswordHasher;

public class PasswordHasher : IHasher
{
  public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

  public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}