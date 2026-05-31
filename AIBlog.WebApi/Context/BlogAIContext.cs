using AIBlog.WebApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIBlog.WebApi.Context
{
    public class BlogAIContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
    "Server=FSI-PC\\SQLEXPRESS;Database=AIBlogDb;Integrated Security=True;TrustServerCertificate=True;"
);
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

    }
}
