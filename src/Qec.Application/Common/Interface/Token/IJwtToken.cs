using Qec.Domain.Entities.cs;

namespace Qec.Application.Common.Interface.Token;

public interface IJwtToken
{
  string GenerateToken(User user);
}

