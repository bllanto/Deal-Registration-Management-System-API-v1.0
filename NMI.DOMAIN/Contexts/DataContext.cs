using NMI.DOMAIN.Contexts.Entities;
using Microsoft.EntityFrameworkCore;

namespace NMI.DOMAIN.Contexts
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options){}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){}

        public DbSet<CompanyDetail> CompanyDetail{ get; set; }
    }
}
