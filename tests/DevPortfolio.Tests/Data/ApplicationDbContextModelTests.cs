using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DevPortfolio.Tests.Data;

public class ApplicationDbContextModelTests
{
    private static ApplicationDbContext CreateModelContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=.;Database=ModelVerificationOnly;Trusted_Connection=True;")
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public void Project_ShouldHaveUniqueSlugIndexAndExpectedConstraints()
    {
        using var context = CreateModelContext();
        var entity = context.Model.FindEntityType(typeof(Project));

        Assert.NotNull(entity);
        Assert.Equal("Projects", entity.GetTableName());

        var slugProperty = entity.FindProperty(nameof(Project.Slug));
        Assert.NotNull(slugProperty);
        Assert.False(slugProperty.IsNullable);
        Assert.Equal(160, slugProperty.GetMaxLength());

        var slugIndex = entity.GetIndexes()
            .SingleOrDefault(i => i.GetDatabaseName() == "IX_Projects_Slug");
        Assert.NotNull(slugIndex);
        Assert.True(slugIndex.IsUnique);

        var createdProperty = entity.FindProperty(nameof(Project.CreatedAtUtc));
        Assert.NotNull(createdProperty);
        Assert.Equal("datetime2", createdProperty.GetColumnType());
    }

    [Fact]
    public void Technology_ShouldHaveUniqueNameIndexAndCategoryIndex()
    {
        using var context = CreateModelContext();
        var entity = context.Model.FindEntityType(typeof(Technology));

        Assert.NotNull(entity);
        Assert.Equal("Technologies", entity.GetTableName());

        var nameIndex = entity.GetIndexes()
            .SingleOrDefault(i => i.GetDatabaseName() == "IX_Technologies_Name");
        Assert.NotNull(nameIndex);
        Assert.True(nameIndex.IsUnique);

        var categoryIndex = entity.GetIndexes()
            .SingleOrDefault(i => i.GetDatabaseName() == "IX_Technologies_Category");
        Assert.NotNull(categoryIndex);
    }

    [Fact]
    public void ProjectTechnology_ShouldHaveCompositePrimaryKeyAndCascadeDeletes()
    {
        using var context = CreateModelContext();
        var entity = context.Model.FindEntityType(typeof(ProjectTechnology));

        Assert.NotNull(entity);
        var pk = entity.FindPrimaryKey();
        Assert.NotNull(pk);
        Assert.Equal(
            new[] { nameof(ProjectTechnology.ProjectId), nameof(ProjectTechnology.TechnologyId) },
            pk.Properties.Select(p => p.Name).ToArray());

        var foreignKeys = entity.GetForeignKeys().ToList();
        Assert.Equal(2, foreignKeys.Count);
        Assert.All(foreignKeys, fk => Assert.Equal(DeleteBehavior.Cascade, fk.DeleteBehavior));
    }

    [Fact]
    public void ProjectImage_ShouldCascadeDeleteFromProjectAndIndexSortOrder()
    {
        using var context = CreateModelContext();
        var entity = context.Model.FindEntityType(typeof(ProjectImage));

        Assert.NotNull(entity);
        var fk = Assert.Single(entity.GetForeignKeys());
        Assert.Equal(typeof(Project), fk.PrincipalEntityType.ClrType);
        Assert.Equal(DeleteBehavior.Cascade, fk.DeleteBehavior);

        var sortIndex = entity.GetIndexes()
            .SingleOrDefault(i => i.GetDatabaseName() == "IX_ProjectImages_ProjectId_SortOrder");
        Assert.NotNull(sortIndex);
    }

    [Fact]
    public void Experience_ShouldHaveDateColumnsAndDateRangeCheckConstraint()
    {
        using var context = CreateModelContext();
        var designTimeModel = context.GetService<IDesignTimeModel>().Model;
        var entity = designTimeModel.FindEntityType(typeof(Experience));

        Assert.NotNull(entity);
        Assert.Equal("date", entity.FindProperty(nameof(Experience.StartDate))?.GetColumnType());
        Assert.Equal("date", entity.FindProperty(nameof(Experience.EndDate))?.GetColumnType());

        var checkConstraint = entity.GetCheckConstraints()
            .SingleOrDefault(c => c.Name == "CK_Experiences_DateRange");
        Assert.NotNull(checkConstraint);
    }

    [Fact]
    public void Education_ShouldHaveDateColumnsAndDateRangeCheckConstraint()
    {
        using var context = CreateModelContext();
        var designTimeModel = context.GetService<IDesignTimeModel>().Model;
        var entity = designTimeModel.FindEntityType(typeof(Education));

        Assert.NotNull(entity);
        Assert.Equal("Educations", entity.GetTableName());
        Assert.Equal("date", entity.FindProperty(nameof(Education.StartDate))?.GetColumnType());
        Assert.Equal("date", entity.FindProperty(nameof(Education.EndDate))?.GetColumnType());

        var checkConstraint = entity.GetCheckConstraints()
            .SingleOrDefault(c => c.Name == "CK_Educations_DateRange");
        Assert.NotNull(checkConstraint);
    }

    [Fact]
    public void ContactMessage_ShouldHaveExpectedIndexesAndLimits()
    {
        using var context = CreateModelContext();
        var entity = context.Model.FindEntityType(typeof(ContactMessage));

        Assert.NotNull(entity);
        Assert.Equal(254, entity.FindProperty(nameof(ContactMessage.Email))?.GetMaxLength());
        Assert.Equal(4000, entity.FindProperty(nameof(ContactMessage.Message))?.GetMaxLength());
        Assert.Equal("datetime2", entity.FindProperty(nameof(ContactMessage.CreatedAtUtc))?.GetColumnType());

        var index = entity.GetIndexes()
            .SingleOrDefault(i => i.GetDatabaseName() == "IX_ContactMessages_IsRead_CreatedAtUtc");
        Assert.NotNull(index);
    }
}
