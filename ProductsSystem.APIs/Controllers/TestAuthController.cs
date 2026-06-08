using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ProductsSystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestAuthController : ControllerBase
    {
        [HttpGet("TestV01")]
        [Authorize]
        public ActionResult TestV01() => Ok("You are authenticated.");

        [HttpGet("TestV02")]
        [Authorize(Policy = "UserOnly")]
        public ActionResult TestV02() => Ok("You are authorized as User.");

        [HttpGet("TestV03")]
        [Authorize(Policy = "AdminOnly")]
        public ActionResult TestV03() => Ok("You are authorized as Admin.");
    }
}