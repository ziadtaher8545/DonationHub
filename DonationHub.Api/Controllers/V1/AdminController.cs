using DonationHub.Application;
using DonationHub.Application.Features.Admin.CreateStaff;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace DonationHub.Api.Controllers.V1
{

    [Authorize(Roles = "Admin")]
    public class AdminController : BaseController
    {

        public AdminController(IMediator mediator, IStringLocalizer<SharedResource> localizer) : base(mediator, localizer)
        {

        }
        [HttpPost("staff")]
        public async Task<ActionResult> staff(CreateStaffCommand command)
        {
            var result = await _mediator.Send(command);
            return ToActionResult(result);
        }
      
    }
}
