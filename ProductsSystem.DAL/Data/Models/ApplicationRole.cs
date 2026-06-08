using Microsoft.AspNetCore.Identity;

namespace ProductsSystem.DAL
{
    public class ApplicationRole : IdentityRole
    {
        public string? Description { get; set; }
    }
}