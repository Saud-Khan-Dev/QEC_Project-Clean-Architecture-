namespace Qec.Application.Common.Interface.Security;

public interface IHasher
{
  string Hash(string password);
  bool Verify(string password, string hash);
}