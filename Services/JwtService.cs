using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;


namespace Practica01.Services;

public class JwtService
{
    private readonly IConfiguration _config;
    public JwtService(IConfiguration config)
    {
        _config=config;
    }

    public string GenerateToken(string userId,string email,string role)
    {
        var jwSetting= _config.GetSection("Jwt");   
        var Key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwSetting["Key"]!));
        var credentials= new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

        var claims=new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };
        var Token=new JwtSecurityToken(
            issuer:jwSetting["Issuer"],
            audience:jwSetting["Audiennce"],
            claims:claims,
            expires:DateTime.UtcNow.AddMinutes(double.Parse(jwSetting["ExpireMinutes"]!)),
            signingCredentials:credentials
        );
        return new JwtSecurityTokenHandler().WriteToken(Token);

        
    }
}