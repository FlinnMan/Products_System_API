using Microsoft.AspNetCore.Mvc;
using ProductsSystem.BLL;
using ProductsSystem.Common;

namespace ProductsSystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly IImageManager _imageManager;
        public ImageController(IImageManager imageManager) { _imageManager = imageManager; }

        [HttpPost("upload")]
        public async Task<ActionResult<GeneralResult<ImageUploadResultDto>>> Upload([FromForm] ImageUploadDto dto)
        {
            var result = await _imageManager.UploadImageAsync(dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("products/{id:int}/image")]
        public async Task<ActionResult<GeneralResult>> SetProductImage(int id, [FromForm] ImageUploadDto dto)
        {
            var result = await _imageManager.SetProductImageAsync(id, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("categories/{id:int}/image")]
        public async Task<ActionResult<GeneralResult>> SetCategoryImage(int id, [FromForm] ImageUploadDto dto)
        {
            var result = await _imageManager.SetCategoryImageAsync(id, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }
    }
}