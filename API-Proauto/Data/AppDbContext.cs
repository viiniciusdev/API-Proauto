using Microsoft.EntityFrameworkCore;
using API_Proauto.Models;

namespace API_Proauto.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Associado> Associados { get; set; }
    }
}