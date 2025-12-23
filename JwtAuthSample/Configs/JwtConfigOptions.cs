using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace JwtAuthSample.Configs
{
    public class JwtConfigOptions
    {
        public static readonly string Name = "JwtConfig";

        public static readonly double DefaultExpiresMinute = 30d;
        public static readonly Encoding DefaultEncoding = Encoding.UTF8;

        [Required]
        public string? Issuer { get; set; }

        [Required]
        public string? Audience { get; set; }

        [Required]
        [MinLength(20, ErrorMessage = "密钥最小长度 20")]
        public string? SymmetricSecurityStringKey { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public double ExpiresMinute { get; set; } = DefaultExpiresMinute;

        public Encoding Encoding { get; set; } = DefaultEncoding;

        public SymmetricSecurityKey SymmetricSecurityKey => new SymmetricSecurityKey(Encoding.GetBytes(SymmetricSecurityStringKey!));
    }
}
