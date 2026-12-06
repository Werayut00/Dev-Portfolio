using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevPortfolio.Web.Data.Configurations;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.ToTable("ContactMessages");

        builder.HasKey(cm => cm.Id);

        builder.Property(cm => cm.Name)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(cm => cm.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.Property(cm => cm.Subject)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cm => cm.Message)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(cm => cm.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(cm => cm.IsRead)
            .HasDefaultValue(false);

        builder.HasIndex(cm => new { cm.IsRead, cm.CreatedAtUtc })
            .HasDatabaseName("IX_ContactMessages_IsRead_CreatedAtUtc");
    }
}
