using Microsoft.EntityFrameworkCore;
using Review_7_Web_API.Models.Entities;

namespace Review_7_Web_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Policy> Policies {  get; set; }
        public DbSet<PremiumPayments> PremiumPayments { get; set; }
    }
}