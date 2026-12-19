using Hotels.Application.DTOs;
using Hotels.Application.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Hotels.Infrastructure.Auth;

public class AuthService(IOptions<JwtSettings> jwtOptions, IOptions<AdminCredentials> adminOptions) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;
    private readonly AdminCredentials _adminCredentials = adminOptions.Value;

    public LoginResponse? Login(LoginRequest request)
    {
        if (!isvalidadmin(request))
        {
            return null;
        }
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryInMinutes);
        var tokenHandler = new JsonWebTokenHandler();
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, "Admin")
            ]),
            Expires = expiresAt,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return new LoginResponse(token, expiresAt);
    }

    private bool isvalidadmin(LoginRequest request)
    {
        var userOk = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(request.Username),
            Encoding.UTF8.GetBytes(_adminCredentials.Username));
        var passwordOk = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(request.Password),
            Encoding.UTF8.GetBytes(_adminCredentials.Password));
        return userOk && passwordOk;
    }

}
