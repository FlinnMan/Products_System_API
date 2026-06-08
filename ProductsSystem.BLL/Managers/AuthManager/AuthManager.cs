using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProductsSystem.Common;
using ProductsSystem.DAL;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ProductsSystem.BLL
{
    public class AuthManager : IAuthManager
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtSettings _jwtSettings;

        public AuthManager(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<GeneralResult<TokenDto>> RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
                return GeneralResult<TokenDto>.Fail("Email is already registered.");

            var user = new ApplicationUser
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                UserName = registerDto.Email,
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
                return GeneralResult<TokenDto>.Fail(result.Errors.First().Description);

            await _userManager.AddToRoleAsync(user, "User");

            var claims = await BuildClaimsAsync(user);
            var token = GenerateJwtToken(claims);
            return GeneralResult<TokenDto>.SuccessResult(token, "User registered successfully.");
        }

        public async Task<GeneralResult<TokenDto>> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
                return GeneralResult<TokenDto>.Fail("Invalid email or password.");

            var passwordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!passwordValid)
                return GeneralResult<TokenDto>.Fail("Invalid email or password.");

            var claims = await BuildClaimsAsync(user);
            var token = GenerateJwtToken(claims);
            return GeneralResult<TokenDto>.SuccessResult(token);
        }

        private async Task<List<Claim>> BuildClaimsAsync(ApplicationUser user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.UserName!),
            };

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            return claims;
        }

        private TokenDto GenerateJwtToken(List<Claim> claims)
        {
            var keyBytes = Convert.FromBase64String(_jwtSettings.SecretKey);
            var key = new SymmetricSecurityKey(keyBytes);
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expireDate = DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes);

            var tokenString = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                signingCredentials: signingCredentials,
                expires: expireDate
            );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenString);
            return new TokenDto(token, _jwtSettings.DurationInMinutes);
        }
    }
}