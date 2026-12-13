using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.MakeDonationSccess
{
    public record MakeDonationSccessCommand(Guid Id):IRequest<Result>
    {
    }
}
