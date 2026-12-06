using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevPortfolio.Web.Data.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Slug)
            .IsRequired()
            .HasMaxLength(160);

        builder.Property(p => p.Summary)
            .IsRequired()
            .HasMaxLength(400);

        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.ProblemStatement)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.Solution)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.Responsibilities)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.Architecture)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.DatabaseDesign)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.ChallengesAndLessons)
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.GitHubUrl)
            .HasMaxLength(500);

        builder.Property(p => p.DemoUrl)
            .HasMaxLength(500);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(ProjectStatus.Draft);

        builder.Property(p => p.IsFeatured)
            .HasDefaultValue(false);

        builder.Property(p => p.SortOrder)
            .HasDefaultValue(0);

        builder.Property(p => p.CreatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(p => p.UpdatedAtUtc)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(p => p.Slug)
            .IsUnique()
            .HasDatabaseName("IX_Projects_Slug");

        builder.HasIndex(p => new { p.Status, p.IsFeatured, p.SortOrder })
            .HasDatabaseName("IX_Projects_Status_IsFeatured_SortOrder");
    }
}
