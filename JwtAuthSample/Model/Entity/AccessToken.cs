using JwtAuthSample.Model.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace JwtAuthSample.Model.Entity {

    [Table("AccessToken")]
    [Comment("Token存放")]
    public class AccessToken : BaseModel {

        [ForeignKey(nameof(user))]
        [Comment("外键，用户")]
        public int UserId { get; set; }

        [Column(TypeName = "varchar(200)")]
        [Comment("Token ID")]
        public string? TokenId { get; set; }

        [Column(TypeName = "varchar(200)")]
        [Comment("刷新Token")]
        public string? RefreshToken { get; set; }

        [Comment("颁发时间")]
        public DateTime IssuedAt { get; set; }

        [Comment("过期时间")]
        public DateTime ExpiresAt { get; set; }

        [Comment("状态：0：None，1：有效、2：无效、3：过期")]
        public TokenStateEnum Status { get; set; }

        [Column(TypeName = "varchar(60)")]
        [Comment("设备")]
        public string? Device { get; set; }

        [Column(TypeName = "varchar(32)")]
        [Comment("设备IP")]
        public string? ClientIp { get; set; }

        [Column(TypeName = "varchar(200)")]
        [Comment("客户端 浏览器/设备信息")]
        public string? UserAgent { get; set; }

        [Comment("最后一次Token刷新时间")]
        public DateTime? LastRefreshAt { get; set; }

        public User? user { get; set; }
    }
}
