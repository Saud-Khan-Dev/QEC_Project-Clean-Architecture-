namespace Qec.Application.Common.Interface.Token;

public interface IJwtToken
{
  string GenerateToken(GenerateTokenParamter paramter);
}

