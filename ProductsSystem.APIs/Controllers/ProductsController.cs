using Microsoft.AspNetCore.Mvc;
using ProductsSystem.BLL;
using ProductsSystem.Common;

namespace ProductsSystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductManager _productManager;

        public ProductsController(IProductManager productManager)
        {
            _productManager = productManager;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<ProductReadDto>>>> GetAll([FromQuery] ProductQueryDto query)
        {
            var result = await _productManager.GetAllProductsAsync(query);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> GetById(int id)
        {
            var result = await _productManager.GetProductByIdAsync(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Create([FromBody] ProductCreateDto productCreateDto)
        {
            var result = await _productManager.CreateProductAsync(productCreateDto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<GeneralResult<ProductReadDto>>> Update(int id, [FromBody] ProductEditDto productEditDto)
        {
            if (id != productEditDto.Id)
                return BadRequest(new { Message = $"Route ID ({id}) does not match body ID ({productEditDto.Id})." });

            var result = await _productManager.UpdateProductAsync(productEditDto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<GeneralResult>> Delete(int id)
        {
            var result = await _productManager.DeleteProductAsync(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }
    }
}