using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using DonationHub.Application.Common.Options;
using FluentValidation;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.CreateDonation
{
    public class CreateDonationCommandValidator : LocalizedValidator<CreateDonationCommand>
    {
        public CreateDonationCommandValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {


            RuleFor(x => x.CampaignId)
                .NotEmpty()
                .WithMessage(_ => Message("Campaign ID is required."));
            RuleFor(x => x.DonorId)
               .NotEmpty()
               .WithMessage(_ => Message("Donor ID is required."));

            RuleFor(x => x.Amount)
                .NotEmpty()
                .WithMessage(_ => Message("Amount is required."));

            RuleFor(x => x.Currency)
                .NotEmpty()
                .WithMessage(_ => Message("Currency is required."))
                .Length(3)
                .WithMessage(_ => Message("Currency must contain exactly 3 characters."))
                .Matches("^[a-zA-Z]{3}$")
                .WithMessage(_ => Message("Currency must contain exactly 3 letters."));
        }
    }
}
