using Microsoft.EntityFrameworkCore;

namespace Lab3.Models
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options) { }
        public DbSet<Pharmacy> Pharmacies => Set<Pharmacy>();
        public DbSet<Medicine> Medicines => Set<Medicine>();
        public DbSet<MyUser> MyUsers => Set<MyUser>();
    }
}
