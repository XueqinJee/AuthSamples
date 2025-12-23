using JwtAuthSample.Services;
using JwtAuthSample.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JwtAuthSample.Controllers
{
    [ApiController]
    [Route("{Controller}")]
    public class AccountController : ControllerBase
    {
        private readonly IAuthTokenService _tokenService;

        public AccountController(IAuthTokenService tokenService)
        {
            _tokenService = tokenService;
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login()
        {
            var data = await _tokenService.CreateJwtToken("Admin", "");
            return new JsonResult(data);
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody]TokenViewModel model)
        {
            var data= await _tokenService.RefreshToken(model);
            return new JsonResult(data);
        }
    }
}
