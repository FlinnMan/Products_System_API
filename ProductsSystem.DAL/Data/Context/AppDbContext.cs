using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProductsSystem.DAL
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public AppDbContext() : base() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public override int SaveChanges()
        {
            AuditLog();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AuditLog();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void AuditLog()
        {
            var dateTime = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries<IAuditEntity>())
            {
                if (entry.State == EntityState.Added)
                    entry.Entity.CreatedAt = dateTime;
                else if (entry.State == EntityState.Modified)
                    entry.Entity.UpdatedAt = dateTime;
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var createdAt = new DateTime(2026, 5, 20, 10, 0, 0);

            var _categories = new List<Category>
            {
                new Category { Id = 1, Name = "Electronics", CreatedAt = createdAt },
                new Category { Id = 2, Name = "Accessories", CreatedAt = createdAt },
                new Category { Id = 3, Name = "Wearables", CreatedAt = createdAt },
            };

            var _products = new List<Product>
            {
                new Product { Id = 1, Title = "Wireless Mouse", Description = "Ergonomic wireless mouse", Price = 15.99m, Count = 120, CategoryId = 2, CreatedAt = createdAt },
                new Product { Id = 2, Title = "Mechanical Keyboard", Description = "RGB backlit mechanical keyboard", Price = 49.99m, Count = 75, CategoryId = 2, CreatedAt = createdAt },
                new Product { Id = 3, Title = "USB-C Charger", Description = "Fast charging adapter", Price = 29.99m, Count = 200, CategoryId = 1, CreatedAt = createdAt },
                new Product { Id = 4, Title = "Headphones", Description = "Over-ear noise cancellation", Price = 89.99m, Count = 50, CategoryId = 1, CreatedAt = createdAt },
                new Product { Id = 5, Title = "Smartwatch", Description = "Fitness tracking smartwatch", Price = 129.99m, Count = 30, CategoryId = 3, CreatedAt = createdAt },
            };

            modelBuilder.Entity<Category>().HasData(_categories);
            modelBuilder.Entity<Product>().HasData(_products);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

        public virtual DbSet<Product> Products => Set<Product>();
        public virtual DbSet<Category> Categories => Set<Category>();
        public virtual DbSet<Cart> Carts => Set<Cart>();
        public virtual DbSet<CartItem> CartItems => Set<CartItem>();
        public virtual DbSet<Order> Orders => Set<Order>();
        public virtual DbSet<OrderItem> OrderItems => Set<OrderItem>();
    }
}