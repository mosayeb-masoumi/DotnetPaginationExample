using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using PaginationExample.Entities;

namespace PaginationExample.Data.Configurations
{
    public class JobConfiguration : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            builder.HasKey(j => j.Id);
            builder.Property(j => j.Title).IsRequired().HasMaxLength(100);
            builder.Property(j => j.Salary).HasPrecision(10, 2);

            builder.HasOne(j => j.User)
                   .WithMany(u => u.Jobs)
                   .HasForeignKey(j => j.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Seed 3 jobs for each user
            var jobs = new List<Job>();
            int idCounter = 1;
            for (int userId = 1; userId <= 10; userId++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    jobs.Add(new Job
                    {
                        Id = idCounter++,
                        Title = $"Job {j} for User {userId}",
                        Salary = 1000 + j * 500,
                        UserId = userId
                    });
                }
            }

            builder.HasData(jobs);
        }
    }
}
