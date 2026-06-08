using Microsoft.AspNetCore.Identity;
using ProductsSystem.Common;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class RoleManager : IRoleManager
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public RoleManager(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<GeneralResult> CreateRoleAsync(RoleCreateDto roleCreateDto)
        {
            var role = new ApplicationRole { Name = roleCreateDto.RoleName };
            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
                return GeneralResult.Fail(result.Errors.First().Description);

            return GeneralResult.SuccessResult("Role created successfully.");
        }
    }
}