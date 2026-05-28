using DN_Digifarm_API.Entities;
using DN_Digifarm_API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DN_Digifarm_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _userService;

        public AuthController(UserManager<IdentityUser> userManager, IAuthService userService)
        {
            _userService = userService;
        }

        [Route("login")]
        [HttpPost]
        public async Task<ActionResult> logIn([FromBody] LoginRequest request)
        {
            var result = await _userService.logIn(request);

            return Ok(result);
        }

        [Route("logout")]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> logOut()
        {
            var username = User.FindFirst("Email")?.Value;
            var result = await _userService.logOut(username);

            return Ok(result);
        }
    }
}
