using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TodoListApp.WebApp.Options;

namespace TodoListApp.WebApp.Extensions;

/// <summary>
/// Extension methods for configuring JWT authentication services.
/// </summary>
public static class AddJwtTokenServicesExtensions
{
    /// <summary>
    /// Configures JWT authentication based on settings from configuration and adds it to the service collection.
    /// </summary>
    /// <param name="services">The service collection to which the authentication services will be added.</param>
    /// <param name="configuration">The application configuration that holds JWT settings.</param>
    public static void AddJwtTokenServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Bind JWT settings from configuration
        var bindJwtSettings = new JwtSettings();
        configuration.Bind("JsonWebTokenKeys", bindJwtSettings);

        // Register JWT settings as a singleton service
        _ = services.AddSingleton(bindJwtSettings);

        // Configure JWT authentication
        _ = services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuerSigningKey = bindJwtSettings.ValidateIssuerSigningKey,
                IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(bindJwtSettings.IssuerSigningKey)),
                ValidateIssuer = bindJwtSettings.ValidateIssuer,
                ValidIssuer = bindJwtSettings.ValidIssuer,
                ValidateAudience = bindJwtSettings.ValidateAudience,
                ValidAudience = bindJwtSettings.ValidAudience,
                RequireExpirationTime = bindJwtSettings.RequireExpirationTime,
                ValidateLifetime = bindJwtSettings.RequireExpirationTime,
                ClockSkew = TimeSpan.FromDays(1),
            };

            // Configure how JWT tokens are retrieved from incoming requests
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    // Attempt to read token from cookies
                    var accessToken = context.Request.Cookies["jwt"];

                    if (!string.IsNullOrEmpty(accessToken))
                    {
                        context.Token = accessToken;
                    }
                    else
                    {
                        context.Token = null;
                    }

                    return Task.CompletedTask;
                },
            };
        });
    }
}
