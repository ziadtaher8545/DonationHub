using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Dtos.Donations;
using DonationHub.Application.Dtos.Donations.Params;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.GetDonations
{
    public record GetDonationsQuery(DonationQueryParams Params) : IRequest<Result<PagedList<DonationDto>>>
    {
    }
}
