using DonationHub.Application.Dtos.Campaigns;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.GetCampaignsById
{
    public record GetCampaignsByIdQuery(Guid Id) : IRequest<Result<CampaignDto>>
    {
    }
}
