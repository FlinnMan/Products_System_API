using Microsoft.AspNetCore.Mvc;
using ProductsSystem.BLL;
using ProductsSystem.Common;

namespace ProductsSystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthManager _authManager;

        public AuthController(IAuthManager authManager)
        {
            _authManager = authManager;
        }

        [HttpPost("register")]
        public async Task<ActionResult<GeneralResult<TokenDto>>> Register([FromBody] RegisterDto registerDto)
        {
            var result = await _authManager.RegisterAsync(registerDto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<GeneralResult<TokenDto>>> Login([FromBody] LoginDto loginDto)
        {
            var result = await _authManager.LoginAsync(loginDto);
            if (!result.Success) return Unauthorized(result);
            return Ok(result);
        }
    }
}