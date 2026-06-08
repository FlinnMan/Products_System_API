using ProductsSystem.Common;

namespace ProductsSystem.BLL
{
    public interface IAuthManager
    {
        Task<GeneralResult<TokenDto>> RegisterAsync(RegisterDto registerDto);
        Task<GeneralResult<TokenDto>> LoginAsync(LoginDto loginDto);
    }
}