using Microsoft.EntityFrameworkCore;
using Housing_Management_Client.Models;

namespace Housing_Management_Client.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; } = null!;
    }
}
