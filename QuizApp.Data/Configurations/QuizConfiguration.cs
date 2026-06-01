using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizApp.Domain;

internal class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(q => q.Title)
            .IsUnique();

        builder.HasOne(q => q.Author)
            .WithMany(u => u.AuthoredQuizzes)
            .HasForeignKey(q => q.AuthorId);
    }
}