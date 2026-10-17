using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
namespace WebApiHome6.Services;
public sealed class JwtTokenFactory(IConfiguration configuration)
{
    public (string Token, DateTime ExpiresAtUtc) Create(string username, TimeSpan? lifetime = null)
    {
        var jwt = configuration.GetSection("Jwt");
        var expires = DateTime.UtcNow.Add(lifetime ?? TimeSpan.FromMinutes(configuration.GetValue<int>("Jwt:ExpiresMinutes")));
        var credentials = new SigningCredentials(new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(jwt["SigningKey"]!)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], [new Claim("Name", username), new Claim(ClaimTypes.Role, "Student")], expires: expires, signingCredentials: credentials);
        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
