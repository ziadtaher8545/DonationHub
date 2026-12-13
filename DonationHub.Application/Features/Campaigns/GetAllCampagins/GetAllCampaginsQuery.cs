using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Dtos.Campaigns.Params;
using DonationHub.Domain.Common.Results;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetAllCampagins
{
    public record GetAllCampaginsQuery : IRequest<Result<PagedList<CampaignDto>>>
    {
        public CampaignQueryParams queryParams { get; set; }
    }
}
