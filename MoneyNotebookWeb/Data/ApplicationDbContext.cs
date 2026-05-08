using Microsoft.EntityFrameworkCore;
using MoneyNotebookWeb.Models.Entities;

namespace MoneyNotebookWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<MoneyEntry> MoneyEntries { get; set; }
    }
}
