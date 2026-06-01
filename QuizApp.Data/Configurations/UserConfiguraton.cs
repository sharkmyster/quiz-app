using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizApp.Domain;

internal class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(u => u.Username)
            .IsUnique(); // usernames must be unique at the DB level

        builder.Property(u => u.Role)
           .HasConversion<string>()  // stores "User", "Author", "Admin" instead of 0, 1, 2
           .IsRequired();
    }
}