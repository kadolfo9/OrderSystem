using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace OrderSystem.Services;

public class JwtService
{
    // private readonly IConfiguration _configuration;
    // private readonly IUserRepository _userRepository;
    //
    // public JwtService(IConfiguration configuration, IUserRepository userRepository)
    // {
    //     _configuration = configuration;
    //     _userRepository = userRepository;
    // }
    //
    // private Dictionary<string, string> Settings()
    // {
    //     return new Dictionary<string, string> {
    //         { "JWT_SECRET_TOKEN", Environment.GetEnvironmentVariable("JWT_SECRET_TOKEN")! },
    //         { "JWT_VALID_ISSUER", Environment.GetEnvironmentVariable("JWT_VALID_ISSUER")! },
    //         { "JWT_VALID_AUDIENCE", Environment.GetEnvironmentVariable("JWT_VALID_AUDIENCE")! },
    //         { "JWT_EXPIRATION", _configuration.GetSection("Authentication")["ExpirationInDays"]! }
    //     };
    // }
    //
    // public string GenerateToken(string userId, string userRoles)
    // {
    //     var settings = Settings();
    //     var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["JWT_SECRET_TOKEN"]));
    //     var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    //     
    //     var user = _userRepository.GetUserById(userId).Result;
    //     
    //     var claims = new[]
    //     {
    //         new Claim(JwtRegisteredClaimNames.Sub, userId),
    //         new Claim(ClaimTypes.Role, userRoles),
    //         new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    //         new Claim(ClaimTypes.NameIdentifier, userId),
    //         new Claim(ClaimTypes.Email, user!.Email!),
    //     };
    //
    //     var token = new JwtSecurityToken(
    //         issuer: settings["JWT_VALID_ISSUER"],
    //         audience: settings["JWT_VALID_AUDIENCE"],
    //         claims: claims,
    //         expires: DateTime.UtcNow.AddDays(
    //             Convert.ToDouble(settings["JWT_EXPIRATION"])
    //         ),
    //         signingCredentials: credentials
    //     );
    //
    //     return new JwtSecurityTokenHandler().WriteToken(token);
    // }
    //
    // public ClaimsPrincipal ValidateToken(string token)
    // {
    //     var tokenHandler = new JwtSecurityTokenHandler();
    //     var settings = Settings();
    //     var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["JWT_SECRET_TOKEN"]));
    //
    //     try
    //     {
    //         var claimsPrincipal = tokenHandler.ValidateToken(token, new TokenValidationParameters
    //         {
    //             ValidateIssuerSigningKey = true,
    //             IssuerSigningKey = key,
    //             ValidateIssuer = true,
    //             ValidIssuer = settings["JWT_VALID_ISSUER"],
    //             ValidateAudience = true,
    //             ValidAudience = settings["JWT_VALID_AUDIENCE"],
    //         }, out SecurityToken validatedToken);
    //
    //         return claimsPrincipal;
    //     }
    //     catch (SecurityTokenException ex)
    //     {
    //         throw new ApplicationException("Token has expired");
    //     }
    // }
}