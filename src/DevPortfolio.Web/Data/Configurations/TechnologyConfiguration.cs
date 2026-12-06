using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevPortfolio.Web.Data.Configurations;

public class TechnologyConfiguration : IEntityTypeConfiguration<Technology>
{
    public void Configure(EntityTypeBuilder<Technology> builder)
    {
        builder.ToTable("Technologies");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(t => t.Category)
            .IsRequired()
            .HasMaxLength(60);

        builder.HasIndex(t => t.Name)
            .IsUnique()
            .HasDatabaseName("IX_Technologies_Name");

        builder.HasIndex(t => t.Category)
            .HasDatabaseName("IX_Technologies_Category");
    }
}
