using MES.Domain.Base.Interfaces;
using MES.Hubs;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Localization;

namespace MES.Controllers
{
    public class ErrorController : BaseController
    {
        public ErrorController(IUnitOfWork unitOfWork, IHubContext<SystemHub> systemHub, IStringLocalizer<MessageResource> localizer)
        : base(unitOfWork, systemHub, localizer)
        {
        }

        [Route("error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            StatusCodeErrorModel model = new();
            var statusCodeResult = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            model.OriginalPath = statusCodeResult.OriginalPath;
            model.OriginalQueryString = statusCodeResult.OriginalQueryString;
            model.Code = statusCode;

            switch (statusCode)
            {
                case 400:
                    model.Message = _localizer["Bad Request"];
                    model.Description = _localizer["The server could not understand the request due to invalid syntax."];
                    break;
                case 401:
                    model.Message = _localizer["Unauthorized"];
                    model.Description = _localizer["The request has not been applied because it lacks valid authentication credentials for the target resource."];
                    break;
                case 402:
                    model.Message = _localizer["Payment Required"];
                    model.Description = _localizer["Reserved for future use."];
                    break;
                case 403:
                    model.Message = _localizer["Forbidden"];
                    model.Description = _localizer["The server understood the request but refuses to authorize it."];
                    break;
                case 404:
                    model.Message = _localizer["Not Found"];
                    model.Description = _localizer["The origin server did not find a current representation for the target resource or is not willing to disclose that one exists."];
                    break;
                case 405:
                    model.Message = _localizer["Method Not Allowed"];
                    model.Description = _localizer["The method received in the request-line is known by the origin server but not supported by the target resource."];
                    break;
                case 500:
                    model.Message = _localizer["Internal Server Error"];
                    model.Description = _localizer["The server encountered an unexpected condition that prevented it from fulfilling the request."];
                    break;
                case 501:
                    model.Message = _localizer["Bad Request"];
                    model.Description = _localizer["The server could not understand the request due to invalid syntax."];
                    break;
                case 502:
                    model.Message = _localizer["Bad Gateway"];
                    model.Description = _localizer["The server, while acting as a gateway or proxy, received an invalid response from an inbound server it accessed while attempting to fulfill the request."];
                    break;
                case 503:
                    model.Message = _localizer["Server Unavailable"];
                    model.Description = _localizer["The server is currently unable to handle the request due to a temporary overload or scheduled maintenance, which will likely be alleviated after some delay."];
                    break;
                case 504:
                    model.Message = _localizer["Gateway Timeout"];
                    model.Description = _localizer["The server, while acting as a gateway or proxy, did not receive a timely response from an upstream server it needed to access in order to complete the request."];
                    break;
                default:
                    model.Message = _localizer["Unhandled Error"];
                    model.Description = _localizer["Unhandled error occured."];
                    break;
            }

            return View("CustomError", model);
        }
    }
}
