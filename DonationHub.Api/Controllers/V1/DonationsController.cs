using DonationHub.Application;
using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Dtos.Donations.Params;
using DonationHub.Application.Features.Donations.GetDonationById;
using DonationHub.Application.Features.Donations.GetDonations;
using DonationHub.Application.Features.Donations.GetMyDonations;
using DonationHub.Application.Features.Donations.MakeDonationSccess;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace DonationHub.Api.Controllers.V1
{
    //[Authorize]
    public class DonationsController : BaseController
    {
        public DonationsController(IMediator mediator, IStringLocalizer<SharedResource> localizer) : base(mediator, localizer)
        {

        }
        [Authorize, HttpGet("{id:Guid}")]
        [EnableRateLimiting("donations")]
        public async Task<ActionResult<DonationDto>> GetDonationById(Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new GetDonationByIdQuery(id), ct);
            return ToActionResult(result);
        }

        [HttpGet, Authorize(Roles = "Admin")]
        [EnableRateLimiting("donations")]

        public async Task<ActionResult<PagedList<DonationDto>>> GetDonations([FromQuery] DonationQueryParams queryParams, CancellationToken ct)
        {
            return ToActionResult(await _mediator.Send(new GetDonationsQuery(queryParams), ct));
        }

        [Authorize, HttpGet("mine")]
        [EnableRateLimiting("donations")]
        public async Task<ActionResult<PagedList<DonationDto>>> GetMyDonations([FromQuery] DonationOfSpecificUserParams queryParams, CancellationToken ct)
        {
            return ToActionResult(await _mediator.Send(new GetMyDonationsQuery(queryParams), ct));
        }

        [Authorize(Roles = "Admin"), HttpPost("{id:guid}/mark-succeeded")]
        [EnableRateLimiting("donations")]
        public async Task<ActionResult> MakeDoantionSuccess([FromRoute] Guid id, CancellationToken ct)
        {
            var result = await _mediator.Send(new MakeDonationSccessCommand(id), ct);
            return ToActionResult(result);

        }


    }
}
