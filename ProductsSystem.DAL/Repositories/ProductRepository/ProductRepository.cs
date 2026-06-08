using Microsoft.EntityFrameworkCore;

namespace ProductsSystem.DAL
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetAllWithCategoryAsync()
            => await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();

        public async Task<Product?> GetByIdWithCategoryAsync(int id)
            => await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
    }
}