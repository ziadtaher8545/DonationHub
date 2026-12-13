using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Donations.MakeDonationSccess
{
    public class MakeDonationSccessCommandValidator : LocalizedValidator<MakeDonationSccessCommand>
    {
        public MakeDonationSccessCommandValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(d => d.Id).NotEmpty().WithMessage(_ => Message("Donation ID Is Required."));
        }
    }
}
