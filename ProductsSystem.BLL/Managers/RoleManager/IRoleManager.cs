using ProductsSystem.Common;

namespace ProductsSystem.BLL
{
    public interface IRoleManager
    {
        Task<GeneralResult> CreateRoleAsync(RoleCreateDto roleCreateDto);
    }
}