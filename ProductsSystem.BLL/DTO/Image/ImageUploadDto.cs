using Microsoft.AspNetCore.Http;

namespace ProductsSystem.BLL
{
    public class ImageUploadDto
    {
        public required IFormFile File { get; set; }
    }
}