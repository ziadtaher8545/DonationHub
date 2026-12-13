using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.GetDonationById
{
    public class GetDonationValidator : LocalizedValidator<GetDonationByIdQuery>
    {
        public GetDonationValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(_ => Message("Donation Id is required"));
        }
    }
}
