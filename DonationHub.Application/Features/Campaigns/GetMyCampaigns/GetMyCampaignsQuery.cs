using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Application.Dtos.Campaigns.Params;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.GetMyCampaigns
{
    public class GetMyCampaignsQuery : IRequest<Result<PagedList<CampaignFullDto>>>
    {
        public CampaignQueryParams QueryParams { get; set; }
    }
}
