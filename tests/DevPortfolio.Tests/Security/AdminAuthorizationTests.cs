using System.Reflection;
using DevPortfolio.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Tests.Security;

public class AdminAuthorizationTests
{
    public static IEnumerable<object[]> ProtectedAdminControllers()
    {
        yield return new object[] { typeof(DashboardController) };
        yield return new object[] { typeof(ProjectsController) };
        yield return new object[] { typeof(TechnologiesController) };
        yield return new object[] { typeof(ExperiencesController) };
        yield return new object[] { typeof(EducationsController) };
        yield return new object[] { typeof(MessagesController) };
    }

    [Theory]
    [MemberData(nameof(ProtectedAdminControllers))]
    public void ProtectedAdminControllers_MustRequireAdminOnlyPolicyAndAdminArea(Type controllerType)
    {
        var areaAttr = controllerType.GetCustomAttribute<AreaAttribute>();
        Assert.NotNull(areaAttr);
        Assert.Equal("Admin", areaAttr.RouteValue);

        var authAttr = controllerType.GetCustomAttribute<AuthorizeAttribute>();
        Assert.NotNull(authAttr);
        Assert.Equal("AdminOnly", authAttr.Policy);
    }

    [Fact]
    public void AllAdminPostActions_MustEnforceValidateAntiForgeryToken()
    {
        var adminControllers = new[]
        {
            typeof(AccountController),
            typeof(DashboardController),
            typeof(ProjectsController),
            typeof(TechnologiesController),
            typeof(ExperiencesController),
            typeof(EducationsController),
            typeof(MessagesController)
        };

        foreach (var controller in adminControllers)
        {
            var postMethods = controller
                .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(m => m.GetCustomAttribute<HttpPostAttribute>() is not null)
                .ToList();

            foreach (var method in postMethods)
            {
                var hasAntiForgery = method.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>() is not null;
                Assert.True(
                    hasAntiForgery,
                    $"{controller.Name}.{method.Name} is an HTTP POST action without [ValidateAntiForgeryToken].");
            }
        }
    }
}
