using Microsoft.Extensions.Localization;
using DonationHub.Application.Validators;
using DonationHub.Application;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.CancelCampaign
{
    public class CancelCampaignValidator : LocalizedValidator<CancelCampaignCommand>
    {
        public CancelCampaignValidator(IStringLocalizer<SharedResource> localizer) : base(localizer)
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage(_ => Message("Id Mustn't Be Empty."));
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(_ => Message("Email Mustn't Be Empty."))
                .EmailAddress().WithMessage(_ => Message("Should Be Valid Email Address"));
        }

    }
}
