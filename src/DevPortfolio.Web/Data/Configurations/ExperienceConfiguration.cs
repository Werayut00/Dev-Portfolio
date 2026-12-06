using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevPortfolio.Web.Data.Configurations;

public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> builder)
    {
        builder.ToTable("Experiences", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_Experiences_DateRange",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Company)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Position)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(e => e.StartDate)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(e => e.EndDate)
            .HasColumnType("date");

        builder.Property(e => e.IsCurrent)
            .HasDefaultValue(false);

        builder.Property(e => e.SortOrder)
            .HasDefaultValue(0);

        builder.HasIndex(e => new { e.IsCurrent, e.StartDate })
            .HasDatabaseName("IX_Experiences_IsCurrent_StartDate");
    }
}
