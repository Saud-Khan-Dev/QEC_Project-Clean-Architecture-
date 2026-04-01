using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Qec.Application.Common.Interface.Token;
using Qec.Domain.Entities.cs;
using Qec.Infrastructure.Configuration;

namespace Qec.Infrastructure.Security.Token;

public class JwtToken(IOptions<JwtSetting> options) : IJwtToken
{
  public string GenerateToken(User user)
  {
    var claims = new[]
    {
      new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
      new Claim("OrganizationId",user.OrganizationId.ToString()),
      new Claim(JwtRegisteredClaimNames.Email,user.Email),
      new Claim(ClaimTypes.Role,user.Role.ToString()),
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.Secret));
    var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
       issuer: options.Value.Issuer,
        audience: options.Value.Audience,
        claims: claims,
        expires: DateTime.UtcNow.AddDays(options.Value.ExpiryMinutes),
        signingCredentials: cred

      );
    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}