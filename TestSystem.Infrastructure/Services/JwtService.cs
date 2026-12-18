using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TestSystem.Core.Configuration;
using TestSystem.Core.Entity;

namespace TestSystem.Infrastructure.Services;

public class JwtService
{
    private readonly JwtOptions _jwtOptions;
    private readonly SymmetricSecurityKey _signingKey;

    public JwtService(JwtOptions jwtOptions)
    {
        _jwtOptions = jwtOptions;
        _signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Secret));
    }
    public string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
        };
        var credentials = new SigningCredentials(_signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(issuer: _jwtOptions.Issuer, audience: _jwtOptions.Audience, claims: claims,
            signingCredentials: credentials, expires: DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}