using DonationHub.Application.Dtos.Donations;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.CreateDonation
{
    public record CreateDonationCommand(Guid DonorId, Guid CampaignId, decimal Amount, string Currency) : IRequest<Result<DonationDto>>
    {

    }
}
