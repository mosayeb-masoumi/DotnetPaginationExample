using Microsoft.EntityFrameworkCore;
using PaginationExample.Data.Configurations;
using PaginationExample.Entities;

namespace PaginationExample.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Job> Jobs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new JobConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
