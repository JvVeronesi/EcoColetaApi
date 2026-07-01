using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EcoColetaApi.ViewModels;
using Microsoft.IdentityModel.Tokens;

namespace EcoColetaApi.Services;

public class AuthService(IConfiguration configuration) : IAuthService
{
    public AuthResponseViewModel GerarToken(AuthRequestViewModel request)
    {
        if (request.Usuario != "admin" || request.Senha != "Eco@123")
        {
            throw new UnauthorizedAccessException("Credenciais invalidas.");
        }

        var expiraEm = DateTime.UtcNow.AddHours(2);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, request.Usuario),
            new Claim(ClaimTypes.Role, "OperadorESG")
        };

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expiraEm,
            signingCredentials: credentials);

        return new AuthResponseViewModel
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEm = expiraEm
        };
    }
}
