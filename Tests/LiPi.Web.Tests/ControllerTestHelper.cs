using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;

namespace LiPi.Web.Tests;

internal static class ControllerTestHelper
{
    public static ControllerContext EmptyContext(HttpContext? httpContext = null)
    {
        return new ControllerContext(
            new ActionContext(
                httpContext ?? new DefaultHttpContext(),
                new RouteData(),
                new ControllerActionDescriptor(),
                new ModelStateDictionary()));
    }
}
