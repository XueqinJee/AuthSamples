using JwtAuthSample.Configs;
using JwtAuthSample.ViewModel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace JwtAuthSample.Services
{
    public class AuthTokenService : IAuthTokenService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly JwtBearerOptions _jwtBearerOptions;
        private readonly JwtConfigOptions _jwtConfigOptions;
        private readonly ILogger<AuthTokenService> _logger;

        public AuthTokenService(
            IMemoryCache memoryCache,
            IOptionsSnapshot<JwtBearerOptions> jwtBearerOptions,
            IOptions<JwtConfigOptions> jwtConfigOptions,
            ILogger<AuthTokenService> logger)
        {
            _memoryCache = memoryCache;
            _jwtBearerOptions = jwtBearerOptions.Get(JwtBearerDefaults.AuthenticationScheme);
            _jwtConfigOptions = jwtConfigOptions.Value;
            _logger = logger;
        }

        /// <summary>
        /// 创建Token
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        /// <returns></returns>
        public async Task<TokenViewModel> CreateJwtToken(string userName, string password)
        {
            var (tokenId, refreshToken) = await CreateRefreshToken(userName);
            var model = new TokenViewModel
            {
                Name = userName,
                LoginTime = DateTime.UtcNow,
                Token = CreateToken(userName, tokenId),
                RefreshToken = refreshToken
            };
            return model;
        }

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<TokenViewModel> RefreshToken(TokenViewModel model)
        {
            var tokenValidParams = _jwtBearerOptions.TokenValidationParameters.Clone();
            tokenValidParams.ValidateLifetime = false;

            var handler = _jwtBearerOptions.TokenHandlers.OfType<JwtSecurityTokenHandler>().FirstOrDefault() ?? new JwtSecurityTokenHandler();
            ClaimsPrincipal principal;
            try
            {
                principal = handler.ValidateToken(model.Token, tokenValidParams, out var _);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("无效的Token，详情：" + ex.Message);
                throw new BadHttpRequestException("Invalid Token");
            }

            // 严重刷新Token是否存在
            var tokenId = principal.Identities.First().Claims.First(x => x.Type == "TokenId").Value;
            var refreshToken = _memoryCache.Get<string>(tokenId);

            if (refreshToken != model.RefreshToken || string.IsNullOrEmpty(tokenId))
            {
                throw new BadHttpRequestException("Invalid Token"); 
            }
            _memoryCache.Remove(tokenId);
            return await CreateJwtToken(model.Name!, "123456");
        }

        public string CreateToken(string userName, string tokenId)
        {
            var securityTokenDescription = new SecurityTokenDescriptor()
            {
                Audience = _jwtConfigOptions.Audience,
                Issuer = _jwtConfigOptions.Issuer,
                Expires = DateTime.UtcNow.AddMinutes(_jwtConfigOptions.ExpiresMinute),
                SigningCredentials = new SigningCredentials(_jwtConfigOptions.SymmetricSecurityKey, SecurityAlgorithms.HmacSha256),

                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, userName),
                    new Claim("TokenId", tokenId),
                    new Claim(ClaimTypes.Role, "Admin")
                })
            };
            var handler = _jwtBearerOptions.TokenHandlers.OfType<JwtSecurityTokenHandler>().FirstOrDefault() ?? new JwtSecurityTokenHandler();
            var securityToken = handler.CreateToken(securityTokenDescription);
            var token = handler.WriteToken(securityToken);
            return token;
        }

        /// <summary>
        /// 创建 刷新Token
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        private Task<(string tokenId, string refrshToken)> CreateRefreshToken(string userName)
        {
            var tokenId = GetTokenKey(userName);

            var bytes = new byte[128];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            var refreshToken = Convert.ToBase64String(bytes);

            _memoryCache.Set(tokenId, refreshToken, DateTimeOffset.Now.Add(TimeSpan.FromDays(7)));
            return Task.FromResult((tokenId, refreshToken));
        }


        private string GetTokenKey(string userName)
        {
            return $"{userName}:{Guid.NewGuid().ToString("N")}";
        }
    }
}
