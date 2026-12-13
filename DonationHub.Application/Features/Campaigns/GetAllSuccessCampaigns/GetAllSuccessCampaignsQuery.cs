using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Dtos.Campaigns.Params;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.GetAllSuccessCampaigns
{
    public record GetAllSuccessCampaignsQuery : IRequest<Result<PagedList<CampaignDto>>>
    {
        public SuccessCampaignQueryParams QueryParams { get; set; }


    }
}
