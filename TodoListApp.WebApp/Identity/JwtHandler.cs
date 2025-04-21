using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using TodoListApp.WebApp.Extensions;
using TodoListApp.WebApp.Options;

namespace TodoListApp.WebApp.Identity;

public class JwtHandler
{
    private readonly JwtSettings jwtSettings;

    private readonly UserManager<AppUser> userManager;

    public JwtHandler(IConfiguration configuration, UserManager<AppUser> userManager)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(userManager);

        this.jwtSettings = configuration.GetSection("JsonWebTokenKeys").Get<JwtSettings>() ?? null!;
        this.userManager = userManager;
    }

    public async Task<string> CreateTokenAsync(AppUser user)
    {
        var signingCredentials = this.GetSigningCredentials();
        var claims = user.GetClaims(this.userManager);

        var tokenOptions = this.GenerateTokenOptions(signingCredentials, claims.ToList());

        return await Task.FromResult(new JwtSecurityTokenHandler().WriteToken(tokenOptions));
    }

    private SigningCredentials GetSigningCredentials()
    {
        var key = Encoding.UTF8.GetBytes(this.jwtSettings.IssuerSigningKey);
        var secret = new SymmetricSecurityKey(key);

        return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
    }

    private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
    {
        var tokenOptions = new JwtSecurityToken(
            issuer: this.jwtSettings.ValidIssuer,
            audience: this.jwtSettings.ValidAudience,
            claims: claims,
            signingCredentials: signingCredentials,
            expires: new DateTimeOffset(DateTime.UtcNow.AddDays(7)).DateTime);

        return tokenOptions;
    }
}
