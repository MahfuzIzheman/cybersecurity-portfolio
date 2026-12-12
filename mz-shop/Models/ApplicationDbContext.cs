namespace _MZ_Shop.Models
{
    using Microsoft.EntityFrameworkCore;
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<AddUser> AddUsers { get; set; }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<OrderInformation> OrderInformations { get; set; }

    }
}
