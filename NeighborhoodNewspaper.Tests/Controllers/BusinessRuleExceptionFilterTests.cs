using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using NeighborhoodNewspaper.Api.Filters;
using NeighborhoodNewspaper.BLL.Services;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class BusinessRuleExceptionFilterTests
{
    private static ExceptionContext Context(Exception exception)
        => new(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), new List<IFilterMetadata>()) { Exception = exception };

    [Fact]
    public void OnException_BusinessRuleException_ReturnsBadRequestAndHandlesException()
    {
        var context = Context(new BusinessRuleException("invalid"));
        new BusinessRuleExceptionFilter().OnException(context);
        var result = Assert.IsType<BadRequestObjectResult>(context.Result);
        Assert.Equal(400, ((ProblemDetails)result.Value!).Status);
        Assert.True(context.ExceptionHandled);
    }

    [Fact]
    public void OnException_DbUpdateException_ReturnsConflictAndHandlesException()
    {
        var context = Context(new DbUpdateException());
        new BusinessRuleExceptionFilter().OnException(context);
        var result = Assert.IsType<ConflictObjectResult>(context.Result);
        Assert.Equal(409, ((ProblemDetails)result.Value!).Status);
        Assert.True(context.ExceptionHandled);
    }

    [Fact]
    public void OnException_UnknownException_RemainsUnhandled()
    {
        var context = Context(new InvalidOperationException());
        new BusinessRuleExceptionFilter().OnException(context);
        Assert.False(context.ExceptionHandled);
        Assert.Null(context.Result);
    }
}
