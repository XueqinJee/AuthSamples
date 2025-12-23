using JwtAuthSample.ViewModel;

namespace JwtAuthSample.Services
{
    public interface IAuthTokenService
    {
        /// <summary>
        /// 创建Token
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <param name="password">密码</param>
        /// <returns>返回Token 包含刷新Token</returns>
        Task<TokenViewModel> CreateJwtToken(string userName, string password);

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<TokenViewModel> RefreshToken(TokenViewModel model);
    }
}
