using Microsoft.EntityFrameworkCore;
using PaginationExample.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PaginationExample.Data.Configurations
{
    public class UserConfiguration: IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(150);

            // Seed 10 sample users
            var users = Enumerable.Range(1, 10)
                .Select(i => new User
                {
                    Id = i,
                    Name = $"User {i}",
                    Email = $"user{i}@example.com"
                });

            builder.HasData(users);
        }
    }
}
