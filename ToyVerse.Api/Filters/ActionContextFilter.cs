// EatFresh.Api/Filters/ActionContextFilter.cs

using Microsoft.AspNetCore.Mvc.Filters;
using Serilog.Context;
using System;

namespace EatFresh.Api.Filters
{

    public class ActionContextFilter : IActionFilter
    {

        private IDisposable _actionContextProperty;


        public void OnActionExecuting(ActionExecutingContext context)
        {

            var controllerName = context.Controller.GetType().Name;


            var actionName = context.ActionDescriptor.RouteValues["action"];


            _actionContextProperty = LogContext.PushProperty("ActionName", $"{controllerName}.{actionName}");
        }


        public void OnActionExecuted(ActionExecutedContext context)
        {
            _actionContextProperty?.Dispose();
        }
    }
}