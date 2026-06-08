using Microsoft.AspNetCore.Mvc;
using ProductsSystem.BLL;
using ProductsSystem.Common;

namespace ProductsSystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryManager _categoryManager;

        public CategoriesController(ICategoryManager categoryManager)
        {
            _categoryManager = categoryManager;
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<CategoryReadDto>>>> GetAll()
        {
            var result = await _categoryManager.GetAllCategoriesAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> GetById(int id)
        {
            var result = await _categoryManager.GetCategoryByIdAsync(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> Create([FromBody] CategoryCreateDto categoryCreateDto)
        {
            var result = await _categoryManager.CreateCategoryAsync(categoryCreateDto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<GeneralResult<CategoryReadDto>>> Update(int id, [FromBody] CategoryEditDto categoryEditDto)
        {
            if (id != categoryEditDto.Id)
                return BadRequest(new { Message = $"Route ID ({id}) does not match body ID ({categoryEditDto.Id})." });

            var result = await _categoryManager.UpdateCategoryAsync(categoryEditDto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<GeneralResult>> Delete(int id)
        {
            var result = await _categoryManager.DeleteCategoryAsync(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }
    }
}