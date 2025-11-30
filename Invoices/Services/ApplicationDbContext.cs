using Invoices.Models;
using Microsoft.EntityFrameworkCore;
namespace Invoices.Services
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        public DbSet<Invoice> Invoices { get; set; } = null!;
    }
}
