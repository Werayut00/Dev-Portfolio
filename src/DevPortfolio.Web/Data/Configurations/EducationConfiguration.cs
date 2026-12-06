using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevPortfolio.Web.Data.Configurations;

public class EducationConfiguration : IEntityTypeConfiguration<Education>
{
    public void Configure(EntityTypeBuilder<Education> builder)
    {
        builder.ToTable("Educations", tableBuilder =>
        {
            tableBuilder.HasCheckConstraint(
                "CK_Educations_DateRange",
                "[EndDate] IS NULL OR [EndDate] >= [StartDate]");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Institution)
            .IsRequired()
            .HasMaxLength(180);

        builder.Property(e => e.Degree)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.FieldOfStudy)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Gpa)
            .HasMaxLength(20);

        builder.Property(e => e.Description)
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
            .HasDatabaseName("IX_Educations_IsCurrent_StartDate");
    }
}
