using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SampleApi.ModelBindingInjection;

/// <summary>
/// Runs after model binding, so the route, the headers, and the JSON body are already parsed.
/// MVC creates the controller before this filter runs, so the services that need the PartnerContext stay deferred.
/// </summary>
public class PartnerNameFilter(ICurrentPartnerProvider _currentPartnerProvider) : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var request = context.ActionArguments.Values.OfType<IPartnerRequest>().SingleOrDefault();
        if (request is null)
        {
            return; // The endpoint is not partner-scoped.
        }

        switch (request.PartnerName)
        {
            case Found found:
                _currentPartnerProvider.ProvidePartnerName(found.Name);
                break;
            case Missing:
                context.Result = new BadRequestObjectResult("partnerName is missing");
                break;
            case Ambiguous:
                context.Result = new BadRequestObjectResult("partnerName is ambiguous");
                break;
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
