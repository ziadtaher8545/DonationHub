using DonationHub.Application;
using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace DonationHub.Api.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected readonly IMediator _mediator;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public BaseController(IMediator imediator, IStringLocalizer<SharedResource> localizer)
        {
            _mediator = imediator;
            _localizer = localizer;
        }



        protected string GetEmailByToken() => User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException("You must to Log in First.");
        protected Guid GetIdByToken()
        {
            if (User.Identity?.IsAuthenticated != true || !Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                throw new UnauthorizedAccessException("You must be logged in with a valid user ID.");
            }

            return userId;
        }

        protected ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(new { isSucess = true, Data = result.Data });
            else
            {
                return ToProblem(result.Error);
            }

        }

        protected ActionResult<T> ToCreatedAtActionResult<T>(Result<T> result, string actionName, string controllerName, Func<T, object> routeValues)
        {
            if (!result.IsSuccess)
                return ToProblem(result.Error);

            var data = result.Data!;

            return CreatedAtAction(actionName, controllerName, routeValues(data), new { isSuccess = true, Data = data });
        }
        protected ActionResult ToActionResult(Result result)
        {
            if (result.IsSuccess)
                return new OkObjectResult(new { isSuccess = true });

            return ToProblem(result.Error);
        }
        protected ObjectResult ToProblem(Error error)
        {


            var status = error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.PayloadTooLarge => StatusCodes.Status413PayloadTooLarge,
                ErrorType.UnprocessableEntity => StatusCodes.Status422UnprocessableEntity,
                ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
                ErrorType.Failure => StatusCodes.Status500InternalServerError,
                _ => StatusCodes.Status500InternalServerError
            };
            var problem = new ProblemDetails
            {
                Status = status,
                Title = _localizer[error.Code].ResourceNotFound ? error.Message : _localizer[error.Code].Value,
                Type = $"https://httpstatuses.io/{status}",
                Extensions = {
                    ["code"] = error.Code
                }
            };

            return new ObjectResult(problem)
            {
                StatusCode = status
            };
        }


    }
}
