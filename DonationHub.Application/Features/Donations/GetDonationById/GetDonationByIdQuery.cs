using DonationHub.Application.Dtos.Donations;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.GetDonationById
{
    public record GetDonationByIdQuery(Guid Id) : IRequest<Result<DonationDto>>
    {
    }
}
