using back_blog.Controllers;
using Microsoft.EntityFrameworkCore;
namespace back_blog.Data;

public class BlogContext : DbContext
{
    public BlogContext(DbContextOptions<BlogContext> options) : base(options) {}
    public DbSet<Cours > Cours { get; set; }
        
}