using System.ComponentModel.DataAnnotations.Schema;

namespace JwtAuthSample.Model.Entity
{
    public class User : BaseModel
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [Column(TypeName = "varchar(64)")]
        public string? UserName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [Column(TypeName = "varchar(64)")]
        public string? Email { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Column(TypeName = "varchar(24)")]
        public string? Phone { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string? Avatar { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public string? Birthday { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [Column(TypeName = "varchar(32)")]
        public string? Password { get; set; }

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime LastLoginTime { get; set; }

        /// <summary>
        /// 最后登录IP
        /// </summary>
        [Column(TypeName = "varchar(32)")]
        public string? LastLoginIp { get; set; }
    }
}
