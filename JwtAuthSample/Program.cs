using JwtAuthSample.Configs;
using JwtAuthSample.Model;
using JwtAuthSample.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddControllers();
builder.Services.AddMemoryCache();

builder.Services.AddOptions<JwtConfigOptions>()
    .Bind(configuration.GetSection(JwtConfigOptions.Name))
    .ValidateDataAnnotations()
    .ValidateOnStart();

#region Jwt≈‰÷√
builder.Services.AddScoped<IAuthTokenService, AuthTokenService>();
builder.Services.AddAuthentication().AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    var jwtConfig = configuration.GetSection(JwtConfigOptions.Name).Get<JwtConfigOptions>()!;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256, SecurityAlgorithms.RsaSha256],
        ValidTypes = [JwtConstants.HeaderType],
        ValidAudience = jwtConfig.Audience,
        ValidateAudience = true,
        ValidIssuer = jwtConfig.Issuer,
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = jwtConfig.SymmetricSecurityKey,
        RequireExpirationTime = true,
        RequireSignedTokens = true,
        NameClaimType = ClaimTypes.Name,
        RoleClaimType = ClaimTypes.Role,
    };
    options.SaveToken = true;
    options.UseSecurityTokenValidators = true;
});
#endregion


#region  ˝æ›ø‚≈‰÷√
builder.Services.AddDbContext<MyDbContext>(options =>
{
    options.UseSqlServer(configuration.GetConnectionString("SqlServer"));
});
#endregion

var app = builder.Build();
app.UseRouting();
app.MapControllerRoute(
    "default", "{controller=Home}/{action=Index}/{id?}");

app.Run();

