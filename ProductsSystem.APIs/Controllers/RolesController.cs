using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProductsSystem.BLL;
using ProductsSystem.Common;
using ProductsSystem.DAL;

namespace ProductsSystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IRoleManager _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RolesController(IRoleManager roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<ActionResult<GeneralResult>> CreateRole([FromBody] RoleCreateDto roleCreateDto)
        {
            var result = await _roleManager.CreateRoleAsync(roleCreateDto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("assign")]
        public async Task<ActionResult<GeneralResult>> AssignRole([FromBody] AssignRoleDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return NotFound(GeneralResult.NotFound("User not found."));

            var result = await _userManager.AddToRoleAsync(user, dto.RoleName);
            if (!result.Succeeded)
                return BadRequest(GeneralResult.Fail(result.Errors.First().Description));

            return Ok(GeneralResult.SuccessResult("Role assigned successfully."));
        }
    }
}