using DevPortfolio.Web.Controllers;
using DevPortfolio.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Tests.Controllers;

public class ErrorControllerTests
{
    private static ErrorController CreateController()
    {
        return new ErrorController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };
    }

    [Fact]
    public void HttpStatusCodeHandler_404_ReturnsNotFoundViewWith404Status()
    {
        var controller = CreateController();

        var result = Assert.IsType<ViewResult>(controller.HttpStatusCodeHandler(StatusCodes.Status404NotFound));

        Assert.Equal("NotFound", result.ViewName);
        Assert.Equal(StatusCodes.Status404NotFound, controller.Response.StatusCode);
    }

    [Fact]
    public void HttpStatusCodeHandler_500_ReturnsServerErrorViewWithModel()
    {
        var controller = CreateController();

        var result = Assert.IsType<ViewResult>(controller.HttpStatusCodeHandler(StatusCodes.Status500InternalServerError));

        Assert.Equal("ServerError", result.ViewName);
        Assert.Equal(StatusCodes.Status500InternalServerError, controller.Response.StatusCode);
        Assert.IsType<ErrorViewModel>(result.Model);
    }
}
