using Microsoft.AspNetCore.Mvc;

namespace NeighborhoodNewspaper.Tests.Controllers;

internal static class ControllerTestHelpers
{
    public static OkObjectResult AssertOk<T>(ActionResult<T> result)
    {
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.IsType<T>(ok.Value);
        return ok;
    }

    public static CreatedAtActionResult AssertCreated<T>(ActionResult<T> result, string actionName, int id)
    {
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(actionName, created.ActionName);
        Assert.Equal(id, created.RouteValues!["id"]);
        Assert.IsType<T>(created.Value);
        return created;
    }
}
