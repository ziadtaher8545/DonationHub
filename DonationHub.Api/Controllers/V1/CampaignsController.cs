using Asp.Versioning;
using DonationHub.Application;
using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Dtos.Campaigns.Params;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Features.Campaigns.CancelCampaign;
using DonationHub.Application.Features.Campaigns.CreateCampaign;
using DonationHub.Application.Features.Campaigns.DeleteCampaign;
using DonationHub.Application.Features.Campaigns.GetAllCampagins;
using DonationHub.Application.Features.Campaigns.GetAllSuccessCampaigns;
using DonationHub.Application.Features.Campaigns.GetCampaignsById;
using DonationHub.Application.Features.Campaigns.GetMyCampaigns;
using DonationHub.Application.Features.Campaigns.UpdateCampaign;
using DonationHub.Application.Features.Donations.CreateDonation;
using DonationHub.Application.Features.Donations.GetDonationById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;

namespace DonationHub.Api.Controllers.V1
{
    [ApiVersion(1), ApiVersion(2)]
    public class CampaignsController : BaseController
    {

        public CampaignsController(IMediator mediator, IStringLocalizer<SharedResource> localizer) : base(mediator, localizer)
        {

        }
        [HttpPost]
        [Authorize(Policy = "CampaignManagement")]

        public async Task<ActionResult<CampaignFullDto>> CreateCampagin(CampaignToCreateDto request, CancellationToken ct)
        {

            var email = GetEmailByToken();
            var result = await _mediator.Send(new CreateCampaignCommand(request.TitleEn, request.TitleAr, request.DescriptionAr, request.DescriptionEn, request.GoalAmount, request.Currency, request.BnnerFileName, request.EndDate, request.CategoryId, email));
            return ToCreatedAtActionResult(result, nameof(GetCampaignById), "Campaigns", c => new { c.Id });

        }

        [HttpGet, AllowAnonymous]
        [EnableRateLimiting("global")]
        public async Task<ActionResult<PagedList<CampaignDto>>> GetCampaigns([FromQuery] CampaignQueryParams queryParams, CancellationToken ct)
        {

            var query = new GetAllCampaginsQuery();
            query.queryParams = queryParams;


            var campagins = await _mediator.Send(query, ct);
            return ToActionResult(campagins);
        }

        [HttpGet, AllowAnonymous, MapToApiVersion(2.0)]
        [EnableRateLimiting("global")]
        public async Task<ActionResult<PagedList<CampaignDto>>> GetCampaignsV2([FromQuery] CampaignQueryParams queryParams, CancellationToken ct)
        {

            var query = new GetAllCampaginsQuery();
            query.queryParams = queryParams;


            var campagins = await _mediator.Send(query, ct);
            return ToActionResult(campagins);
        }
        [HttpGet("success-stories"), AllowAnonymous]
        [EnableRateLimiting("global")]

        public async Task<ActionResult<PagedList<CampaignDto>>> GetSucessCampaigns([FromQuery] SuccessCampaignQueryParams queryParams, CancellationToken ct)
        {


            var query = new GetAllSuccessCampaignsQuery();
            query.QueryParams = queryParams;
            var campagins = await _mediator.Send(query, ct);
            return ToActionResult(campagins);
        }
        [HttpGet("{id:guid}"), AllowAnonymous]
        [EnableRateLimiting("global")]

        public async Task<ActionResult<CampaignDto>> GetCampaignById([FromRoute] Guid id, CancellationToken ct)
        {
            var request = new GetCampaignsByIdQuery(id);
            return ToActionResult(await _mediator.Send(request));
        }
        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "CampaignManagement")]

        public async Task<ActionResult> DeleteCampaigns([FromRoute] DeleteCampaignCommand request, CancellationToken ct)
        {
            return ToActionResult(await _mediator.Send(request));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = "CampaignManagement")]

        public async Task<ActionResult<CampaignFullDto>> UpdateCampaign([FromRoute] Guid id, [FromBody] CampaignsToUpdateDto request, CancellationToken ct)
        {
            var result = await _mediator.Send(new UpdateCampaignCommand(id, request.TitleEn, request.TitleAr, request.DescriptionEn, request.DescriptionAr, request.GoalAmount, request.Currency, request.EndDate, request.BannerFileName, request.RowVersion));
            return ToActionResult(result);


        }

        [HttpPatch("{id:guid}/cancel")]
        [Authorize]
        public async Task<ActionResult> CancelCampaign([FromRoute] Guid id, CancellationToken ct)
        {
            var userEmail = GetEmailByToken();
            var result = await _mediator.Send(new CancelCampaignCommand(id, userEmail), ct);

            return ToActionResult(result);
        }


        [HttpGet("mine")]
        [Authorize(Policy = "CampaignManagerOnly")]
        public async Task<ActionResult<PagedList<CampaignFullDto>>> GetMine([FromQuery] CampaignQueryParams queryParams, CancellationToken ct)
        {
            var query = new GetMyCampaignsQuery();
            query.QueryParams = queryParams;
            var result = await _mediator.Send(query, ct);
            return ToActionResult(result);
        }
        [Authorize, HttpPost("{campaignId:guid}/donations")]
        [EnableRateLimiting("donations")]
        public async Task<ActionResult<DonationDto>> CreateDonation([FromRoute] Guid campaignId, [FromBody] DonationCreationRequest request, CancellationToken ct)
        {
            var donorId = GetIdByToken();

            var result = await _mediator.Send(new CreateDonationCommand(donorId, campaignId, request.Amount, request.Currency), ct);
            return ToCreatedAtActionResult(result, nameof(DonationsController.GetDonationById), "Donations", d => new { id = d.Id });


        }

    }
}
